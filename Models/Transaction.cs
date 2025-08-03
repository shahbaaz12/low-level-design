namespace SplitWise.Models
{
    public class Transaction
    {
        public User UserFrom { get; set; }
        public User UserTo { get; set; }
        public int Amount { get; set; }
    }
}
