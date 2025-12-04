using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace ProdajaAutoDelova
{
    public partial class Form1 : Form
    {
        SqlConnection konekcija = new SqlConnection(Konekcija.Konstring);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'prodajaAutoDelovaDataSet.Narudzbina' table. You can move, or remove it, as needed.
            this.narudzbinaTableAdapter.Fill(this.prodajaAutoDelovaDataSet.Narudzbina);
            puniCbMarka();
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (tbIme.Text == string.Empty)
            {
                errorProvider1.SetError(tbIme, "Ime je obavezno polje!");
                tbIme.Focus();
            }
        }

        private void tbPrezime_Validating(object sender, CancelEventArgs e)
        {
            if (tbPrezime.Text == string.Empty)
            {
                errorProvider1.SetError(tbPrezime, "Polje prezime je obavezno polje!");
                tbPrezime.Focus();
            }
        }

        private void tbJMBG_Validating(object sender, CancelEventArgs e)
        {
            if (tbJMBG.Text==string.Empty)
            {
                errorProvider1.SetError(tbJMBG, "Polje JMBG je obavezno polje!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void puniCbMarka()
        {
            SqlCommand komanda = new SqlCommand("SELECT DISTINCT Naziv FROM Proizvodjac", konekcija);
            try
            {
                konekcija.Open();
                SqlDataReader r = komanda.ExecuteReader();
                while (r.Read())
                {
                    cbMarkaVozila.Items.Add(r[0].ToString());
                }
            }catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                konekcija.Close();
            }
        }
        private void puniCbModel()
        {
            if (cbMarkaVozila.SelectedIndex != -1)
            {
                SqlCommand komanda = new SqlCommand("SELECT DISTINCT Model FROM Vozilo WHERE SifraProizvodjaca= (SELECT SifraProizvodjaca FROM Proizvodjac WHERE Naziv= @naziv)", konekcija);
                komanda.Parameters.AddWithValue("@naziv", cbMarkaVozila.SelectedItem.ToString());
                try
                {
                    konekcija.Open();
                    SqlDataReader r = komanda.ExecuteReader();
                    while (r.Read())
                    {
                        cbModel.Items.Add(r[0].ToString());
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    konekcija.Close();
                }
            }
            else
            {
                errorProvider1.SetError(cbMarkaVozila, "Morate izabrati marku vozila!");
                cbMarkaVozila.Focus();
            }
        }
        private void puniCbTipMotora()
        {
            if (cbModel.SelectedIndex != -1)
            {
                SqlCommand komanda = new SqlCommand("SELECT DISTINCT TipMotora FROM Vozilo WHERE Model= @naziv", konekcija);
                komanda.Parameters.AddWithValue("@naziv", cbModel.SelectedItem.ToString());
                try
                {
                    konekcija.Open();
                    SqlDataReader r = komanda.ExecuteReader();
                    while (r.Read())
                    {
                        cbTipMotora.Items.Add(r[0].ToString());
                    }
                }catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    konekcija.Close();
                }
            }
        }

        private void punicbDelovi()
        {
            SqlCommand komanda = new SqlCommand("SELECT DISTINCT NazivAutoDela FROM AutoDeo WHERE ID_vozila= (SELECT ID_vozila FROM Vozilo WHERE Model=@model AND TipMotora=@tip)", konekcija);
            komanda.Parameters.AddWithValue("@model", cbModel.SelectedItem.ToString());
            komanda.Parameters.AddWithValue("@tip", cbTipMotora.SelectedItem.ToString());
            try
            {
                konekcija.Open();
                SqlDataReader r = komanda.ExecuteReader();
                while (r.Read())
                {
                    cbAutoDeo.Items.Add(r[0].ToString());
                }
            }catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                konekcija.Close();
            }
        }

        private void cbMarkaVozila_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbModel.Enabled = true;
            cbModel.Items.Clear();
            puniCbModel();
            cbModel.Text = string.Empty;
            cbTipMotora.Text = string.Empty;
        }

        private void cbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbTipMotora.Enabled=true;
            cbTipMotora.Items.Clear();
            puniCbTipMotora();
            cbTipMotora.Text = string.Empty;

        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            if (cbModel.SelectedIndex!=-1 && cbMarkaVozila.SelectedIndex!=-1 && cbTipMotora.SelectedIndex!= -1)
            {
                cbAutoDeo.Enabled = true;
                cbAutoDeo.Items.Clear();
                punicbDelovi();
            }else
            {
                MessageBox.Show("Morate uneti sve potrebne podatke");
            }
        }

        private void btnKupi_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbIme.Text)|| String.IsNullOrEmpty(tbPrezime.Text) || String.IsNullOrEmpty(tbJMBG.Text) || String.IsNullOrEmpty(tbGodine.Text) || cbMarkaVozila.SelectedIndex == -1 || cbModel.SelectedIndex == -1 || cbTipMotora.SelectedIndex == -1 || cbAutoDeo.SelectedIndex == -1)
            {
                MessageBox.Show("Niste uneli sve podatke");
                return;
            }
            SqlCommand komanda = new SqlCommand("DECLARE @maks INT;" +
                " SELECT @maks=ISNULL(MAX(Broj_narudzbine)+1,0) FROM Narudzbina" +
                " INSERT INTO Klijent (JMBG, Ime, Prezime, Godine) VALUES (@jmbg,@ime,@prezime,@godine)" +
                " INSERT INTO Narudzbina (Broj_narudzbine, JMBG, SifraAutoDela, Datum_narudzbine) VALUES (@maks, @jmbg, (SELECT SifraAutoDela FROM AutoDeo WHERE NazivAutoDela=@autodeo AND ID_vozila=(SELECT ID_vozila FROM Vozilo WHERE Model=@model)), GETDATE())", konekcija);
            komanda.Parameters.AddWithValue("@JMBG", tbJMBG.Text);
            komanda.Parameters.AddWithValue("@Ime", tbIme.Text);
            komanda.Parameters.AddWithValue("@Prezime", tbPrezime.Text);
            komanda.Parameters.AddWithValue("@Godine", Convert.ToInt32(tbGodine.Text));
            komanda.Parameters.AddWithValue("@autodeo", cbAutoDeo.SelectedItem.ToString());
            komanda.Parameters.AddWithValue("@model", cbModel.SelectedItem.ToString());
            try
            {
                konekcija.Open();
                komanda.ExecuteNonQuery();
                MessageBox.Show("Uspesno unet novi kupac i narudzbina!");
                this.narudzbinaTableAdapter.Fill(this.prodajaAutoDelovaDataSet.Narudzbina);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                konekcija.Close();
            }
        }

        private void tbGodine_Validating(object sender, CancelEventArgs e)
        {
            if (tbGodine.Text == string.Empty)
            {
                errorProvider1.SetError(tbGodine, "Ovo polje je obavezno!");
                tbGodine.Focus();
            }
        }

        private void btnAzuriraj_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Morate selektovati svoju narudzbinu!");
                return;
            }

            if (cbMarkaVozila.SelectedIndex == -1 || cbModel.SelectedIndex == -1 || cbTipMotora.SelectedIndex == -1 || cbAutoDeo.SelectedIndex == -1)
            {
                MessageBox.Show("Niste uneeli potrebne podatke!");
                return;
            }
            gbKupovina.Enabled = true;
            SqlCommand komanda = new SqlCommand("DECLARE @sifra INT; SELECT @sifra=SifraAutoDela FROM AutoDeo WHERE ID_vozila=(SELECT ID_vozila FROM Vozilo WHERE Model=@model AND TipMotora=@tip); " +
                "UPDATE Narudzbina SET SifraAutoDela=@sifra WHERE Broj_narudzbine=@brojn", konekcija);
            komanda.Parameters.AddWithValue("@tip", cbTipMotora.SelectedItem.ToString());
            komanda.Parameters.AddWithValue("@model", cbModel.SelectedItem.ToString());
            komanda.Parameters.AddWithValue("@brojn", Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value));
            try
            {
                konekcija.Open();
                komanda.ExecuteNonQuery();
                MessageBox.Show("Uspesno ste promenili narudzbinu");
                this.narudzbinaTableAdapter.Fill(this.prodajaAutoDelovaDataSet.Narudzbina);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                konekcija.Close();
            }
        }

        private void btnResetuj_Click_1(object sender, EventArgs e)
        {
            tbIme.Clear();
            tbPrezime.Clear();
            tbJMBG.Clear();
            tbGodine.Clear();
            cbMarkaVozila.SelectedIndex = -1;
            cbModel.SelectedIndex = -1;
            cbTipMotora.SelectedIndex = -1;
            cbAutoDeo.SelectedIndex = -1;
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Da li zelite da obrisete selektovanu kupovinu?",
                "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                    string Broj_narudzbine = selectedRow.Cells[0].Value.ToString();
                    string JMBG = selectedRow.Cells[1].Value.ToString();
                    string SifraAutoDela = selectedRow.Cells[2].Value.ToString();
                    string query = "DELETE from Narudzbina where Broj_narudzbine=@Broj_narudzbine AND JMBG=@JMBG AND SifraAutoDela=@SifraAutoDela";

                    try
                    {
                            konekcija.Open();

                            SqlCommand komanda = new SqlCommand(query, konekcija);
                            komanda.Parameters.AddWithValue("@Broj_narudzbine", Broj_narudzbine);
                            komanda.Parameters.AddWithValue("@JMBG", JMBG);
                            komanda.Parameters.AddWithValue("@SifraAutoDela", SifraAutoDela);

                            int affectedRows = komanda.ExecuteNonQuery();

                            if (affectedRows > 0)
                            {
                                MessageBox.Show("Podaci su uspesno obrisani");
                                this.narudzbinaTableAdapter.Fill(this.prodajaAutoDelovaDataSet.Narudzbina);
                            }
                            else
                            {
                                MessageBox.Show("Nije uspelo brisanje podataka.");
                            }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Greska prilikom brisanja kupovine!" + ex.Message);
                    }
                    finally
                    {
                        konekcija.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Greska pirlikom brisanja kupovine!!");
                }
            }
            else
            {
                MessageBox.Show("Morate selektovati ceo red!");
            }
        }

        private void autoDeloviToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Auto_delovi forma = new Auto_delovi();
            forma.Show();
        }

        private void proizvodjaciAutomobilaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Proizvodjac forma = new Proizvodjac();
            forma.Show();
        }
    }
}
