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

            if (string.IsNullOrWhiteSpace(prefix))
            {
                // Logic for no prefix: export with original names
                foreach (var sample in samples)
                {
                    if (!File.Exists(sample.FullFilePath)) continue;

                    string originalFileName = sample.FileName;
                    string newFilePath = Path.Combine(destinationPath, originalFileName);

                    // Handle collisions by adding a counter like "(1)"
                    if (File.Exists(newFilePath))
                    {
                        int collisionCounter = 1;
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                        string extension = Path.GetExtension(originalFileName);
                        do
                        {
                            string tempFileName = $"{fileNameWithoutExt} ({collisionCounter}){extension}";
                            newFilePath = Path.Combine(destinationPath, tempFileName);
                            collisionCounter++;
                        } while (File.Exists(newFilePath));
                    }
                
                    File.Copy(sample.FullFilePath, newFilePath);
                }
            }
            else
            {
                // Original logic for when prefix is provided
                int counter = 1;
                foreach (var sample in samples)
                {
                    if (!File.Exists(sample.FullFilePath)) continue;

                    string extension = Path.GetExtension(sample.FileName);
                    string newFileName = $"{prefix} {counter}{extension}";
                    string newFilePath = Path.Combine(destinationPath, newFileName);

                    File.Copy(sample.FullFilePath, newFilePath);
                    counter++;
                }
            }
        });
    }
}
