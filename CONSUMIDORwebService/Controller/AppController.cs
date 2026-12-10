using CONSUMIDORwebService.Model;
using CONSUMIDORwebService.Repository;
using CONSUMIDORwebService.View;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CONSUMIDORwebService.Controller
{
    public class AppController
    {
        private Form1 f1 = new Form1();
        private RepositoryApp repo = new RepositoryApp();

        private GenreDTO? genreSeleccionat = null;


        public AppController()
        {
            SetListeners();
            LoadData();
            Application.Run(f1);
        }

        private void SetListeners()
        {
            f1.dgvGenres.SelectionChanged += DgvGenres_SelectionChanged;
            f1.cbTipus.SelectedIndexChanged += CbTipus_SelectedIndexChanged;
            f1.btQuery.Click += BtQuery_Click;
            f1.rbPaisos.CheckedChanged += RbLocations_CheckedChanged;
            f1.rbCiutats.CheckedChanged += RbLocations_CheckedChanged;
            f1.btIns.Click += BtIns_Click;
            f1.btUpd.Click += BtUpd_Click;
            f1.btDel.Click += BtDel_Click;
            f1.btDelTree.Click += BtDelTree_Click;
        }
        // BOTÓ INSERIR
        private async void BtIns_Click(object? sender, EventArgs e)
        {
            // Agafem el nom del TextBox de baix
            string nom = f1.tbGenre2.Text; // Canvia tbGenreNom pel nom real del teu textBox

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("El nom no pot estar buit.", "Avís", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nouGenre = new GenreDTO { Name = nom };

            if (await repo.CreateGenreAsync(nouGenre))
            {
                MessageBox.Show("Gènere inserit correctament!", "Èxit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGenres(); // Refresquem la taula
            }
            else
            {
                MessageBox.Show("Error al inserir el gènere.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÓ MODIFICAR
        private async void BtUpd_Click(object? sender, EventArgs e)
        {
            if (genreSeleccionat == null)
            {
                MessageBox.Show("Selecciona un gènere de la taula primer.", "Avís", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nom = f1.tbGenre2.Text; 

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("El nom no pot estar buit.", "Avís", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Actualitzem l'objecte seleccionat
            genreSeleccionat.Name = nom;

            if (await repo.UpdateGenreAsync(genreSeleccionat))
            {
                MessageBox.Show("Gènere modificat correctament!", "Èxit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGenres(); // Refresquem la taula
            }
            else
            {
                MessageBox.Show("Error al modificar el gènere.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÓ ESBORRAR (NOMÉS SI NO TÉ CANÇONS)
        private async void BtDel_Click(object? sender, EventArgs e)
        {
            if (genreSeleccionat == null)
            {
                MessageBox.Show("Selecciona un gènere de la taula primer.", "Avís", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (await repo.DeleteGenreAsync(genreSeleccionat.GenreId))
            {
                MessageBox.Show("Gènere esborrat correctament!", "Èxit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                genreSeleccionat = null; // Netegem la variable
                CargarGenres(); // Refresquem la taula
            }
            else
            {
                // Si el servidor retorna error (ex: codi 409 Conflict), és que té cançons
                MessageBox.Show("No s'ha pogut esborrar. El gènere té cançons associades.\nFes servir 'Esborrar Arbre' si vols esborrar-ho tot.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÓ ESBORRAR TOTALMENT (EN CASCADA)
        private async void BtDelTree_Click(object? sender, EventArgs e)
        {
            if (genreSeleccionat == null)
            {
                MessageBox.Show("Selecciona un gènere de la taula primer.", "Avís", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Per seguretat, preguntem a l'usuari abans de destruir dades en cascada
            var result = MessageBox.Show($"Segur que vols esborrar TOT el gènere '{genreSeleccionat.Name}' i les seves cançons?",
                                         "Confirmació", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (await repo.DeleteGenreCascadeAsync(genreSeleccionat.GenreId))
                {
                    MessageBox.Show("Gènere i les seves cançons esborrats correctament!", "Èxit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    genreSeleccionat = null; // Netegem la variable
                    CargarGenres(); // Refresquem la taula
                }
                else
                {
                    MessageBox.Show("Error al intentar esborrar en cascada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RbLocations_CheckedChanged(object? sender, EventArgs e)
        {
            if (genreSeleccionat != null)
            {
                LoadPaisosCiutatsByGenreId();
            }
        }
        

        private async void BtQuery_Click(object? sender, EventArgs e)
        {
            try
            {
                switch (f1.cbTipus.SelectedIndex)
                {
                    case 0: // TOTS
                            // Crides al mètode original que ja tenies
                        CargarGenres();
                        break;

                    case 1: // PER ID
                        if (int.TryParse(f1.tbGenre1.Text, out int id1))
                        {
                            var llista = await repo.GetGenresByIdsAsync(id1);
                            f1.dgvGenres.DataSource = llista;
                        }
                        else
                        {
                            MessageBox.Show("Introdueix un ID vàlid (número).");
                        }
                        break;

                    case 2: // ENTRE IDS
                        if (int.TryParse(f1.tbGenre1.Text, out int idMin) && int.TryParse(f1.tbGenre2.Text, out int idMax))
                        {
                            var llista = await repo.GetGenresByIdsAsync(idMin, idMax);
                            f1.dgvGenres.DataSource = llista;
                        }
                        else
                        {
                            MessageBox.Show("Introdueix dos IDs vàlids.");
                        }
                        break;

                    case 3: // ENTRE NOMS
                        if (!string.IsNullOrWhiteSpace(f1.tbGenre1.Text) && !string.IsNullOrWhiteSpace(f1.tbGenre2.Text))
                        {
                            var llista = await repo.GetGenresBetweenNamesAsync(f1.tbGenre1.Text, f1.tbGenre2.Text);
                            f1.dgvGenres.DataSource = llista;
                        }
                        else
                        {
                            MessageBox.Show("Introdueix els dos noms per fer la cerca.");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al fer la consulta: " + ex.Message);
            }

        }

        private void CbTipus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Si estem carregant dades i encara és null, no fem res
            if (f1.cbTipus.SelectedIndex == -1) return;

            // Netegem les caixes de text al canviar d'opció
            f1.tbGenre1.Clear();
            f1.tbGenre2.Clear();

            switch (f1.cbTipus.SelectedIndex)
            {
                case 0: // Tots
                    f1.tbGenre1.Enabled = false;
                    f1.tbGenre2.Enabled = false;
                    break;
                case 1: // Id
                    f1.tbGenre1.Enabled = true;
                    f1.tbGenre2.Enabled = false;
                    break;
                case 2: // Entre ids
                case 3: // Entre noms
                   
                case 4://CRUD
                    f1.tbGenre1.Enabled = true;
                    f1.tbGenre2.Enabled = true;
                    break;
            }
        }

        private void DgvGenres_SelectionChanged(object? sender, EventArgs e)
        {
            if (f1.dgvGenres.CurrentRow != null)
            {
                genreSeleccionat = f1.dgvGenres.CurrentRow.DataBoundItem as GenreDTO;
                LoadTracksByGenreId();
                LoadArtistsByGenreId();
                
                LoadPaisosCiutatsByGenreId();
            }
        }

        private async void LoadPaisosCiutatsByGenreId()
        {
            if (genreSeleccionat == null) return;

            try
            {
                int genreId = genreSeleccionat.GenreId;
                string tipus = "pais"; // Per defecte

                // Mirem quin RadioButton està seleccionat
                if (f1.rbCiutats.Checked)
                {
                    tipus = "city";
                }

                // Cridem al repositori
                var llistaLlocacions = await repo.GetLocationsByGenreIdAsync(genreId, tipus);

                // Ho posem al DataGridView corresponent 
                // Canvi pel nom real de la teva tercera graella
                f1.dgvOption.DataSource = llistaLlocacions.Select(l => new { Lloc = l }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al carregar països/ciutats: " + ex.Message);
            }
        }

        private async void LoadArtistsByGenreId()
        {
            if (genreSeleccionat == null) return;

            try
            {
                int genreId = genreSeleccionat.GenreId;

                // Demanem les cançons del gènere
                var trackList = await repo.GetTracksAsync(genreId);

                // Extraiem els artistes sense duplicats i ordenats per nom
                var artistesUnics = trackList
                    .Where(t => t.Album != null && t.Album.Artist != null) // Seguretat
                    .Select(t => t.Album.Artist)                           // Agafem l'artista
                    .GroupBy(a => a.ArtistId)                              // Agrupem per ID per treure duplicats
                    .Select(g => g.First())                                // Ens quedem amb el primer de cada grup
                    .OrderBy(a => a.Name)                                  // Ordenem alfabèticament
                    .ToList();

                // Els posem a la graella
                f1.dgvArtists.DataSource = artistesUnics;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al carregar artistes: " + ex.Message);
            }
        }

        private async void LoadTracksByGenreId()
        {
            int genreId = genreSeleccionat.GenreId;

            var trackList = await repo.GetTracksAsync(genreId);

            //Falta convertir tracks en la forma que queremos que se vea en la vista
            //Ya sea aquí, o en el repositorio o en el servidor
            List<VistaCancons> cancons = new List<VistaCancons>();

            foreach (TrackDTO item in trackList)
            {
                cancons.Add(new VistaCancons(item));
            }

            f1.dgvTracks.DataSource = cancons;


        }

        private void LoadData()
        {
            f1.cbTipus.SelectedIndex = 0;
            CargarGenres();

        }

        private async void CargarGenres()
        {
            try
            {
                // Cridem al repositori
                var llistaGenres = await repo.GetGenresAsync();
                // Ho assignem al DataGridView del formulari
                f1.dgvGenres.DataSource = llistaGenres;
                // Opcional: per assegurar-nos que es refresca
                f1.dgvGenres.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al carregar genres: " + ex.Message);
            }
        }
    }
}
