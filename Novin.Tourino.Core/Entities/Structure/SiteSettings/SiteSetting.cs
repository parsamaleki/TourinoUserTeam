using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteSettings
{
    public class SiteSetting : SQLThing
    {
        public string? DefaultLanguage { get; set; } // zaban pishfarz
        public string? Theme { get; set; } // theme pishfarz
        public bool IsRegistrationEnabled { get; set; } = true; //faal budan ya nabudan sabt naam
        public bool IsLoginEnabled { get; set; } = true; // faal budan ya nabudan login
        public bool EnableCaptcha { get; set; } // faal budan ya nabudan captcha
        public bool IsMaintenanceMode { get; set; }  // faal budan ya nabudan halat site updateing

        public int MaxLoginAttempts { get; set; } // had akxar tedad mojaz baraye login
        public bool EnableTwoFactorAuth { get; set; } // faal budan ya nabudan 2FA

        public bool EnableSsl { get; set; }

        public string? PaymentGateway { get; set; } // url ya name dargah pardakht
        public string? PaymentApiKey { get; set; } // kelid api dargah pardakht
    }
}