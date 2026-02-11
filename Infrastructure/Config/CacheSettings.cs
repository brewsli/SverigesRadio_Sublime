namespace SvergiesRadio_Sublime.Infrastructure.Config
{
    public class CacheSettings
	{
		public string ProgramsCacheKey { get; set; }
		public int ProgramsMinutesToCacheExpiration { get; set; }
		public string PodfilesCacheKey { get; set; }
		public int PodfilesMinutesToCacheExpiration { get; set; }
	}
}
