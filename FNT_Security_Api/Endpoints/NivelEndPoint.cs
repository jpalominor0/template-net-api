namespace FNT_Api_Banner.Endpoints
{
    public static class NivelEndPoint
    {
        public static RouteGroupBuilder MapNivel(this IEndpointRouteBuilder app)
        {

            var api = app.MapGroup("/v1/niveles");
            api.MapGet("/id", async ([FromServices] NivelHandler Handler, [FromQuery] string id) => await Handler.GetById(id));
            api.MapGet("/division", async ([FromServices] NivelHandler Handler, [FromQuery] string division) => await Handler.GetByDivision(division));
            api.MapGet("/all", async ([FromServices] NivelHandler Handler) => await Handler.GetAll());            

            return api;
        }
    }
    [JsonSerializable(typeof(NivelDTO))]
    [JsonSerializable(typeof(List<NivelDTO>))]
    internal partial class NivelSerializerContext : JsonSerializerContext
    {

    }
}
