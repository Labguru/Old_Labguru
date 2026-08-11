using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Telerik.Web.UI.Widgets;

namespace DentaSoft.TicketManagement
{
    public class MyFileBrowserContentProvider : FileBrowserContentProvider
    {
        public MyFileBrowserContentProvider(HttpContext context, string[] searchPatterns, string[] viewPaths, string[] uploadPaths, string[] deletePaths, string selectedUrl, string selectedItemTag)
            : base(context, searchPatterns, viewPaths, uploadPaths, deletePaths, selectedUrl, selectedItemTag)
        {
        }

        public override string CreateDirectory(string path, string name)
        {
            throw new NotImplementedException();
        }

        public override string DeleteDirectory(string path)
        {
            throw new NotImplementedException();
        }

        public override string DeleteFile(string path)
        {
            throw new NotImplementedException();
        }

        public override System.IO.Stream GetFile(string url)
        {
            throw new NotImplementedException();
        }

        public override string GetFileName(string url)
        {
            throw new NotImplementedException();
        }

        public override string GetPath(string url)
        {
            throw new NotImplementedException();
        }

        public override DirectoryItem ResolveDirectory(string path)
        {
            throw new NotImplementedException();
        }

        public override DirectoryItem ResolveRootDirectoryAsTree(string path)
        {
            throw new NotImplementedException();
        }

        public override string StoreBitmap(System.Drawing.Bitmap bitmap, string url, System.Drawing.Imaging.ImageFormat format)
        {
            throw new NotImplementedException();
        }

        public override string StoreFile(Telerik.Web.UI.UploadedFile file, string path, string name, params string[] arguments)
        {
            throw new NotImplementedException();
        }
    }
}
