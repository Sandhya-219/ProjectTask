using System.ComponentModel.DataAnnotations;

namespace ProjectTask.Data
{
    public class ProjectResources
    {
        [Key]
        public int resource_id { get; set; }
        [Required(ErrorMessage = "Resource Name is Required")]
        public string resource_name { get; set; }

    }
}
