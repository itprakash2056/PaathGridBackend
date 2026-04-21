using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.Entities.MasterSetup
{
    public class Gender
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
