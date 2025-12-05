using System;
using System.Collections.Generic;

namespace Data_Layer;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public decimal? TotalIncome { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
