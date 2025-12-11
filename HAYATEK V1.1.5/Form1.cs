using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HAYATEK_V1._1._5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        User user = new User();
        private void label1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblreg.Visible = false;
            lblsesion.Visible = false;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            user.Register(textname.Text, textlastname.Text, textuserR.Text, textPass.Text);
            lblreg.Visible = true;
            textlastname.Clear();
            textuserR.Clear();
            textPass.Clear();
            textname.Clear();


        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void lblsesion_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var validate = user.login(textUser.Text, texpass.Text);
            if(textUser.Text != "" && texpass.Text != "")
            {
                if (validate)
                {    
                    this.Hide();
                    Application application = new Application();
                    application.Show();
                    application.FormClosed += Closeform;
                }
                else lblsesion.Visible = true;
            }
            else lblsesion.Visible = true;
        }
        private void Closeform(object sender, FormClosedEventArgs e)
        {
            this.Show();
            lblreg.Visible = false;
            lblsesion.Visible = false;
            texpass.Text = "";
            textUser.Text = "";
            textUser.Focus();

        }
    }
}
