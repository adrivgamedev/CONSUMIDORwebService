namespace CONSUMIDORwebService.View
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbTipus = new ComboBox();
            label1 = new Label();
            tbGenre1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            tbGenre2 = new TextBox();
            btQuery = new Button();
            dgvGenres = new DataGridView();
            label4 = new Label();
            dgvTracks = new DataGridView();
            label5 = new Label();
            dgvArtists = new DataGridView();
            label6 = new Label();
            rbPaisos = new RadioButton();
            rbCiutats = new RadioButton();
            dgvOption = new DataGridView();
            tbGenereId = new TextBox();
            label7 = new Label();
            label8 = new Label();
            tbGenereNom = new TextBox();
            btDelTree = new Button();
            btUpd = new Button();
            btIns = new Button();
            btDel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGenres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTracks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvArtists).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOption).BeginInit();
            SuspendLayout();
            // 
            // cbTipus
            // 
            cbTipus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipus.FormattingEnabled = true;
            cbTipus.Items.AddRange(new object[] { "Tots", "Id", "Entre Id", "Entre Noms", "CRUD" });
            cbTipus.Location = new Point(12, 25);
            cbTipus.Name = "cbTipus";
            cbTipus.Size = new Size(115, 23);
            cbTipus.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 1;
            label1.Text = "Tipus Consulta";
            // 
            // tbGenre1
            // 
            tbGenre1.Location = new Point(157, 25);
            tbGenre1.Name = "tbGenre1";
            tbGenre1.Size = new Size(117, 23);
            tbGenre1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(157, 9);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 3;
            label2.Text = "Gènere 1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(280, 9);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 5;
            label3.Text = "Gènere 2";
            // 
            // tbGenre2
            // 
            tbGenre2.Location = new Point(280, 25);
            tbGenre2.Name = "tbGenre2";
            tbGenre2.Size = new Size(117, 23);
            tbGenre2.TabIndex = 4;
            // 
            // btQuery
            // 
            btQuery.Location = new Point(418, 12);
            btQuery.Name = "btQuery";
            btQuery.Size = new Size(89, 36);
            btQuery.TabIndex = 6;
            btQuery.Text = "CONSULTAR";
            btQuery.UseVisualStyleBackColor = true;
            // 
            // dgvGenres
            // 
            dgvGenres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dgvGenres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGenres.Location = new Point(12, 70);
            dgvGenres.MultiSelect = false;
            dgvGenres.Name = "dgvGenres";
            dgvGenres.ReadOnly = true;
            dgvGenres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGenres.Size = new Size(188, 150);
            dgvGenres.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 52);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 8;
            label4.Text = "Gèneres";
            // 
            // dgvTracks
            // 
            dgvTracks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTracks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTracks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTracks.Location = new Point(12, 242);
            dgvTracks.MultiSelect = false;
            dgvTracks.Name = "dgvTracks";
            dgvTracks.ReadOnly = true;
            dgvTracks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTracks.Size = new Size(659, 189);
            dgvTracks.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 224);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 10;
            label5.Text = "Cançons";
            // 
            // dgvArtists
            // 
            dgvArtists.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dgvArtists.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArtists.Location = new Point(211, 70);
            dgvArtists.MultiSelect = false;
            dgvArtists.Name = "dgvArtists";
            dgvArtists.ReadOnly = true;
            dgvArtists.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArtists.Size = new Size(261, 150);
            dgvArtists.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(207, 52);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 12;
            label6.Text = "Artistes";
            // 
            // rbPaisos
            // 
            rbPaisos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbPaisos.AutoSize = true;
            rbPaisos.Location = new Point(483, 51);
            rbPaisos.Name = "rbPaisos";
            rbPaisos.Size = new Size(58, 19);
            rbPaisos.TabIndex = 13;
            rbPaisos.TabStop = true;
            rbPaisos.Text = "Països";
            rbPaisos.UseVisualStyleBackColor = true;
            // 
            // rbCiutats
            // 
            rbCiutats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbCiutats.AutoSize = true;
            rbCiutats.Location = new Point(547, 51);
            rbCiutats.Name = "rbCiutats";
            rbCiutats.Size = new Size(62, 19);
            rbCiutats.TabIndex = 14;
            rbCiutats.TabStop = true;
            rbCiutats.Text = "Ciutats";
            rbCiutats.UseVisualStyleBackColor = true;
            // 
            // dgvOption
            // 
            dgvOption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvOption.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOption.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOption.Location = new Point(483, 70);
            dgvOption.MultiSelect = false;
            dgvOption.Name = "dgvOption";
            dgvOption.ReadOnly = true;
            dgvOption.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOption.Size = new Size(188, 150);
            dgvOption.TabIndex = 15;
            // 
            // tbGenereId
            // 
            tbGenereId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            tbGenereId.Enabled = false;
            tbGenereId.Location = new Point(12, 453);
            tbGenereId.Name = "tbGenereId";
            tbGenereId.Size = new Size(68, 23);
            tbGenereId.TabIndex = 16;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Location = new Point(12, 435);
            label7.Name = "label7";
            label7.Size = new Size(17, 15);
            label7.TabIndex = 17;
            label7.Text = "Id";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Location = new Point(86, 435);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 19;
            label8.Text = "Gènere";
            // 
            // tbGenereNom
            // 
            tbGenereNom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            tbGenereNom.Location = new Point(86, 453);
            tbGenereNom.Name = "tbGenereNom";
            tbGenereNom.Size = new Size(167, 23);
            tbGenereNom.TabIndex = 18;
            // 
            // btDelTree
            // 
            btDelTree.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btDelTree.Location = new Point(558, 440);
            btDelTree.Name = "btDelTree";
            btDelTree.Size = new Size(113, 36);
            btDelTree.TabIndex = 20;
            btDelTree.Text = "ESBORRAR ARBRE";
            btDelTree.UseVisualStyleBackColor = true;
            // 
            // btUpd
            // 
            btUpd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btUpd.Location = new Point(368, 440);
            btUpd.Name = "btUpd";
            btUpd.Size = new Size(80, 36);
            btUpd.TabIndex = 22;
            btUpd.Text = "MODIFICAR";
            btUpd.UseVisualStyleBackColor = true;
            // 
            // btIns
            // 
            btIns.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btIns.Location = new Point(272, 440);
            btIns.Name = "btIns";
            btIns.Size = new Size(80, 36);
            btIns.TabIndex = 23;
            btIns.Text = "INSERIR";
            btIns.UseVisualStyleBackColor = true;
            // 
            // btDel
            // 
            btDel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btDel.Location = new Point(463, 440);
            btDel.Name = "btDel";
            btDel.Size = new Size(80, 36);
            btDel.TabIndex = 24;
            btDel.Text = "ESBORRAR";
            btDel.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 485);
            Controls.Add(btDel);
            Controls.Add(btIns);
            Controls.Add(btUpd);
            Controls.Add(btDelTree);
            Controls.Add(label8);
            Controls.Add(tbGenereNom);
            Controls.Add(label7);
            Controls.Add(tbGenereId);
            Controls.Add(dgvOption);
            Controls.Add(rbCiutats);
            Controls.Add(rbPaisos);
            Controls.Add(label6);
            Controls.Add(dgvArtists);
            Controls.Add(label5);
            Controls.Add(dgvTracks);
            Controls.Add(label4);
            Controls.Add(dgvGenres);
            Controls.Add(btQuery);
            Controls.Add(label3);
            Controls.Add(tbGenre2);
            Controls.Add(label2);
            Controls.Add(tbGenre1);
            Controls.Add(label1);
            Controls.Add(cbTipus);
            Name = "Form1";
            Text = "Web Service Consum (Client) - Gèneres";
            ((System.ComponentModel.ISupportInitialize)dgvGenres).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTracks).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvArtists).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOption).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label label1;
        public TextBox tbGenre1;
        public Label label2;
        public Label label3;
        public TextBox tbGenre2;
        public Button btQuery;
        public DataGridView dgvGenres;
        public Label label4;
        public DataGridView dgvTracks;
        public Label label5;
        public DataGridView dgvArtists;
        public Label label6;
        public RadioButton rbPaisos;
        public RadioButton rbCiutats;
        public DataGridView dgvOption;
        public TextBox tbGenereId;
        public Label label7;
        public Label label8;
        public TextBox tbGenereNom;
        public Button btDelTree;
        public Button btUpd;
        public Button btIns;
        public Button btDel;
        public ComboBox cbTipus;
    }
}
