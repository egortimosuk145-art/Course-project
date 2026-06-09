using System;
using System.Collections.Generic;
using System.Text;

namespace LanguageSchoolProject
{
    public class TuitionFee
    {
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }

        public TuitionFee(double amount, string description)
        {
            Date = DateTime.Now;
            Amount = amount;
            Description = description;
        }
    }
}
