namespace Pet_Shopping_App.Core.AppModel
{
    public class GenericResponse<T>
    {
        public GenericResponse() { }



        public GenericResponse(T response, string message = "Success")
        {
            Data = response;
            IsSucceeded = true;
            Message = message;
            StatusCode = 200;
        }



        public GenericResponse(T response, bool isSucceeded, string message, int statusCode)
        {
            Data = response;
            IsSucceeded = isSucceeded;
            Message = message;
            StatusCode = statusCode;
        }


        public GenericResponse(T response, bool isSucceeded, string message, int statusCode, List<ErrorModel> errors)
        {
            Data = response;
            IsSucceeded = isSucceeded;
            Message = message;
            StatusCode = statusCode;
            Errors = new List<ErrorModel>();
            Errors.AddRange(errors);
        }

        public T Data { get; set; }
        public bool IsSucceeded { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<ErrorModel> Errors { get; set; }
    }

    public class ErrorModel
    {
        public string PropertyName { get; set; }
        public string ErrorMessage { get; set; }
    }
}
