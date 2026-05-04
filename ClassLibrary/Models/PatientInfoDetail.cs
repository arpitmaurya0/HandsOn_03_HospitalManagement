using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Models
{
    public class PatientInfoDetail
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(25)]
        public string PatientName { get; set; }
        [Required]
        public int Age {  get; set; }
        [Required]
        [StringLength(10)]
        public string Gender { get; set; }
        [Required]
        [StringLength(4)]
        public string BloodGroup { get; set; }
        [Required]
        [StringLength(10)]
        public string ContactNumber { get; set; }
        [Required]
        [StringLength(30)]
        [EmailAddress]
        public string Email {  get; set; }
    }
}
