using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Models
{
    public class GoogleReCaptchaResponse
    {
        public bool Success { get; set; }
        [JsonProperty("error-codes")]
        public List<string>? ErrorCodes { get; set; }
    }
}
