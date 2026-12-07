
namespace StudentWeb.Data.Response
{
    using StudentWeb.Data.Enums;

    public class ServiceResponse
    {
        public ServiceResponseStatus Status { get; set; }

        public IEnumerable<string> ErrorMessages { get; set; }
            = new List<string>();

        public bool IsSuccess =>
            Status == ServiceResponseStatus.Success;
    }

    public class ServiceResponse<T> : ServiceResponse
    {
        public T? Data { get; set; }
    }
}
