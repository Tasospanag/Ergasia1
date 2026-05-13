using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class SampleRecord
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        public bool Activation { get; set; }
    }
}
// using System.ComponentModel.DataAnnotations;

// public class SampleRecord
// {
//     public int Id { get; set; }

//     [Required]
//     [MinLength(3)]
//     public string Name { get; set; } = string.Empty;

//     [Required]
//     [DataType(DataType.Date)]
//     [CustomValidation(typeof(SampleRecord), nameof(ValidateDate))]
//     public DateTime Date { get; set; }

//     public bool Activation { get; set; }

//     public static ValidationResult? ValidateDate(DateTime date, ValidationContext context)
//     {
//         return date.Date > DateTime.UtcNow.Date
//             ? new ValidationResult("Date cannot be in the future")
//             : ValidationResult.Success;
//     }
// }

