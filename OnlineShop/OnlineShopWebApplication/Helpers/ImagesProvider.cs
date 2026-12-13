
namespace OnlineShopWebApplication.Helpers
{
    public  class ImagesProvider
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ImagesProvider(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public string SaveFile(IFormFile formFile, ImagesFolder imagesFolder)
        {
            if(formFile==null)
                return string.Empty;

            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "img/" + imagesFolder);

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }           
                // Генерируем уникальное имя файла
                var fileName =$"{DateTime.UtcNow.ToString("yyyy-MM-dd_hh-mm-ss")}-{Guid.NewGuid().ToString()}{Path.GetExtension(formFile.FileName)}";
                var path = Path.Combine(filePath, fileName);

                // Сохраняем файл на диск
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    formFile.CopyTo(stream);
                } 
            return $"/img/{imagesFolder}/{fileName}";
        }

        public List<string> SaveFiles(List<IFormFile> formFiles, ImagesFolder imagesFolder)
        {
            if (formFiles == null)
                return null;

            var files = new List<string>();

            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "img/" + imagesFolder);

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Генерируем уникальное имя файла

            foreach (var formFile in formFiles)
            {
                var fileName = $"{DateTime.UtcNow.ToString("yyyy-MM-dd_hh-mm-ss")}-{Guid.NewGuid().ToString()}{Path.GetExtension(formFile.FileName)}";
                var path = Path.Combine(filePath, fileName);

                // Сохраняем файл на диск
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    formFile.CopyTo(stream);
                }
                files.Add($"/img/{imagesFolder}/{fileName}");
            }
                return files;
        }
    }
}
