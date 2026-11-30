using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Bugs
    {
        public int Id { get; set; }
        public int TestCaseResultsId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Severity { get; set; }
        public TestCaseResults? TestCaseResult { get; set; }
    }
}
