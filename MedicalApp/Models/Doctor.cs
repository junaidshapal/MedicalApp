using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace MedicalApp.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter name"), MaxLength(20)]
        [DataType(DataType.Text)]
        public string Name { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Please enter age bigger than {1}")]

        //[RegularExpression("^[a-zA-Z]-$*", ErrorMessage = "Special character should not be entered")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Please Enter Speciality."), MaxLength(20)]
        public string Speciality { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Registration number should start from {1}")]
        public string RegNo { get; set; } = null!; 


    }
}
