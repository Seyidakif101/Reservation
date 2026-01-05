using RezervationMPA101.Models.BaseEnt;

namespace RezervationMPA101.Models
{
    public class Coupon:BaseEn
    {
        public DateTime CreatedDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CouponTitle { get; set; } = null!;
    }
}
