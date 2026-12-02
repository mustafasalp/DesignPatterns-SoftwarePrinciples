using System;
using System.Collections.Generic;
using System.Text;

namespace ProxyPattern
{
    public class GradeServiceProxy : IGradeService
    {
        private User _user;
        private RealGradeService _realGradeService = null;
        private Dictionary<string, string> _gradeCache = new Dictionary<string, string>();

        public GradeServiceProxy(User currentUser)
        {
            _user = currentUser;
        }

        public string GetGrade(int studentId, string courseCode)
        {
            if(_user.Role == Roles.Student && _user.Id != studentId)
                throw new UnauthorizedAccessException("You are not authorized to access another student's grade.");

            string key = studentId + "_" + courseCode;
            if (_gradeCache.TryGetValue(key, out string cached))
                return cached;

            // cache miss, fetch from real service, do lazy loading
            if(_realGradeService == null)
                _realGradeService = new RealGradeService();

            string grade = _realGradeService.GetGrade(studentId, courseCode); // Original service call
            _gradeCache[key] = grade; // cache it.
            return grade;
        }
    }
}
