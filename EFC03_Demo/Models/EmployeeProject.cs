using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
	internal class EmployeeProject
	{
        //[Key]
        //[ForeignKey(nameof(Employee))]
        //public int EmployeeId { get; set; }

        //[InverseProperty(nameof(Employee.EmployeeProject))]
        //public virtual Employee Employee { get; set; } = null!;

        //public int ProjectId { get; set; }

        //[InverseProperty(nameof(Project.ProjectEmployees))]
        //public virtual Project Project { get; set; } = null!;

        public int EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public Employee? Employee { get; set; }

        public int ProjectId { get; set; }
        [ForeignKey(nameof(ProjectId))]
        public Project? Project { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }
}
