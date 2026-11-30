using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class TestCases
    {
        public int Id { get; set; }
        public int TestSuiteId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Steps { get; set; }
        public string ExpectedResult { get; set; }
        public TestSuites? TestSuite { get; set; }

        public List<TestCaseResults> TestCaseResults { get; set; } = new();
    }
}
    

