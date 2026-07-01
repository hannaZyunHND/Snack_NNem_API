namespace Snack_NNem_BE.DTOs.WEB
{
    public class BaseRequestResponseDTO
    {
    }

    public class RequestBaseDTO
    {
        public string? languagePrefix { get; set; } = "fr";
        public int? pageIndex { get; set; } = 1;
        public int? pageSize { get; set;} = 30;
    }

    public class ResponseBaseDTO
    {
        public int? totalRecords { get; set; } = 0;
    }
}
