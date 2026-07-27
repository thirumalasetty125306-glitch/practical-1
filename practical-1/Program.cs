using System;

namespace Practical_1
{
    internal class Student
    {
        // Data Members
        public int AdmissionNumber;
        public string StudentName;
        public string Course;
        public int Semester;

        private double Fees;
        private bool IsScholarshipEligible;
        private float ScholarshipRate;

        // Method to Accept Student Details
        public void AcceptDetails()
        {
            Console.WriteLine("----------- ENTER STUDENT DETAILS -----------");

            Console.Write("Enter Student Name: ");
            StudentName = Console.ReadLine();

            Console.Write("Enter Admission Number: ");
            AdmissionNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Semester: ");
            Semester = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Course: ");
            Course = Console.ReadLine();

            Console.Write("Enter Fees: ");
            Fees = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("---------------------------------------------");
        }

        // Method to Check Scholarship Eligibility
        public double CheckScholarshipEligibility()
        {
            if (Fees > 50000)
            {
                IsScholarshipEligible = true;
                ScholarshipRate = 10;
            }
            else
            {
                IsScholarshipEligible = false;
                ScholarshipRate = 0;
            }

            double scholarshipAmount = Fees * ScholarshipRate / 100;
            double finalFees = Fees - scholarshipAmount;

            return finalFees;
        }

        // Method to Display Student Details
        public void DisplayDetails()
        {
            // Calculate scholarship and final fees
            double finalFees = CheckScholarshipEligibility();

            Console.WriteLine("\n========== FINAL STUDENT DETAILS ==========");

            Console.WriteLine("Student Name : " + StudentName);
            Console.WriteLine("Admission Number : " + AdmissionNumber);
            Console.WriteLine("Semester : " + Semester);
            Console.WriteLine("Course : " + Course);

            Console.WriteLine("Original Fees : " + Fees);
            Console.WriteLine("Scholarship Eligible : " + IsScholarshipEligible);
            Console.WriteLine("Scholarship Rate : " + ScholarshipRate + "%");
            Console.WriteLine("Final Fees : " + finalFees);

            Console.WriteLine("===========================================");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create Student object
            Student s = new Student();

            // Accept student details
            s.AcceptDetails();

            // Display student details
            s.DisplayDetails();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}