using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DartsWpf_
{
    public class Darts
    {
        /*  {
    "id": 1,
    "name": "Phil Taylor",
    "birth_date": "1960-08-10",
    "world_ch_won": 16,
    "profile_url": "https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)",
    "image_url": "https://www.sulla.hu/Phil_Taylor.jpg"
  }
         */
        public int id {  get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won {  get; set; }
        public string profile_url {  get; set; }
        public string image_url {  get; set; }

        public Darts(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
}
