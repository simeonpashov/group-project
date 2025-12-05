using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Business_Layer;

namespace Data_Layer
{
    public class StudentContext : IDb<Student, int>
    {
        private OnlineCoursesContext dbContext;

        public StudentContext(OnlineCoursesContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Create(Student item)
        {
            if (item.Enrollments != null)
            {
                List<Enrollment> enrollments = new List<Enrollment>(item.Enrollments.Count);

                foreach (var enrollment in item.Enrollments)
                {
                    Enrollment enrollmentFromDb = dbContext.Enrollments.Find(enrollment.StudentId);
                    if (enrollmentFromDb != null)
                        enrollments.Add(enrollmentFromDb);
                    else
                        enrollments.Add(enrollment);
                }

                item.Enrollments = enrollments;
            }

            dbContext.Students.Add(item);
            dbContext.SaveChanges();
        }

        public void Delete(int key)
        {
            Student studentFromDb = Read(key);
            dbContext.Students.Remove(studentFromDb);
            dbContext.SaveChanges();
        }

        public Student Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Student> query = dbContext.Students;

            if (useNavigationalProperties)
                query = query
                            .Include(s => s.Enrollments)
                                .ThenInclude(e => e.Course);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            Student student = query.FirstOrDefault(s => s.StudentId == key);

            if (student == null)
                throw new ArgumentException($"Student with ID {key} does not exist!");

            return student;
        }

        public List<Student> ReadAll(bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Student> query = dbContext.Students;

            if (useNavigationalProperties)
                query = query
                            .Include(s => s.Enrollments)
                                .ThenInclude(e => e.Course);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            return query.ToList();
        }

        public void Update(Student item, bool useNavigationalProperties = false)
        {
            Student studentFromDb = Read(item.StudentId, useNavigationalProperties);

            dbContext.Entry(studentFromDb).CurrentValues.SetValues(item);

            if (useNavigationalProperties && item.Enrollments != null)
            {
                List<Enrollment> enrollments = new List<Enrollment>(item.Enrollments.Count);

                foreach (var enrollment in item.Enrollments)
                {
                    Enrollment enrollmentFromDb = dbContext.Enrollments.Find(enrollment.StudentId);
                    if (enrollmentFromDb != null)
                        enrollments.Add(enrollmentFromDb);
                    else
                        enrollments.Add(enrollment);
                }

                studentFromDb.Enrollments = enrollments;
            }

            dbContext.SaveChanges();
        }
    }
}
