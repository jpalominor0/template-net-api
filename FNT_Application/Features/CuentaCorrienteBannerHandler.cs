using FNT_Domain.CuentaCorrienteAggregates;
using System.Collections.Generic;

namespace FNT_Application.Features
{
    public class CuentaCorrienteBannerHandler
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        
        public CuentaCorrienteBannerHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;            
        }

        public async Task<Response<long>> AddCtaCorrienteNRC(CuentaCorrienteNRCDTO data)
        {
            var result = await _unitOfWork.CuentaCorrienteBanner.AddCtaCorrienteNRC(data.PERIODO, data.BLOQUE,data.BLOQUE_ORIGEN,data.NRC,data.NRC_ORIGEN,data.PIDM,data.ID_CTACORRIENTE,data.USUARIO_CREACION,data.MOTIVO,data.ACTIVO);
            return result;
        }

        public async Task<Response<bool>> UpdateCtaCorrienteNRC(UpdateCuentaCorrienteNRCDTO data)
        {
            var result = await _unitOfWork.CuentaCorrienteBanner.UpdateCtaCorrienteNRC(data.IDMATRICULA,data.PERIODO, data.BLOQUE, data.BLOQUE_ORIGEN, data.NRC, data.NRC_ORIGEN, data.PIDM, data.ID_CTACORRIENTE, data.USUARIO_MODIFICACION, data.MOTIVO, data.ACTIVO);
            return result;
        }

        public async Task<Response<IEnumerable<CuentaCorrienteNRCDTO>>> ObtenerCuentaCorrienteNRCPorIDCtaCorriente(long idctacte)
        {
            var result = new Response<IEnumerable<CuentaCorrienteNRCDTO>>();
            var data = await _unitOfWork.CuentaCorrienteBanner.ObtenerCuentaCorrienteNRCPorIDCtaCorriente(idctacte);

            if (data.Data.Any())
            {
                var list = _mapper.Map<List<CuentaCorrienteNRCDTO>>(data.Data);
                result.IsSuccess = data.IsSuccess;
                result.Message = data.Message;
                result.Data = list;
            }
            else
            {
                result.IsSuccess = data.IsSuccess;
                result.Message = data.Message;
                result.Data = null;
            }

            return result;
        }
    }
}
