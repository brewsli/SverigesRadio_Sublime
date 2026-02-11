using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SvergiesRadio_Sublime.Application.Constants;
using SvergiesRadio_Sublime.Application.Enums;
using SvergiesRadio_Sublime.Application.Interfaces;
using SvergiesRadio_Sublime.Infrastructure.Clients;
using SvergiesRadio_Sublime.Infrastructure.Config;
using SvergiesRadio_Sublime.Views.Api;
using SvergiesRadio_Sublime.Views.ViewModels;

namespace SvergiesRadio_Sublime.Application.Services
{
    public class ProgramService : IProgramService
    {
        private readonly ISverigesRadioClient _srClient;
        private readonly IMemoryCache _memoryCache;
        private readonly CacheSettings _cacheSettings;
        private readonly ILogger<ProgramService> _logger;

        public ProgramService(ISverigesRadioClient srClient, IMemoryCache memoryCache, IOptions<CacheSettings> cacheOptions, ILogger<ProgramService> logger)
        {
            _srClient = srClient;
            _memoryCache = memoryCache;
            _cacheSettings = cacheOptions.Value;
            _logger = logger;
        }

        public async Task<HumorProgramsViewModel> GetHumorProgramsViewModelAsync()
        {
            if (_memoryCache.TryGetValue(_cacheSettings.ProgramsCacheKey, out HumorProgramsViewModel cachedHumorProgramsViewModel))
            {
                return cachedHumorProgramsViewModel;
            }

            try
            {
                var programsResponse = await _srClient.GetProgramsInformation(
                    programsCategoryId: (int)ProgramCategory.Humor,
                    hasPod: true,
                    isArchived: false,
                    pagination: false);

                if (programsResponse?.Programs == null)
                {
                    return CreateErrorViewModel("Kunde inte läsa program från Sveriges Radio.");
                }

                var programViewModels = new List<ProgramViewModel>();

                foreach (var program in programsResponse.Programs)
                {
                    List<PodfileViewModel> latestPodfiles;

                    try
                    {
                        latestPodfiles = await GetLatestPodfilesForProgramAsync(program.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch podfiles for program {ProgramId}", program.Id);
                        continue;
                    }

                    if (latestPodfiles.Count == 0)
                    {
                        continue;
                    }

                    programViewModels.Add(new ProgramViewModel
                    {
                        Id = program.Id,
                        Name = program.Name,
                        Description = program.Description,
                        ImageUrl = program.Programimage,
                        Channel = GetChannelName(program.Channel),
                        LatestPodfiles = latestPodfiles
                    });
                }

                if (programViewModels.Count == 0)
                {
                    return CreateErrorViewModel("Inga program med avsnitt kunde hämtas.");
                }

                var channelViewModels = programViewModels
                    .GroupBy(p => p.Channel)
                    .OrderBy(g => g.Key == ChannelConstants.Unknown) 
                    .ThenBy(g => g.Key)
                    .Select(g => new ChannelViewModel
                    {
                        ChannelName = g.Key,
                        Programs = g.ToList()
                    })
                    .ToList();

                var humorProgramsViewModel = new HumorProgramsViewModel
                {
                    Channels = channelViewModels,
                    HasError = false
                };

                _memoryCache.Set(_cacheSettings.ProgramsCacheKey, humorProgramsViewModel, TimeSpan.FromMinutes(_cacheSettings.ProgramsMinutesToCacheExpiration));

                return humorProgramsViewModel;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching programs from SR API.");

                return CreateErrorViewModel("Kunde inte hämta program just nu. Försök igen senare.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout when calling SR API.");

                return CreateErrorViewModel("Tjänsten svarade inte i tid. Försök igen senare.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ProgramService.");

                return CreateErrorViewModel("Ett oväntat fel uppstod.");
            }
        }

        private async Task<List<PodfileViewModel>> GetLatestPodfilesForProgramAsync(int programId)
        {
            var cacheKey = $"{_cacheSettings.PodfilesCacheKey}_{programId}";

            if (_memoryCache.TryGetValue(cacheKey, out List<PodfileViewModel> cached))
            {
                return cached;
            }

            var response = await _srClient.GetPodfilesInformation(programId, pagination: false);

            var latest3Podfiles = response.Podfiles
                .OrderByDescending(p => p.Publishdateutc)
                .Take(3)
                .Select(p => new PodfileViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Url = p.Url,
                    Duration = TimeSpan.FromSeconds(p.Duration),
                    PublishDateUtc = p.Publishdateutc
                }).ToList();

            _memoryCache.Set(cacheKey, latest3Podfiles, TimeSpan.FromMinutes(_cacheSettings.PodfilesMinutesToCacheExpiration));

            return latest3Podfiles;
        }

        private static HumorProgramsViewModel CreateErrorViewModel(string message)
        {
            return new HumorProgramsViewModel
            {
                HasError = true,
                ErrorMessage = message,
                Channels = new List<ChannelViewModel>()
            };
        }

        private static string GetChannelName(Channel channel)
        {
            var name = channel?.Name;
            if (string.IsNullOrWhiteSpace(name) || name == "[No channel]")
            {
                return ChannelConstants.Unknown;
            }

            return name;
        }
    }
}
