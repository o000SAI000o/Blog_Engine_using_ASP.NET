using System.Reflection.Metadata;

namespace ASP_Task_Manager.Models
{
    public class TaskItem
    {
        public int Id { get; set;} //primary key
        public string Title { get; set;}
        public string Description { get; set;}
        public bool isCompleted { get; set;}
        public string Priority { get; set; }  // Low, Medium, High, Severe
        public int OrderIndex { get; set; }   // For drag-drop ordering

        //relationship later
        public int UserId { get; set;} //foreign key which refers to Id of user in User model
        public User User { get; set;} //navigation property
    }
}