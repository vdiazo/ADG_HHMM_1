namespace APP.AppDomain.Utils
{

    public class ApiResponse<T>
    {
        public string status { get; set; }
        public T data { get; set; }
        public string message { get; set; }
    }

}
