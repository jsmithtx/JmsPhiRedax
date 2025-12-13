using Microsoft.Extensions.Logging;

namespace Redax.Domain
{
    public class Redactor
    {
        private readonly IRedactorFileRunner _runner;
        private readonly string _outputDirectory;
        private readonly ILogger<Redactor> _logger;

        public Redactor(IRedactorFileRunner runner, string outputDirectory, ILogger<Redactor> logger)
        {
            _runner = runner;
            _outputDirectory = outputDirectory;
            _logger = logger;
        }
        public async Task<bool> ProcessFilesAsync(string path, CancellationToken cancellationToken = default)
        {
            if (!Directory.Exists(path))
            {
                _logger.LogWarning("Directory {path} did not exist", path);
                return false;
            }

            if (!Directory.Exists(_outputDirectory))
                Directory.CreateDirectory(_outputDirectory);

            using var logScope = _logger.BeginScope("Beginning file process at {path}", path);

            // load each file in the directory, redact it, and save it to the output
            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                // load the file
                string? data = null;
                try
                {
                    data = await File.ReadAllTextAsync(file, cancellationToken);
                }
                catch (Exception fileReadEx)
                {
                    _logger.LogError(fileReadEx, "Error loading file {filePath} due to error: {message}", file, fileReadEx.Message);
                    continue; // skip to next file
                }

                if (string.IsNullOrWhiteSpace(data))
                {
                    _logger.LogWarning("File {file} had no data", file);
                    continue;
                }

                try
                {
                    // redaction and save of file will be treated together for exception handling
                    // redact the data
                    var redactedData = _runner.RedactData(data);

                    // now save to new output
                    await File.WriteAllTextAsync($"{_outputDirectory}\\{Path.GetFileNameWithoutExtension(file)}_sanitized.txt", redactedData, cancellationToken);
                    _logger.LogInformation("Redacted file {file} and saved to sanitized output at {directory}", file, _outputDirectory);
                }
                catch (Exception rdEx)
                {
                    _logger.LogError(rdEx, "Redaction and save of file {file} failed due to error: {message}", file, rdEx.Message);
                }
            }
            return true;
        }
    }
}
