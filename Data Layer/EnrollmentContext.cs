using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Business_Layer;

namespace Data_Layer
{
    public class EnrollmentContext : IDb<Enrollment, int>
    {
        private OnlineCoursesContext dbContext;

        public EnrollmentContext(OnlineCoursesContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Create(Enrollment item)
        {
           
            if (item.Student != null)
            {
                Student studentFromDb = dbContext.Students.Find(item.Student.StudentId);
                if (studentFromDb != null)
                    item.Student = studentFromDb;
            }

            
            if (item.Course != null)
            {
                Course courseFromDb = dbContext.Courses.Find(item.Course.CourseId);
                if (courseFromDb != null)
                    item.Course = courseFromDb;
            }

            dbContext.Enrollments.Add(item);
            dbContext.SaveChanges();
        }

        public void Delete(int key)
        {
            Enrollment enrollmentFromDb = Read(key);
            dbContext.Enrollments.Remove(enrollmentFromDb);
            dbContext.SaveChanges();
        }

        public Enrollment Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Enrollment> query = dbContext.Enrollments;

            if (useNavigationalProperties)
                query = query
                            .Include(e => e.Student)
                            .Include(e => e.Course)
                                .ThenInclude(c => c.Teacher);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            Enrollment enrollment = query.FirstOrDefault(e => e.EnrollmentId == key);

            if (enrollment == null)
                throw new ArgumentException($"Enrollment with ID {key} does not exist!");

            return enrollment;
        }

        public List<Enrollment> ReadAll(bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Enrollment> query = dbContext.Enrollments;

            if (useNavigationalProperties)
                query = query
                            .Include(e => e.Student)
                            .Include(e => e.Course)
                                .ThenInclude(c => c.Teacher);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            return query.ToList();
        }

        public void Update(Enrollment item, bool useNavigationalProperties = false)
        {
            Enrollment enrollmentFromDb = Read(item.EnrollmentId, useNavigationalProperties);

            dbContext.Entry(enrollmentFromDb).CurrentValues.SetValues(item);

            if (useNavigationalProperties)
            {
                if (item.Student != null)
                {
                    Student studentFromDb = dbContext.Students.Find(item.Student.StudentId);
                    if (studentFromDb != null)
                        enrollmentFromDb.Student = studentFromDb;
                    else
                        enrollmentFromDb.Student = item.Student;
                }

                if (item.Course != null)
                {
                    Course courseFromDb = dbContext.Courses.Find(item.Course.CourseId);
                    if (courseFromDb != null)
                        enrollmentFromDb.Course = courseFromDb;
                    else
                        enrollmentFromDb.Course = item.Course;
                }
            }

            dbContext.SaveChanges();
        }
    }
}
