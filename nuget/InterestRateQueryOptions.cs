using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.InterestRate
{
    /// <summary>
    /// Query options for the Interest Rate API
    /// </summary>
    public class InterestRateQueryOptions
    {
        /// <summary>
        /// Country code: AU, BR, CA, CH, CN, CZ, DK, EU (euro area), GB, HU, IL, IN, JP, KR, MX, NO, NZ, PL, RU, SE, TR, US or ZA. ISO 3-letter codes (USA, GBR) and UK are also accepted
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Optional month in YYYY-MM format for a historical lookup; a full date (YYYY-MM-DD) looks up its month and is echoed as requestedDate. Omit for the current rate.
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// Include the 12 monthly rates ending at the returned month
        /// </summary>
        [JsonProperty("history")]
        public bool? History { get; set; }

        /// <summary>
        /// Include the 12-month change and the 12-month high, low and average
        /// </summary>
        [JsonProperty("changes")]
        public bool? Changes { get; set; }
    }
}
