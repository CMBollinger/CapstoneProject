using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAnimeList_Capstone
{ 
    public class Repository
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("title")]
        public required string Title { get; set; }
        [JsonProperty("start_date")]
        public required DateTime StartDate { get; set; }
        [JsonProperty("end_date")]
        public required DateTime EndDate { get; set; }
        [JsonProperty("mean")]
        public required decimal Mean { get; set; }
        [JsonProperty("rating")]
        public required string Rating { get; set; }

    }

}
