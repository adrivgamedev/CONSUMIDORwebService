using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace CONSUMIDORwebService.Model
{
    public class AlbumDTO
    {
        public int AlbumId { get; set; }

        public string Title { get; set; } = null!;

        public int ArtistId { get; set; }

        public virtual ArtistDTO Artist { get; set; } = null!;

        public virtual ICollection<TrackDTO> Tracks { get; set; } = new List<TrackDTO>();
    }
}
