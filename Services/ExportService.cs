using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ResonanceVault.Models;

namespace ResonanceVault.Services;

public class ExportService
{
    public async Task ExportFilesAsync(IEnumerable<AudioSample> samples, string destinationPath, string prefix)
    {
        await Task.Run(() =>
        {
            if (!Directory.Exists(destinationPath))
            {
                Directory.CreateDirectory(destinationPath);
            }

            int counter = 1;
            foreach (var sample in samples)
            {
                if (!File.Exists(sample.FullFilePath)) continue;

                string extension = Path.GetExtension(sample.FileName);
                string newFileName = $"{prefix} {counter}{extension}";
                string newFilePath = Path.Combine(destinationPath, newFileName);

                // Handle potential collisions if a file already exists
                while (File.Exists(newFilePath))
                {
                    counter++;
                    newFileName = $"{prefix} {counter}{extension}";
                    newFilePath = Path.Combine(destinationPath, newFileName);
                }

                File.Copy(sample.FullFilePath, newFilePath);
                counter++;
            }
        });
    }
}
