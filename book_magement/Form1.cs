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
    public partial class Form1 : Form


    {// var for sqlcon
        //SqlConnection cn = new SqlConnection(@"Server=DESKTOP-4Q6UNLA;DataBase=taj_aldeen;Integrated Security=true");
        //SqlCommand cmd;
        //SqlDataReader dr;
        SqlConnection con = new SqlConnection();
        SqlDataAdapter da = new SqlDataAdapter();
       

        int move;
        int movx;
        int movy;
        public Form1()
        {
            InitializeComponent();
        }

        private void doubleBitmapControl1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            Environment.Exit(1);//للخروج من التطبيق
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bunifuImageButton1_Click_1(object sender, EventArgs e)
        {
            WindowState=FormWindowState.Minimized;//تصغير الشاشه
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            if (WindowState==FormWindowState.Normal)
            {
                WindowState=FormWindowState.Maximized; // تكبيرا لشاشه
            }
            else
            {
                WindowState=FormWindowState.Normal;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            move=1;
            movx=e.X;
            movy=e.Y;
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            move=0;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if(move==1)
            {
                this.SetDesktopLocation(MousePosition.X-movx, MousePosition.Y-movy);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            con.ConnectionString=(@"Server=DESKTOP-4Q6UNLA;DataBase=taj_aldeen;Integrated Security=true");
            var sql = "SELECT ID,TITLE,AUTHER,PRICE,CAT FROM DBBOOK";
            da=new SqlDataAdapter(sql, con);
            da.Fill(dt);
            dataGridView1.DataSource=dt;
            dataGridView1.Columns[0].HeaderText="التسلسل";
            dataGridView1.Columns[1].HeaderText="العنوان";
            dataGridView1.Columns[2].HeaderText="الكاتب";
            dataGridView1.Columns[3].HeaderText="السعر";
            dataGridView1.Columns[4].HeaderText="التقييم";
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            Form frm_add = new FRM_ADD();
            bunifuTransition1.ShowSync(frm_add);
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {
            Form frm_diadd = new FRM_DIADD();
            frm_diadd.Show();
        }
    }
}
