using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class LibrarySubjectDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string SubjectName { get; set; } = string.Empty;
    }
}
