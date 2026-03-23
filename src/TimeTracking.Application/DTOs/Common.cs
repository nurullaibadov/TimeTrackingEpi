namespace TimeTracking.Application.DTOs;

public class PaginationDto
{
    private int _pageSize = 10;
    public int Page { get; set; } = 1;
    public int PageSize { get => _pageSize; set => _pageSize = value > 100 ? 100 : value; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; } = false;
}

public class PagedResultDto<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public static ApiResponse<T> Ok(T data, string? msg = null) => new() { Success = true, Data = data, Message = msg };
    public static ApiResponse<T> Fail(string msg, IEnumerable<string>? errors = null) => new() { Success = false, Message = msg, Errors = errors };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public static ApiResponse Ok(string? msg = null) => new() { Success = true, Message = msg };
    public static ApiResponse Fail(string msg, IEnumerable<string>? errors = null) => new() { Success = false, Message = msg, Errors = errors };
}
