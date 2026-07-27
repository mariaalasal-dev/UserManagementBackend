namespace UserManagementBackend.Integrations
/// <summary>
/// Represents a company from the JSONPlaceholder API.
/// Contains all fields returned by the API.
/// </summary>
{
    public class JsonPlaceholderCompany
    {
        public string Name { get; set; } = string.Empty;

        public string CatchPhrase { get; set; } = string.Empty;

        public string Bs { get; set; } = string.Empty;
    }
}
