using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class DateDimension
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public byte Day { get; set; }

    public string DaySuffix { get; set; } = null!;

    public byte Weekday { get; set; }

    public string WeekDayName { get; set; } = null!;

    public bool IsWeekend { get; set; }

    public byte DowInMonth { get; set; }

    public short DayOfYear { get; set; }

    public byte WeekOfMonth { get; set; }

    public byte WeekOfYear { get; set; }

    public byte IsoWeekOfYear { get; set; }

    public byte Month { get; set; }

    public string MonthName { get; set; } = null!;

    public byte Quarter { get; set; }

    public string QuarterName { get; set; } = null!;

    public int Year { get; set; }

    public string Mmyyyy { get; set; } = null!;

    public string MonthYear { get; set; } = null!;

    public DateOnly FirstDayOfMonth { get; set; }

    public DateOnly LastDayOfMonth { get; set; }

    public DateOnly FirstDayOfQuarter { get; set; }

    public DateOnly LastDayOfQuarter { get; set; }

    public DateOnly FirstDayOfYear { get; set; }

    public DateOnly LastDayOfYear { get; set; }

    public DateOnly FirstDayOfNextMonth { get; set; }

    public DateOnly FirstDayOfNextYear { get; set; }

    public virtual ICollection<DateDimensionHoliday> DateDimensionHolidays { get; set; } = new List<DateDimensionHoliday>();
}
