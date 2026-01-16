using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GolfMPA101.Helpers
{
    public static class FileHelper
    {

        public static bool CheckSize(this IFormFile file,int mb)
        {
            return file.Length < mb * 1024 * 1024;

        }
        public static bool CheckType(this IFormFile file,string format)
        {
            return file.ContentType.Contains(format);

        }

        public static async Task<string> FileUpload(this IFormFile file,string folderPath)
        {
            string uniqueName = Guid.NewGuid().ToString() + file.FileName;
            string imagePath = Path.Combine(folderPath, uniqueName);
            FileStream stream = new FileStream(imagePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return uniqueName;
        }


    }
}
