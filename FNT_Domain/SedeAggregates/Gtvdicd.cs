namespace FNT_Domain.SedeAggregates;

/// <summary>
/// This table is used to subdivide geographic regions to capture cost center information by disctirct or division.
/// </summary>
public partial class Gtvdicd
{
    /// <summary>
    /// The district or division associated with an employee.
    /// </summary>
    public string GtvdicdCode { get; set; } = null!;

    /// <summary>
    /// The description for the corresponding district/division code
    /// </summary>
    public string GtvdicdDesc { get; set; } = null!;

    /// <summary>
    /// The date this row was updated.
    /// </summary>
    public DateTime GtvdicdActivityDate { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long GtvdicdSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long GtvdicdVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? GtvdicdUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? GtvdicdDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? GtvdicdVpdiCode { get; set; }
}
