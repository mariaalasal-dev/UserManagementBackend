namespace UserManagementBackend.Integrations
{
    /// <summary>
    /// Represents geographical coordinates from the JSONPlaceholder API.
    /// Contains all fields returned by the API.
    /// </summary>
    public class JsonPlaceholderGeo
    {
        public string Lat { get; set; } = string.Empty;

        public string Lng { get; set; } = string.Empty;
    }
}
