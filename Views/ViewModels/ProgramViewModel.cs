namespace SvergiesRadio_Sublime.Views.ViewModels
{
    public class ProgramViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Channel { get; set; } = string.Empty;
        public List<PodfileViewModel> LatestPodfiles { get; set; } = new();
    }
}
