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
namespace form_1
{
    public partial class Salep: Form
    {
        public Salep()
        {
            InitializeComponent();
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

        private void btn_back_Click(object sender, EventArgs e)
        {
            ADDP ad = new ADDP();
            this.Close();
            ad.Show();
        }

        private void btn_sell_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {
                con.Open();



                SqlCommand cd = new SqlCommand("UPDATE PRODUCTS SET P_Quantity = P_Quantity-@P_quantity where P_id like @P_id", con);
                cd.Parameters.AddWithValue("@P_id", int.Parse(pid.Text));
                
               cd.Parameters.AddWithValue("@P_quantity", int.Parse(textBox1.Text));
                SqlCommand se = new SqlCommand(" INSERT INTO order1(Order_No,P_id,P_quantity,Payment_amount,Supplier_id) VALUES(@Order_No,@P_id,@P_quantity,@Payment_amount,@Supplier_id)", con);
                se.Parameters.AddWithValue("@Order_No", int.Parse(textBox3.Text));
                se.Parameters.AddWithValue("@P_id", int.Parse(pid.Text));
                se.Parameters.AddWithValue("@P_quantity", int.Parse(textBox1.Text));
                se.Parameters.AddWithValue("@Payment_amount", int.Parse(textBox5.Text));
                se.Parameters.AddWithValue("@Supplier_id", int.Parse(textBox2.Text));


                SqlCommand sr = new SqlCommand("INSERT INTO Payment(Pay_Methood,Pay_Amount,Order_No) VALUES(@Pay_Methood,@Pay_Amount,@Order_No)",con);
                sr.Parameters.AddWithValue("@Pay_Methood", textBox4.Text);
                sr.Parameters.AddWithValue("@Pay_Amount", int.Parse(textBox5.Text));
                sr.Parameters.AddWithValue("@Order_No", int.Parse(textBox3.Text));

                SqlCommand vs = new SqlCommand("INSERT INTO Supplier(S_id,Order_No) VALUES(@S_id,@Order_No)", con);
                vs.Parameters.AddWithValue("@S_id", int.Parse(textBox2.Text));
                vs.Parameters.AddWithValue("@Order_No", int.Parse(textBox3.Text));


                vs.ExecuteNonQuery();
                sr.ExecuteNonQuery();
                cd.ExecuteNonQuery();
                se.ExecuteNonQuery();
                MessageBox.Show("Sold Successfully");


                con.Close();
            }
        }
    }
}
