namespace FNT_Domain
{
    public class GenericRecordsPagination<T>
    {
        public int TotalRecords { get; set; }
        public List<T>? Records { get; set; }
    }
}
