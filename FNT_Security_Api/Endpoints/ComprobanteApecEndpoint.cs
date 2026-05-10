namespace FNT_Api_Banner.Endpoints
{
    public static class ComprobanteApecEndPoint
    {
        public static RouteGroupBuilder MapComprobanteApec(this IEndpointRouteBuilder app)
        {

            var api = app.MapGroup("/v1/ComprobantesApec");
            api.MapGet("/dependencia-tipo-serie-docventa", async ([FromServices] ComprobantesApecHandler Handler, [FromQuery] string Dependencia, int Tipo, int Serie, int DocuVenta) => await Handler.GetComprobanteApec(Dependencia, Tipo, Serie, DocuVenta));
                      

            return api;
        }
    }
    [JsonSerializable(typeof(ComprobanteDTO))]
    [JsonSerializable(typeof(List<ComprobanteDTO>))]
    internal partial class ComprobanteApecSerializerContext : JsonSerializerContext
    {

    }
}
