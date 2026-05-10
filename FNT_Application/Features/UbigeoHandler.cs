
namespace FNT_Application.Features
{
    public class UbigeoHandler
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWorkUcci _unitOfWork;
        
        public UbigeoHandler(IMapper mapper, IUnitOfWorkUcci unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;            
        }

        public async Task<IEnumerable<UbigeoPaisDTO>> GetAllCountries()
        {
            return _mapper.Map<List<UbigeoPaisDTO>>(await _unitOfWork.Ubigeo.GetAllCountries());
        }
        public async Task<IEnumerable<UbigeoDepartmentoDTO>> GetAllDepartments()
        {
            return _mapper.Map<List<UbigeoDepartmentoDTO>>(await _unitOfWork.Ubigeo.GetAllDepartments());
        }
        public async Task<IEnumerable<UbigeoProvinciaDTO>> GetAllProvincesByDepartment(string department)
        {
            return _mapper.Map<List<UbigeoProvinciaDTO>>(await _unitOfWork.Ubigeo.GetAllProvincesByDepartment(department));
        }
        public async Task<IEnumerable<UbigeoDistritoDTO>> GetAllDistrictsByProvince(string province)
        {
            return _mapper.Map<List<UbigeoDistritoDTO>>(await _unitOfWork.Ubigeo.GetAllDistrictsByProvince(province));
        }
    }
}
