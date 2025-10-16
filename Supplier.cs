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
    public partial class Supplier: Form
    {
        public Supplier()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GSTORE gs = new GSTORE();
            this.Close();
            gs.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-DQNVCRR;Initial Catalog=General;Integrated Security=True;");
            {

            }


            BindData();

            void BindData()
            {
                SqlCommand cd = new SqlCommand("select * from Supplier ", con);
                SqlDataAdapter sd = new SqlDataAdapter(cd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView14.DataSource = dt;


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddSupplier gs = new AddSupplier();
            this.Close();
            gs.Show();
        }
    }
}
