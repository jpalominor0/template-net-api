
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FNT_Application.Features
{
    public class ComprobantesApecHandler
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWorkUcci _unitOfWork;

        public ComprobantesApecHandler(IMapper mapper, IUnitOfWorkUcci unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<ComprobanteDTO> GetComprobanteApec(string c_IDDependencia, int n_Tipo, int n_IDSerie, int n_IDDocuVenta)
        {
            var jsonString = await _unitOfWork.ComprobantesApec.GetComprobanteJsonAsync(c_IDDependencia, n_Tipo, n_IDSerie, n_IDDocuVenta);

            if (string.IsNullOrEmpty(jsonString))
                return null;

            using JsonDocument doc = JsonDocument.Parse(jsonString);

            // If it has a property called 'json_result' that contains the actual JSON
            if (doc.RootElement.TryGetProperty("json_result", out JsonElement innerJson))
            {
                var actualJson = innerJson.GetString();
                return JsonSerializer.Deserialize<ComprobanteDTO>(actualJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                });
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
            };

            // Otherwise deserialize directly
            return JsonSerializer.Deserialize<ComprobanteDTO>(jsonString, options);
        }

        
    }
}
