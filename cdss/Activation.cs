using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace cdss
{
    public partial class Activation : Form
    {
        public Activation()
        {
            InitializeComponent();
        }
        string getpassword;
        string regPath;
        public static string p_name;
        public Activation(String passname, String path)
        {
            InitializeComponent();
            getpassword = passname;
            regPath = path;
        }
        public bool passwordEntry(String originalPass, String pass)
        {
            if (originalPass == pass)
            {
                RegistryKey regkey = Registry.CurrentUser;
                regkey = regkey.CreateSubKey(regPath); //path

                if (regkey != null)
                {
                    regkey.SetValue("Password", pass); //Value Name,Value Data
                }
                return true;
            }
            else
                return false;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Insert Product Key!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                textBox1.Select();
            }
            else
            {
                //if password true then send true			
                bool value = passwordEntry(getpassword, textBox1.Text);
                if (value == true)
                {
                    MessageBox.Show("Thank you for Activation! "+p_name+" is Activate for This PC", "Activation Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    this.button3.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Product Key is not valid! Please Enter a valid Product Key", "Invalid Key", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    textBox1.Select();
                    textBox1.Text = "";
                }
                //----------------------------------------------		
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Select();
            txt_pid.Text = GPID.Value().ToString();
            txt_p_name.Text = p_name;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("http://coredeveloper.me.pn/");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(txt_pid.Text);
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 obj = new Form2();
            obj.ShowDialog();
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(txt_p_name.Text);
        }
    }
}
