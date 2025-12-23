namespace Pet_Shopping_App.Core.AppModel
{
    public class ErrorResponse
    {
        public string? Data { get; set; }
        public string Message { get; set; }
        public bool IsSucceeded { get; set; }
        public int StatusCode { get; set; }
        public string? ErrorDetails { get; set; } 

        public ErrorResponse(string message, int statusCode)
        {
            Data = null;
            IsSucceeded = false;
            Message = message;
            StatusCode = statusCode;

        }
    }
}
