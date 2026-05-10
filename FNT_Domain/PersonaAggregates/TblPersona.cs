using System;
using System.Collections.Generic;

namespace FNT_Persistence.Context;

public partial class TblPersona
{
    public string Idpersona { get; set; } = null!;

    public string Appat { get; set; } = null!;

    public string ApMat { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string? FotoRuta { get; set; }

    public string? Sexo { get; set; }

    public DateTime? FecNac { get; set; }

    public string IddepartamentoNac { get; set; } = null!;

    public string IdprovinciaNac { get; set; } = null!;

    public string IddistritoNac { get; set; } = null!;

    public string IddepartamentoProc { get; set; } = null!;

    public string IdprovinciaProc { get; set; } = null!;

    public string IddistritoProc { get; set; } = null!;

    public string? Boleta { get; set; }

    public string? Lmilitar { get; set; }

    public string? Dni { get; set; }

    public string? Partida { get; set; }

    public string? Direccion { get; set; }

    public string Iddepartamento { get; set; } = null!;

    public string Idprovincia { get; set; } = null!;

    public string Iddistrito { get; set; } = null!;

    public string? TelfCasa { get; set; }

    public string? TeflOficina { get; set; }

    public string? Celular { get; set; }

    public string? Rpm { get; set; }

    public string? TelfReferencia { get; set; }

    /// <summary>
    /// Quien es la referencia del telefono
    /// </summary>
    public string? Qreferencia { get; set; }

    public string? Email1 { get; set; }

    public string? Email2 { get; set; }

    public string? Email3 { get; set; }

    public string? Email4 { get; set; }

    public string? EstCivil { get; set; }

    public string? Conyuge { get; set; }

    public string? Codseguro { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public string? IdpersonaContacto { get; set; }

    /// <summary>
    /// sede en la que fue creado el contacto
    /// </summary>
    public string? Idsede { get; set; }

    public string? CentroTrabajo { get; set; }

    public string? CentroEstudio { get; set; }

    public string? Ocupacion { get; set; }

    public string? Cargo { get; set; }

    public string? DireccionEstudio { get; set; }

    public string? DireccionTrabajo { get; set; }

    public string IddistritoEstudio { get; set; } = null!;

    public string IddistritoTrabajo { get; set; } = null!;

    public string IdprovinciaEstudio { get; set; } = null!;

    public string IdprovinciaTrabajo { get; set; } = null!;

    public DateTime FechaActDato { get; set; }

    public decimal IdonpAfp { get; set; }

    public string? NroAfponp { get; set; }

    /// <summary>
    /// Año de egreso de secundaria
    /// </summary>
    public int AnoEgresoSec { get; set; }

    public string? Observaciones { get; set; }

    public decimal Idcolegio { get; set; }

    public string? Idusuariont { get; set; }

    public string? CuentaBancaria { get; set; }

    public string? CuentaBancariaCts { get; set; }

    public string? TituloGrado { get; set; }

    public string? Especializacion { get; set; }

    public string? Idusuario { get; set; }

    public string? Egcl { get; set; }

    public string? Entidad { get; set; }

    public string TipoEntidad { get; set; } = null!;

    public string? AreaTrabajo { get; set; }

    public string? TipoSanguineo { get; set; }

    public string? Secundaria { get; set; }

    public string? Tecnica { get; set; }

    public string? Universitaria { get; set; }

    public string? SuperiorNu { get; set; }

    public DateTime? Fnconyugue { get; set; }

    public string? OcConyugue { get; set; }

    public string? Eliminado { get; set; }

    public string? IddepartamentoTrabajo { get; set; }

    public string? LugarNacimiento { get; set; }

    public string? NivelEducacion { get; set; }

    public string? ProfesionOcupacion { get; set; }

    public double? UltimaPension { get; set; }

    public string? DepEvenInde { get; set; }

    public string? EstableContratado { get; set; }

    public string? Especialidad { get; set; }

    public string? AnnoCiclo { get; set; }

    public double? CostoPension { get; set; }

    public double? AporteEconomico { get; set; }

    public string? DepIndepen { get; set; }

    public double? AportePresuFami { get; set; }

    public string? LugarResidencia { get; set; }

    public string? Vivo { get; set; }

    public string? Ruc { get; set; }

    public byte[]? Foto { get; set; }

    public short? ColegioAnoEgresado { get; set; }

    public string? Actividad { get; set; }

    public string? ColegioBeca { get; set; }

    public string? DireccionReferencia { get; set; }

    public decimal? IdcolegioAnt { get; set; }

    public string? Rpc { get; set; }

    public string? Ce { get; set; }

    public string? TipoPrepCasa { get; set; }

    public string? Inactivo { get; set; }

    public string? Pea { get; set; }

    public string? RamaActidad { get; set; }

    public string? EstructuraMercado { get; set; }

    public string? Trabaja { get; set; }

    public string? Discapacidad { get; set; }

    public string? Bachiller { get; set; }

    public string? Titulado { get; set; }

    public string? Especializacion2 { get; set; }

    public string? Maestria { get; set; }

    public string? MedioPublicidad { get; set; }

    public string? Doctorado { get; set; }

    public string? MedioTv { get; set; }

    public string? MedioDiario { get; set; }

    public string? MedioRadio { get; set; }

    public string? MedioBanner { get; set; }

    public string? MedioAfiches { get; set; }

    public string? MedioVallas { get; set; }

    public string? MedioVisitaEpg { get; set; }

    public string? MedioCarte { get; set; }

    public string? MedioVisitaOf { get; set; }

    public string? MedioEmail { get; set; }

    public string? MedioAmigos { get; set; }

    public string? MedioRevista { get; set; }

    public string? MedioPanel { get; set; }

    public string? ProgramaInteres { get; set; }

    public string? IdprovinciaAntes { get; set; }

    public string? IddistritoAntes { get; set; }

    public string? IddepartamentoAntes { get; set; }

    public string? Ubigeo { get; set; }

    public string? IddepartamentoEstudio { get; set; }

    public string? IdprovinciaNacAntes { get; set; }

    public string? IddistritoNacAntes { get; set; }

    public string? IddepartamentoNacAntes { get; set; }

    public string? UbigeoNac { get; set; }

    public string? IdprovinciaProcAntes { get; set; }

    public string? IddistritoProcAntes { get; set; }

    public string? IddepartamentoProcAntes { get; set; }

    public string? UbigeoProc { get; set; }

    public string? IdprovinciaTrabajoAntes { get; set; }

    public string? IddistritoTrabajoAntes { get; set; }

    public string? IddepartamentoTrabajoAntes { get; set; }

    public string? UbigeoTrabajo { get; set; }

    public string? IdprovinciaEstudioAntes { get; set; }

    public string? IddistritoEstudioAntes { get; set; }

    public string? IddepartamentoEstudioAntes { get; set; }

    public string? UbigeoEstudio { get; set; }

    public string? Nanexo { get; set; }

    public string? ImpedidoAdm { get; set; }

    public string? Transfusiones { get; set; }

    public string? GrupoSanguineo { get; set; }

    public string? Rh { get; set; }

    public string? MedicacionHabitual { get; set; }

    public string? Celularnextel { get; set; }

    public string? Enfermedad { get; set; }

    public string? TelfTutor { get; set; }

    public int IdpersonaN { get; set; }

    public string? Seguro { get; set; }

    public DateOnly? SeguroFi { get; set; }

    public DateOnly? SeguroFf { get; set; }

    public string? CheckTelfCasa { get; set; }

    public string? CheckTelfOficina { get; set; }

    public string? CheckCelular { get; set; }

    public string? CheckRpm { get; set; }

    public string? CheckRpc { get; set; }

    public string? CheckTelfReferencia { get; set; }

    public string? CheckEmail1 { get; set; }

    public string? CheckIddepartamentoProc { get; set; }

    public string? CheckIdprovinciaProc { get; set; }

    public string? CheckIddistritoProc { get; set; }

    public string? CheckIddepartamento { get; set; }

    public string? CheckIdprovincia { get; set; }

    public string? CheckIddistrito { get; set; }

    public string? CheckDireccion { get; set; }

    public string? CheckQreferencia { get; set; }

    public string? VtigerPersona { get; set; }

    public string Nacionalidad { get; set; } = null!;

    public string? PaisTrabaja { get; set; }

    public string? DireccionProc { get; set; }

    public string? ActDni { get; set; }

    public DateTime? FechaActDni { get; set; }

    public string? ActNombres { get; set; }

    public DateTime? FechaActNombres { get; set; }

    public DateTime? FechaActFoto { get; set; }

    public int? IdinstitucionN { get; set; }

    public string? Facebook { get; set; }

    public string? ValidaDatos { get; set; }

    public string? Idpais { get; set; }

    public string? Cepass { get; set; }

    public string? AppatAnt { get; set; }

    public string? ApMatAnt { get; set; }

    public string? NombresAnt { get; set; }

    public string? GuidPersonaRecruiter { get; set; }

    public string? TipoDocumento { get; set; }

    public string? CodigoUbigeo { get; set; }

    public string? GuidContacto { get; set; }

    public bool? HabeasData { get; set; }

    public DateTime? FechaAceptaHabeasData { get; set; }

    public DateTime? RegistroHabeasData { get; set; }

    public string? ValidadorDni { get; set; }

    public string? RemuneMensu { get; set; }
}
