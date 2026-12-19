
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EFrameWorkORM.Entity
{
    [Table("Department")]
    public class Department
    {
        [Key]
        [Column("dept_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DeptId { get; set; }

        [Column("dept_name")]
        public string DepartmentName { get; set; }

        [Column("location")]
        public string Loation { get; set; }
    }
}