using Newtonsoft.Json;

namespace SvergiesRadio_Sublime.Views.Api
{
    public class SverigesRadioPodfilesResponseDto
    {
        [JsonProperty("podfiles")]
        public List<Podfile> Podfiles { get; set; }
    }

    public class Podfile
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("duration")]
        public int Duration { get; set; }

        [JsonProperty("publishdateutc")]
        public DateTime Publishdateutc { get; set; }

        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }
    }
}
