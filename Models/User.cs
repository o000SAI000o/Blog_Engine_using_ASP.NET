namespace ASP_Task_Manager.Models
{
    public class User
    {
        public int Id{get; set;} // primary key : EF will auto detect
        public string Name{get; set;}
        public string Email{get; set;}
        public string Password{get; set;}
    }
}