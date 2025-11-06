using Microsoft.EntityFrameworkCore;
using UdemyCourse.Database;
using UdemyCourse.Dtos;
using UdemyCourse.Entities;

namespace UdemyCourse.Services
{
    public class UserService
    {
        private readonly MyDbContext _db;
        public UserService(MyDbContext db) { _db = db; }

        internal void RegisterNewUser(UserRegisterRm user)
        {
            _db.Users.Add(user.ConvertToEntity());
            _db.SaveChanges();
        }

        internal UserEntity? LoginUser(UserLoginRm user)
        {
            return _db.Users.FirstOrDefault(item => item.Email.Equals(user.Email.ToLower()) && item.Password.Equals(user.Password.ToLower()));

        }

        internal List<CourseVm>? GetCourses(int id)
        {
            UserEntity? user = _db.Users
                .Include(item => item.UserCourses)
                .ThenInclude(item => item.Course)
                .FirstOrDefault(item => item.Id == id);
            if(user != null) {
                return user
                    .UserCourses
                    .Select(item => item.Course.ConvertToVm())
                    .ToList();
            }
            else
            {
                return null;
            }
        }

        internal void DeleteUser(int userID)
        {
            UserEntity? u = _db.Users.FirstOrDefault(item => item.Id == userID);
            if (u != null)
            {
                _db.Users.Remove(u);
                //DeleteEntryByUserId(userID);
                _db.SaveChanges();
            }
        }

        public void DeleteEntryByUserId(int userID)
        {
            List<UserCourse>? u = _db.UserCourses.Where(item => item.UserEntityId == userID).ToList();
            if (u != null)
            {
                _db.UserCourses.RemoveRange(u);
                _db.SaveChanges();
            }
        }

    }
}