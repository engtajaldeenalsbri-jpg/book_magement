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
    public partial class FRM_CAT : Form
    {
        //var for sqlcon
        SqlConnection con = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        public FRM_CAT()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuMaterialTextbox1_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            if(TXT_CAT.Text!= "")
            {
                con=new SqlConnection(con.ConnectionString=(@"Server=DESKTOP-4Q6UNLA;DataBase=taj_aldeen;Integrated Security=true"));
                con.Open();
                cmd.Connection=con;
                cmd.CommandText="INSERT INTO TBCAT (CAT) VALUES (@CAT)";
                cmd.Parameters.AddWithValue("@CAT", TXT_CAT.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Form frm_add= new FRM_DIADD();
                frm_add.Show();
            }
          else
            {
                MessageBox.Show("اكتب اسم الصنف اولا");
            }
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}



/*try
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
            }*/
