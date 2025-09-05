using ClassLibrary.Domain.Gym;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class PackageMaster
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid LocationId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid PackageTypeId { get; set; }

    public string? BarCode { get; set; }

    public decimal Cost { get; set; }

    public bool Taxable { get; set; }

    public string? PictureBlobUrl { get; set; }

    public byte[]? Picture { get; set; }

    public string? PictureHeader { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual LocationMaster Location { get; set; } = null!;

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();

    public virtual ReferenceItem PackageType { get; set; } = null!;
}
