namespace UserManagementBackend.Integrations
{
    /// <summary>
    /// Represents an address from the JSONPlaceholder API.
    /// Contains all fields returned by the API.
    /// </summary>
    public class JsonPlaceholderAddress
    {
        public string Street { get; set; } = string.Empty;

        public string Suite { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Zipcode { get; set; } = string.Empty;

        public JsonPlaceholderGeo Geo { get; set; } = new();
    }
}
