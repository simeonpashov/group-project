using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Business_Layer;

namespace Data_Layer
{
    public class TeacherContext : IDb<Teacher, int>
    {
        private OnlineCoursesContext dbContext;

        public TeacherContext(OnlineCoursesContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Create(Teacher item)
        {
            if (item.Courses != null)
            {
                List<Course> courses = new List<Course>(item.Courses.Count);

                foreach (var course in item.Courses)
                {
                    Course courseFromDb = dbContext.Courses.Find(course.TeacherId);
                    if (courseFromDb != null)
                        courses.Add(courseFromDb);
                    else
                        courses.Add(course);
                }

                item.Courses = courses;
            }

            dbContext.Teachers.Add(item);
            dbContext.SaveChanges();
        }

        public void Delete(int key)
        {
            Teacher teacherFromDb = Read(key);
            dbContext.Teachers.Remove(teacherFromDb);
            dbContext.SaveChanges();
        }

        public Teacher Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Teacher> query = dbContext.Teachers;

            if (useNavigationalProperties)
                query = query.Include(t => t.Courses);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            Teacher teacher = query.FirstOrDefault(t => t.TeacherId == key);

            if (teacher == null)
                throw new ArgumentException($"Teacher with ID {key} does not exist!");

            return teacher;
        }

        public List<Teacher> ReadAll(bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Teacher> query = dbContext.Teachers;

            if (useNavigationalProperties)
                query = query.Include(t => t.Courses);

            if (isReadOnly)
                query = query.AsNoTrackingWithIdentityResolution();

            return query.ToList();
        }

        public void Update(Teacher item, bool useNavigationalProperties = false)
        {
            Teacher teacherFromDb = Read(item.TeacherId, useNavigationalProperties);

            dbContext.Entry(teacherFromDb).CurrentValues.SetValues(item);

            if (useNavigationalProperties && item.Courses != null)
            {
                List<Course> courses = new List<Course>(item.Courses.Count);

                foreach (var course in item.Courses)
                {
                    Course courseFromDb = dbContext.Courses.Find(course.TeacherId);
                    if (courseFromDb != null)
                        courses.Add(courseFromDb);
                    else
                        courses.Add(course);
                }

                teacherFromDb.Courses = courses;
            }

            dbContext.SaveChanges();
        }
    }
}
