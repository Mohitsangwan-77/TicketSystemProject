namespace TicketSystem.DTOs
{
    public class TicketFilterDto
    {
        public string Status { get; set; }

        public string Priority { get; set; }

        public int? CategoryId { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
