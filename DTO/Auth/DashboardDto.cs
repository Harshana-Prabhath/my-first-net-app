namespace my_first_app.DTO
{
    public class DashboardDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        
        // --- New Dashboard Metrics ---
        public int TotalItems { get; set; }
        public decimal TotalValue { get; set; }
        public List<ItemDto> RecentItems { get; set; } = new List<ItemDto>();
    }

    // A lightweight version of your Item model just for the API response
    public class ItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}