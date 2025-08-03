namespace SplitWise.Models
{
    public class User
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Password { get; set; }

        public IList<Group> Groups { get; set; }

 
    }
}
