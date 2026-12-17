using Newtonsoft.Json;

// raiden
namespace MIS.Model
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    internal class modelOCR : modelBase
    {
        [JsonIgnore]
        public decimal? Amount { get; set; }

        [JsonIgnore]
        public string ReceiptDate { get; set; }

        public bool isSuccess { get; set; }
        public string Error { get; set; }
        public string File { get; set; }
        public string Text { get; set; }
        public modelOCRImage Image { get; set; } = new modelOCRImage();
    }

    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    internal class modelOCRImage : modelBase
    {
        public string FileName { get; set; }
        public string Extension { get; set; }
        public long FileSize { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
    }
}