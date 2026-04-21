using System.ComponentModel.DataAnnotations;

namespace PaathGridSelfBackend.Entities.MasterSetup
{
    public class BloodGroup
    {

        public int Id { get; set; }
        [Required]
        public string BloodGroupName { get; set; }
        [Required]
        public string BloodGroupCode { get; set; }
        [Required]
        public string BloodGroupDescription { get; set; }
        [Required]

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }


    }
}
