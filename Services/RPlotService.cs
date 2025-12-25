using System.Diagnostics;

namespace RPlotViewerWeb.Services
{
    public class RPlotService
    {
        private readonly string _rScriptPath;
        private readonly string _createPlotsScriptPath;
        private readonly string _outputDirectory;
        private readonly IWebHostEnvironment _environment;

        public RPlotService(IWebHostEnvironment environment)
        {
            _environment = environment;

            // Use web root for R resources
            var resourcesPath = Path.Combine(_environment.ContentRootPath, "Resources");
            _rScriptPath = Path.Combine(resourcesPath, "R-Portable", "bin", "Rscript.exe");
            _createPlotsScriptPath = Path.Combine(resourcesPath, "create_plots.R");

            // Store plots in wwwroot/plots so they're web-accessible
            _outputDirectory = Path.Combine(_environment.WebRootPath, "plots");
            Directory.CreateDirectory(_outputDirectory);

            ValidatePaths();
        }

        private void ValidatePaths()
        {
            if (!File.Exists(_rScriptPath))
                throw new FileNotFoundException($"Rscript.exe not found at: {_rScriptPath}");

            if (!File.Exists(_createPlotsScriptPath))
                throw new FileNotFoundException($"R script not found at: {_createPlotsScriptPath}");
        }

        public async Task<string> GeneratePlotAsync(string plotType, Action<string>? logCallback = null)
        {
            var outputFileName = $"plot_{plotType}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var outputFilePath = Path.Combine(_outputDirectory, outputFileName);

            logCallback?.Invoke($"Generating {plotType} plot...");

            var processInfo = new ProcessStartInfo
            {
                FileName = _rScriptPath,
                Arguments = $"\"{_createPlotsScriptPath}\" \"{plotType}\" \"{outputFilePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Path.GetDirectoryName(_createPlotsScriptPath)
            };

            using var process = Process.Start(processInfo);
            if (process == null)
                throw new Exception("Failed to start R process");

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            if (!string.IsNullOrEmpty(output))
                logCallback?.Invoke($"[R OUTPUT] {output}");

            if (!string.IsNullOrEmpty(error))
                logCallback?.Invoke($"[R INFO] {error}");

            if (process.ExitCode != 0)
                throw new Exception($"R script failed with exit code {process.ExitCode}.\n\nDetails:\n{error}");

            if (!File.Exists(outputFilePath))
                throw new FileNotFoundException($"Plot file was not created: {outputFilePath}");

            // Return relative web path
            return $"/plots/{outputFileName}";
        }

        public void CleanupOldPlots(int hoursOld = 1)
        {
            try
            {
                if (Directory.Exists(_outputDirectory))
                {
                    var files = Directory.GetFiles(_outputDirectory, "plot_*.png");
                    var cutoffTime = DateTime.Now.AddHours(-hoursOld);

                    foreach (var file in files)
                    {
                        var fileInfo = new FileInfo(file);
                        if (fileInfo.CreationTime < cutoffTime)
                            File.Delete(file);
                    }
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}
