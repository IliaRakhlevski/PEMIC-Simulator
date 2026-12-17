using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Simulator
{
    // class describing dialog box "Events"
    public partial class Events : Form
    {
        // pointer to parent main frame form
        public MainFrame mainFrame;

        public Events()
        {
            InitializeComponent();
        }

        // function checks if pressed chereckter is digit
        void KeyPressCheck(KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        // some initializations by loading of this form
        // set deafault values and length of text boxes
        private void Events_Load(object sender, EventArgs e)
        {
            textBox1stInt.MaxLength = 3;
            textBox2ndInt.MaxLength = 3;
            textBox3rdInt.MaxLength = 3;
            textBox4thInt.MaxLength = 3;

            textBoxPort0.MaxLength = 3;
            textBoxPort1.MaxLength = 3;
            textBoxPort2.MaxLength = 3;
            textBoxPort3.MaxLength = 3;

            textBox1stInt.Text = "0";
            textBox2ndInt.Text = "0";
            textBox3rdInt.Text = "0";
            textBox4thInt.Text = "0";

            textBoxPort0.Text = "0";
            textBoxPort1.Text = "0";
            textBoxPort2.Text = "0";
            textBoxPort3.Text = "0";
        }

        // clicking on OK button - get data, set by user,
        // and put it in variabkes of main form object
        private void buttonOK_Click(object sender, EventArgs e)
        {
            mainFrame.b_int1 = checkBox1stInt.Checked;
            mainFrame.b_int2 = checkBox2ndInt.Checked;
            mainFrame.b_int3 = checkBox3rdInt.Checked;
            mainFrame.b_int4 = checkBox4thInt.Checked;

            mainFrame.b_port0 = checkBoxPort0.Checked;
            mainFrame.b_port1 = checkBoxPort1.Checked;
            mainFrame.b_port2 = checkBoxPort2.Checked;
            mainFrame.b_port3 = checkBoxPort3.Checked;

            mainFrame.int1 = (byte)Convert.ToByte(textBox1stInt.Text);
            mainFrame.int2 = (byte)Convert.ToByte(textBox2ndInt.Text);
            mainFrame.int3 = (byte)Convert.ToByte(textBox3rdInt.Text);
            mainFrame.int4 = (byte)Convert.ToByte(textBox4thInt.Text);

            mainFrame.port0 = (byte)Convert.ToByte(textBoxPort0.Text);
            mainFrame.port1 = (byte)Convert.ToByte(textBoxPort1.Text);
            mainFrame.port2 = (byte)Convert.ToByte(textBoxPort2.Text);
            mainFrame.port3 = (byte)Convert.ToByte(textBoxPort3.Text);

            // close the form
            Close();
        }

        // check pressed charackter - must be digit
        private void textBox1stInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        // check string in text bos by loosing focus
        // string must present number 0-255
        private void textBox1stInt_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBox1stInt.Text);
            if (code > 255)
            {
                textBox1stInt.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox2ndInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBox2ndInt_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBox2ndInt.Text);
            if (code > 255)
            {
                textBox2ndInt.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox3rdInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBox3rdInt_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBox3rdInt.Text);
            if (code > 255)
            {
                textBox3rdInt.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox4thInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBox4thInt_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBox4thInt.Text);
            if (code > 255)
            {
                textBox4thInt.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        

        private void textBoxPort0_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBoxPort0_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBoxPort0.Text);
            if (code > 255)
            {
                textBoxPort0.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxPort1_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBoxPort1_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBoxPort1.Text);
            if (code > 255)
            {
                textBoxPort1.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxPort2_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBoxPort2_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBoxPort2.Text);
            if (code > 255)
            {
                textBoxPort2.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxPort3_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressCheck(e);
        }

        private void textBoxPort3_Leave(object sender, EventArgs e)
        {
            ushort code = Convert.ToUInt16(textBoxPort3.Text);
            if (code > 255)
            {
                textBoxPort3.Text = "0";
                MessageBox.Show("Interrupt code can be 0 - 255", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
