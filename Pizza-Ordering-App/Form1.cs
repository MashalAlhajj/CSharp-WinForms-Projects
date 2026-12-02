using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int CalculatTotoalprice()
        {
            int pric = 0;


            if (rdsmall.Checked)
            {
                pric += 5;

            }
            if (rdmedium.Checked)
            {
                pric += 10;

            }
            if (rblarge.Checked)
            {
                pric += 15;

            }

            if (rbCrusttypethick.Checked)
            {
                pric += 10;
            }
            if (rbCrusttypethick.Checked)
            {
                pric += 20;
            }
            if (chkMashroom.Checked)
            {
                pric += 5;
            }
            if (chkcheese.Checked)
            {
                pric += 5;
            }
            if (chkperppers.Checked)
            {
                pric += 5;
            }
            if (chktomatoes.Checked)
            {
                pric += 5;
            }
            if (chkonion.Checked)
            {
                pric += 5;
            }
            if (chkOiles.Checked)
            {
                pric += 5;
            }

            if (rbEatIn.Checked)
            {
                pric += 5;
            }
            if (rdEatOut.Checked)
            {
                pric += 0;
            }

            return pric;
        }

        private void rdsmall_CheckedChanged(object sender, EventArgs e)
        {
            labelResulsize.Text = "Small";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());
        }

        private void rdmedium_CheckedChanged(object sender, EventArgs e)
        {
            labelResulsize.Text = "Medium";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void rblarge_CheckedChanged(object sender, EventArgs e)
        {
            labelResulsize.Text = "Large";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }
        string GetSelectedToppings()
        {
            string toppings = "";

            if (chkMashroom.Checked)
            {
                toppings += "Mashrooms,";
            }
            if (chkcheese.Checked)
            {
                toppings += "Extra Cheese,";
            }
            if (chkperppers.Checked)
            {
                toppings += "Green Perrpers,";
            }
            if (chktomatoes.Checked)
            {
                toppings += "Tometomes,";
            }
            if (chkonion.Checked)
            {
                toppings += "Onion,";
            }
            if (chkOiles.Checked)
            {
                toppings += "Olives,";
            }
            return toppings;
        }

        private void chkcheese_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void chkonion_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void chkMashroom_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void chkOiles_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void chktomatoes_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void chkperppers_CheckedChanged(object sender, EventArgs e)
        {
            label1ReusltTopping.Text = GetSelectedToppings();
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());


        }

        private void rbCrusttype_CheckedChanged(object sender, EventArgs e)
        {
            lbResultCrust.Text = "Thin";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void rbcrust2_CheckedChanged(object sender, EventArgs e)
        {
            lbResultCrust.Text = "Thick";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            lbResultwheretoeat.Text = "Eat In";
            lbResultTotoalprice.Text = "$" + Convert.ToString(CalculatTotoalprice());

        }

        private void rdEatOut_CheckedChanged(object sender, EventArgs e)
        {
            lbResultwheretoeat.Text = "Take Out";
            lbResultTotoalprice.Text ="$"+ Convert.ToString(CalculatTotoalprice());

        }

        private void butOrder_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure?", "ConFirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("User SccessFULLY");
            }

        }

        private void butRest_Click(object sender, EventArgs e)
        {


          
            if (MessageBox.Show("Are You Sure?", "ConFirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                lbResultwheretoeat.Text = "";
                lbResultCrust.Text = "";
                label1ReusltTopping.Text = "$ 0 ";
                labelResulsize.Text = "";
            }




        }
    }
}