namespace StudentPlanner.Tests.Integration;

/// <summary>Lažne Google OAuth postavke za testove (ApiFactoryBase); nisu pravi Google klijent.</summary>
public static class TestGoogle
{
    public const string ClientId = "test-client-id.apps.googleusercontent.com";

    public const string RedirectUri = "http://localhost/api/v1/integrations/google/callback";
}
