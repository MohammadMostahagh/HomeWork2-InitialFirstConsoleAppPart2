using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{

    // Question 1
    internal class Student
    {
        private string name;
        private int age;

        public string Name { get { return name; } set { name = value; } }
        public int Age { get { return age; } set { age = value; } }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void Introduce()
        {
            Console.WriteLine($"Hello , my name is {name} and I am {age} years old");
        }


    }

    // Question 2
    internal class BankAccount
    {
        private int balance;

        public void Deposit(double amount)
        {
            balance = (int)(balance + amount);
        }
        public void Withdraw(double amount)
        {
            balance = (int)(balance - amount);

            if (balance < 0)
            {
                Console.WriteLine("Insufficient account balance!!!");
                balance = (int)(balance + amount);
            }

        }
        public void ShowBalance()
        {
            Console.WriteLine($"Your current balance is {balance}.");
        }
    }

    // Question 3
    internal class Statistics
    {
        public void AnalyzeNumbers(int num1, ref int squared, out int sum)
        {
            sum = num1 + squared;

            squared = squared * squared;

            Console.WriteLine("First Number is: " + num1);


        }
    }

    // Question 4
    internal class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] myarray, ref int max, out double average)
        {


            int sum = 0;

            if (myarray.Length == 0)
            {
                average = 0.0;
                max = 0;
            }
            else
            {
                max = myarray[0];

                foreach (int i in myarray)
                {

                    if (i > max) max = i;

                    sum += i;

                }
                average = (double)sum / myarray.Length;
            }


        }

    }
}
