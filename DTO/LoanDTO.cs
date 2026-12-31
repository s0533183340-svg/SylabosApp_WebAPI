namespace DTO
{
    public class LoanDTO
    {
        public int Id { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
        public int UserId { get; set; }
        public int LibraryBookId { get; set; }
    }
}
