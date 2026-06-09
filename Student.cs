using System;
using System.Collections.Generic;
using System.Linq;

namespace LanguageSchoolProject
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }   
        public string Level { get; set; }
        public double CoursePrice { get; set; }

        public double Debt => GetDebt();

        public List<TuitionFee> PaymentHistory { get; set; } = new List<TuitionFee>();

        public Student() { } 

        public Student(string lName, string fName, string lvl, double price)
        {
            LastName = lName;
            FirstName = fName;
            Level = lvl;
            CoursePrice = price;

            PaymentHistory = new List<TuitionFee>();
        }

        public double GetTotalPaid() => PaymentHistory?.Sum(p => p.Amount) ?? 0;
        public double GetDebt()
        {
            double totalPaid = PaymentHistory.Sum(p => p.Amount);
            double debt = CoursePrice - totalPaid;

            return debt < 0 ? 0 : debt;
        }
    }
}