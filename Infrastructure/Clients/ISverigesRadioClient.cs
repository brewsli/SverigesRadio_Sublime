using SvergiesRadio_Sublime.Views.Api;

namespace SvergiesRadio_Sublime.Infrastructure.Clients
{
    public interface ISverigesRadioClient
	{
        public Task<SverigesRadioProgramsResponseDto> GetProgramsInformation(int programsCategoryId, bool hasPod, bool isArchived, bool pagination, string format = "json");
        public Task<SverigesRadioPodfilesResponseDto> GetPodfilesInformation(int programId, bool pagination, string format = "json");
    }
}
