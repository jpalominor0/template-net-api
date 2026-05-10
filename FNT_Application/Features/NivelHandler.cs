namespace FNT_Application.Features
{
    public class NivelHandler
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        
        public NivelHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;            
        }

        public async Task<IEnumerable<NivelDTO>> GetAll()
        {
            var data = _mapper.Map<List<NivelDTO>>(await _unitOfWork.Nivel.GetDetailAll());
            return data;
        }

        public async Task<NivelDTO> GetById(string id)
        {
            var data = _mapper.Map<NivelDTO>(await _unitOfWork.Nivel.GetDetailById(id));
            return data == null ? new NivelDTO() : data;
        }

        public async Task<IEnumerable<NivelDTO>> GetByDivision(string division)
        {
            return _mapper.Map<List<NivelDTO>>(await _unitOfWork.Nivel.GetDetailByDivision(division));            
        }
    }
}
