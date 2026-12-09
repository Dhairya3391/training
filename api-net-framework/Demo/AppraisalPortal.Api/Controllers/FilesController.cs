// Module: File upload/download
// Purpose: store a contribution's evidence file and serve it back by id.
// Original Author: dhairya

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Hosting;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Evidence files for contributions. Upload returns a url that can be saved as
    /// Contribution.EvidenceLink; download streams the stored file. No database row:
    /// the GUID in the file name is the id.
    /// </summary>
    [ApiVersion("1.0")]
    [RoutePrefix("api/v1/files")]
    public class FilesController : ApiController
    {
        private static readonly string[] AllowedExtensions =
            { ".pdf", ".png", ".jpg", ".jpeg", ".txt" };

        private const long MaxBytes = 3 * 1024 * 1024;

        private static string UploadFolder
        {
            get { return HostingEnvironment.MapPath("~/App_Data/uploads"); }
        }

        [HttpPost]
        [Route("")]
        [Authorize]
        public async Task<IHttpActionResult> Upload()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new ValidationException("Send the file as multipart/form-data.");
            }

            Directory.CreateDirectory(UploadFolder);

            var provider = new MultipartFormDataStreamProvider(UploadFolder);
            await Request.Content.ReadAsMultipartAsync(provider).ConfigureAwait(false);

            var uploaded = provider.FileData.FirstOrDefault();
            if (uploaded == null)
            {
                throw new ValidationException("No file was uploaded.");
            }

            var originalName = Path.GetFileName(
                (uploaded.Headers.ContentDisposition.FileName ?? "file").Trim('"'));
            var extension = Path.GetExtension(originalName).ToLowerInvariant();
            var info = new FileInfo(uploaded.LocalFileName);

            if (!AllowedExtensions.Contains(extension))
            {
                info.Delete();
                throw new ValidationException(
                    "Allowed file types: " + string.Join(", ", AllowedExtensions) + ".");
            }

            if (info.Length > MaxBytes)
            {
                info.Delete();
                throw new ValidationException("The file is larger than 3 MB.");
            }

            var safeName = SafeName(originalName);
            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = "upload" + extension;
            }
            if (safeName.Length > 100)
            {
                safeName = safeName.Substring(safeName.Length - 100);
            }

            var id = Guid.NewGuid().ToString("N");
            File.Move(uploaded.LocalFileName, Path.Combine(UploadFolder, id + "_" + safeName));

            var url = Request.RequestUri.GetLeftPart(UriPartial.Authority) + "/api/v1/files/" + id;
            return Created(url, new
            {
                id,
                fileName = originalName,
                sizeBytes = info.Length,
                url
            });
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IHttpActionResult Download(string id)
        {
            Guid parsed;
            if (!Guid.TryParseExact(id, "N", out parsed))
            {
                throw new NotFoundException("File " + id + " was not found.");
            }

            id = parsed.ToString("N");
            var path = Directory.Exists(UploadFolder)
                ? Directory.GetFiles(UploadFolder, id + "_*").FirstOrDefault()
                : null;

            if (path == null)
            {
                throw new NotFoundException("File " + id + " was not found.");
            }

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(File.OpenRead(path))
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = Path.GetFileName(path).Substring(id.Length + 1)
            };

            return ResponseMessage(response);
        }

        private static string SafeName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            return new string(name.Select(character => invalid.Contains(character) ? '_' : character)
                .ToArray());
        }
    }
}
