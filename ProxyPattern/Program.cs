namespace ProxyPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var student1 = new User { Id = 1, Role = Roles.Student };
            var instructor = new User { Id = 2, Role = Roles.Instructor };
            var student2 = new User { Id = 3, Role = Roles.Student };

            IGradeService gradeService = new GradeServiceProxy(student1);
            Console.WriteLine("Ogrenci1 -> BIL101: " + gradeService.GetGrade(1, "BIL101"));
            Console.WriteLine("Ogrenci1 -> BIL101: " + gradeService.GetGrade(1, "BIL101") + "   (önbellekten, anında)");

            // Öğrenci başkasının notunu istiyor
            try
            {
                gradeService.GetGrade(3, "BIL101");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Erişim reddedildi: " + ex.Message);
            }

            // Akademisyen herhangi bir öğrencinin notunu istiyor
            IGradeService instructorService = new GradeServiceProxy(instructor);
            Console.WriteLine("Ogrenci2 -> BIL101: " + instructorService.GetGrade(2, "BIL101"));

            Console.ReadLine();    
        }
    }
}
