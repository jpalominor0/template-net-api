
namespace FNT_Domain.FacultadAggregates;

/// <summary>
/// College Validation Table
/// </summary>
public partial class Stvcoll
{
    /// <summary>
    /// This field identifies the college code referenced in the Catalog, Class Schedule, Recruiting, Admissions, General Student, Registration, Academic History and Degree Audit Modules. Reqd value: 00 - No College Designated.
    /// </summary>
    public string StvcollCode { get; set; } = null!;

    /// <summary>
    /// This field specifies the college or school (i.e. **Banner&quot;s** highest administrative unit) associated with the college code.
    /// </summary>
    public string StvcollDesc { get; set; } = null!;

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrStreetLine1 { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrStreetLine2 { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrStreetLine3 { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrCity { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrState { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrCountry { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrZipCode { get; set; }

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime? StvcollActivityDate { get; set; }

    /// <summary>
    /// System Required Indicator
    /// </summary>
    public string? StvcollSystemReqInd { get; set; }

    /// <summary>
    /// The Voice Response message number assigned to the recorded message that describes the college code.
    /// </summary>
    public int? StvcollVrMsgNo { get; set; }

    /// <summary>
    /// Statistics Canadian reporting institution specific code.
    /// </summary>
    public string? StvcollStatscanCde3 { get; set; }

    /// <summary>
    /// MIS DISTRICT/DIVISION CODE: This field indicates equivalent district or division associated with an Institution.
    /// </summary>
    public string? StvcollDicdCode { get; set; }

    /// <summary>
    /// HOUSE NUMBER: Building or lot number on a street or in an area.
    /// </summary>
    public string? StvcollHouseNumber { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string? StvcollAddrStreetLine4 { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvcollSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvcollVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvcollUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvcollDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvcollVpdiCode { get; set; }
}
