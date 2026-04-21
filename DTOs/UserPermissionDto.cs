namespace PaathGridSelfBackend.DTOs
{
    public class UserPermissionDto
    {
        public string ModuleName { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
