using System;
using System.Collections.Generic;
using System.Text;

namespace CONSUMIDORwebService.Model
{
    public class VistaCancons
    {
        public int ArtistId { get; set; }
        public string NameTrack { get; set; } = null!;
        public string TitleAlbum { get; set; } = null!;
        public string? NameArtista { get; set; }

        public VistaCancons() { }
        public VistaCancons(TrackDTO tk) 
        {
            this.ArtistId = tk.Album.Artist.ArtistId;
            this.NameTrack = tk.Name;
            this.TitleAlbum = tk.Album.Title;
            this.NameArtista = tk.Album.Artist.Name;
        }

    }
}
