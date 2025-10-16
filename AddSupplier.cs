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
    public partial class AddSupplier : Form
    {
        public AddSupplier()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Supplier cc = new Supplier();
            this.Close();
            cc.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

            }


            BindData();

            void BindData()
            {
                SqlCommand cd = new SqlCommand("select * from Sup ", con);
                SqlDataAdapter sd = new SqlDataAdapter(cd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

                con.Open();

                SqlCommand ced = new SqlCommand("insert into Sup values(@Supplier_id,@Supplier_Name,@Supplier_Address,@Supplier_PhoneNo)", con);
                ced.Parameters.AddWithValue("@Supplier_id", int.Parse(pid.Text));
                ced.Parameters.AddWithValue("@Supplier_Name", pname.Text);
                ced.Parameters.AddWithValue("@Supplier_Address", pprice.Text);
                ced.Parameters.AddWithValue("@Supplier_PhoneNo", int.Parse(pqty.Text));

                ced.ExecuteNonQuery();
                MessageBox.Show("Successfully Added");
                con.Close();
            
            
            
            
            }
        }
    }
}
