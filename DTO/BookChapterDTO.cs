namespace DTO
{
    public class BookChapterDTO
    {
        public int Id { get; set; }
        public int LibraryBookId { get; set; }
        public string ChapterTitle { get; set; } = string.Empty;
    }
}
