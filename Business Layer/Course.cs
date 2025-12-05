using System;
using System.Collections.Generic;

namespace Data_Layer;

public partial class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public int Hours { get; set; }

    public DateTime StartDate { get; set; }

    public decimal Price { get; set; }

    public int TeacherId { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Teacher Teacher { get; set; } = null!;
}
