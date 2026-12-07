using System.Diagnostics;

namespace OpenAIRealtimeAgents.API.Services;

public class FrontendService : IHostedService
{
    private readonly ILogger<FrontendService> _logger;
    private Process? _frontendProcess;

    public FrontendService(ILogger<FrontendService> logger)
    {
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting Next.js frontend...");

        var nodePath = Environment.OSVersion.Platform == PlatformID.Win32NT ? "node.exe" : "node";
        
        _frontendProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = nodePath,
                Arguments = "run-frontend.js",
                WorkingDirectory = AppContext.BaseDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            }
        };

        _frontendProcess.OutputDataReceived += (sender, args) =>
        {
            if (args.Data != null)
            {
                _logger.LogInformation("[Frontend] {Data}", args.Data);
            }
        };

        _frontendProcess.ErrorDataReceived += (sender, args) =>
        {
            if (args.Data != null)
            {
                _logger.LogError("[Frontend] {Data}", args.Data);
            }
        };

        try
        {
            _frontendProcess.Start();
            _frontendProcess.BeginOutputReadLine();
            _frontendProcess.BeginErrorReadLine();
            _logger.LogInformation("Next.js frontend started successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start Next.js frontend");
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_frontendProcess != null && !_frontendProcess.HasExited)
        {
            _logger.LogInformation("Stopping Next.js frontend...");
            try
            {
                _frontendProcess.Kill(true);
                _frontendProcess.WaitForExit();
                _logger.LogInformation("Next.js frontend stopped successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping Next.js frontend");
            }
        }

        return Task.CompletedTask;
    }
}
