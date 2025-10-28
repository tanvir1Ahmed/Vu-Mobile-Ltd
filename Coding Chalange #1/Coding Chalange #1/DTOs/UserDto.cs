using System.ComponentModel.DataAnnotations;

namespace Coding_Chalange__1.DTOs
{
    public class UserDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
