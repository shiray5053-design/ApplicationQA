using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class TestSuites
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Projects? Project { get; set; }
        public List<TestCases> TestCases { get; set; } = new();
        public List<TestRun> TestRuns { get; set; } = new();
    }
}
