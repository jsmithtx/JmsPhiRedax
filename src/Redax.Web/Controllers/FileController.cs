using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Redax.Domain;
using Redax.Web.Model;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Net.Mime;

namespace Redax.Web.Controllers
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

            var list = new List<Model.FileResult>();
            foreach (var file in files)
            {
                try
                {
                    await using FileStream fs = new($"{_inputDirectory}\\{file.FileName}", FileMode.OpenOrCreate);
                    await file.CopyToAsync(fs);
                    list.Add(new Model.FileResult { Name = file.FileName, Uploaded = true, Processed = true });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "File {file} did not upload due to error: {message}", file.FileName, ex.Message);
                    list.Add(new Model.FileResult { Name = file.FileName });
                }
            }

            var result = await _redactor.ProcessFilesAsync(_inputDirectory);            
            return new CreatedResult(new Uri($"{Request.Scheme}://{Request.Host}/"), list);
        }
    }
}
