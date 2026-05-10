namespace FNT_Api_Banner.Endpoints
{
    public static class UbigeoEndPoint
    {
        public static RouteGroupBuilder MapUbigeo(this IEndpointRouteBuilder app)
        {

            var api = app.MapGroup("/v1/ubigeos");
            api.MapGet("/provinces-department", async ([FromServices] UbigeoHandler Handler, [FromQuery] string department) => await Handler.GetAllProvincesByDepartment(department));
            api.MapGet("/countries", async ([FromServices] UbigeoHandler Handler) => await Handler.GetAllCountries());
            api.MapGet("/departments", async ([FromServices] UbigeoHandler Handler) => await Handler.GetAllDepartments());
            api.MapGet("/districts-province", async ([FromServices] UbigeoHandler Handler, [FromQuery] string province) => await Handler.GetAllDistrictsByProvince(province));


            return api;
        }
    }
    [JsonSerializable(typeof(UbigeoPaisDTO))]
    [JsonSerializable(typeof(List<UbigeoPaisDTO>))]
    internal partial class UbigeoSerializerContext : JsonSerializerContext
    {

    }
}
