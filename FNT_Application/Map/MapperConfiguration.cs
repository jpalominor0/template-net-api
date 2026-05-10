
namespace FNT_Application.Map
{
    public static class MapperConfiguration
    {
        public static void Configure()
        {
            TypeAdapterConfig<Stvlevl, NivelDTO>.NewConfig()
                .Map(dest => dest.Codigo, src => src.StvlevlCode)
                .Map(dest => dest.Descripcion, src => src.StvlevlDesc)
                .Map(dest => dest.UsuarioModificacion, src => src.StvlevlUserId)
                .Map(dest => dest.FechaModificacion, src => src.StvlevlActivityDate);

            TypeAdapterConfig<Gtvdicd, SedeDTO>.NewConfig()
                .Map(dest => dest.Codigo, src => src.GtvdicdCode)
                .Map(dest => dest.Descripcion, src => src.GtvdicdDesc)
                .Map(dest => dest.UsuarioModificacion, src => src.GtvdicdUserId)
                .Map(dest => dest.FechaModificacion, src => src.GtvdicdActivityDate);

            TypeAdapterConfig<Stvcoll, FacultadDTO>.NewConfig()
                .Map(dest => dest.Codigo, src => src.StvcollCode)
                .Map(dest => dest.Descripcion, src => src.StvcollDesc)
                .Map(dest => dest.UsuarioModificacion, src => src.StvcollUserId)
                .Map(dest => dest.FechaModificacion, src => src.StvcollActivityDate);

            TypeAdapterConfig<Stvdept, DepartamentoDTO>.NewConfig()
                .Map(dest => dest.Codigo, src => src.StvdeptCode)
                .Map(dest => dest.Descripcion, src => src.StvdeptDesc)
                .Map(dest => dest.UsuarioModificacion, src => src.StvdeptUserId)
                .Map(dest => dest.FechaModificacion, src => src.StvdeptActivityDate);

            TypeAdapterConfig<TblLdepartamento, UbigeoDepartmentoDTO>.NewConfig();
            TypeAdapterConfig<TblLpai, UbigeoPaisDTO>.NewConfig();
            TypeAdapterConfig<TblLdistrito, UbigeoDistritoDTO>.NewConfig();
            TypeAdapterConfig<TblLprovincium, UbigeoProvinciaDTO>.NewConfig();
            TypeAdapterConfig<Persona, PersonaDTO>.NewConfig();
            TypeAdapterConfig<Alumno, AlumnoDTO>.NewConfig();
            TypeAdapterConfig<EstadoAlumno, EstadoAlumnoDTO>.NewConfig();
            TypeAdapterConfig<Programa, ProgramaDTO>.NewConfig();
            TypeAdapterConfig<TipoDocumentos, TipoDocumentoDTO>.NewConfig();
            TypeAdapterConfig.GlobalSettings.ForType(typeof(GenericRecordsPagination<>), typeof(GenericRecordsPaginationDTO<>)).Map("value", "Value");
        }
    }
}
