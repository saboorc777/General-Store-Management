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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace form_1
{
    public partial class ADDP: Form
    {
        public ADDP()
        {
            InitializeComponent();
        }

        private void ADDP_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_addp_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;") ;
            {

                con.Open();

                SqlCommand cmd = new SqlCommand("insert into PRODUCTS values(@P_name,@P_id,@P_price,@P_quantity)", con);
                cmd.Parameters.AddWithValue("@P_name", pname.Text);
                cmd.Parameters.AddWithValue("@P_id", int.Parse(pid.Text));
                cmd.Parameters.AddWithValue("@P_price", int.Parse(pprice.Text));
                cmd.Parameters.AddWithValue("@P_quantity", int.Parse(pqty.Text));
                int rowsAffected= cmd.ExecuteNonQuery();
                

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Successfully Inserted");
                }
                else
                {
                    MessageBox.Show("Please Enter Correct Data");
                }
                    clearForm();
                con.Close();
                BindData();
               
                void BindData()
                {
                    SqlCommand cd = new SqlCommand("select * from PRODUCTS",con);
                    SqlDataAdapter sd = new SqlDataAdapter(cd);
                    DataTable dt = new DataTable();
                    sd.Fill(dt);
                    dataGridView1.DataSource = dt;
                   

                }
                void clearForm()
                {
                    pname.Text = "";
                    pid.Text = "";
                    pprice.Text = "";
                    pqty.Text = "";

                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            GSTORE gs = new GSTORE();
            this.Close();
            gs.Show();

        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_show_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

            }

                
                BindData();

            void BindData()
            {
                SqlCommand cd = new SqlCommand("select * from PRODUCTS", con);
                SqlDataAdapter sd = new SqlDataAdapter(cd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;


            }
        }

        private void btn_sell_Click(object sender, EventArgs e)
        {
            Salep ss = new Salep();
            this.Close();
            ss.Show();

        }
    }
}
