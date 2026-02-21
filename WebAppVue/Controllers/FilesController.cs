using Microsoft.AspNetCore.Mvc;

namespace WebAppVue.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly ILogger<FilesController> _logger;
        private readonly IWebHostEnvironment _env;

        public FilesController(ILogger<FilesController> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        [HttpPost(Name = "upload")]
        public async Task<IActionResult> Upload(
            IFormFile file,
            [FromForm] string comment,
            [FromForm] DateTime? dueDate
            )
        {
            if (file == null || file.Length == 0) {
                return BadRequest("File is empty");
            }

            var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads");
            Directory.CreateDirectory(uploadsFolder);
            
            var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(uploadsFolder, storedFileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return Ok(new
            {
                id = storedFileName,
                fileName = file.FileName,
                comment,
                dueDate
            });
        }

        [HttpGet("download/{fileName}")]
        public IActionResult Download(string fileName)
        {
            var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads");
            var path = Path.Combine(uploadsFolder, fileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            var contentType = "application/octet-stream";

            return PhysicalFile(path, contentType, fileName);
        }
    }
}
