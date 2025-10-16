using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace form_1
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GSTORE gs = new GSTORE();
            this.Close();
            gs.Show();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

                con.Open();

                SqlCommand cmd = new SqlCommand("insert into Employees values(@Emp_Id,@Emp_Name,@Emp_address,@Emp_PhoneNo)", con);
                cmd.Parameters.AddWithValue("@Emp_Id", int.Parse(textBox4.Text));
                cmd.Parameters.AddWithValue("@Emp_Name", textBox3.Text);
                cmd.Parameters.AddWithValue("@Emp_Address", textBox2.Text);
                cmd.Parameters.AddWithValue("@Emp_PhoneNo", int.Parse(textBox1.Text));
                int rowsAffected = cmd.ExecuteNonQuery();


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
                    SqlCommand cd = new SqlCommand("select * from Employees", con);
                    SqlDataAdapter sd = new SqlDataAdapter(cd);
                    DataTable dt = new DataTable();
                    sd.Fill(dt);
                    dataGridView1.DataSource = dt;


                }
                void clearForm()
                {
                    textBox4.Text = "";
                    textBox3.Text = "";
                    textBox2.Text = "";
                    textBox1.Text = "";

                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

            }


            BindData();

            void BindData()
            {
                SqlCommand cd = new SqlCommand("select * from Employees", con);
                SqlDataAdapter sd = new SqlDataAdapter(cd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {
                con.Open();
                SqlCommand cd = new SqlCommand("delete  from Employees where Emp_Id like @Emp_Id", con);
                cd.Parameters.AddWithValue("@Emp_Id", int.Parse(textBox4.Text));
                cd.ExecuteNonQuery();
                MessageBox.Show("Delete Successfully");
                con.Close();
                
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

            }
            bindData();
            void bindData()
            {
                SqlCommand cd = new SqlCommand("select * from Employees where Emp_Id=@Emp_Id", con);
                cd.Parameters.AddWithValue("@Emp_Id", int.Parse(textBox4.Text));
                SqlDataAdapter sd = new SqlDataAdapter(cd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;
            }

        }
    }
}
