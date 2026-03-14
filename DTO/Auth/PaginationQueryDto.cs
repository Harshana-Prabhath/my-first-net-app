namespace my_first_app.DTO
{
    public class PaginationQueryDto
    {
        public int PageNumber {get; set;} = 1;
        private int _pageSize = 10;

        private int MaxPageSize = 50;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value >MaxPageSize )? MaxPageSize: value;
        }

    }
}