using System;
using System.Collections.Generic;
using System.Text;

namespace ProxyPattern
{
    public class RealGradeService : IGradeService
    {
        public string GetGrade(int studentId, string courseCode)
        {
            Console.WriteLine($"Fetching grade for student {studentId} in course {courseCode}");
            Thread.Sleep(1500); // 1.5s delay
            return "BA";
        }
    }
}
