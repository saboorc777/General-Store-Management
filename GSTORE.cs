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
    public partial class GSTORE: Form
    {
        public GSTORE()
        {
            InitializeComponent();
        }

        private void products_Click(object sender, EventArgs e)
        {
            ADDP adp = new ADDP();
            this.Close();
            adp.Show();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Employees ep = new Employees();
            this.Close();
            ep.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Order os = new Order();
            this.Close();
            os.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Supplier cs = new Supplier();
            this.Close();
            cs.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Payments ps = new Payments();
            this.Close();
            ps.Show();
            
        }
    }
}
