
namespace ProdajaAutoDelova
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.brojnarudzbineDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jMBGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sifraAutoDelaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumnarudzbineDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.narudzbinaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.prodajaAutoDelovaDataSet = new ProdajaAutoDelova.ProdajaAutoDelovaDataSet();
            this.narudzbinaTableAdapter = new ProdajaAutoDelova.ProdajaAutoDelovaDataSetTableAdapters.NarudzbinaTableAdapter();
            this.gbKupovina = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbAutoDeo = new System.Windows.Forms.ComboBox();
            this.btnKupi = new System.Windows.Forms.Button();
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.cbTipMotora = new System.Windows.Forms.ComboBox();
            this.cbModel = new System.Windows.Forms.ComboBox();
            this.cbMarkaVozila = new System.Windows.Forms.ComboBox();
            this.gbUnesitePodatke = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbGodine = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbJMBG = new System.Windows.Forms.TextBox();
            this.tbPrezime = new System.Windows.Forms.TextBox();
            this.tbIme = new System.Windows.Forms.TextBox();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnResetuj = new System.Windows.Forms.Button();
            this.btnAzuriraj = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.informacijeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoDeloviToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proizvodjaciAutomobilaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.narudzbinaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodajaAutoDelovaDataSet)).BeginInit();
            this.gbKupovina.SuspendLayout();
            this.gbUnesitePodatke.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.brojnarudzbineDataGridViewTextBoxColumn,
            this.jMBGDataGridViewTextBoxColumn,
            this.sifraAutoDelaDataGridViewTextBoxColumn,
            this.datumnarudzbineDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.narudzbinaBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(333, 275);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(444, 160);
            this.dataGridView1.TabIndex = 0;
            // 
            // brojnarudzbineDataGridViewTextBoxColumn
            // 
            this.brojnarudzbineDataGridViewTextBoxColumn.DataPropertyName = "Broj_narudzbine";
            this.brojnarudzbineDataGridViewTextBoxColumn.FillWeight = 190F;
            this.brojnarudzbineDataGridViewTextBoxColumn.HeaderText = "Broj_narudzbine";
            this.brojnarudzbineDataGridViewTextBoxColumn.Name = "brojnarudzbineDataGridViewTextBoxColumn";
            // 
            // jMBGDataGridViewTextBoxColumn
            // 
            this.jMBGDataGridViewTextBoxColumn.DataPropertyName = "JMBG";
            this.jMBGDataGridViewTextBoxColumn.FillWeight = 150F;
            this.jMBGDataGridViewTextBoxColumn.HeaderText = "JMBG";
            this.jMBGDataGridViewTextBoxColumn.Name = "jMBGDataGridViewTextBoxColumn";
            // 
            // sifraAutoDelaDataGridViewTextBoxColumn
            // 
            this.sifraAutoDelaDataGridViewTextBoxColumn.DataPropertyName = "SifraAutoDela";
            this.sifraAutoDelaDataGridViewTextBoxColumn.FillWeight = 150F;
            this.sifraAutoDelaDataGridViewTextBoxColumn.HeaderText = "SifraAutoDela";
            this.sifraAutoDelaDataGridViewTextBoxColumn.Name = "sifraAutoDelaDataGridViewTextBoxColumn";
            // 
            // datumnarudzbineDataGridViewTextBoxColumn
            // 
            this.datumnarudzbineDataGridViewTextBoxColumn.DataPropertyName = "Datum_narudzbine";
            this.datumnarudzbineDataGridViewTextBoxColumn.FillWeight = 150F;
            this.datumnarudzbineDataGridViewTextBoxColumn.HeaderText = "Datum_narudzbine";
            this.datumnarudzbineDataGridViewTextBoxColumn.Name = "datumnarudzbineDataGridViewTextBoxColumn";
            // 
            // narudzbinaBindingSource
            // 
            this.narudzbinaBindingSource.DataMember = "Narudzbina";
            this.narudzbinaBindingSource.DataSource = this.prodajaAutoDelovaDataSet;
            // 
            // prodajaAutoDelovaDataSet
            // 
            this.prodajaAutoDelovaDataSet.DataSetName = "ProdajaAutoDelovaDataSet";
            this.prodajaAutoDelovaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // narudzbinaTableAdapter
            // 
            this.narudzbinaTableAdapter.ClearBeforeFill = true;
            // 
            // gbKupovina
            // 
            this.gbKupovina.Controls.Add(this.label7);
            this.gbKupovina.Controls.Add(this.label6);
            this.gbKupovina.Controls.Add(this.label5);
            this.gbKupovina.Controls.Add(this.label4);
            this.gbKupovina.Controls.Add(this.cbAutoDeo);
            this.gbKupovina.Controls.Add(this.btnKupi);
            this.gbKupovina.Controls.Add(this.btnPretrazi);
            this.gbKupovina.Controls.Add(this.cbTipMotora);
            this.gbKupovina.Controls.Add(this.cbModel);
            this.gbKupovina.Controls.Add(this.cbMarkaVozila);
            this.gbKupovina.Location = new System.Drawing.Point(333, 30);
            this.gbKupovina.Name = "gbKupovina";
            this.gbKupovina.Size = new System.Drawing.Size(444, 191);
            this.gbKupovina.TabIndex = 1;
            this.gbKupovina.TabStop = false;
            this.gbKupovina.Text = "Kupovina delova:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(233, 96);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "Izaberi auto deo:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(29, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Tip motora:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Izaberi model:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Izaberi marku:";
            // 
            // cbAutoDeo
            // 
            this.cbAutoDeo.Enabled = false;
            this.cbAutoDeo.FormattingEnabled = true;
            this.cbAutoDeo.Location = new System.Drawing.Point(236, 112);
            this.cbAutoDeo.Name = "cbAutoDeo";
            this.cbAutoDeo.Size = new System.Drawing.Size(121, 21);
            this.cbAutoDeo.TabIndex = 5;
            // 
            // btnKupi
            // 
            this.btnKupi.Location = new System.Drawing.Point(236, 149);
            this.btnKupi.Name = "btnKupi";
            this.btnKupi.Size = new System.Drawing.Size(121, 23);
            this.btnKupi.TabIndex = 4;
            this.btnKupi.Text = "Potvrdi narudzbinu";
            this.btnKupi.UseVisualStyleBackColor = true;
            this.btnKupi.Click += new System.EventHandler(this.btnKupi_Click);
            // 
            // btnPretrazi
            // 
            this.btnPretrazi.Location = new System.Drawing.Point(236, 51);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Size = new System.Drawing.Size(121, 23);
            this.btnPretrazi.TabIndex = 3;
            this.btnPretrazi.Text = "Pretrazi auto delove";
            this.btnPretrazi.UseVisualStyleBackColor = true;
            this.btnPretrazi.Click += new System.EventHandler(this.btnPretrazi_Click);
            // 
            // cbTipMotora
            // 
            this.cbTipMotora.Enabled = false;
            this.cbTipMotora.FormattingEnabled = true;
            this.cbTipMotora.Location = new System.Drawing.Point(29, 151);
            this.cbTipMotora.Name = "cbTipMotora";
            this.cbTipMotora.Size = new System.Drawing.Size(121, 21);
            this.cbTipMotora.TabIndex = 2;
            // 
            // cbModel
            // 
            this.cbModel.Enabled = false;
            this.cbModel.FormattingEnabled = true;
            this.cbModel.Location = new System.Drawing.Point(29, 99);
            this.cbModel.Name = "cbModel";
            this.cbModel.Size = new System.Drawing.Size(121, 21);
            this.cbModel.TabIndex = 1;
            this.cbModel.SelectedIndexChanged += new System.EventHandler(this.cbModel_SelectedIndexChanged);
            // 
            // cbMarkaVozila
            // 
            this.cbMarkaVozila.FormattingEnabled = true;
            this.cbMarkaVozila.Location = new System.Drawing.Point(29, 47);
            this.cbMarkaVozila.Name = "cbMarkaVozila";
            this.cbMarkaVozila.Size = new System.Drawing.Size(121, 21);
            this.cbMarkaVozila.TabIndex = 0;
            this.cbMarkaVozila.SelectedIndexChanged += new System.EventHandler(this.cbMarkaVozila_SelectedIndexChanged);
            // 
            // gbUnesitePodatke
            // 
            this.gbUnesitePodatke.Controls.Add(this.label8);
            this.gbUnesitePodatke.Controls.Add(this.tbGodine);
            this.gbUnesitePodatke.Controls.Add(this.label3);
            this.gbUnesitePodatke.Controls.Add(this.label2);
            this.gbUnesitePodatke.Controls.Add(this.label1);
            this.gbUnesitePodatke.Controls.Add(this.tbJMBG);
            this.gbUnesitePodatke.Controls.Add(this.tbPrezime);
            this.gbUnesitePodatke.Controls.Add(this.tbIme);
            this.gbUnesitePodatke.Location = new System.Drawing.Point(55, 30);
            this.gbUnesitePodatke.Name = "gbUnesitePodatke";
            this.gbUnesitePodatke.Size = new System.Drawing.Size(205, 233);
            this.gbUnesitePodatke.TabIndex = 2;
            this.gbUnesitePodatke.TabStop = false;
            this.gbUnesitePodatke.Text = "Unesite podatke:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 200);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 13);
            this.label8.TabIndex = 8;
            this.label8.Text = "Godine:";
            // 
            // tbGodine
            // 
            this.tbGodine.Location = new System.Drawing.Point(81, 193);
            this.tbGodine.Name = "tbGodine";
            this.tbGodine.Size = new System.Drawing.Size(100, 20);
            this.tbGodine.TabIndex = 7;
            this.tbGodine.Validating += new System.ComponentModel.CancelEventHandler(this.tbGodine_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "JMBG:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Prezime:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ime:";
            // 
            // tbJMBG
            // 
            this.tbJMBG.Location = new System.Drawing.Point(81, 152);
            this.tbJMBG.Name = "tbJMBG";
            this.tbJMBG.Size = new System.Drawing.Size(100, 20);
            this.tbJMBG.TabIndex = 2;
            this.tbJMBG.Validating += new System.ComponentModel.CancelEventHandler(this.tbJMBG_Validating);
            // 
            // tbPrezime
            // 
            this.tbPrezime.Location = new System.Drawing.Point(81, 100);
            this.tbPrezime.Name = "tbPrezime";
            this.tbPrezime.Size = new System.Drawing.Size(100, 20);
            this.tbPrezime.TabIndex = 1;
            this.tbPrezime.Validating += new System.ComponentModel.CancelEventHandler(this.tbPrezime_Validating);
            // 
            // tbIme
            // 
            this.tbIme.Location = new System.Drawing.Point(81, 54);
            this.tbIme.Name = "tbIme";
            this.tbIme.Size = new System.Drawing.Size(100, 20);
            this.tbIme.TabIndex = 0;
            this.tbIme.Validating += new System.ComponentModel.CancelEventHandler(this.textBox1_Validating);
            // 
            // btnObrisi
            // 
            this.btnObrisi.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnObrisi.Location = new System.Drawing.Point(108, 298);
            this.btnObrisi.Name = "btnObrisi";
            this.btnObrisi.Size = new System.Drawing.Size(128, 30);
            this.btnObrisi.TabIndex = 3;
            this.btnObrisi.Text = "Obrisi";
            this.btnObrisi.UseVisualStyleBackColor = true;
            this.btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);
            // 
            // btnResetuj
            // 
            this.btnResetuj.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnResetuj.Location = new System.Drawing.Point(108, 351);
            this.btnResetuj.Name = "btnResetuj";
            this.btnResetuj.Size = new System.Drawing.Size(128, 30);
            this.btnResetuj.TabIndex = 4;
            this.btnResetuj.Text = "Resetuj";
            this.btnResetuj.UseVisualStyleBackColor = true;
            this.btnResetuj.Click += new System.EventHandler(this.btnResetuj_Click_1);
            // 
            // btnAzuriraj
            // 
            this.btnAzuriraj.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnAzuriraj.Location = new System.Drawing.Point(108, 405);
            this.btnAzuriraj.Name = "btnAzuriraj";
            this.btnAzuriraj.Size = new System.Drawing.Size(128, 30);
            this.btnAzuriraj.TabIndex = 5;
            this.btnAzuriraj.Text = "Zameni narudzbinu";
            this.btnAzuriraj.UseVisualStyleBackColor = true;
            this.btnAzuriraj.Click += new System.EventHandler(this.btnAzuriraj_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.informacijeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(820, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // informacijeToolStripMenuItem
            // 
            this.informacijeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.autoDeloviToolStripMenuItem,
            this.proizvodjaciAutomobilaToolStripMenuItem});
            this.informacijeToolStripMenuItem.Name = "informacijeToolStripMenuItem";
            this.informacijeToolStripMenuItem.Size = new System.Drawing.Size(82, 20);
            this.informacijeToolStripMenuItem.Text = "Informacije ";
            // 
            // autoDeloviToolStripMenuItem
            // 
            this.autoDeloviToolStripMenuItem.Name = "autoDeloviToolStripMenuItem";
            this.autoDeloviToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.autoDeloviToolStripMenuItem.Text = "Auto delovi";
            this.autoDeloviToolStripMenuItem.Click += new System.EventHandler(this.autoDeloviToolStripMenuItem_Click);
            // 
            // proizvodjaciAutomobilaToolStripMenuItem
            // 
            this.proizvodjaciAutomobilaToolStripMenuItem.Name = "proizvodjaciAutomobilaToolStripMenuItem";
            this.proizvodjaciAutomobilaToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.proizvodjaciAutomobilaToolStripMenuItem.Text = "Proizvodjaci automobila";
            this.proizvodjaciAutomobilaToolStripMenuItem.Click += new System.EventHandler(this.proizvodjaciAutomobilaToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ProdajaAutoDelova.Properties.Resources.stabilizatori_spone;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(820, 447);
            this.Controls.Add(this.btnResetuj);
            this.Controls.Add(this.btnAzuriraj);
            this.Controls.Add(this.btnObrisi);
            this.Controls.Add(this.gbUnesitePodatke);
            this.Controls.Add(this.gbKupovina);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.narudzbinaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodajaAutoDelovaDataSet)).EndInit();
            this.gbKupovina.ResumeLayout(false);
            this.gbKupovina.PerformLayout();
            this.gbUnesitePodatke.ResumeLayout(false);
            this.gbUnesitePodatke.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private ProdajaAutoDelovaDataSet prodajaAutoDelovaDataSet;
        private System.Windows.Forms.BindingSource narudzbinaBindingSource;
        private ProdajaAutoDelovaDataSetTableAdapters.NarudzbinaTableAdapter narudzbinaTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn brojnarudzbineDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jMBGDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sifraAutoDelaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumnarudzbineDataGridViewTextBoxColumn;
        private System.Windows.Forms.GroupBox gbKupovina;
        private System.Windows.Forms.ComboBox cbAutoDeo;
        private System.Windows.Forms.Button btnKupi;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.ComboBox cbTipMotora;
        private System.Windows.Forms.ComboBox cbModel;
        private System.Windows.Forms.ComboBox cbMarkaVozila;
        private System.Windows.Forms.GroupBox gbUnesitePodatke;
        private System.Windows.Forms.TextBox tbJMBG;
        private System.Windows.Forms.TextBox tbPrezime;
        private System.Windows.Forms.TextBox tbIme;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnResetuj;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAzuriraj;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbGodine;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem informacijeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoDeloviToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proizvodjaciAutomobilaToolStripMenuItem;
    }
}

