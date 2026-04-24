using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bustamante_IT201WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        // fields used by the sample computation methods
        private int qty = 0;
        private double price = 0.0;
        private double discount_amt = 0.0;
        private double discounted_amt = 0.0;
        private string[] itemPrices;
        // arrays populated at runtime to reference designer-created controls
        private System.Windows.Forms.PictureBox[] itemPictureBoxes;
        private System.Windows.Forms.Label[] nameLabels;
        private System.Windows.Forms.Button[] numButtons;

        public Form1()
        {
            InitializeComponent();
            // initialize item prices matching the book sample
            itemPrices = new string[] {
                "89.50","101.50","100.50","111.50","120.50",
                "90.50","101.50","123.50","188.00","680.50",
                "199.50","99.00","190.50","121.50","599.50",
                "91.50","81.50","71.50","211.50","576.00"
            };
            // populate arrays that reference the explicit controls created by the designer
            this.itemPictureBoxes = new System.Windows.Forms.PictureBox[] {
                this.pictureBox1,this.pictureBox2,this.pictureBox3,this.pictureBox4,this.pictureBox5,
                this.pictureBox6,this.pictureBox7,this.pictureBox8,this.pictureBox9,this.pictureBox10,
                this.pictureBox11,this.pictureBox12,this.pictureBox13,this.pictureBox14,this.pictureBox15,
                this.pictureBox16,this.pictureBox17,this.pictureBox18,this.pictureBox19,this.pictureBox20
            };

            this.nameLabels = new System.Windows.Forms.Label[] {
                this.name1lbl,this.name2lbl,this.name3lbl,this.name4lbl,this.name5lbl,
                this.name6lbl,this.name7lbl,this.name8lbl,this.name9lbl,this.name10lbl,
                this.name11lbl,this.name12lbl,this.name13lbl,this.name14lbl,this.name15lbl,
                this.name16lbl,this.name17lbl,this.name18lbl,this.name19lbl,this.name20lbl
            };

            this.numButtons = new System.Windows.Forms.Button[] {
                this.button0,this.button1,this.button2,this.button3,this.button4,
                this.button5,this.button6,this.button7,this.button8,this.button9
            };

            // ensure name labels exist and set default names if present
            if (this.nameLabels != null)
            {
                for (int i = 0; i < this.nameLabels.Length && i < itemPrices.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(this.nameLabels[i].Text))
                        this.nameLabels[i].Text = "Item " + (i + 1).ToString();
                }
            }
        }

        // Function method for clearing the quantity textbox and placing the cursor inside it
        private void quantityTxtbox()
        {
            if (this.quantitytxtbox != null)
            {
                this.quantitytxtbox.Clear();
                this.quantitytxtbox.Focus();
            }
        }

        // Function method for converting quantity and price input from a string to a numeric value
        private void quantity_price_Convert()
        {
            // safe parsing with defaults; will throw to caller if invalid
            qty = 0;
            price = 0.0;
            if (this.quantitytxtbox != null)
            {
                int.TryParse(this.quantitytxtbox.Text, out qty);
            }
            if (this.pricetextbox != null)
            {
                double.TryParse(this.pricetextbox.Text, out price);
            }
        }

        // Function method for the formula needed in the program's computations
        private void computation_Formula_and_DisplayData()
        {
            // compute totals
            discounted_amt = (qty * price) - discount_amt;

            if (this.discounttxtbox != null)
            {
                this.discounttxtbox.Text = discount_amt.ToString("N2");
            }
            if (this.discountedtxtbox != null)
            {
                this.discountedtxtbox.Text = discounted_amt.ToString("N2");
            }
        }

        // Function with a return value for the item name and price textboxes
        public void price_item_TextValue(string itemname, string priceText)
        {
            if (this.itemnametxtbox != null)
            {
                this.itemnametxtbox.Text = itemname;
            }
            if (this.pricetextbox != null)
            {
                this.pricetextbox.Text = priceText;
            }
        }

        // Shared click handler for item picture boxes
        private void itemPictureBox_Click(object sender, EventArgs e)
        {
            var pb = sender as PictureBox;
            if (pb == null) return;
            if (pb.Tag is int idx && idx >= 0 && idx < itemPrices.Length)
            {
                string name = (this.nameLabels != null && this.nameLabels.Length > idx) ? this.nameLabels[idx].Text : "Item " + (idx + 1);
                price_item_TextValue(name, itemPrices[idx]);
                quantityTxtbox();
            }
        }

        // Numeric keypad button click
        private void numButton_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null || this.quantitytxtbox == null) return;
            if (b.Tag is int digit)
            {
                this.quantitytxtbox.Text = this.quantitytxtbox.Text + digit.ToString();
            }
        }

        // ENTER button — compute change using cash rendered
        private void enterButton_Click(object sender, EventArgs e)
        {
            if (this.cashRenderedtxtbox == null || this.changetxtbox == null) return;
            if (!double.TryParse(this.cashRenderedtxtbox.Text, out double cash))
            {
                MessageBox.Show("Invalid cash amount");
                return;
            }
            double change = cash - discounted_amt;
            this.changetxtbox.Text = change.ToString("N2");
        }

        private void seniorRbtn_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
                // uncheck others
                this.discCardRbtn.Checked = false;
                this.employeeRbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void discCardRbtn_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
                this.seniorRbtn.Checked = false;
                this.employeeRbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void employeeRbtn_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.15;
                computation_Formula_and_DisplayData();
                this.seniorRbtn.Checked = false;
                this.discCardRbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
