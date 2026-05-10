
namespace FNT_Application.DTOs
{
    public class GenericRecordsPaginationDTO<T>
    {
        public int TotalRecords { get; set; }
        public List<T>? Records { get; set; }
    }

    public class SearchWithPaginationDTO
    {
        public string? SearchText { get; set; }
        public int Start { get; set; }
        public int PageLength { get; set; }
        public string? Nombre { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }        
    }
}
