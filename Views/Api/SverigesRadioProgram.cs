using Newtonsoft.Json;

namespace SvergiesRadio_Sublime.Views.Api
{
    public class SverigesRadioProgram
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("programimage")]
        public string Programimage { get; set; }

        [JsonProperty("channel")]
        public Channel Channel { get; set; }

        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class Channel
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
