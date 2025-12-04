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
    public partial class Auto_delovi : Form
    {
        SqlConnection konekcija = new SqlConnection(Konekcija.Konstring);
        public Auto_delovi()
        {
            InitializeComponent();
        }

        private void Auto_delovi_Load(object sender, EventArgs e)
        {
            SqlCommand komanda = new SqlCommand("SELECT DISTINCT NazivAutoDela, VrstaAutoDela, Opis FROM AutoDeo", konekcija);
            try
            {
                konekcija.Open();
                SqlDataReader r = komanda.ExecuteReader();
                while (r.Read())
                {
                    richTextBox1.AppendText("Naziv auto dela: " + r[0].ToString() + "\nVrsta auto dela: " + r[2].ToString() + "\nOpis: " + r[2].ToString()+"\n\n");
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
