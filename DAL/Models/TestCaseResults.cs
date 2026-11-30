using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class TestCaseResults
    {
        public int Id { get; set; }
        public int TestRunId { get; set; }
        public int TestCaseId { get; set; }
        public string Result { get; set; }
        public TestRun? TestRun { get; set; }
        public TestCases? TestCase { get; set; }

        public List<Bugs> Bugs { get; set; } = new();
    }
}
