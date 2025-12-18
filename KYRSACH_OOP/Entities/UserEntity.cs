using System.Collections.Generic;

namespace KYRSACH_OOP.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int Rating { get; set; }
        public List<string> History { get; set; } = new List<string>();
    }
}