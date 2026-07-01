namespace Snack_NNem_BE.Repositories
{
    public class BaseDTO
    {
    }

    public class RequestFilterBase
    {
        public string? keyword { get; set; }
        public int? index { get; set; } = 1;
        public int? size { get; set; } = 10;
    }

    public class ResponseFilterBase
    {
        public string? message { get; set; }
        public string? statusCode { get; set; }
        public int? totalRecords { get; set; }
    }
}
