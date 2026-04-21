using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.Entities.MasterSetup
{
    public class Salution
    {
        public int Id { get; set; }
        [Required]
        public string SalutionName { get; set; }
        [Required]
        public string SalutionDescription { get; set; }
        [Required]
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

    }
}
