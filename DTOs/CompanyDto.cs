namespace UserManagementBackend.DTOs
{
    /// <summary>
    /// Data transfer object for updating a company.
    /// Contains only the fields that can be updated.
    /// </summary>
    public class CompanyDto
    {
        public string? Name { get; set; }
        public string? CatchPhrase { get; set; }
        public string? Bs { get; set; }
    }
}
