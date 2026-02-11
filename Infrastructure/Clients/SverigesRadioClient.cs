using Newtonsoft.Json;
using SvergiesRadio_Sublime.Views.Api;

namespace SvergiesRadio_Sublime.Infrastructure.Clients
{
    public class SverigesRadioClient : ISverigesRadioClient
    {
        private readonly HttpClient _httpClient;

        public SverigesRadioClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SverigesRadioProgramsResponseDto> GetProgramsInformation(int programsCategoryId, bool hasPod, bool isArchived, bool pagination, string format = "json")
        {            
            var response = await _httpClient.GetAsync($"programs?programcategoryid={programsCategoryId}&haspod={hasPod}&isarchived={isArchived}&pagination={pagination}&format={format}");
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"SR API returned {(int)response.StatusCode}: {content}");
            }

            var result = JsonConvert.DeserializeObject<SverigesRadioProgramsResponseDto>(content);
            if (result == null)
            {
                throw new InvalidOperationException("Invalid response from SR API.");
            }
            return result;
        }

        public async Task<SverigesRadioPodfilesResponseDto> GetPodfilesInformation(int programId, bool pagination, string format = "json")
        {           
            var response = await _httpClient.GetAsync($"podfiles?programid={programId}&pagination={pagination}&format={format}");
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"SR API returned {(int)response.StatusCode}: {content}");
            }

            var result = JsonConvert.DeserializeObject<SverigesRadioPodfilesResponseDto>(content);
            if (result == null) 
            {
                throw new InvalidOperationException("Invalid response from SR API.");
            }
            return result;            
        }
    }
}
