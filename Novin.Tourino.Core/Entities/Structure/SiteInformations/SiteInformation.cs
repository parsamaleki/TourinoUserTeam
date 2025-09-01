using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Structure.SiteInformations.AboutSite;
using Novin.Tourino.Core.Entities.Structure.SiteInformations.ApplicationAPK;
using Novin.Tourino.Core.Entities.Structure.SiteInformations.CommonQuestions;
using Novin.Tourino.Core.Entities.Structure.SiteInformations.SocialMedia;
using Novin.Tourino.Core.Entities.Structure.SiteInformations.TermsAndRules;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations
{
    public class SiteInformation : SQLThing
    {
        public required string SiteName { get; set; }
        public string? LogoUrl { get; set; } // site logo
        public string? FaviconUrl { get; set; } // site icon
        public string? BaseUrl { get; set; } // site url
        public List<Support>? Supports { get; set; } // poshtibani
        public List<ApkDownload>? ApkDownloadLinks { get; set; } // bazar va myket va . . .
        public List<Media>? SocialMedias { get; set; } // shabake haye ejtemayii
        public List<OtherLink>? OtherLinks { get; set; } // enamad va . . .
        public List<CommunicationMethod>? CommunicationMethods { get; set; } // rah haye ertebati
        public List<Rule>? Rules { get; set; } // ghavanin va sharayet
        public List<CommonQuestionsCategory>? CommonQuestionsCategorys { get; set; } // sowalat motedavel
        public int AboutUsId { get; set; } 
        public required AboutUs AboutUs { get; set; } // darbare ma
    }
}