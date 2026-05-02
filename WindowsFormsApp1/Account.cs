using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class QuizAnswers
{
    // 1. Method
    public double getCircleDiameter(double radius)
    {
        return radius * 2;
    }

    // 2. Struct
    public struct Product
    {
        public string code;
        public string description;
        public double price;
    }

    // 3. Class Person
    public class Person
    {
        public string full_name;

        public Person()
        {
            full_name = "Unknown";
        }
    }
}

// 4. Class Account in Accounts namespace
namespace Accounts
{
    public class Account
    {
        public string account_number;
    }
}
