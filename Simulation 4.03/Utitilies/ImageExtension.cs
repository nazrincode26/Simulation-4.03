using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Simulation_4._03.Utitilies
{
    public static class ImageExtension
    {
        public static string SaveImage(this IFormFile imageFile,IWebHostEnvironment env,string folder)
        {
            string path = Path.Combine(env.WebRootPath, folder);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string fullName = imageFile.Name;
            string fullPath=Path.Combine(path, fullName);
            using (FileStream STREAM = new FileStream(fullPath,FileMode.Create))
            {
                imageFile.CopyTo(STREAM);
            }
            return fullName;
        }
    }
}
