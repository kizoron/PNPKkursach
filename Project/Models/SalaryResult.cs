using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    public class SalaryResult
    {
        public Employee Employee { get; set; } = new();
        public int Experience { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Accrued { get; set; }
        public decimal Tax { get; set; }
        public decimal NetSalary { get; set; }
    }
}
