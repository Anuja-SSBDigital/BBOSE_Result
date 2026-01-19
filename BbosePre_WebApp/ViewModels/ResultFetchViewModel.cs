using System.ComponentModel.DataAnnotations;

namespace BbosePre_WebApp.ViewModels
{
    public class ResultFetchViewModel
    {
        [Required(ErrorMessage = "ExamRoll Number No is required")]
        public string ExamrollNumber { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        public string DateOfBirth { get; set; }
    }
}
