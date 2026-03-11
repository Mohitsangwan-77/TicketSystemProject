namespace TicketSystem.Helpers
{
    public class ApiResponse
    { 
        public bool IsSuccess { get; set; }
        public string? StatusCode { get; set; }
        public string? Message {  get; set; }
        public object Data { get; set; }
        public List<string> Errors { get; set; }   

    }
}
