using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class LibraryBookDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Author { get; set; } = string.Empty;

        public int PageCont { get; set; } = 200;

        [MaxLength(200)]
        public string? Notes { get; set; }

        public int LibrarySubjectId { get; set; }

        // שדה תצוגה: שם הנושא במקום אובייקט LibrarySubject שלם
        public string SubjectName { get; set; } = string.Empty;
    }
}
