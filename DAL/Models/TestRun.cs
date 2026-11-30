using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DAL.Models
{
    public class TestRun
    {
        public int Id { get; set; }
        public int TestSuiteId { get; set; }
        public DateTime RunDate { get; set; }
        [MaxLength(50)]//מוסכמיות בקוד
        public string Status { get; set; }
        public TestSuites? TestSuite { get; set; }

        public List<TestCaseResults> TestCaseResults { get; set; } = new();
    }
}
