using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_1.Enttities
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
