using System;
using System.Collections.Generic;
using System.Text;

namespace CONSUMIDORwebService.Model
{
    public class ArtistDTO
    {
        public int ArtistId { get; set; }

        public string? Name { get; set; }

        //public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}
