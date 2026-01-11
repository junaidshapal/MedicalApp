using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter name"), MaxLength(20)]
        [Column(TypeName = "nvarchar(12)")]
        public string  Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid age")]
        [Column(TypeName = "nvarchar(12)")]
        public int Age { get; set; }

        [StringLength(11, ErrorMessage = "Do not enter more than 11 characters")]
        [DisplayName("Phone Number")]
        [Column(TypeName = "nvarchar(12)")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Address"), MaxLength(30)]
        [Column(TypeName = "nvarchar(12)")]
        public string Address { get; set; } = string.Empty;

        [RegularExpression("^[0-9]{5}-[0-9]{7}-[0-9]$", ErrorMessage ="Please enter a valid CNIC")]
        [Column(TypeName = "nvarchar(12)")]
        public string CNIC { get; set; } = string.Empty;
    }
}
