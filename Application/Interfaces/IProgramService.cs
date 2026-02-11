using SvergiesRadio_Sublime.Views.ViewModels;

namespace SvergiesRadio_Sublime.Application.Interfaces
{
    public interface IProgramService
    {
        public Task<HumorProgramsViewModel> GetHumorProgramsViewModelAsync();
    }
}
