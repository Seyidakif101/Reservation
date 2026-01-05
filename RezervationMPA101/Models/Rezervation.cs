using RezervationMPA101.Models.BaseEnt;
using System.ComponentModel.DataAnnotations;
namespace RezervationMPA101.Models
{
    public class Rezervation:BaseEn
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        [EmailAddress]
        public string Email { get; set; } = null!;
        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public int CouponId { get; set; }
        public Coupon Coupon { get; set; } = null!;
        public bool isBoarding { get; set; }
        public bool isFooding { get; set; }
        public bool isSightseeing { get;set; }
        public bool isTermsAccepted { get; set; }
    }
}
