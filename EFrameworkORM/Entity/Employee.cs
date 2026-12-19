
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EFrameWorkORM.Entity
{
    [Table("Employee")]
    public class Employee
    {
        [Key]
        [Column("emp_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id{get;set;}

        [Column("first_name")]
        public string FirstName{get;set;}

        [Column("last_name")]
        public string LastName{get;set;}

        [Column("salary")]
        public double salary{get;set;}

        [Column("hire_date")]
        public DateTime HireDate{get;set;}

        [Column("dept_id")]
        public int DeptId{get;set;}

        [ForeignKey("DeptId")]
        public Department Department { get; set; }

        [Column("email")]
        public string Email{get;set;}
    }
}