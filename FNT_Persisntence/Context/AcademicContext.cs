using FNT_Domain.AdmisionAggregates;
using FNT_Domain.CuentaCorrienteAggregates;
using FNT_Domain.DegreeAggregates;
using FNT_Domain.MatriculaAggregates;
using FNT_Domain.ProgramaAggregates;

namespace FNT_Persistence.Context;

public partial class AcademicContext : DbContext
{
    public AcademicContext(DbContextOptions<AcademicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Govsdav> Govsdavs { get; set; }
    public virtual DbSet<Gtvdicd> Gtvdicds { get; set; }

    public virtual DbSet<Smrprle> Smrprles { get; set; }

    public virtual DbSet<Stvcoll> Stvcolls { get; set; }

    public virtual DbSet<Stvdegc> Stvdegcs { get; set; }

    public virtual DbSet<Stvdept> Stvdepts { get; set; }

    public virtual DbSet<Alumno> Alumnos { get; set; }

    public virtual DbSet<DetalleMatricula> DetalleMatriculas { get; set; }

    public virtual DbSet<EstadoAlumno> EstadoAlumnos { get; set; }

    public virtual DbSet<Stvlevl> Stvlevls { get; set; }

    public virtual DbSet<Stvterm> Stvterms { get; set; }

    public virtual DbSet<Stvtrmt> Stvtrmts { get; set; }

    public virtual DbSet<Sobcurr> Sobcurrs { get; set; }

    public virtual DbSet<Sorcmjr> Sorcmjrs { get; set; }

    public virtual DbSet<Gtvsdax> Gtvsdaxs { get; set; }

    public virtual DbSet<Stvcamp> Stvcamps { get; set; }

    public virtual DbSet<CuentaCorrienteNRC> CuentaCorrienteNRCs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("SSAPPPERIFERICOS");

        modelBuilder.Entity<Stvcamp>(entity =>
        {
            entity.HasKey(e => e.StvcampCode);

            entity.ToTable("STVCAMP", "SATURN", tb => tb.HasComment("Campus Validation Table"));

            entity.HasIndex(e => e.StvcampSurrogateId, "UK_STVCAMP_SURROGATE_ID").IsUnique();

            entity.Property(e => e.StvcampCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                //.ValueGeneratedOnAdd()
                .HasComment("STVCAMP_DICD_CODE: District Identifier Code validated by form GTVDICD.")
                .HasColumnName("STVCAMP_CODE");
            entity.Property(e => e.StvcampActivityDate)
                //.ValueGeneratedOnAdd()
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVCAMP_ACTIVITY_DATE");
            entity.Property(e => e.StvcampDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                //.ValueGeneratedOnAdd()
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVCAMP_DATA_ORIGIN");
            entity.Property(e => e.StvcampDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("This field defines the institution\"s campus associated with the campus code.")
                .HasColumnName("STVCAMP_DESC");
            entity.Property(e => e.StvcampDicdCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("District Identifier Code validated by HR form PTVDICD.")
                .HasColumnName("STVCAMP_DICD_CODE");
            entity.Property(e => e.StvcampSurrogateId)
                .HasPrecision(19)
                //.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVCAMP_SURROGATE_ID");
            entity.Property(e => e.StvcampTimezoneName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("TIMEZONE NAME: This field identifies the time zone in which campus resides.")
                .HasColumnName("STVCAMP_TIMEZONE_NAME");
            entity.Property(e => e.StvcampUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                //.ValueGeneratedOnAdd()
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVCAMP_USER_ID");
            entity.Property(e => e.StvcampUtcOffset)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("UTC OFFSET:  Offset value to Universal Time (UTC) for campus.")
                .HasColumnName("STVCAMP_UTC_OFFSET");
            entity.Property(e => e.StvcampVersion)
                .HasPrecision(19)
                //.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVCAMP_VERSION");
            entity.Property(e => e.StvcampVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVCAMP_VPDI_CODE");
        });

        modelBuilder.Entity<Govsdav>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("GOVSDAV", "BANINST1");

            entity.Property(e => e.GovsdavAttrBaseCol)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_BASE_COL");
            entity.Property(e => e.GovsdavAttrDataLen)
                .HasPrecision(8)
                .HasColumnName("GOVSDAV_ATTR_DATA_LEN");
            entity.Property(e => e.GovsdavAttrDataScale)
                .HasPrecision(2)
                .HasColumnName("GOVSDAV_ATTR_DATA_SCALE");
            entity.Property(e => e.GovsdavAttrDataType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_DATA_TYPE");
            entity.Property(e => e.GovsdavAttrInfo)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_INFO");
            entity.Property(e => e.GovsdavAttrName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_NAME");
            entity.Property(e => e.GovsdavAttrOrder)
                .HasPrecision(3)
                .HasColumnName("GOVSDAV_ATTR_ORDER");
            entity.Property(e => e.GovsdavAttrPrompt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_PROMPT");
            entity.Property(e => e.GovsdavAttrPromptDisp)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_PROMPT_DISP");
            entity.Property(e => e.GovsdavAttrReqdInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_REQD_IND");
            entity.Property(e => e.GovsdavAttrType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_ATTR_TYPE");
            entity.Property(e => e.GovsdavDesc)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_DESC");
            entity.Property(e => e.GovsdavDisc)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_DISC");
            entity.Property(e => e.GovsdavDiscMethod)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_DISC_METHOD");
            entity.Property(e => e.GovsdavDiscType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_DISC_TYPE");
            entity.Property(e => e.GovsdavDiscValidation)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_DISC_VALIDATION");
            entity.Property(e => e.GovsdavGjapdefValidation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_GJAPDEF_VALIDATION");
            entity.Property(e => e.GovsdavLovAttrOvrd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_ATTR_OVRD");
            entity.Property(e => e.GovsdavLovCodeTitle)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_CODE_TITLE");
            entity.Property(e => e.GovsdavLovDescTitle)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_DESC_TITLE");
            entity.Property(e => e.GovsdavLovForm)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_FORM");
            entity.Property(e => e.GovsdavLovHighRange)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_HIGH_RANGE");
            entity.Property(e => e.GovsdavLovHighSysdateInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_HIGH_SYSDATE_IND");
            entity.Property(e => e.GovsdavLovLowRange)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_LOW_RANGE");
            entity.Property(e => e.GovsdavLovLowSysdateInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_LOW_SYSDATE_IND");
            entity.Property(e => e.GovsdavLovTableOvrd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_LOV_TABLE_OVRD");
            entity.Property(e => e.GovsdavPkParenttab)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_PK_PARENTTAB");
            entity.Property(e => e.GovsdavRowid)
                .HasColumnType("ROWID")
                .HasColumnName("GOVSDAV_ROWID");
            entity.Property(e => e.GovsdavSddcCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_SDDC_CODE");
            entity.Property(e => e.GovsdavSqlSqprCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_SQL_SQPR_CODE");
            entity.Property(e => e.GovsdavSqlSqruCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_SQL_SQRU_CODE");
            entity.Property(e => e.GovsdavSurrogateId)
                .HasPrecision(19)
                .HasColumnName("GOVSDAV_SURROGATE_ID");
            entity.Property(e => e.GovsdavTableName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_TABLE_NAME");
            entity.Property(e => e.GovsdavValueAsChar)
                .IsUnicode(false)
                .HasColumnName("GOVSDAV_VALUE_AS_CHAR");
            entity.Property(e => e.GovsdavValueAsClob)
                .HasColumnType("CLOB")
                .HasColumnName("GOVSDAV_VALUE_AS_CLOB");
        });
        modelBuilder.Entity<Gtvdicd>(entity =>
        {
            entity.HasKey(e => e.GtvdicdCode);

            entity.ToTable("GTVDICD", "GENERAL", tb => tb.HasComment("This table is used to subdivide geographic regions to capture cost center information by disctirct or division."));

            entity.HasIndex(e => e.GtvdicdSurrogateId, "UK_GTVDICD_SURROGATE_ID").IsUnique();

            entity.Property(e => e.GtvdicdCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("The district or division associated with an employee.")
                .HasColumnName("GTVDICD_CODE");
            entity.Property(e => e.GtvdicdActivityDate)
                .HasComment("The date this row was updated.")
                .HasColumnType("DATE")
                .HasColumnName("GTVDICD_ACTIVITY_DATE");
            entity.Property(e => e.GtvdicdDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("GTVDICD_DATA_ORIGIN");
            entity.Property(e => e.GtvdicdDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("The description for the corresponding district/division code")
                .HasColumnName("GTVDICD_DESC");
            entity.Property(e => e.GtvdicdSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("GTVDICD_SURROGATE_ID");
            entity.Property(e => e.GtvdicdUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("GTVDICD_USER_ID");
            entity.Property(e => e.GtvdicdVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("GTVDICD_VERSION");
            entity.Property(e => e.GtvdicdVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("GTVDICD_VPDI_CODE");
        });
        modelBuilder.Entity<Smrprle>(entity =>
        {
            entity.HasKey(e => e.SmrprleProgram);

            entity.ToTable("SMRPRLE", "SATURN", tb => tb.HasComment("Program Rules Table"));

            entity.HasIndex(e => e.SmrprleSurrogateId, "UK_SMRPRLE_SURROGATE_ID").IsUnique();

            entity.Property(e => e.SmrprleProgram)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("A program code which will represent a specific university program.")
                .HasColumnName("SMRPRLE_PROGRAM");
            entity.Property(e => e.SmrprleActivityDate)
                .HasComment("Date of most recent activity.")
                .HasColumnType("DATE")
                .HasColumnName("SMRPRLE_ACTIVITY_DATE");
            entity.Property(e => e.SmrprleCampCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("Campus code.")
                .HasColumnName("SMRPRLE_CAMP_CODE");
            entity.Property(e => e.SmrprleCollCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Required if program is curriculum dependent.")
                .HasColumnName("SMRPRLE_COLL_CODE");
            entity.Property(e => e.SmrprleCurrInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Curriculum indicator.")
                .HasColumnName("SMRPRLE_CURR_IND");
            entity.Property(e => e.SmrprleCurrRuleInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Curriculum rules attachment.  Value will be (Y) if program is on SOACURR, and (N) if program is not on SOACURR.")
                .HasColumnName("SMRPRLE_CURR_RULE_IND");
            entity.Property(e => e.SmrprleDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("SMRPRLE_DATA_ORIGIN");
            entity.Property(e => e.SmrprleDegcCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Required if program is curriculum dependent.")
                .HasColumnName("SMRPRLE_DEGC_CODE");
            entity.Property(e => e.SmrprleDescription)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasComment("Program long description which further describes program code.")
                .HasColumnName("SMRPRLE_DESCRIPTION");
            entity.Property(e => e.SmrprleGuid)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasComment("Program Rules Table Global Unique Identifier: Stores the global unique identifier for a program object")
                .HasColumnName("SMRPRLE_GUID");
            entity.Property(e => e.SmrprleLevlCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Course Level Code.")
                .HasColumnName("SMRPRLE_LEVL_CODE");
            entity.Property(e => e.SmrprleLevlCodeStu)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Student Level Code.")
                .HasColumnName("SMRPRLE_LEVL_CODE_STU");
            entity.Property(e => e.SmrprleLockedInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Program locked indicator.")
                .HasColumnName("SMRPRLE_LOCKED_IND");
            entity.Property(e => e.SmrprlePidm)
                .HasPrecision(8)
                .HasComment("Unique student identifier which may be present if this program has been designated as unique to a particular student")
                .HasColumnName("SMRPRLE_PIDM");
            entity.Property(e => e.SmrprleProgramDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Program description which further describes program code.")
                .HasColumnName("SMRPRLE_PROGRAM_DESC");
            entity.Property(e => e.SmrprleSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("SMRPRLE_SURROGATE_ID");
            entity.Property(e => e.SmrprleUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("SMRPRLE_USER_ID");
            entity.Property(e => e.SmrprleVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("SMRPRLE_VERSION");
            entity.Property(e => e.SmrprleVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("SMRPRLE_VPDI_CODE");
            entity.Property(e => e.SmrprleWebInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("SMRPRLE_WEB_IND : This field indicates whether the Program code and/or description can be displayed on the web for what-if or degree shopping fucntionality.")
                .HasColumnName("SMRPRLE_WEB_IND");

            //entity.HasOne(d => d.SmrprleCollCodeNavigation).WithMany(p => p.Smrprles)
            //    .HasForeignKey(d => d.SmrprleCollCode)
            //    .HasConstraintName("FK1_SMRPRLE_INV_STVCOLL_CODE");

            //entity.HasOne(d => d.SmrprleDegcCodeNavigation).WithMany(p => p.Smrprles)
            //    .HasForeignKey(d => d.SmrprleDegcCode)
            //    .HasConstraintName("FK1_SMRPRLE_INV_STVDEGC_CODE");

            //entity.HasOne(d => d.SmrprleLevlCodeNavigation).WithMany(p => p.SmrprleSmrprleLevlCodeNavigations)
            //    .HasForeignKey(d => d.SmrprleLevlCode)
            //    .OnDelete(DeleteBehavior.ClientSetNull)
            //    .HasConstraintName("FK1_SMRPRLE_INV_STVLEVL_CODE");

            //entity.HasOne(d => d.SmrprleLevlCodeStuNavigation).WithMany(p => p.SmrprleSmrprleLevlCodeStuNavigations)
            //    .HasForeignKey(d => d.SmrprleLevlCodeStu)
            //    .OnDelete(DeleteBehavior.ClientSetNull)
            //    .HasConstraintName("FK2_SMRPRLE_INV_STVLEVL_CODE");
        });
        modelBuilder.Entity<Stvcoll>(entity =>
        {
            entity.HasKey(e => e.StvcollCode);

            entity.ToTable("STVCOLL", "SATURN", tb => tb.HasComment("College Validation Table"));

            entity.HasIndex(e => e.StvcollSurrogateId, "UK_STVCOLL_SURROGATE_ID").IsUnique();

            entity.Property(e => e.StvcollCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the college code referenced in the Catalog, Class Schedule, Recruiting, Admissions, General Student, Registration, Academic History and Degree Audit Modules. Reqd value: 00 - No College Designated.")
                .HasColumnName("STVCOLL_CODE");
            entity.Property(e => e.StvcollActivityDate)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVCOLL_ACTIVITY_DATE");
            entity.Property(e => e.StvcollAddrCity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_CITY");
            entity.Property(e => e.StvcollAddrCountry)
                .HasMaxLength(28)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_COUNTRY");
            entity.Property(e => e.StvcollAddrState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_STATE");
            entity.Property(e => e.StvcollAddrStreetLine1)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_STREET_LINE1");
            entity.Property(e => e.StvcollAddrStreetLine2)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_STREET_LINE2");
            entity.Property(e => e.StvcollAddrStreetLine3)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_STREET_LINE3");
            entity.Property(e => e.StvcollAddrStreetLine4)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_STREET_LINE4");
            entity.Property(e => e.StvcollAddrZipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVCOLL_ADDR_ZIP_CODE");
            entity.Property(e => e.StvcollDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVCOLL_DATA_ORIGIN");
            entity.Property(e => e.StvcollDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field specifies the college or school (i.e. **Banner\"s** highest administrative unit) associated with the college code.")
                .HasColumnName("STVCOLL_DESC");
            entity.Property(e => e.StvcollDicdCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("MIS DISTRICT/DIVISION CODE: This field indicates equivalent district or division associated with an Institution.")
                .HasColumnName("STVCOLL_DICD_CODE");
            entity.Property(e => e.StvcollHouseNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("HOUSE NUMBER: Building or lot number on a street or in an area.")
                .HasColumnName("STVCOLL_HOUSE_NUMBER");
            entity.Property(e => e.StvcollStatscanCde3)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Statistics Canadian reporting institution specific code.")
                .HasColumnName("STVCOLL_STATSCAN_CDE3");
            entity.Property(e => e.StvcollSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVCOLL_SURROGATE_ID");
            entity.Property(e => e.StvcollSystemReqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("System Required Indicator")
                .HasColumnName("STVCOLL_SYSTEM_REQ_IND");
            entity.Property(e => e.StvcollUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVCOLL_USER_ID");
            entity.Property(e => e.StvcollVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVCOLL_VERSION");
            entity.Property(e => e.StvcollVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVCOLL_VPDI_CODE");
            entity.Property(e => e.StvcollVrMsgNo)
                .HasPrecision(6)
                .HasComment("The Voice Response message number assigned to the recorded message that describes the college code.")
                .HasColumnName("STVCOLL_VR_MSG_NO");
        });
        modelBuilder.Entity<Stvdegc>(entity =>
        {
            entity.HasKey(e => e.StvdegcCode);

            entity.ToTable("STVDEGC", "SATURN", tb => tb.HasComment("Degree Code Validation Table"));

            entity.HasIndex(e => e.StvdegcSurrogateId, "UK_STVDEGC_SURROGATE_ID").IsUnique();

            entity.Property(e => e.StvdegcCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the degree code referenced in the Recruiting, Admissions, Gen. Student, Registration, Academic History and Degree Audit Modules. 000000 - Degree Not Declared.")
                .HasColumnName("STVDEGC_CODE");
            entity.Property(e => e.StvdegcAcatCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Degree Award Catagory Code.")
                .HasColumnName("STVDEGC_ACAT_CODE");
            entity.Property(e => e.StvdegcActivityDate)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVDEGC_ACTIVITY_DATE");
            entity.Property(e => e.StvdegcDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVDEGC_DATA_ORIGIN");
            entity.Property(e => e.StvdegcDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("This field specifies the degree (e.g. Bachelor of Business Administration, Master of Arts, Juris Doctor, etc.) associated with the degree code.")
                .HasColumnName("STVDEGC_DESC");
            entity.Property(e => e.StvdegcDispWebInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("'N' ")
                .HasComment("Web display indicator")
                .HasColumnName("STVDEGC_DISP_WEB_IND");
            entity.Property(e => e.StvdegcDlevCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Degree Level Code.")
                .HasColumnName("STVDEGC_DLEV_CODE");
            entity.Property(e => e.StvdegcFaCountInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("This field indicates whether the degree will count toward financial aid. Y - Count in financial aid.")
                .HasColumnName("STVDEGC_FA_COUNT_IND");
            entity.Property(e => e.StvdegcLevelOne)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVDEGC_LEVEL_ONE");
            entity.Property(e => e.StvdegcLevelThree)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVDEGC_LEVEL_THREE");
            entity.Property(e => e.StvdegcLevelTwo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVDEGC_LEVEL_TWO");
            entity.Property(e => e.StvdegcSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVDEGC_SURROGATE_ID");
            entity.Property(e => e.StvdegcSystemReqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("System Required Indicator")
                .HasColumnName("STVDEGC_SYSTEM_REQ_IND");
            entity.Property(e => e.StvdegcUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVDEGC_USER_ID");
            entity.Property(e => e.StvdegcVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVDEGC_VERSION");
            entity.Property(e => e.StvdegcVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVDEGC_VPDI_CODE");
            entity.Property(e => e.StvdegcVrMsgNo)
                .HasPrecision(6)
                .HasComment("The Voice Response message number assigned to the recorded message that describes the degree code.")
                .HasColumnName("STVDEGC_VR_MSG_NO");
        });
        modelBuilder.Entity<Stvdept>(entity =>
        {
            entity.HasKey(e => e.StvdeptCode);

            entity.ToTable("STVDEPT", "SATURN", tb => tb.HasComment("Department Validation Table"));

            entity.HasIndex(e => e.StvdeptSurrogateId, "UK_STVDEPT_SURROGATE_ID").IsUnique();

            entity.Property(e => e.StvdeptCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the department code referenced in the Catalog, Recruiting, Admissions, and Acad.  Hist.  Modules.  Required value: 0000 - Dept.  Not Declared.")
                .HasColumnName("STVDEPT_CODE");
            entity.Property(e => e.StvdeptActivityDate)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVDEPT_ACTIVITY_DATE");
            entity.Property(e => e.StvdeptDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVDEPT_DATA_ORIGIN");
            entity.Property(e => e.StvdeptDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field specifies the department associated with the department code.")
                .HasColumnName("STVDEPT_DESC");
            entity.Property(e => e.StvdeptSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVDEPT_SURROGATE_ID");
            entity.Property(e => e.StvdeptSystemReqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("System Required Indicator")
                .HasColumnName("STVDEPT_SYSTEM_REQ_IND");
            entity.Property(e => e.StvdeptUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVDEPT_USER_ID");
            entity.Property(e => e.StvdeptVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVDEPT_VERSION");
            entity.Property(e => e.StvdeptVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVDEPT_VPDI_CODE");
            entity.Property(e => e.StvdeptVrMsgNo)
                .HasPrecision(6)
                .HasComment("The Voice Response message number assigned to the recorded message that describes the department code.")
                .HasColumnName("STVDEPT_VR_MSG_NO");
        });
        modelBuilder.Entity<Stvlevl>(entity =>
        {
            entity.HasKey(e => e.StvlevlCode);

            entity.ToTable("STVLEVL", "SATURN", tb => tb.HasComment("Student Level Validation Table"));

            entity.HasIndex(e => e.StvlevlSurrogateId, "UK_STVLEVL_SURROGATE_ID").IsUnique();

            entity.Property(e => e.StvlevlCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the student level code referenced in the Catalog, Recruiting, Admissions, Gen Student, Registration, and Acad Hist Modules. Required value: 00 - Level Not Declared.")
                .HasColumnName("STVLEVL_CODE");
            entity.Property(e => e.StvlevlAcadInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVLEVL_ACAD_IND");
            entity.Property(e => e.StvlevlActivityDate)
                ////////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVLEVL_ACTIVITY_DATE");
            entity.Property(e => e.StvlevlCeuInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Continuing Education Indicator.")
                .HasColumnName("STVLEVL_CEU_IND");
            entity.Property(e => e.StvlevlDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVLEVL_DATA_ORIGIN");
            entity.Property(e => e.StvlevlDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("This field specifies the student level (e.g. undergraduate, graduate, professional) associated with the student level code.")
                .HasColumnName("STVLEVL_DESC");
            entity.Property(e => e.StvlevlEdiEquiv)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("EDI Level Code")
                .HasColumnName("STVLEVL_EDI_EQUIV");
            entity.Property(e => e.StvlevlSurrogateId)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVLEVL_SURROGATE_ID");
            entity.Property(e => e.StvlevlSystemReqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("System Required Indicator")
                .HasColumnName("STVLEVL_SYSTEM_REQ_IND");
            entity.Property(e => e.StvlevlUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                ////////.ValueGeneratedOnAdd()
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVLEVL_USER_ID");
            entity.Property(e => e.StvlevlVersion)
                .HasPrecision(19)
                ////////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVLEVL_VERSION");
            entity.Property(e => e.StvlevlVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVLEVL_VPDI_CODE");
            entity.Property(e => e.StvlevlVrMsgNo)
                .HasPrecision(6)
                .HasComment("The Voice Response message number assigned to the recorded message that describes the student level.")
                .HasColumnName("STVLEVL_VR_MSG_NO");
        });
        modelBuilder.Entity<Stvtrmt>(entity =>
        {
            entity.HasKey(e => e.StvtrmtCode);

            entity.ToTable("STVTRMT", "SATURN", tb => tb.HasComment("Term Type Validation Table"));

            entity.Property(e => e.StvtrmtCode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Type of term, eg.  2 - semester, 4 - quarter.")
                .HasColumnName("STVTRMT_CODE");
            entity.Property(e => e.StvtrmtActivityDate)
                .HasComment("Most recent date record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVTRMT_ACTIVITY_DATE");
            entity.Property(e => e.StvtrmtDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVTRMT_DATA_ORIGIN");
            entity.Property(e => e.StvtrmtDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Specifies the type of term associated with term type code.")
                .HasColumnName("STVTRMT_DESC");
            entity.Property(e => e.StvtrmtSurrogateId)
                .HasPrecision(19)
                //////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVTRMT_SURROGATE_ID");
            entity.Property(e => e.StvtrmtUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVTRMT_USER_ID");
            entity.Property(e => e.StvtrmtVersion)
                .HasPrecision(19)
                //////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVTRMT_VERSION");
            entity.Property(e => e.StvtrmtVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVTRMT_VPDI_CODE");
        });
        modelBuilder.Entity<Stvterm>(entity =>
        {
            entity.HasKey(e => e.StvtermCode);

            entity.ToTable("STVTERM", "SATURN", tb => tb.HasComment("Term Code Validation Table"));

            entity.Property(e => e.StvtermCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                //////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the term code referenced in the Catalog, Recruiting, Admissions, Gen. Student, Registration, Student Billing and Acad. Hist. Modules. Reqd. value: 999999 - End of Time.")
                .HasColumnName("STVTERM_CODE");
            entity.Property(e => e.StvtermActivityDate)
                .HasComment("This field identifies the most recent date a record was created or updated.")
                .HasColumnType("DATE")
                .HasColumnName("STVTERM_ACTIVITY_DATE");
            entity.Property(e => e.StvtermAcyrCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("This field is not currently in use.")
                .HasColumnName("STVTERM_ACYR_CODE");
            entity.Property(e => e.StvtermDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("STVTERM_DATA_ORIGIN");
            entity.Property(e => e.StvtermDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                //////.ValueGeneratedOnAdd()
                .HasComment("This field specifies the term associated with the term code. The term is identified by the academic year and term number and is formatted YYYYTT.")
                .HasColumnName("STVTERM_DESC");
            entity.Property(e => e.StvtermEndDate)
                //////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the term end date and is fomatted DD-MON-YY.")
                .HasColumnType("DATE")
                .HasColumnName("STVTERM_END_DATE");
            entity.Property(e => e.StvtermFaEndPeriod)
                .HasPrecision(2)
                .HasComment("This field identifies the financial aid award ending period.")
                .HasColumnName("STVTERM_FA_END_PERIOD");
            entity.Property(e => e.StvtermFaPeriod)
                .HasPrecision(2)
                .HasComment("This field identifies the financial aid award beginning period.")
                .HasColumnName("STVTERM_FA_PERIOD");
            entity.Property(e => e.StvtermFaProcYr)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("This field identifies the financial aid processing start and end years (e.g. The financial aid processing year 1988 - 1989 is formatted 8889.).")
                .HasColumnName("STVTERM_FA_PROC_YR");
            entity.Property(e => e.StvtermFaSummerInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("SUMMER INDICATOR: Indicates a summer term to financial aid.")
                .HasColumnName("STVTERM_FA_SUMMER_IND");
            entity.Property(e => e.StvtermFaTerm)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("This field identifies the financial aid award term.")
                .HasColumnName("STVTERM_FA_TERM");
            entity.Property(e => e.StvtermHousingEndDate)
                .HasComment("Housing End Date.")
                .HasColumnType("DATE")
                .HasColumnName("STVTERM_HOUSING_END_DATE");
            entity.Property(e => e.StvtermHousingStartDate)
                .HasComment("Housing Start Date.")
                .HasColumnType("DATE")
                .HasColumnName("STVTERM_HOUSING_START_DATE");
            entity.Property(e => e.StvtermStartDate)
                //////.ValueGeneratedOnAdd()
                .HasComment("This field identifies the term start date and is formatted DD-MON-YY.")
                .HasColumnType("DATE")
                .HasColumnName("STVTERM_START_DATE");
            entity.Property(e => e.StvtermSurrogateId)
                .HasPrecision(19)
                //////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("STVTERM_SURROGATE_ID");
            entity.Property(e => e.StvtermSystemReqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("System Required Indicator")
                .HasColumnName("STVTERM_SYSTEM_REQ_IND");
            entity.Property(e => e.StvtermTrmtCode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Term type for this term. Will default from SHBCGPA_TRMT_CODE.")
                .HasColumnName("STVTERM_TRMT_CODE");
            entity.Property(e => e.StvtermUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("STVTERM_USER_ID");
            entity.Property(e => e.StvtermVersion)
                .HasPrecision(19)
                //////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("STVTERM_VERSION");
            entity.Property(e => e.StvtermVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("STVTERM_VPDI_CODE");
        });
        modelBuilder.Entity<Gtvsdax>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GTVSDAX", "GENERAL", tb => tb.HasComment("SDA crosswalk/conversion table"));

            entity.HasIndex(e => new { e.GtvsdaxInternalCodeGroup, e.GtvsdaxInternalCode, e.GtvsdaxExternalCode, e.GtvsdaxInternalCodeSeqno }, "GTVSDAX_KEY_INDEX").IsUnique();

            entity.HasIndex(e => e.GtvsdaxSurrogateId, "UK_GTVSDAX_SURROGATE_ID").IsUnique();

            entity.Property(e => e.GtvsdaxActivityDate)
                .HasComment("The last activity date for this row of data")
                .HasColumnType("DATE")
                .HasColumnName("GTVSDAX_ACTIVITY_DATE");
            entity.Property(e => e.GtvsdaxComments)
                .HasComment("COMMENTS: Comments related to this entry.")
                .HasColumnType("CLOB")
                .HasColumnName("GTVSDAX_COMMENTS");
            entity.Property(e => e.GtvsdaxConcept)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("CONCEPT: Conceptual usage grouping for this entry.")
                .HasColumnName("GTVSDAX_CONCEPT");
            entity.Property(e => e.GtvsdaxDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("GTVSDAX_DATA_ORIGIN");
            entity.Property(e => e.GtvsdaxDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("The description of the SDA code/concept")
                .HasColumnName("GTVSDAX_DESC");
            entity.Property(e => e.GtvsdaxExternalCode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Banner/concept code for to be retrieved")
                .HasColumnName("GTVSDAX_EXTERNAL_CODE");
            entity.Property(e => e.GtvsdaxInternalCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("The pre-determined SDA retrieval code")
                .HasColumnName("GTVSDAX_INTERNAL_CODE");
            entity.Property(e => e.GtvsdaxInternalCodeGroup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("The group typing for translated or crosswalked values to specifically identify which grouping each series of codes belongs too")
                .HasColumnName("GTVSDAX_INTERNAL_CODE_GROUP");
            entity.Property(e => e.GtvsdaxInternalCodeSeqno)
                .HasPrecision(2)
                .HasComment("The sequence number for internal codes requiring multiple values")
                .HasColumnName("GTVSDAX_INTERNAL_CODE_SEQNO");
            entity.Property(e => e.GtvsdaxReportingDate)
                .HasComment("The date column used for various reporting needs")
                .HasColumnType("DATE")
                .HasColumnName("GTVSDAX_REPORTING_DATE");
            entity.Property(e => e.GtvsdaxSurrogateId)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("GTVSDAX_SURROGATE_ID");
            entity.Property(e => e.GtvsdaxSysiCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("SYSTEM INDICATOR: Indicator which identifies the Banner System to which this entry belongs.")
                .HasColumnName("GTVSDAX_SYSI_CODE");
            entity.Property(e => e.GtvsdaxSysreqInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("A Y in this field indicates that this row is required for production processing")
                .HasColumnName("GTVSDAX_SYSREQ_IND");
            entity.Property(e => e.GtvsdaxTranslationCode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("The hard-coded translation of the user defined external code, eg. Freshman, PUB for Public School, etc")
                .HasColumnName("GTVSDAX_TRANSLATION_CODE");
            entity.Property(e => e.GtvsdaxUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: User ID of the person who created or last updated the row.")
                .HasColumnName("GTVSDAX_USER_ID");
            entity.Property(e => e.GtvsdaxVersion)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("GTVSDAX_VERSION");
            entity.Property(e => e.GtvsdaxVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("GTVSDAX_VPDI_CODE");
        });
        modelBuilder.Entity<Sobcurr>(entity =>
        {
            entity.HasKey(e => e.SobcurrCurrRule);

            entity.ToTable("SOBCURR", "SATURN", tb => tb.HasComment("Curriculum Base Rules."));

            entity.HasIndex(e => new { e.SobcurrLevlCode, e.SobcurrCampCode, e.SobcurrCollCode, e.SobcurrDegcCode, e.SobcurrProgram }, "SOBCURR_KEY_INDEX").IsUnique();

            entity.HasIndex(e => e.SobcurrSurrogateId, "UK_SOBCURR_SURROGATE_ID").IsUnique();

            entity.Property(e => e.SobcurrCurrRule)
                .HasPrecision(8)
                .ValueGeneratedNever()
                .HasComment("Base Curriculum Rule Reference")
                .HasColumnName("SOBCURR_CURR_RULE");
            entity.Property(e => e.SobcurrActivityDate)
                .HasComment("Date of Last Base Curriculum Rule Update")
                .HasColumnType("DATE")
                .HasColumnName("SOBCURR_ACTIVITY_DATE");
            entity.Property(e => e.SobcurrCampCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("Base Curriculum Campus Code")
                .HasColumnName("SOBCURR_CAMP_CODE");
            entity.Property(e => e.SobcurrCollCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Base Curriculum College Code")
                .HasColumnName("SOBCURR_COLL_CODE");
            entity.Property(e => e.SobcurrDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("SOBCURR_DATA_ORIGIN");
            entity.Property(e => e.SobcurrDegcCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Base Curriculum Degree Code")
                .HasColumnName("SOBCURR_DEGC_CODE");
            entity.Property(e => e.SobcurrLevlCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Base Curriculum Level Code")
                .HasColumnName("SOBCURR_LEVL_CODE");
            entity.Property(e => e.SobcurrLockInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Indicator Controlling updates to Base Curriculum")
                .HasColumnName("SOBCURR_LOCK_IND");
            entity.Property(e => e.SobcurrPrimRollInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Indicator Controlling Primary Curriculum Roll to History")
                .HasColumnName("SOBCURR_PRIM_ROLL_IND");
            entity.Property(e => e.SobcurrProgram)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Base Curriculum Program Code")
                .HasColumnName("SOBCURR_PROGRAM");
            entity.Property(e => e.SobcurrSecdRollInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Indicator Controlling secondary Curriculum Roll to History")
                .HasColumnName("SOBCURR_SECD_ROLL_IND");
            entity.Property(e => e.SobcurrStudyPathInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("STUDY PATH: Indicator to turn study path creation on for the curriculum from the admissions applications.")
                .HasColumnName("SOBCURR_STUDY_PATH_IND");
            entity.Property(e => e.SobcurrSurrogateId)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("SOBCURR_SURROGATE_ID");
            entity.Property(e => e.SobcurrTermCodeInit)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Initial Term Associated with the Base Curriculum Rule")
                .HasColumnName("SOBCURR_TERM_CODE_INIT");
            entity.Property(e => e.SobcurrUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("SOBCURR_USER_ID");
            entity.Property(e => e.SobcurrVersion)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("SOBCURR_VERSION");
            entity.Property(e => e.SobcurrVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("SOBCURR_VPDI_CODE");
            
        });
        modelBuilder.Entity<Sorcmjr>(entity =>
        {
            entity.HasKey(e => e.SorcmjrCmjrRule);

            entity.ToTable("SORCMJR", "SATURN", tb => tb.HasComment("Curriculum Major Rules."));

            entity.HasIndex(e => new { e.SorcmjrCurrRule, e.SorcmjrTermCodeEff, e.SorcmjrMajrCode, e.SorcmjrDeptCode }, "SORCMJR_KEY_INDEX").IsUnique();

            entity.HasIndex(e => new { e.SorcmjrDegrCde, e.SorcmjrEdiQlfr, e.SorcmjrEdiValue }, "SORCMJR_KEY_INDEX2");

            entity.HasIndex(e => e.SorcmjrSurrogateId, "UK_SORCMJR_SURROGATE_ID").IsUnique();

            entity.Property(e => e.SorcmjrCmjrRule)
                .HasPrecision(8)
                .ValueGeneratedNever()
                .HasComment("Major/Department Rule Number")
                .HasColumnName("SORCMJR_CMJR_RULE");
            entity.Property(e => e.SorcmjrActivityDate)
                .HasComment("Last Date Record was Modified")
                .HasColumnType("DATE")
                .HasColumnName("SORCMJR_ACTIVITY_DATE");
            entity.Property(e => e.SorcmjrAdmInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("On-Off Indicator for Major/Department rule in Admissions")
                .HasColumnName("SORCMJR_ADM_IND");
            entity.Property(e => e.SorcmjrAutoDecInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Indicator to Allow Automatic decision on Web Application")
                .HasColumnName("SORCMJR_AUTO_DEC_IND");
            entity.Property(e => e.SorcmjrCurrRule)
                .HasPrecision(8)
                .HasComment("Base Curriculum Rule Reference")
                .HasColumnName("SORCMJR_CURR_RULE");
            entity.Property(e => e.SorcmjrDataOrigin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("DATA ORIGIN: Source system that created or updated the data.")
                .HasColumnName("SORCMJR_DATA_ORIGIN");
            entity.Property(e => e.SorcmjrDauInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("On-Off Indicator for Major/Department rule in Degree Audit")
                .HasColumnName("SORCMJR_DAU_IND");
            entity.Property(e => e.SorcmjrDegrCde)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("EDI Degree Level Code associated with the Major Rule")
                .HasColumnName("SORCMJR_DEGR_CDE");
            entity.Property(e => e.SorcmjrDeptCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("Department Code Associated with the Major/Department Rule")
                .HasColumnName("SORCMJR_DEPT_CODE");
            entity.Property(e => e.SorcmjrDesc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Curriculum Rule Description to be Displayed on web")
                .HasColumnName("SORCMJR_DESC");
            entity.Property(e => e.SorcmjrDispWebInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("Indicator denoting whether the curriculum rule should display on Web LOV")
                .HasColumnName("SORCMJR_DISP_WEB_IND");
            entity.Property(e => e.SorcmjrEdiQlfr)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("EDI Qualifier Code associated with the EDI Value")
                .HasColumnName("SORCMJR_EDI_QLFR");
            entity.Property(e => e.SorcmjrEdiValue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("EDI Field of Study Identifier associated with the Major Rule")
                .HasColumnName("SORCMJR_EDI_VALUE");
            entity.Property(e => e.SorcmjrHisInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("On-Off Indicator for Major/Department rule in Academic History")
                .HasColumnName("SORCMJR_HIS_IND");
            entity.Property(e => e.SorcmjrMajrCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("Major Code Associated with the Major/Department Rule")
                .HasColumnName("SORCMJR_MAJR_CODE");
            entity.Property(e => e.SorcmjrRecInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("On-Off Indicator for Major/Department rule in Recruiting")
                .HasColumnName("SORCMJR_REC_IND");
            entity.Property(e => e.SorcmjrStuInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("On-Off Indicator for Major/Department rule in Student")
                .HasColumnName("SORCMJR_STU_IND");
            entity.Property(e => e.SorcmjrSurrogateId)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("SURROGATE ID: Immutable unique key")
                .HasColumnName("SORCMJR_SURROGATE_ID");
            entity.Property(e => e.SorcmjrTermCodeEff)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Effective Term for Major/Department Rule")
                .HasColumnName("SORCMJR_TERM_CODE_EFF");
            entity.Property(e => e.SorcmjrUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("USER ID: The user ID of the person who inserted or last updated this record.")
                .HasColumnName("SORCMJR_USER_ID");
            entity.Property(e => e.SorcmjrVersion)
                .HasPrecision(19)
                ////.ValueGeneratedOnAdd()
                .HasComment("VERSION: Optimistic lock token.")
                .HasColumnName("SORCMJR_VERSION");
            entity.Property(e => e.SorcmjrVpdiCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("VPDI CODE: Multi-entity processing code.")
                .HasColumnName("SORCMJR_VPDI_CODE");

            entity.HasOne(d => d.SorcmjrCurrRuleNavigation).WithMany(p => p.Sorcmjrs)
                .HasForeignKey(d => d.SorcmjrCurrRule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK1_SORCMJR_INV_SOBCURR_KEY");            
        });
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.CodigoAlumno).HasColumnName("CodigoAlumno");
            entity.Property(e => e.CodigoNivel).HasColumnName("CodigoNivel");
            entity.Property(e => e.NombreNivel).HasColumnName("NombreNivel");
            entity.Property(e => e.CodigoDepartamento).HasColumnName("CodigoDepartamento");
            entity.Property(e => e.NombreDepartamento).HasColumnName("NombreDepartamento");
            entity.Property(e => e.Pidm).HasColumnName("Pidm");
            entity.Property(e => e.Apellidos).HasColumnName("Apellidos");
            entity.Property(e => e.Nombres).HasColumnName("Nombres");
            entity.Property(e => e.CodigoFacultad).HasColumnName("CodigoFacultad");
            entity.Property(e => e.NombreFacultad).HasColumnName("NombreFacultad");
            entity.Property(e => e.CodigoPrograma).HasColumnName("CodigoPrograma");
            entity.Property(e => e.NombrePrograma).HasColumnName("NombrePrograma");
            entity.Property(e => e.CodigoCampus).HasColumnName("CodigoCampus");
            entity.Property(e => e.NombreCampus).HasColumnName("NombreCampus");
            entity.Property(e => e.PlanEstudio).HasColumnName("PlanEstudio");
            entity.Property(e => e.UltimaMatricula).HasColumnName("UltimaMatricula");
            entity.Property(e => e.PromedioGeneral).HasColumnName("PromedioGeneral");
            entity.Property(e => e.EstadoAlumno).HasColumnName("EstadoAlumno");
        });

        modelBuilder.Entity<EstadoAlumno>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.Pidm).HasColumnName("Pidm");
            entity.Property(e => e.CodigoNivel).HasColumnName("CodigoNivel");
            entity.Property(e => e.NombreNivel).HasColumnName("NombreNivel");
            entity.Property(e => e.CodigoPrograma).HasColumnName("CodigoPrograma");
            entity.Property(e => e.NombrePrograma).HasColumnName("NombrePrograma");
            entity.Property(e => e.CodigoEstadoEstudiante).HasColumnName("CodigoEstadoEstudiante");
            entity.Property(e => e.EstadoEstudiante).HasColumnName("EstadoEstudiante");            
            entity.Property(e => e.CodigoTipoAlumno).HasColumnName("CodigoTipoAlumno");
            entity.Property(e => e.TipoAlumno).HasColumnName("TipoAlumno");
            entity.Property(e => e.CodigoEstadoPorCarrera).HasColumnName("CodigoEstadoPorCarrera");
            entity.Property(e => e.EstadoPorCarrera).HasColumnName("EstadoPorCarrera");            
        });

        modelBuilder.Entity<DetalleMatricula>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.CodigoCurso).HasColumnName("CodigoCurso");
            entity.Property(e => e.NombreCurso).HasColumnName("NombreCurso");
            entity.Property(e => e.Seccion).HasColumnName("Seccion");
            entity.Property(e => e.CreditosMatriculados).HasColumnName("CreditosMatriculados");
            entity.Property(e => e.NRCMatricula).HasColumnName("NRCMatricula");
            entity.Property(e => e.MetodoAsistencia).HasColumnName("MetodoAsistencia");
            entity.Property(e => e.EstadoNRC).HasColumnName("EstadoNRC");
            entity.Property(e => e.HorasCredito).HasColumnName("HorasCredito");
            entity.Property(e => e.HorasCobro).HasColumnName("HorasCobro");
            entity.Property(e => e.PartePeriodo).HasColumnName("PartePeriodo");
            entity.Property(e => e.Periodo).HasColumnName("Periodo");
            entity.Property(e => e.CodidoCampus).HasColumnName("CodidoCampus");
            entity.Property(e => e.NombreCampus).HasColumnName("NombreCampus");
            entity.Property(e => e.CodigoNivel).HasColumnName("CodigoNivel");
            entity.Property(e => e.NombreNivel).HasColumnName("NombreNivel");
            entity.Property(e => e.CodigoPrograma).HasColumnName("CodigoPrograma");
            entity.Property(e => e.NombrePrograma).HasColumnName("NombrePrograma");
            entity.Property(e => e.CodigoDepartamento).HasColumnName("CodigoDepartamento");
            entity.Property(e => e.NombreDepartamento).HasColumnName("NombreDepartamento");
            entity.Property(e => e.Promedio).HasColumnName("Promedio");
            entity.Property(e => e.Estado).HasColumnName("Estado");
        });

        modelBuilder.Entity<CuentaCorrienteNRC>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.IDMATRICULA).HasColumnName("SZTICIEF_IDMATRICULA");
            entity.Property(e => e.PERIODO).HasColumnName("SZTICIEF_PERIODO");
            entity.Property(e => e.BLOQUE).HasColumnName("SZTICIEF_BLOQUE");
            entity.Property(e => e.BLOQUE_ORIGEN).HasColumnName("SZTICIEF_BLOQUE_ORIGEN");
            entity.Property(e => e.NRC).HasColumnName("SZTICIEF_NRC");
            entity.Property(e => e.NRC_ORIGEN).HasColumnName("SZTICIEF_NRC_ORIGEN");
            entity.Property(e => e.PIDM).HasColumnName("SZTICIEF_PIDM");
            entity.Property(e => e.ID_CTACORRIENTE).HasColumnName("SZTICIEF_ID_CTACORRIENTE");
            entity.Property(e => e.FECHA_CREACION).HasColumnName("SZTICIEF_FECHA_CREACION");
            entity.Property(e => e.USUARIO_CREACION).HasColumnName("SZTICIEF_USUARIO_CREACION");
            entity.Property(e => e.MOTIVO).HasColumnName("SZTICIEF_MOTIVO");
            entity.Property(e => e.ACTIVO).HasColumnName("SZTICIEF_ACTIVO");
            
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
