using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.DTOs.MasterSetup
{
    public class GenderDto
    {

        public int Id { get; set; }
        [Required]
        public string GenderName { get; set; }
        [Required]
        public string GenderCode { get; set; }
        [Required]
        public string GenderDescription { get; set; }
        [Required]
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
