public class ApiResponse
{
    public bool Success { get; set; }
    public required string Message { get; set; }
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
}