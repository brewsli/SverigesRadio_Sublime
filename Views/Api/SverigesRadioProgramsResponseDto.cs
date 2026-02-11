using Newtonsoft.Json;

namespace SvergiesRadio_Sublime.Views.Api
{
    public class SverigesRadioProgramsResponseDto
    {
        [JsonProperty("programs")]
        public List<SverigesRadioProgram> Programs { get; set; }
    }
}
