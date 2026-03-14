namespace my_first_app.DTO
{
    public class UserItemsResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ItemDto> Items { get; set; } = new List<ItemDto>();
    }
}