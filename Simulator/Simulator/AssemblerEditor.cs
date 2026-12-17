using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.IO;

namespace Simulator
{
    // class describing 'Assembly Editor'
    public partial class AssemblerEditor : Form
    {
        int ScreenWidth, ScreenHeight;
        public List<AssemblerLine> compiledProgram;   //  program after compilation
        public bool IfMustBeLoaded;                   //  indicates if compiled program must be loaded to 
                                                      //  be run
        public  UInt16 StartAddress;                  // start address of running
        string current_file;                          // name of file (path), containing current editted assembly code
        bool IfChanged;                               // if code has been changed

        public AssemblerEditor()
        {
            InitializeComponent();
        }

        // this function is invoked by loading of this form
        private void AssemblerEditor_Load(object sender, EventArgs e)
        {

            // set bounds of editor and its element
            ScreenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            ScreenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            this.SetBounds(0, 0, ScreenWidth / 2, ScreenHeight);

            Rectangle clRect = this.ClientRectangle;

            textBoxCode.SetBounds(2, menuStripAssEdit.Height + 5, 
                 clRect.Width - 4, clRect.Height / 6 * 4);

            labelOut.SetBounds(2, 15 + textBoxCode.Bottom, 
                            labelOut.Width, labelOut.Height);

            listBoxOutput.SetBounds(2, labelOut.Location.Y + labelOut.Height + 2,
                                       clRect.Width - 4, clRect.Height / 6);
              

            buttonCompile.SetBounds(2, clRect.Height - buttonCompile.Height - 5,
                                    buttonCompile.Width, buttonCompile.Height);


            buttonClose.SetBounds(buttonCompile.Location.X + buttonCompile.Width + 4,
                                  clRect.Height - buttonCompile.Height - 5,
                                  buttonClose.Width, buttonClose.Height);

            IfChanged=IfMustBeLoaded = false;
            current_file = "";

        }

        // clicking on "Compile" button,
        // compiles current assembly code is contained in editor
        private void buttonCompile_Click(object sender, EventArgs e)
        {
            textBoxCode.Select(0, 0);
            compiledProgram = Compiler.CompileProgram(textBoxCode.Text);
            StartAddress = Compiler.StartAddress;
            string s = Compiler.AllErrors;
            listBoxOutput.Items.Clear();
            if (Compiler.AllErrors == "")  // no compilation errors
            {
                listBoxOutput.Items.Add("Compilation succeeded");
            }
            else  // compilation errors
            {
          
                char[] delimiterChars = {'\n' };
                string[] lines = Compiler.AllErrors.Split(delimiterChars);
                foreach (string st in lines)
                {
                    if (st == "") continue;
                    listBoxOutput.Items.Add(st);
                
                }
            }
        }


        // clicking on "Run" menu item
        private void runToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Compiler.AllErrors == "")
                             IfMustBeLoaded = true;
            Close();
        }

        // clicking on "Close" - close button
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // clicking on output list box: choose some compilation error
        // and it will be found in assembly code text
        private void listBoxOutput_Click(object sender, EventArgs e)
        {
            string st = listBoxOutput.SelectedItem.ToString();
            int f = st.IndexOf("'");
            if (f < 0) return;
            int sec = st.IndexOf("'", f + 1);
            if (sec < 0) return;
            string com = st.Substring(f + 1, sec - f - 1);

            if (com.Length > 0)
            {
                int ind = textBoxCode.Text.IndexOf(com, 0);
                if(ind >= 0)
                textBoxCode.Select(ind, com.Length);
            }
        }

        // saving editted assembly code in file,
        // invoke dialog box for choosing file name and save it
        // in this file
        void SaveFile()
        {
            // create and open dialog box for choosing file name (and path)
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.DefaultExt = "asm";
            saveDialog.AddExtension = true;
            if (current_file == "")
                saveDialog.FileName = "Program";
            else
                saveDialog.FileName = current_file;

            saveDialog.OverwritePrompt = true;
            saveDialog.Title = "Save Program";
            saveDialog.ValidateNames = true;

            DialogResult dr = saveDialog.ShowDialog();

            if (dr == DialogResult.OK)
            {
                // write code into file
                using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                {
                    writer.Write(textBoxCode.Text);
                    writer.Close();
                }
            }
        }


        // clicking on "Save" menu item
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
            IfChanged = false;
        }

        // clicking on "Load" menu item
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // create and open dialog box for choosing
            // loadd file
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Assembler files (*.asm)|*.asm";
            openFile.Title = "Open File";

            DialogResult dr = openFile.ShowDialog();

            if (dr == DialogResult.OK)
            {
                // load code from file into editor
                using (StreamReader reader = new StreamReader(openFile.FileName))
                {
                    textBoxCode.Text = reader.ReadToEnd();
                    reader.Close();
                    current_file = openFile.FileName;
                    IfChanged = false;
                }
                
            }

        }

        // if were made some changes ask the user if he/she wants this 
        // changes to be saved
        void SaveChanges()
        {
            // code belongs to some file 
            if (current_file != "" && IfChanged)
            {
                DialogResult dr = MessageBox.Show("Do you want to save your changes?", "Save Changes",
                     MessageBoxButtons.YesNo , MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    // write changes into file
                    using (StreamWriter writer = new StreamWriter(current_file))
                    {
                        writer.Write(textBoxCode.Text);
                        writer.Close();
                    }
                }
            }
            // code doesn't belong to any file 
            else if (current_file == "" && IfChanged)
            {
                DialogResult dr = MessageBox.Show("Do you want to save your changes?", "Save Changes",
                       MessageBoxButtons.YesNo , MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    // invoke dialog box for choosing file name
                    // and save it
                    SaveFile();
                }
            }
        }

        // clicking on "New" menu item - clear current assembly code 
        // (with option of its saving) for creating new code
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveChanges();
            textBoxCode.Clear();
            current_file = "";
            IfChanged = false;
        }

        // if were changed assembly code in code text box
        // remember it in variable 'IfChanged'
        private void textBoxCode_TextChanged(object sender, EventArgs e)
        {
            IfChanged = true;
        }

        // close editor form  -  save changes (if were made)
        private void AssemblerEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveChanges();
        }  // end click

    }


}
