using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CONSUMIDORwebService.Model
{
    public class TrackDTO
    {
        public int TrackId { get; set; }

        public string Name { get; set; } = null!;

        public int? AlbumId { get; set; }

        public int MediaTypeId { get; set; }

        public int? GenreId { get; set; }

        public string? Composer { get; set; }

        public int Milliseconds { get; set; }

        public int? Bytes { get; set; }

        public decimal UnitPrice { get; set; }

        public AlbumDTO Album { get; set; }

        public GenreDTO Genre { get; set; }

        //public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();

        //public virtual MediaType MediaType { get; set; } = null!;

        //public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        ////

        //public string NameTrack { get; set; } = null!;
        //public string TitleAlbum { get; set; } = null!;
        //public string? NameArtist { get; set; }

        public TrackDTO() { }



    }
}
