namespace Snack_NNem_BE.DTOs.UploadService
{
    public class UploadServiceResponse<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public T? Data { get; set; }
    }

    public class UploadSingleResponseDTO
    {
        [Newtonsoft.Json.JsonProperty("imageUrl")]
        public string? ImageUrl { get; set; }

        [Newtonsoft.Json.JsonProperty("webpUrl")]
        public string? WebpUrl { get; set; }

        [Newtonsoft.Json.JsonProperty("success")]
        public bool Success { get; set; }

        [Newtonsoft.Json.JsonProperty("message")]
        public string? Message { get; set; }
    }

    public class UploadMultipleResponseDTO
    {
        [Newtonsoft.Json.JsonProperty("success")]
        public bool Success { get; set; }

        [Newtonsoft.Json.JsonProperty("message")]
        public string? Message { get; set; }

        [Newtonsoft.Json.JsonProperty("items")]
        public List<UploadSingleResponseDTO> Items { get; set; } = new();
    }
}
