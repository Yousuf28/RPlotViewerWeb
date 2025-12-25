using Microsoft.AspNetCore.Mvc;
using RPlotViewerWeb.Services;
using System.Text;

namespace RPlotViewerWeb.Controllers
{
    public class PlotController : Controller
    {
        private readonly RPlotService _plotService;
        private readonly ILogger<PlotController> _logger;

        public PlotController(RPlotService plotService, ILogger<PlotController> logger)
        {
            _plotService = plotService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generate(string plotType)
        {
            try
            {
                var logs = new StringBuilder();

                var plotUrl = await _plotService.GeneratePlotAsync(
                    plotType,
                    msg => logs.AppendLine(msg)
                );

                return Json(new
                {
                    success = true,
                    plotUrl = plotUrl,
                    logs = logs.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating plot");
                return Json(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        public IActionResult Cleanup()
        {
            try
            {
                _plotService.CleanupOldPlots();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
