using FNT_Domain.ProgramaAggregates;

namespace FNT_Domain.DepartamentoAggregates;

/// <summary>
/// Curriculum Base Rules.
/// </summary>
public partial class Sobcurr
{
    /// <summary>
    /// Base Curriculum Rule Reference
    /// </summary>
    public int SobcurrCurrRule { get; set; }

    /// <summary>
    /// Initial Term Associated with the Base Curriculum Rule
    /// </summary>
    public string SobcurrTermCodeInit { get; set; } = null!;

    /// <summary>
    /// Base Curriculum Level Code
    /// </summary>
    public string SobcurrLevlCode { get; set; } = null!;

    /// <summary>
    /// Date of Last Base Curriculum Rule Update
    /// </summary>
    public DateTime SobcurrActivityDate { get; set; }

    /// <summary>
    /// Indicator Controlling Primary Curriculum Roll to History
    /// </summary>
    public string SobcurrPrimRollInd { get; set; } = null!;

    /// <summary>
    /// Indicator Controlling secondary Curriculum Roll to History
    /// </summary>
    public string SobcurrSecdRollInd { get; set; } = null!;

    /// <summary>
    /// Indicator Controlling updates to Base Curriculum
    /// </summary>
    public string SobcurrLockInd { get; set; } = null!;

    /// <summary>
    /// Base Curriculum Campus Code
    /// </summary>
    public string? SobcurrCampCode { get; set; }

    /// <summary>
    /// Base Curriculum College Code
    /// </summary>
    public string? SobcurrCollCode { get; set; }

    /// <summary>
    /// Base Curriculum Degree Code
    /// </summary>
    public string? SobcurrDegcCode { get; set; }

    /// <summary>
    /// Base Curriculum Program Code
    /// </summary>
    public string? SobcurrProgram { get; set; }

    /// <summary>
    /// STUDY PATH: Indicator to turn study path creation on for the curriculum from the admissions applications.
    /// </summary>
    public string SobcurrStudyPathInd { get; set; } = null!;

    /// <summary>
    /// SURROGATE ID: Immutable unique key
    /// </summary>
    public long SobcurrSurrogateId { get; set; }

    /// <summary>
    /// VERSION: Optimistic lock token.
    /// </summary>
    public long SobcurrVersion { get; set; }

    /// <summary>
    /// USER ID: The user ID of the person who inserted or last updated this record.
    /// </summary>
    public string? SobcurrUserId { get; set; }

    /// <summary>
    /// DATA ORIGIN: Source system that created or updated the data.
    /// </summary>
    public string? SobcurrDataOrigin { get; set; }

    /// <summary>
    /// VPDI CODE: Multi-entity processing code.
    /// </summary>
    public string? SobcurrVpdiCode { get; set; }

    public virtual Stvcoll? SobcurrCollCodeNavigation { get; set; }

    public virtual Stvdegc? SobcurrDegcCodeNavigation { get; set; }

    public virtual Stvlevl SobcurrLevlCodeNavigation { get; set; } = null!;

    public virtual Smrprle? SobcurrProgramNavigation { get; set; }

    public virtual Stvterm SobcurrTermCodeInitNavigation { get; set; } = null!;

    public virtual ICollection<Sorcmjr> Sorcmjrs { get; set; } = new List<Sorcmjr>();
}
