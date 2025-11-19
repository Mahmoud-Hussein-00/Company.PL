namespace Company.PL.Healper
{
    public static class DocumentSettings
    {

        public static string UploadFile(IFormFile File, string FolderName)
        {
            var FolderPath = Path.Combine(Directory.GetCurrentDirectory()
                , @"wwwroot\files\", FolderName);

            var FileName = $"{Guid.NewGuid()}{File.FileName}";

            var FilePath = Path.Combine(FolderPath , FileName);

            using var FileStream = new FileStream(FilePath, FileMode.Create);
            File.CopyTo(FileStream);

            return FileName ;
        }

        public static void DeleteFile(string FileName , string FolderName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(),
                @"wwwroot\files\", FileName, FolderName);

            if(File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }

        }

    }
}
