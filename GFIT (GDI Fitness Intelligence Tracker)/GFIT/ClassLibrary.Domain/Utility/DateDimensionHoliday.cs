using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class DateDimensionHoliday
{
    public int Id { get; set; }

    public int DateDimensionId { get; set; }

    public DateOnly Date { get; set; }

    public string Text { get; set; } = null!;

    public virtual DateDimension DateDimension { get; set; } = null!;
}
