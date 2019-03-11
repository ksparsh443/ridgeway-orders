using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace Ridgeway.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private const string DocumentFolder = @"D:\RidgewayData\Documents\";

        [HttpPost]
        public ActionResult Upload(int orderId, HttpPostedFileBase file)
        {
            var folder = DocumentFolder + orderId + "\\";
            Directory.CreateDirectory(folder);
            var path = folder + file.FileName;
            file.SaveAs(path);

            if (path.EndsWith(".jpg") || path.EndsWith(".png"))
            {
                using (var image = Image.FromFile(path))
                using (var thumb = image.GetThumbnailImage(160, 160, null, System.IntPtr.Zero))
                {
                    thumb.Save(folder + "thumb-" + file.FileName);
                }
            }
            else
            {
                // Office documents are converted to PDF by the tool installed on the web server.
                Process.Start("C:\\Tools\\doc2pdf\\doc2pdf.exe", "\"" + path + "\" \"" + path + ".pdf\"");
            }
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }

        public ActionResult Download(int orderId, string name)
        {
            return File(System.IO.File.ReadAllBytes(DocumentFolder + orderId + "\\" + name), "application/octet-stream", name);
        }
    }
}
