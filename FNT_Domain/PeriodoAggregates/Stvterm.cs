using System;
using System.Collections.Generic;

namespace FNT_Domain.PeriodoAggregates;

/// <summary>
/// Term Code Validation Table
/// </summary>
public partial class Stvterm
{
    /// <summary>
    /// This field identifies the term code referenced in the Catalog, Recruiting, Admissions, Gen. Student, Registration, Student Billing and Acad. Hist. Modules. Reqd. value: 999999 - End of Time.
    /// </summary>
    public string StvtermCode { get; set; } = null!;

    /// <summary>
    /// This field specifies the term associated with the term code. The term is identified by the academic year and term number and is formatted YYYYTT.
    /// </summary>
    public string StvtermDesc { get; set; } = null!;

    /// <summary>
    /// This field identifies the term start date and is formatted DD-MON-YY.
    /// </summary>
    public DateTime StvtermStartDate { get; set; }

    /// <summary>
    /// This field identifies the term end date and is fomatted DD-MON-YY.
    /// </summary>
    public DateTime StvtermEndDate { get; set; }

    /// <summary>
    /// This field identifies the financial aid processing start and end years (e.g. The financial aid processing year 1988 - 1989 is formatted 8889.).
    /// </summary>
    public string? StvtermFaProcYr { get; set; }

    /// <summary>
    /// This field identifies the most recent date a record was created or updated.
    /// </summary>
    public DateTime StvtermActivityDate { get; set; }

    /// <summary>
    /// This field identifies the financial aid award term.
    /// </summary>
    public string? StvtermFaTerm { get; set; }

    /// <summary>
    /// This field identifies the financial aid award beginning period.
    /// </summary>
    public byte? StvtermFaPeriod { get; set; }

    /// <summary>
    /// This field identifies the financial aid award ending period.
    /// </summary>
    public byte? StvtermFaEndPeriod { get; set; }

    /// <summary>
    /// This field is not currently in use.
    /// </summary>
    public string StvtermAcyrCode { get; set; } = null!;

    /// <summary>
    /// Housing Start Date.
    /// </summary>
    public DateTime StvtermHousingStartDate { get; set; }

    /// <summary>
    /// Housing End Date.
    /// </summary>
    public DateTime StvtermHousingEndDate { get; set; }

    /// <summary>
    /// System Required Indicator
    /// </summary>
    public string? StvtermSystemReqInd { get; set; }

    /// <summary>
    /// Term type for this term. Will default from SHBCGPA_TRMT_CODE.
    /// </summary>
    public string? StvtermTrmtCode { get; set; }

    /// <summary>
    /// SUMMER INDICATOR: Indicates a summer term to financial aid.
    /// </summary>
    public string? StvtermFaSummerInd { get; set; }

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long StvtermSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long StvtermVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? StvtermUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? StvtermDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? StvtermVpdiCode { get; set; }

    public string? CodigoNivel { get; set; }

    public string? NombreNivel { get; set; }

    //public virtual Stvtrmt? StvtermTrmtCodeNavigation { get; set; }
}
