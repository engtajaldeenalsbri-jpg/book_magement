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

namespace book_magement
{
    public partial class FRM_ADD : Form
    {
        //far for sql
        SqlConnection con = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        List<String> list = new List<String>();
        public FRM_ADD()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {

        }

        private void close_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuMaterialTextbox1_OnValueChanged(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm_cat = new FRM_CAT();
            bunifuTransition1.ShowSync(frm_cat);
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                con.ConnectionString=(@"Server=DESKTOP-4Q6UNLA;DataBase=taj_aldeen;Integrated Security=true");
                cmd.Connection=con;
                con.Open();
                cmd.CommandText="SELECT CAT FROM TBCAT";
                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(Convert.ToString(rd[2]));
                }
                int i = 0;
                while (i<list.LongCount())
                {
                    comboBox1.Items.Add(list[i]);
                    i=i+1;
                }
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
