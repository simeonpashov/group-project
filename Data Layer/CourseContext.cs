using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Business_Layer;

namespace Data_Layer
{
    public class CourseContext : IDb<Course, int>
    {
        private OnlineCoursesContext dbContext;

        public CourseContext(OnlineCoursesContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Create(Course item)
        {
            
            if (item.Teacher != null)
            {
                Teacher teacherFromDb = dbContext.Teachers.Find(item.Teacher.TeacherId);
                if (teacherFromDb != null)
                    item.Teacher = teacherFromDb;
            }

        
            if (item.Enrollments != null)
            {
                List<Enrollment> enrollments = new List<Enrollment>(item.Enrollments.Count);

                foreach (var enrollment in item.Enrollments)
                {
                    Enrollment enrollmentFromDb = dbContext.Enrollments.Find(enrollment.CourseId);
                    if (enrollmentFromDb != null)
                        enrollments.Add(enrollmentFromDb);
                    else
                        enrollments.Add(enrollment);
                }

                item.Enrollments = enrollments;
            }

            dbContext.Courses.Add(item);
            dbContext.SaveChanges();
        }

        public void Delete(int key)
        {
            Course courseFromDb = Read(key);
            dbContext.Courses.Remove(courseFromDb);
            dbContext.SaveChanges();
        }

        public Course Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Course> query = dbContext.Courses;

            if (useNavigationalProperties)
                query = query
                            .Include(c => c.Teacher)
                            .Include(c => c.Enrollments)
                                .ThenInclude(e => e.Student);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            Course course = query.FirstOrDefault(c => c.CourseId == key);

            if (course == null)
                throw new ArgumentException($"Course with ID {key} does not exist!");

            return course;
        }

        public List<Course> ReadAll(bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Course> query = dbContext.Courses;

            if (useNavigationalProperties)
                query = query
                            .Include(c => c.Teacher)
                            .Include(c => c.Enrollments)
                                .ThenInclude(e => e.Student);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            return query.ToList();
        }

        public void Update(Course item, bool useNavigationalProperties = false)
        {
            Course courseFromDb = Read(item.CourseId, useNavigationalProperties);

            dbContext.Entry(courseFromDb).CurrentValues.SetValues(item);

            if (useNavigationalProperties)
            {
                
                if (item.Teacher != null)
                {
                    Teacher teacherFromDb = dbContext.Teachers.Find(item.Teacher.TeacherId);
                    if (teacherFromDb != null)
                        courseFromDb.Teacher = teacherFromDb;
                    else
                        courseFromDb.Teacher = item.Teacher;
                }

                
                if (item.Enrollments != null)
                {
                    List<Enrollment> enrollments = new List<Enrollment>(item.Enrollments.Count);

                    foreach (var enrollment in item.Enrollments)
                    {
                        Enrollment enrollmentFromDb = dbContext.Enrollments.Find(enrollment.CourseId);
                        if (enrollmentFromDb != null)
                            enrollments.Add(enrollmentFromDb);
                        else
                            enrollments.Add(enrollment);
                    }

                    courseFromDb.Enrollments = enrollments;
                }
            }

            dbContext.SaveChanges();
        }
    }
}
