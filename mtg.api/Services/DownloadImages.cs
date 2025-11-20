using mtg.api.Model;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Xml.Linq;

namespace mtg.api.Services
{
    public class DownloadImages
    {
        public async Task<string> DownloadSaveImages(HttpClient _http, 
                                                     IWebHostEnvironment _env, 
                                                     IConfiguration _config, 
                                                     string apiUrl, 
                                                     string name, 
                                                     string? folder,
                                                     bool latesd)
        {            
            try
            {
                var response = await _http.GetStringAsync(apiUrl);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<ScryfallResponse>(response, options);
                var images = new List<byte[]>();

                foreach (var card in result.data)
                {
                    if (card.image_uris != null)
                    {
                        var imageUrl = card.image_uris.normal;
                        var imageBytes = await _http.GetByteArrayAsync(imageUrl);
                        images.Add(imageBytes);
                    }
                }

                if (images.Count == 0)
                    return "No image found";

                var firsImage = images.First();

                var lastImage = images.Last();

                var folder_tmp = _config["ImagesSavePath"];

                if(!string.IsNullOrEmpty(folder))
                    folder = Path.Combine(folder_tmp, folder);
                else
                    folder = folder_tmp;

                var saveDir = folder;

                if (!Directory.Exists(saveDir))
                {
                    Directory.CreateDirectory(saveDir);
                }

                var safeName = name.Replace(":", "").Replace("/", "").Replace("\\", "");

                var firstPath = Path.Combine(saveDir, $"{safeName}_latesd.png");
                var lastPath = Path.Combine(saveDir, $"{safeName}_first.png");

                await System.IO.File.WriteAllBytesAsync(firstPath, firsImage);
                if(!latesd)
                    await System.IO.File.WriteAllBytesAsync(lastPath, lastImage);

                return "Images save successfully";
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao baixar e salvar a imagem: " + ex.Message);
            }
        }
    }
}
