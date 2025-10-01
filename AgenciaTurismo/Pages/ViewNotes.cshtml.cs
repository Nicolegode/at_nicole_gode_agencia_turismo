using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _env;
        private readonly HtmlEncoder _htmlEncoder;

        public ViewNotesModel(IWebHostEnvironment env, HtmlEncoder htmlEncoder)
        {
            _env = env;
            _htmlEncoder = htmlEncoder;
        }
        
        [BindProperty, StringLength(100)]
        public string? InputTitle { get; set; }

        [BindProperty, Required(ErrorMessage = "O conteúdo não pode ser vazio.")]
        public string? InputText { get; set; }
        
        public List<string> Files { get; private set; } = new();
        public string? SelectedFileName { get; private set; }
        public string? SelectedFileContent { get; private set; }

        private string FilesDirPhysical =>
            Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "files");

        public void OnGet(string? file = null)
        {
            EnsureFilesDirectory();
            
            Files = Directory.EnumerateFiles(FilesDirPhysical, "*.txt")
                .Select(Path.GetFileName)
                .Where(n => n != null)
                .OrderByDescending(n => n)
                .ToList()!;
            
            if (!string.IsNullOrWhiteSpace(file))
            {
                var safeFile = SanitizeFileName(file);
                var fullPath = Path.Combine(FilesDirPhysical, safeFile);

                if (System.IO.File.Exists(fullPath))
                {
                    SelectedFileName = safeFile;
                    var raw = System.IO.File.ReadAllText(fullPath, Encoding.UTF8);
                    
                    SelectedFileContent = _htmlEncoder.Encode(raw);
                }
            }
        }

        public IActionResult OnPostSave()
        {
            EnsureFilesDirectory();

            if (!ModelState.IsValid)
            {
                Files = Directory.EnumerateFiles(FilesDirPhysical, "*.txt")
                    .Select(Path.GetFileName)
                    .Where(n => n != null)
                    .OrderByDescending(n => n)
                    .ToList()!;
                return Page();
            }
            
            var baseName = string.IsNullOrWhiteSpace(InputTitle)
                ? $"nota-{DateTime.Now:yyyyMMdd-HHmmss}"
                : Slug(InputTitle!);

            var fileName = $"{baseName}.txt";
            var fullPath = Path.Combine(FilesDirPhysical, fileName);
            
            int suffix = 1;
            while (System.IO.File.Exists(fullPath))
            {
                fileName = $"{baseName}-{suffix}.txt";
                fullPath = Path.Combine(FilesDirPhysical, fileName);
                suffix++;
            }
            
            System.IO.File.WriteAllText(fullPath, InputText!, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            
            return RedirectToPage("/ViewNotes");
        }

        private void EnsureFilesDirectory()
        {
            if (!Directory.Exists(FilesDirPhysical))
                Directory.CreateDirectory(FilesDirPhysical);
        }

        private static string SanitizeFileName(string name)
        {
            var onlyName = Path.GetFileName(name);
            if (string.IsNullOrWhiteSpace(onlyName)) onlyName = "invalid.txt";
            if (!onlyName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                onlyName += ".txt";
            return onlyName;
        }

        private static string Slug(string text)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(text.Trim().Select(ch => invalid.Contains(ch) ? '-' : ch).ToArray());
            cleaned = string.Join("-", cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
            return string.IsNullOrWhiteSpace(cleaned) ? $"nota-{DateTime.Now:yyyyMMdd-HHmmss}" : cleaned;
        }
    }
}
