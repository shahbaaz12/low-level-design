namespace SplitWise.Models
{
    public class Group
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public DateTime CreatedOn { get; set; }
        public int  CreatedBy { get; set; }
        public IList<User> Users { get; set; }

        

        public List<Expense> Expenses { get; set; }

    }
}
