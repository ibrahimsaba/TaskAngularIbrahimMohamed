using System.ComponentModel.DataAnnotations.Schema;

namespace LastITI.Models
{
    public class Department
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
    }
}
