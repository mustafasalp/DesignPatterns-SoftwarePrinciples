using System;
using System.Collections.Generic;
using System.Text;

namespace ProxyPattern
{
    public interface IGradeService
    {
        string GetGrade(int studentId, string courseCode);
    }
}
