namespace SvergiesRadio_Sublime.Views.ViewModels
{
    public class HumorProgramsViewModel
    {
        public List<ChannelViewModel> Channels { get; set; }
        public bool HasError { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
