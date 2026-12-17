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
    // class describing 'Assembly Line Editor' form
    public partial class AssemblyLineEditor : Form
    {
        public AssemblerLine compiledProgramLine;   //  program line after compilation
        public bool IfMustBeLoaded;                 //  indicates if compiled program line must be loaded to 
                                                    //  memory for running

        public AssemblyLineEditor()
        {
            InitializeComponent();
        }

        // clicking on "Compile" button
        // compilation of written string, describing assembly command or data
        private void buttonCompile_Click(object sender, EventArgs e)
        {
            compiledProgramLine = Compiler.CompileAssemblerLineWithoutLocation(this.textBoxAsLine.Text);
            if (Compiler.Error == "")  // no compilation errors
            {
                this.labelResults.Text = "Compilation succeeded";
            }
            else  // compilation errors
                this.labelResults.Text = Compiler.Error;
        }


        // this function is invoked by loading of this form
        private void AssemblyLineEditor_Load(object sender, EventArgs e)
        {
            compiledProgramLine = null;
            IfMustBeLoaded = false;
        }

        // clicking on 'Add' button
        // add compiled command to main memory list view
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            IfMustBeLoaded = true;
            Close();
        }
    }
}
