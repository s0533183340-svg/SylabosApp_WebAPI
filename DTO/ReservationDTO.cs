namespace DTO
{
    public class ReservationDTO
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int LibraryBookId { get; set; }
    }
}
