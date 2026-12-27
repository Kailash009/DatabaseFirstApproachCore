using System;
using System.Collections.Generic;

namespace DatabaseFirstCore10AM.Models;

public partial class TblEmployee
{
    public int Eid { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public string? Mobileno { get; set; }

    public string? Post { get; set; }

    public decimal? Salary { get; set; }
}
