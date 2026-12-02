namespace StudentWeb.Data.Response
{
    using StudentWeb.Data.Enums;
    public class EventServiceStatusResponseModel
    {
        public EventServiceResponseStatus Status { get; set; }
        public IEnumerable<string?> ErrorMessages { get; set; } = new List<string>();
    }
}
