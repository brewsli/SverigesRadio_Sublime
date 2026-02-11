namespace SvergiesRadio_Sublime.Views.ViewModels
{
    public class PodfileViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishDateUtc { get; set; }
        public TimeSpan Duration { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
