using System.ComponentModel.DataAnnotations.Schema;

namespace Dinopol_ELNET1_MVC.Models
{
    public class Student
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public string Name { get; set; }
        public string Course { get; set; }
        public int Age { get; set; }
    }
}