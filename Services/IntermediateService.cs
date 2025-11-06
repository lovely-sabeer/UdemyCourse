using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using UdemyCourse.Database;
using UdemyCourse.Dtos;
using UdemyCourse.Entities;

namespace UdemyCourse.Services
{
    public class IntermediateService
    {
        private readonly MyDbContext _db;
        public IntermediateService(MyDbContext db) { _db = db; }
        public void BuyNewBook(IntermediateRm inter)
        {
            _db.UserCourses.Add(inter.ConvertToEntity());
            _db.SaveChanges();
        }

        internal void DeleteEntry(int userID, int courseID)
        {

            UserCourse? u = _db.UserCourses.FirstOrDefault(item => item.UserEntityId == userID && item.CourseEntityId == courseID);
            if (u != null)
            {
                _db.UserCourses.Remove(u);
                _db.SaveChanges();
            }
        }

        internal List<UserVm> GetData()
        {
            return _db.UserCourses.Include(i=>i.User).Where(i=>i.CourseEntityId == 1).Select(i=> i.User.ConvertToUserVm()).ToList();
        }
    }
}
