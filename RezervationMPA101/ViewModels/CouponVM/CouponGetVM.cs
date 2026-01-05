namespace RezervationMPA101.ViewModels.CouponVM
{
    public class CouponGetVM
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CouponTitle { get; set; } = null!;
    }
}
