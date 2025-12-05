using System;
using System.Collections.Generic;

namespace Data_Layer;

public partial class Student
{
    public int StudentId { get; set; }

    public string FullName { get; set; } = null!;

    public int? Age { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
