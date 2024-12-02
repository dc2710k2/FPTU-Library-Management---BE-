using Newtonsoft.Json;

namespace CRUD.Models
{
    public class OcrApiResponse
    {
        [JsonProperty("ParsedResults")]
        public ParsedResult[] ParsedResults { get; set; }
    }

    public class ParsedResult
    {
        [JsonProperty("ParsedText")]
        public string ParsedText { get; set; }
    }
    public class OcrSettings
    {
        public string OcrSpaceApiKey { get; set; }
    }

}
