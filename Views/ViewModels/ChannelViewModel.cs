namespace SvergiesRadio_Sublime.Views.ViewModels
{
    public class ChannelViewModel
    {
        public string ChannelName { get; set; } = string.Empty;  
        public List<ProgramViewModel> Programs { get; set; } = new();
    }
}
