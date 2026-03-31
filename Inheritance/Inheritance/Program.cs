/* 
 Create a base class called "Course" with properties like "title", "duration", and "courseFee". 
 Then, create two derived classes called "JobInterviewCourse" and "CompetitiveProgrammingCourse" 
 that inherit from the "Course" class.
*/

using System;

namespace Bismillah
{
    // Base class
    public class Course
    {
        public string title;
        public int duration;      // in hours
        public double courseFee;

        public void EnrollCourse()
        {
            Console.WriteLine($"Enrolled in {title} course.");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Course: {title}, Duration: {duration} hours, Fee: {courseFee} USD");
        }
    }

    // Derived class 1
    public class JobInterviewCourse : Course
    {
        public void PrepareInterview()
        {
            Console.WriteLine("Preparing for job interviews...");
        }
    }

    // Derived class 2
    public class CompetitiveProgrammingCourse : Course
    {
        public void PracticeProblems()
        {
            Console.WriteLine("Practicing competitive programming problems...");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            JobInterviewCourse jobCourse = new JobInterviewCourse();
            jobCourse.title = "Job Interview Preparation";
            jobCourse.duration = 40;
            jobCourse.courseFee = 300;
            jobCourse.EnrollCourse();
            jobCourse.ShowInfo();
            jobCourse.PrepareInterview();

            CompetitiveProgrammingCourse cpCourse = new CompetitiveProgrammingCourse();
            cpCourse.title = "Competitive Programming";
            cpCourse.duration = 60;
            cpCourse.courseFee = 500;
            cpCourse.EnrollCourse();
            cpCourse.ShowInfo();
            cpCourse.PracticeProblems();
        }
    }
}

