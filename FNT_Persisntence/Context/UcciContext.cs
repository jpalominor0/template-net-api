using FNT_Domain.TipoDocumentoAggregates;

namespace FNT_Persistence.Context;

public partial class UcciContext : DbContext
{
    public UcciContext(DbContextOptions<UcciContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblColegio> TblColegios { get; set; }

    public virtual DbSet<TblLdepartamento> TblLdepartamentos { get; set; }

    public virtual DbSet<TblLdistrito> TblLdistritos { get; set; }

    public virtual DbSet<TblLpai> TblLpais { get; set; }

    public virtual DbSet<TblLprovincium> TblLprovincia { get; set; }

    public virtual DbSet<TblPersona> TblPersonas { get; set; }

    public virtual DbSet<TipoDocumentos> TipoDocumentos { get; set; }

    public virtual DbSet<PersonaBaseResult> PersonaBaseResults { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public DbSet<ComprobanteResponse> ComprobanteResults { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComprobanteResponse>(entity =>
        {
            entity.HasNoKey();
            entity.ToView(null); // Not mapped to a table
            entity.Property(e => e.JsonResult).HasColumnName("json_result");
        });

        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AI");

        modelBuilder.Entity<TblColegio>(entity =>
        {
            entity.HasKey(e => e.Idcolegio);

            entity.ToTable("tblColegio","dbo", tb => tb.HasTrigger("TRG_Up_UbigeoColegio"));

            entity.Property(e => e.Idcolegio)
                //.ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("IDColegio");
            entity.Property(e => e.Abre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Area)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ciudad)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CodigoModular)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Director)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Genero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Gestion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IdcolegioNew)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("IDColegioNew");
            entity.Property(e => e.Iddepartamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento");
            entity.Property(e => e.IddepartamentoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento_Antes");
            entity.Property(e => e.Iddistrito)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistrito");
            entity.Property(e => e.IddistritoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistrito_Antes");
            entity.Property(e => e.Idprovincia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvincia");
            entity.Property(e => e.IdprovinciaAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvincia_Antes");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nalumnos).HasColumnName("NAlumnos");
            entity.Property(e => e.Ndocentes).HasColumnName("NDocentes");
            entity.Property(e => e.Nhombres).HasColumnName("NHombres");
            entity.Property(e => e.Nmujeres).HasColumnName("NMujeres");
            entity.Property(e => e.NomColegio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nsecciones).HasColumnName("NSecciones");
            entity.Property(e => e.Telefono)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TipoColegio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Dependencia");
            entity.Property(e => e.Turno)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Ubigeo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ubigeo");
        });

        modelBuilder.Entity<TblLdepartamento>(entity =>
        {
            entity.HasKey(e => e.Iddepartamento);

            entity.ToTable("tblLDepartamento", "dbo");

            entity.Property(e => e.Iddepartamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento");
            entity.Property(e => e.AbrevDep)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Departamento)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoDocumentos>(entity =>
        {
            entity.ToTable("tblTipoDocumento", "dbo");
            entity.HasNoKey();
            entity.Property(e => e.IdTipoDocumento)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("IdTipoDocumento");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TipoDocumento");
            entity.Property(e => e.IDCRM)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDCRM"); ;
        });

        modelBuilder.Entity<TblLdistrito>(entity =>
        {
            entity.HasKey(e => new { e.Idprovincia, e.Iddistrito });

            entity.ToTable("tblLDistrito","dbo");

            entity.HasIndex(e => new { e.Iddistrito, e.Distrito }, "_dta_index_tblLDistrito_6_94883655__K2_K3").HasFillFactor(90);

            entity.Property(e => e.Idprovincia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvincia");
            entity.Property(e => e.Iddistrito)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistrito");
            entity.Property(e => e.Abrev)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Distrito)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Iddepartamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento");
        });

        modelBuilder.Entity<TblLpai>(entity =>
        {
            entity.HasKey(e => e.Idpais).HasName("PK__tblLPais__8A5C2D2F87AE8C46");

            entity.ToTable("tblLPais", "dbo");

            entity.Property(e => e.Idpais)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("IDPais");
            entity.Property(e => e.CodRecruiter)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("codRecruiter");
            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.CodigoCrm)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("CodigoCRM");
            entity.Property(e => e.Idrecruiter)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("IDRecruiter");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pais)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PaisEsp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Pais_esp");
        });

        modelBuilder.Entity<TblLprovincium>(entity =>
        {
            entity.HasKey(e => new { e.Iddepartamento, e.Idprovincia });

            entity.ToTable("tblLProvincia", "dbo");

            entity.Property(e => e.Iddepartamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento");
            entity.Property(e => e.Idprovincia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvincia");
            entity.Property(e => e.AbrevProv)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Provincia)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblPersona>(entity =>
        {
            entity.HasKey(e => e.Idpersona);

            entity.ToTable("tblPersona","dbo", tb =>
                {
                    tb.HasTrigger("TRG_DtblPersona");
                    tb.HasTrigger("TRG_IFechaCreacion");
                    tb.HasTrigger("TRG_IPerNat_tblPersona2Banner");
                    tb.HasTrigger("TRG_InsertPersona");
                    tb.HasTrigger("TRG_ItblPersona");
                    tb.HasTrigger("TRG_UFoto");
                    tb.HasTrigger("TRG_UIDUsuariont");
                    tb.HasTrigger("TRG_UPerNat_tblPersona2Banner");
                    tb.HasTrigger("TRG_UPersonaCRM");
                    tb.HasTrigger("TRG_Up_CambDatos_DNI_AP_NOM");
                    tb.HasTrigger("TRG_Up_DNI");
                    tb.HasTrigger("TRG_Up_Dato");
                    tb.HasTrigger("TRG_Up_Datos_Reniec");
                    tb.HasTrigger("TRG_Up_Personal");
                    tb.HasTrigger("TRG_Up_Ubigeo");
                    tb.HasTrigger("TRG_UtblPersona");
                });

            entity.HasIndex(e => e.GuidContacto, "DPA_RECIDX_2").HasFillFactor(90);

            entity.HasIndex(e => e.IdpersonaN, "PK_tblPersonan").IsUnique();

            entity.HasIndex(e => e.Ce, "_dta_index_tblPersona_07").HasFillFactor(90);

            entity.HasIndex(e => e.Celular, "_dta_index_tblPersona_11").HasFillFactor(90);

            entity.HasIndex(e => e.Dni, "_dta_index_tblPersona_5_1809805905__K16").HasFillFactor(90);

            entity.HasIndex(e => new { e.Idpersona, e.Appat, e.ApMat, e.Nombres }, "_dta_index_tblPersona_5_1809805905__K1_K2_K3_K4_22_23_24_25_26").HasFillFactor(90);

            entity.HasIndex(e => new { e.Idpersona, e.Idprovincia, e.IdprovinciaProc, e.IdprovinciaTrabajo, e.IddistritoTrabajo, e.Iddistrito, e.Appat, e.ApMat, e.Nombres }, "_dta_index_tblPersona_6_1399324395__K1_K20_K12_K47_K45_K21_K2_K3_K4").HasFillFactor(90);

            entity.HasIndex(e => new { e.Idpersona, e.Idprovincia, e.Iddistrito, e.IdprovinciaProc, e.Appat, e.ApMat, e.Nombres, e.TelfCasa, e.Direccion }, "_dta_index_tblPersona_6_1666365251__K1_K20_K21_K12_K2_K3_K4_K22_K18").HasFillFactor(90);

            entity.HasIndex(e => new { e.Idpersona, e.Sexo, e.Appat, e.FecNac }, "_dta_index_tblPersona_6_1666365251__K1_K6_K2_K7_3_4").HasFillFactor(90);

            entity.HasIndex(e => e.Sexo, "_dta_index_tblPersona_6_1666365251__K6_1_2_3_4").HasFillFactor(90);

            entity.HasIndex(e => e.IdpersonaN, "_dta_index_tblPersona_IDPersonaN").HasFillFactor(90);

            entity.Property(e => e.Idpersona)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDPersona");
            entity.Property(e => e.ActDni)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActNombres)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Actividad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AnnoCiclo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.AnoEgresoSec).HasComment("Año de egreso de secundaria");
            entity.Property(e => e.ApMat)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApMatAnt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Appat)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AppatAnt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AreaTrabajo)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Bachiller)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Boleta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cargo)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Ce)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CE");
            entity.Property(e => e.Celular)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Celularnextel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("celularnextel");
            entity.Property(e => e.CentroEstudio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CentroTrabajo)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Cepass)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CEPass");
            entity.Property(e => e.CheckCelular)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CheckDireccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CheckEmail1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CheckIddepartamento)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDDepartamento");
            entity.Property(e => e.CheckIddepartamentoProc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDDepartamentoProc");
            entity.Property(e => e.CheckIddistrito)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDDistrito");
            entity.Property(e => e.CheckIddistritoProc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDDistritoProc");
            entity.Property(e => e.CheckIdprovincia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDProvincia");
            entity.Property(e => e.CheckIdprovinciaProc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckIDProvinciaProc");
            entity.Property(e => e.CheckQreferencia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckQReferencia");
            entity.Property(e => e.CheckRpc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckRPC");
            entity.Property(e => e.CheckRpm)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("CheckRPM");
            entity.Property(e => e.CheckTelfCasa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CheckTelfOficina)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CheckTelfReferencia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.Codseguro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ColegioBeca)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Conyuge)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CuentaBancaria)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CuentaBancariaCts)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CuentaBancariaCTS");
            entity.Property(e => e.DepEvenInde)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DepIndepen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DireccionEstudio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DireccionProc)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DireccionReferencia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DireccionTrabajo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Discapacidad)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Dni)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DNI");
            entity.Property(e => e.Doctorado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Egcl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("egcl");
            entity.Property(e => e.Eliminado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength()
                .HasColumnName("eliminado");
            entity.Property(e => e.Email1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email3)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email4)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Enfermedad)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Entidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Especialidad)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Especializacion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Especializacion2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstCivil)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstableContratado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstructuraMercado)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Facebook)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FecNac).HasColumnType("datetime");
            entity.Property(e => e.FechaAceptaHabeasData).HasColumnType("datetime");
            entity.Property(e => e.FechaActDato)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaActDni).HasColumnType("datetime");
            entity.Property(e => e.FechaActFoto).HasColumnType("datetime");
            entity.Property(e => e.FechaActNombres).HasColumnType("datetime");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Fnconyugue)
                .HasColumnType("datetime")
                .HasColumnName("FNConyugue");
            entity.Property(e => e.FotoRuta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.GrupoSanguineo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.GuidContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GUID_Contacto");
            entity.Property(e => e.GuidPersonaRecruiter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("guid_persona_recruiter");
            entity.Property(e => e.Idcolegio)
                .HasDefaultValue(656m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("IDColegio");
            entity.Property(e => e.IdcolegioAnt)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("IDColegioAnt");
            entity.Property(e => e.Iddepartamento)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDepartamento");
            entity.Property(e => e.IddepartamentoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamento_Antes");
            entity.Property(e => e.IddepartamentoEstudio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDepartamentoEstudio");
            entity.Property(e => e.IddepartamentoEstudioAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamentoEstudio_Antes");
            entity.Property(e => e.IddepartamentoNac)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDepartamentoNac");
            entity.Property(e => e.IddepartamentoNacAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamentoNac_Antes");
            entity.Property(e => e.IddepartamentoProc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDepartamentoProc");
            entity.Property(e => e.IddepartamentoProcAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamentoProc_Antes");
            entity.Property(e => e.IddepartamentoTrabajo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDepartamentoTrabajo");
            entity.Property(e => e.IddepartamentoTrabajoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDepartamentoTrabajo_Antes");
            entity.Property(e => e.Iddistrito)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDistrito");
            entity.Property(e => e.IddistritoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistrito_Antes");
            entity.Property(e => e.IddistritoEstudio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDistritoEstudio");
            entity.Property(e => e.IddistritoEstudioAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistritoEstudio_Antes");
            entity.Property(e => e.IddistritoNac)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDistritoNac");
            entity.Property(e => e.IddistritoNacAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistritoNac_Antes");
            entity.Property(e => e.IddistritoProc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDistritoProc");
            entity.Property(e => e.IddistritoProcAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistritoProc_Antes");
            entity.Property(e => e.IddistritoTrabajo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDDistritoTrabajo");
            entity.Property(e => e.IddistritoTrabajoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDDistritoTrabajo_Antes");
            entity.Property(e => e.IdinstitucionN).HasColumnName("IDInstitucionN");
            entity.Property(e => e.IdonpAfp)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("IDOnpAfp");
            entity.Property(e => e.Idpais)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("IDPais");
            entity.Property(e => e.IdpersonaContacto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IDPersonaContacto");
            entity.Property(e => e.IdpersonaN)
                //.ValueGeneratedOnAdd()
                .HasColumnName("IDPersonaN");
            entity.Property(e => e.Idprovincia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDProvincia");
            entity.Property(e => e.IdprovinciaAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvincia_Antes");
            entity.Property(e => e.IdprovinciaEstudio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDProvinciaEstudio");
            entity.Property(e => e.IdprovinciaEstudioAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvinciaEstudio_Antes");
            entity.Property(e => e.IdprovinciaNac)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDProvinciaNac");
            entity.Property(e => e.IdprovinciaNacAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvinciaNac_Antes");
            entity.Property(e => e.IdprovinciaProc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDProvinciaProc");
            entity.Property(e => e.IdprovinciaProcAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvinciaProc_Antes");
            entity.Property(e => e.IdprovinciaTrabajo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("IDProvinciaTrabajo");
            entity.Property(e => e.IdprovinciaTrabajoAntes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IDProvinciaTrabajo_Antes");
            entity.Property(e => e.Idsede)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("sede en la que fue creado el contacto")
                .HasColumnName("IDSede");
            entity.Property(e => e.Idusuario)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComputedColumnSql("(substring([idusuariont],(13),(30)))", false)
                .HasColumnName("IDUsuario");
            entity.Property(e => e.Idusuariont)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("CONTINENTAL\\")
                .HasColumnName("IDUsuariont");
            entity.Property(e => e.ImpedidoAdm)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.Inactivo)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Lmilitar)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LugarNacimiento)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LugarResidencia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Maestria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedicacionHabitual)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MedioAfiches)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioAmigos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioBanner)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioCarte)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioDiario)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioEmail)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioPanel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioPublicidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MedioRadio)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioRevista)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioTv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MedioTV");
            entity.Property(e => e.MedioVallas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MedioVisitaEpg)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MedioVisitaEPG");
            entity.Property(e => e.MedioVisitaOf)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("PE");
            entity.Property(e => e.Nanexo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NAnexo");
            entity.Property(e => e.NivelEducacion)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Nombres)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NombresAnt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NroAfponp)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("NroAFPONP");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OcConyugue)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PaisTrabaja)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Partida)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pea)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PEA");
            entity.Property(e => e.ProfesionOcupacion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProgramaInteres)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Qreferencia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Quien es la referencia del telefono")
                .HasColumnName("QReferencia");
            entity.Property(e => e.RamaActidad)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.RegistroHabeasData).HasColumnType("datetime");
            entity.Property(e => e.RemuneMensu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Remune_mensu");
            entity.Property(e => e.Rh)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Rpc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RPC");
            entity.Property(e => e.Rpm)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ruc)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("ruc");
            entity.Property(e => e.Secundaria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .IsFixedLength();
            entity.Property(e => e.Seguro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SeguroFf).HasColumnName("SeguroFF");
            entity.Property(e => e.SeguroFi).HasColumnName("SeguroFI");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("1")
                .IsFixedLength();
            entity.Property(e => e.SuperiorNu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .IsFixedLength()
                .HasColumnName("SuperiorNU");
            entity.Property(e => e.Tecnica)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .IsFixedLength();
            entity.Property(e => e.TeflOficina)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TelfCasa)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TelfReferencia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TelfTutor)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoEntidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((4))")
                .IsFixedLength();
            entity.Property(e => e.TipoPrepCasa)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoSanguineo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Titulado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TituloGrado)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Trabaja)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("0")
                .IsFixedLength();
            entity.Property(e => e.Transfusiones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ubigeo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ubigeo");
            entity.Property(e => e.UbigeoEstudio)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UbigeoNac)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UbigeoProc)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UbigeoTrabajo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Universitaria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .IsFixedLength();
            entity.Property(e => e.ValidaDatos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ValidadorDni)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ValidadorDNI");
            entity.Property(e => e.Vivo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((1))")
                .IsFixedLength();
            entity.Property(e => e.VtigerPersona)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("(NULL)")
                .IsFixedLength()
                .HasColumnName("vtigerPersona");
        });

        modelBuilder.Entity<PersonaBaseResult>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.Result).HasColumnName("Result");
            entity.Property(e => e.strResult).HasColumnName("strResult");
            entity.Property(e => e.IDPersona).HasColumnName("IDPersona");
            entity.Property(e => e.IDpersonaN).HasColumnName("IDpersonaN");
            entity.Property(e => e.IDRegistroFormulario).HasColumnName("IDRegistroFormulario");
            entity.Property(e => e.ApMat).HasColumnName("ApMat");
            entity.Property(e => e.ApPat).HasColumnName("ApPat");
            entity.Property(e => e.celular).HasColumnName("celular");
            entity.Property(e => e.correo).HasColumnName("correo");
            entity.Property(e => e.dniVal).HasColumnName("dniVal");
            entity.Property(e => e.fechaNac).HasColumnName("fechaNac");
            entity.Property(e => e.genero).HasColumnName("genero");
            entity.Property(e => e.direccion).HasColumnName("direccion");
            entity.Property(e => e.idLugarTrabajo).HasColumnName("idLugarTrabajo");
            entity.Property(e => e.ubigeo).HasColumnName("ubigeo");
            entity.Property(e => e.nombres).HasColumnName("nombres");
            entity.Property(e => e.numDoc).HasColumnName("numDoc");
            entity.Property(e => e.telefono).HasColumnName("telefono");
            entity.Property(e => e.pais).HasColumnName("pais");
            entity.Property(e => e.tipoDoc).HasColumnName("tipoDoc");
            entity.Property(e => e.codecuf).HasColumnName("codecuf");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasNoKey(); // Mark as keyless entity
            entity.Property(e => e.Idpersona).HasColumnName("IDPersona");
            entity.Property(e => e.IdpersonaN).HasColumnName("IDpersonaN");
            entity.Property(e => e.ApellidoPaterno).HasColumnName("ApellidoPaterno");
            entity.Property(e => e.ApellidoMaterno).HasColumnName("ApellidoMaterno");
            entity.Property(e => e.Nombres).HasColumnName("Nombres");
            entity.Property(e => e.FotoRuta).HasColumnName("FotoRuta");
            entity.Property(e => e.Sexo).HasColumnName("Sexo");
            entity.Property(e => e.FechaNacimiento).HasColumnName("FechaNacimiento");
            entity.Property(e => e.TipoDocumento).HasColumnName("TipoDocumento");
            entity.Property(e => e.Dni).HasColumnName("Dni");
            entity.Property(e => e.Direccion).HasColumnName("Direccion");
            entity.Property(e => e.Departamento).HasColumnName("Departamento");
            entity.Property(e => e.Provincia).HasColumnName("Provincia");
            entity.Property(e => e.Distrito).HasColumnName("Distrito");
            entity.Property(e => e.TelefonofCasa).HasColumnName("TelefonofCasa");
            entity.Property(e => e.Celular).HasColumnName("Celular");
            entity.Property(e => e.Email1).HasColumnName("Email1");
            entity.Property(e => e.Email2).HasColumnName("Email2");
            entity.Property(e => e.Email3).HasColumnName("Email3");
            entity.Property(e => e.Email4).HasColumnName("Email4");
            entity.Property(e => e.EstadoCivil).HasColumnName("EstadoCivil");
            entity.Property(e => e.Idcolegio).HasColumnName("Idcolegio");
            entity.Property(e => e.GuidContacto).HasColumnName("GuidContacto");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
