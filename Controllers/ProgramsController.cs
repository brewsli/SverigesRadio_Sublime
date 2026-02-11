using Microsoft.AspNetCore.Mvc;
using SvergiesRadio_Sublime.Application.Interfaces;
using SvergiesRadio_Sublime.Models;
using SvergiesRadio_Sublime.Views.ViewModels;
using System.Diagnostics;

namespace SvergiesRadio_Sublime.Controllers
{
    public class ProgramsController : Controller
	{
		private readonly ILogger<ProgramsController> _logger;
		private readonly IProgramService _programService;

		public ProgramsController(ILogger<ProgramsController> logger, IProgramService programService)
		{
			_logger = logger;
			_programService = programService;
        }

		public async Task<IActionResult> Index()
		{
			HumorProgramsViewModel humorProgramsViewModel= await _programService.GetHumorProgramsViewModelAsync();

            return View(humorProgramsViewModel);
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
