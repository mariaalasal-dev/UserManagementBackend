namespace UserManagementBackend.Integrations
{
    /// <summary>
    /// Represents a user from the JSONPlaceholder API.
    /// Contains all fields returned by the API.
    /// </summary>
    public class JsonPlaceholderUser
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Website { get; set; } = string.Empty;

        public JsonPlaceholderAddress Address { get; set; } = new();

        public JsonPlaceholderCompany Company { get; set; } = new();
    }
}
