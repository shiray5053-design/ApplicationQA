using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Projects
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<TestSuites> TestSuites { get; set; } = new();
    }
}
