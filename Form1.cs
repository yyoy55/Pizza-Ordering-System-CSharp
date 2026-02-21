using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Porject
{
    public partial class PizzaPorject : Form
    {
        public PizzaPorject()
        {
            InitializeComponent();
        }

        private void rbsmall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbsmall.Checked)
            {
                Lbsizechoice.Text=rbsmall.Text;
                UpdateTotalPrice();
            }
        }

        private void rbmeduim_CheckedChanged(object sender, EventArgs e)
        {
            if (rbmeduim.Checked)
            {
                Lbsizechoice.Text = rbmeduim.Text;
                UpdateTotalPrice();
            }
        }

        private void rblarge_CheckedChanged(object sender, EventArgs e)
        {
            if (rblarge.Checked)
            {
                Lbsizechoice.Text = rblarge.Text;
                UpdateTotalPrice();
            }
        }

        private void UpdateToppings()
        {
            List<string> ListTopping = new List<string>();

            if(chkExtraChees.Checked)
                ListTopping.Add(chkExtraChees.Text);

            if(chkMushrooms.Checked)
                ListTopping.Add(chkMushrooms.Text);

            if(chkTomatoes.Checked)
                ListTopping.Add(chkTomatoes.Text);

            if(chkOnion.Checked)
                ListTopping.Add(chkOnion.Text);

            if(chkOlives.Checked)
                ListTopping.Add(chkOlives.Text);

            if(chkGreenPeppers.Checked)
                ListTopping.Add(chkGreenPeppers.Text);

            LbTopping1.Text=string.Join(",", ListTopping);
        }


       
       
        private void UpdateTotalPrice()
        {
            decimal TotalPrice = 0;

            if (rbsmall.Checked)
                TotalPrice += Convert.ToDecimal(rbsmall.Tag);
            if(rbmeduim.Checked)
                TotalPrice += Convert.ToDecimal(rbmeduim.Tag);
            if(rblarge.Checked)
                TotalPrice += Convert.ToDecimal(rblarge.Tag);
            if (chkExtraChees.Checked)
                TotalPrice += Convert.ToDecimal(chkExtraChees.Tag);
            if (chkMushrooms.Checked)
                TotalPrice += Convert.ToDecimal(chkMushrooms.Tag);
            if (chkTomatoes.Checked)
                TotalPrice += Convert.ToDecimal(chkTomatoes.Tag);
            if (chkOnion.Checked)
                TotalPrice += Convert.ToDecimal(chkOnion.Tag);
            if (chkOlives.Checked)
                TotalPrice += Convert.ToDecimal(chkOlives.Tag);
            if (chkGreenPeppers.Checked)
                TotalPrice += Convert.ToDecimal(chkGreenPeppers.Tag);
            if(rbThin.Checked)
                TotalPrice += Convert.ToDecimal(rbThin.Tag);
            if(rbThick.Checked)
                TotalPrice += Convert.ToDecimal(rbThick.Tag);

            TotalPrice *= numericUpDown1.Value;

            LbTotalPrice.Text = ("$" + TotalPrice.ToString());
        }




        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            if (rbThin.Checked)
            {
                LBcrust.Text = rbThin.Text;
                UpdateTotalPrice();
            }
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            if (rbThick.Checked)
            {
                LBcrust.Text = rbThick.Text;
                UpdateTotalPrice();
            }
        }

        private void rbeatin_CheckedChanged(object sender, EventArgs e)
        {
            if(rbeatin.Checked)
                LBwheretoeat.Text = rbeatin.Text;
        }

        private void rbTakeout_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTakeout.Checked)
                LBwheretoeat.Text = rbTakeout.Text;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully");
                gbSize.Enabled = false;
                gbCrust.Enabled = false;
                gbTopping.Enabled = false;
                gbWheretoeate.Enabled = false;


            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {

            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            gbTopping.Enabled = true;
            gbWheretoeate.Enabled = true;

            rbsmall.Checked = true;
            rbmeduim.Checked = false;
            rblarge.Checked = false;

            rbThin.Checked = false;
            rbThick.Checked = false;
            
            chkExtraChees.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatoes.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkGreenPeppers.Checked = false;

            rbeatin.Checked = false;
            rbTakeout.Checked = false;

            LBcrust.Text = "";
            LBwheretoeat.Text = "";
            numericUpDown1.Value = 1;

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if(numericUpDown1.Value>0)
            {
                UpdateTotalPrice();
            }
        }

       
    }
}
