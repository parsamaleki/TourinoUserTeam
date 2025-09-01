using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.ApplicationAPK
{
    public class ApkDownload : SQLThing
    {
        public required string CompanyName { get; set; } // App Stor - Bazar - Myket and . . .
        public required string DownloadUrl { get; set; }
        public string? IconUrl { get; set; }
    }
}