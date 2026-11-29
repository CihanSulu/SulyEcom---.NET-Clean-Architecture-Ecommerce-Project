using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SulyEcom.Application.Models.Files
{
    public class FileUploadItem
    {
        public string FileName { get; set; } = string.Empty;
        public Stream FileStream { get; set; } = Stream.Null;
    }
}
