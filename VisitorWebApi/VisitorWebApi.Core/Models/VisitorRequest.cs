using System.ComponentModel.DataAnnotations;

namespace VisitorWebApi.Core.Models
{
    public class VisitorRequest
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Visitor Name is required.")]
        [StringLength(100, ErrorMessage = "Visitor Name cannot exceed 100 characters.")]
        public string VisitorName { get; set; }

        [Required(ErrorMessage = "Mobile Number is required.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Company Name is required.")]
        [StringLength(100, ErrorMessage = "Company Name cannot exceed 100 characters.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Person To Meet is required.")]
        [StringLength(100, ErrorMessage = "Person To Meet cannot exceed 100 characters.")]
        public string PersonToMeet { get; set; }

        [Required(ErrorMessage = "Purpose is required.")]
        [StringLength(250, ErrorMessage = "Purpose cannot exceed 250 characters.")]
        public string Purpose { get; set; }

        [Required(ErrorMessage = "Visit Date is required.")]
        public DateTime VisitDate { get; set; }

        public string Status { get; set; }
        public string Remarks { get; set; }
    }
}