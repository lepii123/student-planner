using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Putanja greške iz sheme → ključ polja kao kod DataAnnotations (D19, D38).</summary>
public sealed class JsonSchemaValidatorTests
{
    [Theory]
    [InlineData("", "$")]
    [InlineData("/title", "Title")]
    [InlineData("/dueTime", "DueTime")]
    [InlineData("/subtasks", "Subtasks")]
    [InlineData("/subtasks/0/title", "Subtasks[0].Title")]
    [InlineData("/subtasks/12", "Subtasks[12]")]
    [InlineData("/a~1b", "A/b")] // JSON Pointer escape: ~1 = "/"
    [InlineData("/+1", "+1")]     // nije indeks: samo znamenke
    [InlineData("/", "$")]        // polje praznog imena na korijenu
    public void ToFieldKey_MapsPointerToModelStateKey(string pointer, string expected)
    {
        Assert.Equal(expected, JsonSchemaValidator.ToFieldKey(pointer));
    }
}
