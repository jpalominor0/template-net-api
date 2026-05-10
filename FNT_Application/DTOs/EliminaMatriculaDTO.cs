
namespace FNT_Application.DTOs
{
    public class EliminaMatriculaDTO
    {
        [Required]
        public string term { get; set; } = null!;

        [Required]
        public string pidm { get; set; } = null!;

        [Required]
        public string crn { get; set; } = null!;
    }
}
