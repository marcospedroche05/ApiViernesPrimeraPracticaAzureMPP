using ApiViernesPrimeraPracticaAzureMPP.Helpers;
using ApiViernesPrimeraPracticaAzureMPP.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiViernesPrimeraPracticaAzureMPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagenesController : ControllerBase
    {
        private HelperPathProvider _helper;

        public ImagenesController(HelperPathProvider helper)
        {
            this._helper = helper;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<string>> UploadImage([FromBody] FileModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.FileName) || string.IsNullOrEmpty(model.FileContent))
            {
                return BadRequest("No se ha enviado ningún archivo válido.");
            }

            string fileName = model.FileName;
            string path = this._helper.MapPath(fileName, Folders.Images);

            // ASEGURARNOS DE QUE LA CARPETA EXISTE ANTES DE GUARDAR
            string folderPath = Path.GetDirectoryName(path);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string urlPath = this._helper.MapUrlPath(fileName, Folders.Images);

            // Limpiar cabeceras tipo "data:image/png;base64," si Angular las incluye
            string fileContent = model.FileContent;
            if (fileContent.Contains(","))
            {
                fileContent = fileContent.Substring(fileContent.IndexOf(",") + 1);
            }

            // Guardar fichero a partir del string en base64
            byte[] imageBytes = Convert.FromBase64String(fileContent);
            await System.IO.File.WriteAllBytesAsync(path, imageBytes);

            return Ok(urlPath);
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<string>> Images()
        {
            // Para asegurar la ruta a la carpeta 'images', generamos una ruta falsa y cogemos su directorio
            string dummyPath = this._helper.MapPath("dummy.txt", Folders.Images);
            string folderPath = Path.GetDirectoryName(dummyPath);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                return Ok(new List<string>());
            }

            string[] files = Directory.GetFiles(folderPath);
            List<string> imageUrls = new List<string>();

            string baseUrl = $"{Request.Scheme}://{Request.Host}";

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string urlPath = $"{baseUrl}/images/{fileName}";

                imageUrls.Add(urlPath);
            }

            return Ok(imageUrls);
        }
    }
}
