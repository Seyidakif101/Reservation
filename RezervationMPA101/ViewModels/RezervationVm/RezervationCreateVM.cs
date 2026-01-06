using RezervationMPA101.Models;
using System.ComponentModel.DataAnnotations;

namespace RezervationMPA101.ViewModels.RezervationVm
{
    public class RezervationCreateVM
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        [EmailAddress]
        public string Email { get; set; } = null!;
        public string CouponName { get; set; } = null!;
        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public bool isBoarding { get; set; }
        public bool isFooding { get; set; }
        public bool isSightseeing { get; set; }
        [Required(ErrorMessage = "Şərtləri qəbul etməlisiniz")]
        public bool? isTermsAccepted { get; set; }

    }
}
