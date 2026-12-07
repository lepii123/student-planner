using System.Globalization;
using System.Text.Json;
using Json.Pointer;
using Json.Schema;

namespace StudentPlanner.Api.Services;

/// <summary>
/// JSON Schema validacija tijela zahtjeva (PLAN 9.3, O14). Sheme iz mape Schemas/ učitavaju se
/// jednom pri pokretanju (singleton); neispravna ili nepostojeća shema ruši pokretanje, a ne
/// prvi zahtjev. Greške se vraćaju s istim ključevima kao DataAnnotations ("Title",
/// "Subtasks[0].Title"), pa ih frontend prikazuje jednako bez obzira na izvor (D19).
/// </summary>
public sealed class JsonSchemaValidator
{
    public const string CreateTask = "create-task";

    private static readonly EvaluationOptions Options = new()
    {
        OutputFormat = OutputFormat.List,
        RequireFormatValidation = true, // inače je "format": "date" samo napomena, ne provjera
        IncludeApplicatorErrors = false, // bez zbirnih "properties/items nije prošao" — samo stvarne greške
    };

    private readonly Dictionary<string, (JsonSchema Schema, JsonElement Document)> schemas = [];

    public JsonSchemaValidator(IWebHostEnvironment environment)
    {
        foreach (var name in new[] { CreateTask })
        {
            var path = Path.Combine(environment.ContentRootPath, "Schemas", $"{name}.schema.json");
            using var parsed = JsonDocument.Parse(File.ReadAllText(path));
            var document = parsed.RootElement.Clone(); // kopija koja živi i nakon Dispose
            // Vlastiti registar: globalni ne dopušta ponovnu registraciju istog $id (npr. više
            // test-servera u jednom procesu).
            var options = new BuildOptions { SchemaRegistry = new SchemaRegistry() };
            schemas[name] = (JsonSchema.Build(document, options), document);
        }
    }

    /// <summary>Shema kakva je u datoteci (za GET /schemas/{name}); null ako ne postoji.</summary>
    public JsonElement? GetDocument(string name) =>
        schemas.TryGetValue(name, out var entry) ? entry.Document : null;

    /// <summary>Greške po polju; prazno ako je instanca valjana.</summary>
    public IReadOnlyDictionary<string, string[]> Validate(string name, JsonElement instance)
    {
        var (schema, document) = schemas[name];
        var results = schema.Evaluate(instance, Options);
        if (results.IsValid)
        {
            return new Dictionary<string, string[]>();
        }

        var errors = new Dictionary<string, List<string>>();
        foreach (var detail in results.Details ?? [])
        {
            foreach (var (keyword, message) in detail.Errors ?? new Dictionary<string, string>())
            {
                var location = detail.InstanceLocation.ToString();
                // "required" se prijavljuje na objektu; ključ je svako polje koje nedostaje.
                var keys = keyword == "required"
                    ? MissingProperties(document, instance, location)
                        .Select(property => ToFieldKey($"{location}/{property}"))
                    : [ToFieldKey(location)];
                foreach (var key in keys.DefaultIfEmpty(ToFieldKey(location)))
                {
                    (errors.TryGetValue(key, out var list) ? list : errors[key] = []).Add(message);
                }
            }
        }

        if (errors.Count == 0)
        {
            errors["$"] = ["The request body does not match the schema."]; // nevaljano nikad ne prolazi tiho
        }
        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    /// <summary>
    /// JSON Pointer instance → ključ polja kao u ModelStateu: "/subtasks/0/title" →
    /// "Subtasks[0].Title"; korijen ("") → "$" (kao kod neispravnog JSON-a).
    /// </summary>
    public static string ToFieldKey(string pointer)
    {
        if (string.IsNullOrEmpty(pointer))
        {
            return "$";
        }

        var key = "";
        foreach (var segment in pointer[1..].Split('/'))
        {
            var name = segment.Replace("~1", "/").Replace("~0", "~");
            key += IsIndex(name, out var index)
                ? $"[{index}]"
                : (key.Length == 0 ? "" : ".") + (name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name[1..]);
        }
        return key.Length == 0 ? "$" : key;
    }

    // Samo "0", "12"… (bez predznaka i razmaka), kao indeksi u JSON Pointeru.
    private static bool IsIndex(string segment, out int index) =>
        int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out index);

    // Popis "required" iz dijela sheme za taj objekt, minus polja koja instanca ima. Dio sheme se
    // traži po putanji instance (ime → properties, indeks → items); SchemaLocation iz biblioteke
    // za stavke niza nije pouzdan. Dovoljno za naše jednostavne sheme (bez $ref/allOf).
    private static IEnumerable<string> MissingProperties(JsonElement document, JsonElement instance, string instanceLocation)
    {
        var schemaPart = document;
        foreach (var segment in instanceLocation.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            var name = segment.Replace("~1", "/").Replace("~0", "~");
            var found = IsIndex(name, out _)
                ? schemaPart.TryGetProperty("items", out var items) ? items : (JsonElement?)null
                : schemaPart.TryGetProperty("properties", out var properties) && properties.TryGetProperty(name, out var property)
                    ? property : null;
            if (found is not { } next)
            {
                return [];
            }
            schemaPart = next;
        }

        var target = JsonPointer.Parse(instanceLocation).Evaluate(instance);
        if (!schemaPart.TryGetProperty("required", out var required) || target is not { ValueKind: JsonValueKind.Object } obj)
        {
            return [];
        }

        return required.EnumerateArray()
            .Select(r => r.GetString()!)
            .Where(property => !obj.TryGetProperty(property, out _));
    }
}
