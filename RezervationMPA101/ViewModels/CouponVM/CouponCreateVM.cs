namespace RezervationMPA101.ViewModels.CouponVM
{
    public class CouponCreateVM
    {
        public int Id { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CouponTitle { get; set; } = null!;
    }
}
