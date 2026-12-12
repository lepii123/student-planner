using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace StudentPlanner.Api.Data;

/// <summary>Prepoznavanje MySQL grešaka koje servisi pretvaraju u 400 umjesto 500.</summary>
public static class MySqlErrors
{
    // MySQL greška 1062 = ER_DUP_ENTRY (povreda jedinstvenog indeksa).
    private const int DuplicateKey = 1062;

    /// <summary>
    /// INSERT/UPDATE je odbio jedinstveni indeks. Događa se kad dva istovremena zahtjeva prođu
    /// provjeru u servisu, pa drugi zapis zaustavi tek baza.
    /// </summary>
    public static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { Number: DuplicateKey };
}
