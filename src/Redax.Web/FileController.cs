using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Redax.Domain;
using System.IO;
using System.Net.Mime;

namespace Redax.Web
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly Redactor _redactor;
        private readonly ILogger<FileController> _logger;
        private readonly string _inputDirectory;

        public FileController(Redactor redactor, ILogger<FileController> logger, IConfiguration configuration)
        {
            _redactor = redactor;
            _logger = logger;
            _inputDirectory = configuration["InputDirectory"]!.ToString();
        }

        [HttpGet]
        public IActionResult Get() => Ok();

        [HttpPost]
        public async Task<IActionResult> UploadFile([FromForm] IEnumerable<IFormFile> files)
        {
            if (!Directory.Exists(_inputDirectory)) // shortcut for now
                Directory.CreateDirectory(_inputDirectory);

            var list = new List<string>();
            foreach (var file in files)
            {
                try
                {
                    await using FileStream fs = new($"{_inputDirectory}\\{file.Name}", FileMode.OpenOrCreate);
                    await file.CopyToAsync(fs);
                    list.Add(file.Name);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "File {file} did not upload due to error: {message}", file.Name, ex.Message);
                }
            }

            return new CreatedResult("Files", list);
        }


        [HttpPost("execute")]
        public async Task<ContentResult> ProcessFiles()
        {
            var result = await _redactor.ProcessFilesAsync(_inputDirectory);

            return Content(result.ToString());
        }
    }
}
