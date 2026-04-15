using System.ComponentModel.DataAnnotations;

namespace ProjectTask.Data
{
    public class Project
    {
        [Key]
        public int project_id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        public string project_name { get; set; }

        [Required(ErrorMessage = "Project year is required")]
        public int project_year { get; set; }

        [Required(ErrorMessage = "Project description is required")]
        public string project_description { get; set; }
    }
}


