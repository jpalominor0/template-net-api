namespace FNT_Api_Banner.Endpoints
{
    public static class CuentaCorrienteBannerEndPoint
    {
        public static RouteGroupBuilder MapCuentaCorrienteBanner(this IEndpointRouteBuilder app)
        {

            var api = app.MapGroup("/v1/CuentaCorrienteBanner");
            api.MapPost("/CtaCorrienteNRC", async ([FromServices] CuentaCorrienteBannerHandler Handler, [FromBody] CuentaCorrienteNRCDTO data) => await Handler.AddCtaCorrienteNRC(data));
            api.MapPut("/CtaCorrienteNRC", async ([FromServices] CuentaCorrienteBannerHandler Handler, [FromBody] UpdateCuentaCorrienteNRCDTO data) => await Handler.UpdateCtaCorrienteNRC(data));
            api.MapGet("/get-idctacte", async ([FromServices] CuentaCorrienteBannerHandler Handler, [FromQuery] long idctacte) => await Handler.ObtenerCuentaCorrienteNRCPorIDCtaCorriente(idctacte));


            return api;
        }
    }
    [JsonSerializable(typeof(CuentaCorrienteNRCDTO))]
    [JsonSerializable(typeof(List<CuentaCorrienteNRCDTO>))]
    internal partial class CuentaCorrienteBannerSerializerContext : JsonSerializerContext
    {

    }
}
