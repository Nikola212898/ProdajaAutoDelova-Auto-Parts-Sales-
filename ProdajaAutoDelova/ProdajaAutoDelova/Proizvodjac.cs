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

namespace ProdajaAutoDelova
{
    public partial class Proizvodjac : Form
    {
        SqlConnection konekcija = new SqlConnection(Konekcija.Konstring);

        public Proizvodjac()
        {
            InitializeComponent();
        }

        private void Proizvodjac_Load(object sender, EventArgs e)
        {
            puniproizvodjace();
        }

        private void puniproizvodjace()
        {
            SqlCommand komanda = new SqlCommand("SELECT DISTINCT Naziv FROM Proizvodjac", konekcija);
            try
            {
                konekcija.Open();
                SqlDataReader r = komanda.ExecuteReader();
                while (r.Read())
                {
                    comboBox1.Items.Add(r[0].ToString());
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


        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Morate odabrati proizvodjaca");
                return;
            }
            rtbProizvodjaci.Text = string.Empty;
            SqlCommand komanda = new SqlCommand("SELECT * FROM Proizvodjac WHERE Naziv= @naziv", konekcija);
            komanda.Parameters.AddWithValue("@naziv", comboBox1.SelectedItem.ToString());
            try
            {
                konekcija.Open();
                SqlDataReader r = komanda.ExecuteReader();
                while (r.Read())
                {
                    rtbProizvodjaci.Text+="Sifra proizvodjaca: " + r[0].ToString() + "\nDrzava: " + r[2].ToString() + "\nGodina osnivanja: " + r[3].ToString();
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
    }
}
