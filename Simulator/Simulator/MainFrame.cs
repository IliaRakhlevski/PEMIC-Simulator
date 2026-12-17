using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Win32;
using System.IO;

namespace Simulator
{

    // delegate for changing values of UI controls
    public delegate void ChangeGUIObjectHandler(string val);

    // delegate for changing values of memory list control
    public delegate void ChangeMemListObjectHandler(UInt16 val, Color color,string text);

    // delegate for enable/disable of UI user controls
    public delegate void ChangeUserObjectHandler(bool val);

    // delegate for changing background color of a control
    public delegate void ChangeColorHandler(Control control, Color color);

    // delegate for changing values of INT list control
    public delegate void ChangeIntListObjectHandler(UInt16 val, string text);



    // this class describes main window of the program
    public partial class MainFrame : Form
    {

        int ScreenWidth, ScreenHeight;                 //  client's screen dimensions
        public List <AssemblerLine> compiledProgram;   //  program after compilation
        public Computer computer;                      //  object describing logic computer 
        public Running run;                            //  object performing running of assembly code
        Thread RunThread;                              //  object that creates thread performing 
                                                       //  running of previous object 'run'

        // help file is looked up next to the executable, not in the current directory
        static readonly string HelpFile = System.IO.Path.Combine(Application.StartupPath, "Help.chm");

        // these variables contain values coming from 'Events' dialog box
        public byte int1, int2, int3, int4, port0, port1, port2, port3;

        // these flags indicates if some values, coming from 'Events' dialog box,
        // must be used when user invoke events by pressing button 'Set Events'
        public bool b_int1, b_int2, b_int3, b_int4, b_port0, b_port1, b_port2, b_port3;
        
        

        public MainFrame()
        {
            InitializeComponent();
        }

        // the function is invoked by loading main frame of rpogram
        private void MainFrame_Load(object sender, EventArgs e)
        {
            ScreenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            ScreenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            this.SetBounds(0, 0, ScreenWidth, ScreenHeight);
            Rectangle clRect= this.ClientRectangle;

           
            b_int1=b_int2=b_int3=b_int4=b_port0=b_port1=b_port2=b_port3=false;
            int1=int2=int3=int4=port0=port1=port2=port3=0;

            //  ********************  Set bounds of main panels of computer  *************************************

            // control panel
            ControlPanel.SetBounds(clRect.X, clRect.Y + MainMenu.Height,
                                   clRect.Width / 7, 
                                   clRect.Height - MainMenu.Height);


            // track bar
            trackBarSpeed.SetBounds((ControlPanel.Width - (ControlPanel.Width-20)) / 2,
                                     ControlPanel.Height / 10,
                                     (ControlPanel.Width - 20),
                                     trackBarSpeed.Height);

            // set default values of track bar is used to change speed of running
            trackBarSpeed.Minimum = 500;
            trackBarSpeed.Maximum = 5000;
            trackBarSpeed.TickFrequency = 500;
            trackBarSpeed.LargeChange = 500;
            trackBarSpeed.SmallChange = 0;
            trackBarSpeed.Value = 2000;


            // delay label
            labelDelay.SetBounds((trackBarSpeed.Width - labelDelay.Width) / 2,
                                  trackBarSpeed.Top - labelDelay.Height - 5,
                                  labelDelay.Width, labelDelay.Height);

            // label 500
            label500.SetBounds(trackBarSpeed.Location.X,
                               trackBarSpeed.Bottom - label500.Height,
                               label500.Width, label500.Height);

            // label 5000
            label5000.SetBounds(trackBarSpeed.Right - label5000.Width,
                                trackBarSpeed.Bottom - label5000.Height,
                                label5000.Width, label5000.Height);

            // fast running check box
            checkBoxFastRun.SetBounds(trackBarSpeed.Location.X+10,
                                      ControlPanel.Height / 10 * 2,
                                      checkBoxFastRun.Width,
                                      checkBoxFastRun.Height);

            // Run/Stop button
            buttonRunStop.SetBounds(checkBoxFastRun.Location.X-2,
                                    checkBoxFastRun.Bottom + 10,
                                    buttonRunStop.Width,
                                    buttonRunStop.Height);

            buttonRunStop.Text = "Run";

            // label from
            labelFrom.SetBounds(checkBoxFastRun.Location.X,
                                ControlPanel.Height / 20 * 7,
                                labelFrom.Width, labelFrom.Height);


            // label to
            labelTo.SetBounds(checkBoxFastRun.Location.X,
                                ControlPanel.Height / 20 * 8,
                                labelTo.Width, labelTo.Height);

            // from text box
            textBoxFrom.SetBounds(
                (trackBarSpeed.Location.X + trackBarSpeed.Width) 
                                      - textBoxFrom.Width - 10,
                 ControlPanel.Height / 20 * 7 - 5,
                  textBoxFrom.Width, textBoxFrom.Height);

            textBoxFrom.MaxLength = 5;

            textBoxFrom.Text = "0";

            // to text box
            textBoxTo.SetBounds(
                (trackBarSpeed.Location.X + trackBarSpeed.Width)
                - textBoxTo.Width - 10,
                 ControlPanel.Height / 20 * 8 - 5,
                  textBoxTo.Width, textBoxTo.Height);

            textBoxTo.MaxLength = 5;

            textBoxTo.Text = "32767";

            buttonClearMem.SetBounds(checkBoxFastRun.Location.X - 2,
                                     ControlPanel.Height / 20 * 9,
                                     buttonClearMem.Width,
                                     buttonClearMem.Height);


            buttonLoadToEditor.SetBounds(checkBoxFastRun.Location.X - 2,
                                     ControlPanel.Height / 20 * 11,
                                     buttonClearMem.Width,
                                     buttonClearMem.Height);


            buttonSetEvents.SetBounds(checkBoxFastRun.Location.X - 2,
                                      ControlPanel.Height / 20 * 13,
                                      buttonClearMem.Width,
                                      buttonClearMem.Height);




            // computer panel
            ComputerPanel.SetBounds(clRect.Width / 7, clRect.Y + MainMenu.Height,
                                    clRect.Width / 7 * 6,
                                   (clRect.Height - MainMenu.Height) / 5 * 4);

            // output list box
            listBoxOutput.SetBounds(clRect.Width / 7,
                                    clRect.Y + MainMenu.Height + ComputerPanel.Height,
                                    clRect.Width / 7 * 6,
                                    (clRect.Height) / 5 );



            // computer panel rectangle
            Rectangle cpRect = ComputerPanel.ClientRectangle;

   
            //  *************  Set bounds of elements of memory panel  *********************************

            // Memory panel
            listViewMemory.SetBounds(cpRect.Width / 5 * 4, cpRect.Height / 20, cpRect.Width / 5,cpRect.Height / 6 * 5);
        
            // Memory label
            Rectangle mlRect = labelMemory.ClientRectangle;
            labelMemory.SetBounds(listViewMemory.Location.X + (listViewMemory.ClientRectangle.Width - mlRect.Width) / 2,
                                   cpRect.Height / 20 - mlRect.Height - 5, 
                                   mlRect.Width, 
                                   mlRect.Height);
                                   


            listViewMemory.View=View.Details; 
            listViewMemory.Columns.Add("",listViewMemory.ClientSize.Width / 6 *2, HorizontalAlignment.Center);
            listViewMemory.Columns.Add("", listViewMemory.ClientSize.Width / 6 * 4, HorizontalAlignment.Left);

        
            // build main memory cells in list view
            for (int i = 0; i < 32768; i++)
            {
                ListViewItem lvi;
                ListViewItem.ListViewSubItem lvsi;

                lvi = new ListViewItem();
                lvi.Text = i.ToString();

                lvsi = new ListViewItem.ListViewSubItem();
                lvsi.Text = "";
                lvi.SubItems.Add(lvsi);
                listViewMemory.Items.Add(lvi);
                
            }

           

            // **********************  Set bounds of CPU panel and its elements *************************************************

            // CPU panel
            panelCPU.SetBounds(cpRect.Width / 100 * 30, cpRect.Height / 10, cpRect.Width / 10 *  4, cpRect.Height / 4 * 3 );

            // CPU label
            Rectangle cpuRect = labelCPU.ClientRectangle;
            labelCPU.SetBounds(panelCPU.Location.X + (panelCPU.ClientRectangle.Width - cpuRect.Width) / 2,
                                   cpRect.Height / 10 - cpuRect.Height - 5,
                                   cpuRect.Width,
                                   cpuRect.Height);


            //  ALU panel 
            panelALU.SetBounds(panelCPU.ClientRectangle.Width / 3,     panelCPU.ClientRectangle.Height / 7 * 2,
                               panelCPU.ClientRectangle.Width / 3 * 2, panelCPU.ClientRectangle.Height / 6 * 2);

            // ALU label
            labelALU.SetBounds(panelALU.Location.X + (panelALU.ClientRectangle.Width - labelALU.ClientRectangle.Width) / 2,
                               panelALU.Location.Y - labelALU.ClientRectangle.Height - 5,        
                               labelALU.ClientRectangle.Width, labelALU.ClientRectangle.Height);

    


             // register A in binary mode in ALU
            labelRegABin.SetBounds((panelALU.Size.Width - labelRegABin.Size.Width) / 2,
                                    panelALU.ClientRectangle.Height / 6,
                                    labelRegABin.Width,
                                    labelRegABin.Height);

            // label A in ALU
            labelAinALU.SetBounds(labelRegABin.Location.X + (labelRegABin.Size.Width - labelAinALU.Size.Width) / 2,
                                  labelRegABin.Location.Y - labelAinALU.Height - 5,
                                  labelAinALU.Size.Width, labelAinALU.Size.Height);


           

            // MBR in ALU
            labelRegMBRinALU.SetBounds((panelALU.Size.Width - labelRegMBRinALU.Size.Width) / 2,
                                       panelALU.ClientRectangle.Height / 2,
                                       labelRegMBRinALU.Width,
                                       labelRegMBRinALU.Height);

            // label MBR in ALU
            labelMBRinALU.SetBounds(labelRegMBRinALU.Location.X + (labelRegMBRinALU.Size.Width - labelMBRinALU.Size.Width) / 2,
                                    labelRegMBRinALU.Location.Y - labelMBRinALU.Height - 5,
                                    labelMBRinALU.Size.Width, labelMBRinALU.Size.Height);
            


            // Result in ALU
            labelResultALU.SetBounds((panelALU.Size.Width - labelResultALU.Size.Width) / 2,
                                     panelALU.ClientRectangle.Height / 6 * 5,
                                     labelResultALU.Width,
                                     labelResultALU.Height);

            // label in ALU
            labelRes.SetBounds(labelResultALU.Location.X + (labelResultALU.Size.Width - labelRes.Size.Width) / 2,
                               labelResultALU.Location.Y - labelMBRinALU.Height - 5,
                               labelRes.Size.Width, labelRes.Size.Height);



            // Register M
            labelRegM.SetBounds(panelCPU.ClientRectangle.Left + 10, panelCPU.ClientRectangle.Height / 7 * 2 + 20,
                                labelRegM.ClientRectangle.Width, labelRegM.ClientRectangle.Height);

            labelRegM.Text = "0";

            // label of M
            labelM.SetBounds(labelRegM.Location.X + (labelRegM.Size.Width - labelM.Size.Width) / 2,
                             labelRegM.Location.Y - labelM.Height - 5,
                             labelM.Size.Width, labelM.Size.Height);

            // Register Z
            labelRegZ.SetBounds(labelRegM.Location.X +
                                labelRegM.ClientRectangle.Width + 2,
                                panelCPU.ClientRectangle.Height / 7 * 2 + 20,
                                labelRegZ.ClientRectangle.Width, labelRegZ.ClientRectangle.Height);

            labelRegZ.Text = "0";

            // label of Z
            labelZ.SetBounds(labelRegZ.Location.X + (labelRegZ.Size.Width - labelZ.Size.Width) / 2,
                             labelRegZ.Location.Y - labelZ.Height - 5,
                             labelZ.Size.Width, labelZ.Size.Height);

            // Register O
            labelRegO.SetBounds(labelRegZ.Location.X +
                                labelRegZ.ClientRectangle.Width + 2,
                                panelCPU.ClientRectangle.Height / 7 * 2 + 20,
                                labelRegO.ClientRectangle.Width, labelRegO.ClientRectangle.Height);

            labelRegO.Text = "0";

            // label of O
            labelO.SetBounds(labelRegO.Location.X + (labelRegO.Size.Width - labelO.Size.Width) / 2,
                             labelRegO.Location.Y - labelO.Height - 5,
                             labelO.Size.Width, labelO.Size.Height);

            // Register C
            labelRegC.SetBounds(labelRegO.Location.X +
                                labelRegO.ClientRectangle.Width + 2,
                                panelCPU.ClientRectangle.Height / 7 * 2 + 20,
                                labelRegC.ClientRectangle.Width, labelRegC.ClientRectangle.Height);

            labelRegC.Text = "0";

            // label of C
            labelC.SetBounds(labelRegC.Location.X + (labelRegC.Size.Width - labelC.Size.Width) / 2,
                             labelRegC.Location.Y - labelC.Height - 5,
                             labelC.Size.Width, labelC.Size.Height);


            // Register S
            labelRegS.SetBounds(labelRegC.Location.X +
                                labelRegC.ClientRectangle.Width + 2,
                                panelCPU.ClientRectangle.Height / 7 * 2 + 20,
                                labelRegS.ClientRectangle.Width, labelRegS.ClientRectangle.Height);

            labelRegS.Text = "0";

            // label of S
            labelS.SetBounds(labelRegS.Location.X + (labelRegS.Size.Width - labelS.Size.Width) / 2,
                             labelRegS.Location.Y - labelS.Height - 5,
                             labelS.Size.Width, labelS.Size.Height);


            // register A
            labelRegA.SetBounds(panelALU.Location.X + 30, (panelALU.Location.Y - cpRect.Y) / 3,
                                labelRegA.Size.Width, labelRegA.Size.Height);

            labelRegA.Text = "0";

            // label of register A
            labelA.SetBounds(labelRegA.Location.X + (labelRegA.Size.Width - labelA.Size.Width) / 2,
                             labelRegA.Location.Y - labelA.Height - 5,
                             labelA.Size.Width, labelA.Size.Height);


            // register MBR
            labelRegMBR.SetBounds(panelALU.Location.X + panelALU.Size.Width - labelRegMBR.Size.Width - 30,
                                  (panelALU.Location.Y - cpRect.Y) / 3,
                                  labelRegMBR.Size.Width, labelRegMBR.Size.Height);

            labelRegMBR.Text = "0";


            // label of MBR
            labelMBR.SetBounds(labelRegMBR.Location.X + (labelRegMBR.Size.Width - labelMBR.Size.Width) / 2,
                               labelRegMBR.Location.Y - labelMBR.Height - 5,
                               labelMBR.Size.Width, labelMBR.Size.Height);


            // INT register
            listViewINT.SetBounds(panelCPU.ClientRectangle.Width / 20 * 15,
                                  panelALU.Bottom + 30,
                                  panelCPU.ClientRectangle.Width / 20 * 5,
                                  panelCPU.Size.Height / 4
                                  );

            listViewINT.View = View.Details;
            listViewINT.Columns.Add("Bit", listViewINT.ClientSize.Width / 2, HorizontalAlignment.Left);
            listViewINT.Columns.Add("", listViewINT.ClientSize.Width / 2, HorizontalAlignment.Left);

            // build cells in INT register
            for (int i = 0; i < 256; i++)
            {

                ListViewItem lvi;
                ListViewItem.ListViewSubItem lvsi;

                lvi = new ListViewItem();
                lvi.Text = i.ToString();

                lvsi = new ListViewItem.ListViewSubItem();
                lvsi.Text = "0";
                lvi.SubItems.Add(lvsi);
                listViewINT.Items.Add(lvi);

            }

            // label of INT register
            labelINT.SetBounds(listViewINT.Location.X + (listViewINT.Size.Width - labelINT.Size.Width) / 2,
                               listViewINT.Location.Y - labelINT.Height - 5,
                               labelINT.Size.Width, labelINT.Size.Height);


            // ICODE register
            labelRegICODE.SetBounds(panelCPU.Size.Width / 2, panelCPU.Size.Height / 20 * 17,
                                    labelRegICODE.Size.Width, labelRegICODE.Size.Height);

            labelRegICODE.Text = "0";


            // ICODE label
            labelICODE.SetBounds(labelRegICODE.Location.X + (labelRegICODE.Size.Width - labelICODE.Size.Width) / 2,
                                 labelRegICODE.Location.Y - labelICODE.Height - 5,
                                 labelICODE.Size.Width, labelICODE.Size.Height);

                                 

            // register MAR
            labelRegMAR.SetBounds(panelCPU.Size.Width / 8,
                                  panelCPU.ClientRectangle.Bottom - labelRegMAR.Size.Height - 20,
                                  labelRegMAR.Size.Width, labelRegMAR.Size.Height);

            labelRegMAR.Text = "0";

            // label of register MAR
            labelMAR.SetBounds(labelRegMAR.Location.X + (labelRegMAR.Size.Width - labelMAR.Size.Width) / 2,
                               labelRegMAR.Location.Y - labelMAR.Height - 5,
                               labelMAR.Size.Width, labelMAR.Size.Height);

            // register X
            labelRegX.SetBounds(panelCPU.Size.Width / 24,
                                panelCPU.ClientRectangle.Height / 20 * 14,
                                labelRegX.Size.Width, labelRegX.Size.Height);

            labelRegX.Text = "0";

            // label of X
            labelX.SetBounds(labelRegX.Location.X + (labelRegX.Size.Width - labelX.Size.Width) / 2,
                             labelRegX.Location.Y - labelX.Height - 5,
                             labelX.Size.Width, labelX.Size.Height);

            // IR command
            labelIRCom.SetBounds(labelRegX.Location.X + labelRegX.ClientRectangle.Width + 15,
                                 panelCPU.ClientRectangle.Height / 20 * 14,
                                 labelRegX.Size.Width, labelRegX.Size.Height);

            labelIRCom.Text = "";


            // IR Addressing mode 
            labelIRAm.SetBounds(labelIRCom.Location.X + labelIRCom.ClientRectangle.Width + 1,
                                panelCPU.ClientRectangle.Height / 20 * 14,
                                labelIRAm.Size.Width, labelIRAm.Size.Height);

            labelIRAm.Text = "0";


            // IR Address
            labelRegIRAddr.SetBounds(labelIRAm.Location.X + labelIRAm.ClientRectangle.Width + 1,
                                     panelCPU.ClientRectangle.Height / 20 * 14,
                                     labelRegIRAddr.Size.Width, labelRegIRAddr.Size.Height);

            labelRegIRAddr.Text = "0";

            // label IR 
            labelIR.SetBounds(labelIRAm.Location.X,
                              labelRegIRAddr.Location.Y - labelIR.Height - 5,
                              labelIR.Size.Width, labelIR.Size.Height);



            // reister PC
            labelRegPC.SetBounds(panelCPU.Size.Width / 7, panelCPU.Size.Height / 6,
                                 labelRegPC.Size.Width, labelRegPC.Size.Height);

            labelRegPC.Text = "0";
             
            // label of PC
            labelPC.SetBounds(labelRegPC.Location.X + (labelRegPC.Size.Width - labelPC.Size.Width) / 2,
                               labelRegPC.Location.Y - labelPC.Height - 5,
                               labelPC.Size.Width, labelPC.Size.Height);


            // register E
            labelRegE.SetBounds(panelCPU.Size.Width / 30, panelCPU.Size.Height / 18,
                               labelRegE.Size.Width, labelRegE.Size.Height);

            labelRegE.Text = "0";

            // label of register E
            labelE.SetBounds(labelRegE.Location.X + (labelRegE.Size.Width - labelE.Size.Width) / 2,
                             labelRegE.Location.Y - labelE.Height - 5,
                             labelE.Size.Width, labelE.Size.Height);
            
            // register F
            labelRegF.SetBounds(labelRegE.Location.X + 
                                labelRegE.ClientRectangle.Width + 2,
                                panelCPU.Size.Height / 18,
                                labelRegF.Size.Width, labelRegF.Size.Height);

            labelRegF.Text = "0";

            // label of register F
            labelF.SetBounds(labelRegF.Location.X + (labelRegF.Size.Width - labelF.Size.Width) / 2,
                             labelRegF.Location.Y - labelF.Height - 5,
                             labelF.Size.Width, labelF.Size.Height);

            

            // ******************* Set bounds of I/O  panel and its elements ****************************************************

            //  I/O   panel
            panelIO.SetBounds(cpRect.Location.X, cpRect.Height / 8, cpRect.Width / 7, cpRect.Height / 6 * 4);

            //   I/O panel label
            Rectangle rIO = labelIO.ClientRectangle;
            labelIO.SetBounds(panelIO.Location.X + (panelIO.ClientRectangle.Width - rIO.Width) / 2,
                                   cpRect.Height / 8 - rIO.Height - 5,
                                   rIO.Width,
                                   rIO.Height);


            // port 0
            labelPort0.SetBounds((panelIO.Size.Width - labelPort0.Size.Width) / 2,
                                  panelIO.ClientRectangle.Height / 5,
                                  labelPort0.Width,
                                  labelPort0.Height);

            labelPort0.Text = "0";


            // label of port 0
            labelP0.SetBounds(labelPort0.Location.X + (labelPort0.Size.Width - labelP0.Size.Width) / 2,
                              labelPort0.Location.Y - labelP0.Height - 5,
                              labelP0.Size.Width, labelP0.Size.Height);


            // port 1
            labelPort1.SetBounds((panelIO.Size.Width - labelPort1.Size.Width) / 2,
                                  panelIO.ClientRectangle.Height / 5 * 2,
                                  labelPort1.Width,
                                  labelPort1.Height);

            labelPort1.Text = "0";


            // label of port 1
            labelP1.SetBounds(labelPort1.Location.X + (labelPort1.Size.Width - labelP1.Size.Width) / 2,
                              labelPort1.Location.Y - labelP1.Height - 5,
                              labelP1.Size.Width, labelP1.Size.Height);

            // port 2
            labelPort2.SetBounds((panelIO.Size.Width - labelPort2.Size.Width) / 2,
                                  panelIO.ClientRectangle.Height / 5 * 3,
                                  labelPort2.Width,
                                  labelPort2.Height);

            labelPort2.Text = "0";


            // label of port 2
            labelP2.SetBounds(labelPort2.Location.X + (labelPort2.Size.Width - labelP2.Size.Width) / 2,
                              labelPort2.Location.Y - labelP2.Height - 5,
                              labelP2.Size.Width, labelP2.Size.Height);

            // port 3
            labelPort3.SetBounds((panelIO.Size.Width - labelPort3.Size.Width) / 2,
                                  panelIO.ClientRectangle.Height / 5 * 4,
                                  labelPort3.Width,
                                  labelPort3.Height);

            labelPort3.Text = "0";


            // label of port 3
            labelP3.SetBounds(labelPort3.Location.X + (labelPort3.Size.Width - labelP3.Size.Width) / 2,
                              labelPort3.Location.Y - labelP3.Height - 5,
                              labelP3.Size.Width, labelP3.Size.Height);



            // **************************** Set bounds of Busses elements *********************************************

            // Read/Write bus (I/O panel)
            labelRWBus.SetBounds(panelIO.Location.X + panelIO.Width,
                                 cpRect.Height / 10 * 3, 
                                 panelCPU.Left - panelIO.Right,                              
                                 labelRWBus.Height);

            labelRWBus.Text = "0";

            // label of Read/Write bus (I/O panel)
            labelRW.SetBounds(labelRWBus.Location.X + (labelRWBus.Size.Width - labelRW.Size.Width) / 2,
                             labelRWBus.Location.Y - labelRW.Height - 5,
                             labelRW.Size.Width, labelRW.Size.Height);

            // address bus (I/O panel)
            labelAddrBus.SetBounds(panelIO.Location.X + panelIO.Width,
                                 cpRect.Height / 10 * 4,
                                 panelCPU.Left - panelIO.Right,
                                 labelAddrBus.Height);

            labelAddrBus.Text = "0";

            // label of address bus (I/O panel)
            labelAddr.SetBounds(labelAddrBus.Location.X + (labelAddrBus.Size.Width - labelAddr.Size.Width) / 2,
                                labelAddrBus.Location.Y - labelAddr.Height - 5,
                                labelAddr.Size.Width, labelAddr.Size.Height);

            // data bus (I/O panel)
            labelDataBus.SetBounds(panelIO.Location.X + panelIO.Width,
                                 cpRect.Height / 10 * 5,
                                 panelCPU.Left - panelIO.Right,
                                 labelDataBus.Height);

            labelDataBus.Text = "0";

            // label of address bus (I/O panel)
            labelData.SetBounds(labelDataBus.Location.X + (labelDataBus.Size.Width - labelData.Size.Width) / 2,
                                labelDataBus.Location.Y - labelData.Height - 5,
                                labelData.Size.Width, labelData.Size.Height);


            // Read/Write bus (main memory)
            labelRWBusM.SetBounds(panelCPU.Location.X + panelCPU.Width,
                                 cpRect.Height / 10 * 3,
                                 listViewMemory.Left - panelCPU.Right,
                                 labelRWBusM.Height);

            labelRWBusM.Text = "0";

            // label of Read/Write bus (main memory)
            labelRWM.SetBounds(labelRWBusM.Location.X + (labelRWBusM.Size.Width - labelRWM.Size.Width) / 2,
                             labelRWBusM.Location.Y - labelRWM.Height - 5,
                             labelRWM.Size.Width, labelRWM.Size.Height);

            // address bus (main memory)
            labelAddrBusM.SetBounds(panelCPU.Location.X + panelCPU.Width,
                                 cpRect.Height / 10 * 4,
                                 listViewMemory.Left - panelCPU.Right,
                                 labelAddrBusM.Height);

            labelAddrBusM.Text = "0";

            // label of address bus (main memory)
            labelAddrM.SetBounds(labelAddrBusM.Location.X + (labelAddrBusM.Size.Width - labelAddrM.Size.Width) / 2,
                                labelAddrBusM.Location.Y - labelAddrM.Height - 5,
                                labelAddrM.Size.Width, labelAddrM.Size.Height);

            // data bus (main memory)
            labelDataBusM.SetBounds(panelCPU.Location.X + panelCPU.Width,
                                   cpRect.Height / 10 * 5,
                                   listViewMemory.Left - panelCPU.Right,
                                   labelDataBusM.Height);

            labelDataBusM.Text = "0";

            // label of data bus (main memory)
            labelDataM.SetBounds(labelDataBusM.Location.X + (labelDataBusM.Size.Width - labelDataM.Size.Width) / 2,
                                labelDataBusM.Location.Y - labelDataM.Height - 5,
                                labelDataM.Size.Width, labelDataM.Size.Height);



            // ************** Set bounds of current operation label ******************************

            labelCurOper.SetBounds(2, cpRect.Height - labelCurOper.Height - 2,
                                   labelCurOper.Width, labelCurOper.Height);

            labelCurOper.Text = "";


            compiledProgram = new List<AssemblerLine>();

            computer = new Computer();
            run = new Running(this);            

        }   // end load


        // check if entered chereckter in 'From' text box is digit
        private void textBoxFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        // check if entered chereckter in 'To' text box is digit
        private void textBoxTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        // clicking on "Assembly Editor" main menu item
        // invoking 'Assembly Editor' dialog box
        private void assemblerEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (run.state == RunState.Run) return;
            AssemblerEditor aEditor = new AssemblerEditor();
            aEditor.ShowDialog();
            if (aEditor.IfMustBeLoaded)
            {
                NewRun();
                compiledProgram.Clear();
                compiledProgram = aEditor.compiledProgram.ToList();
                setProgramToMemory();
                textBoxFrom.Text = aEditor.StartAddress.ToString();
                textBoxTo.Text = "32767";
            }
            aEditor = null;
        }

        // set compiled assembly line to certain index of main memory
        void setLineToMemory(AssemblerLine al, ushort index)
        {
            computer.memory.memcells[index].AssLine = null;
            computer.memory.memcells[index].AssLineString = "";
            if (al.type_line == TypeOfLine.Command)
            {
                computer.memory.memcells[index].AssLine = new CommandLine();
                ((CommandLine)computer.memory.memcells[index].AssLine).address = ((CommandLine)al).address;
                ((CommandLine)computer.memory.memcells[index].AssLine).addressing = ((CommandLine)al).addressing;
                ((CommandLine)computer.memory.memcells[index].AssLine).assembler_command = ((CommandLine)al).assembler_command;
                ((CommandLine)computer.memory.memcells[index].AssLine).location = index;
                ((CommandLine)computer.memory.memcells[index].AssLine).type_line = TypeOfLine.Command;
                if (((CommandLine)al).assembler_command == AssemblerCommand.HLT ||
                   ((CommandLine)al).assembler_command == AssemblerCommand.IRET ||
                   ((CommandLine)al).assembler_command == AssemblerCommand.SHL)
                {
                    computer.memory.memcells[al.location].AssLineString +=
                                           ((CommandLine)al).assembler_command.ToString();
                }
                else if (((CommandLine)al).assembler_command == AssemblerCommand.JMP ||
                        ((CommandLine)al).assembler_command == AssemblerCommand.JL ||
                        ((CommandLine)al).assembler_command == AssemblerCommand.JG ||
                        ((CommandLine)al).assembler_command == AssemblerCommand.JE ||
                        ((CommandLine)al).assembler_command == AssemblerCommand.IN ||
                        ((CommandLine)al).assembler_command == AssemblerCommand.OUT)
                {
                    computer.memory.memcells[index].AssLineString += ((CommandLine)al).assembler_command.ToString();
                    computer.memory.memcells[index].AssLineString += " ";
                    computer.memory.memcells[index].AssLineString += ((CommandLine)al).address.ToString();

                }
                else
                {
                    if (((CommandLine)al).addressing == Addressing.Direct)
                    {
                        computer.memory.memcells[index].AssLineString += ((CommandLine)al).assembler_command.ToString();
                        computer.memory.memcells[index].AssLineString += " 0 ";
                        computer.memory.memcells[index].AssLineString += ((CommandLine)al).address.ToString();
                    }
                    else
                    {

                        computer.memory.memcells[index].AssLineString += ((CommandLine)al).assembler_command.ToString();
                        computer.memory.memcells[index].AssLineString += " 1 ";
                        computer.memory.memcells[index].AssLineString += ((CommandLine)al).address.ToString();
                    }

                }

                listViewMemory.Items[index].SubItems[1].Text = computer.memory.memcells[index].AssLineString;

            }
            else if (al.type_line == TypeOfLine.Data)
            {
                computer.memory.memcells[index].AssLine = new DataLine();
                ((DataLine)computer.memory.memcells[index].AssLine).location = ((DataLine)al).location;
                ((DataLine)computer.memory.memcells[index].AssLine).type_line = TypeOfLine.Data;
                ((DataLine)computer.memory.memcells[index].AssLine).number = ((DataLine)al).number;
                computer.memory.memcells[index].AssLineString = ((DataLine)al).number.ToString();
                listViewMemory.Items[index].SubItems[1].Text = computer.memory.memcells[index].AssLineString;
            }

        }

       
        // function sets compiled program into memory
        private void setProgramToMemory()
        {
            ushort vis_addr=0;
            for (int i = 0; i < compiledProgram.Count; i++)
            {
                AssemblerLine al = compiledProgram[i];
                if (i == 0) vis_addr = al.location;
                setLineToMemory(al, al.location);
                 
            }

            listViewMemory.TopItem = listViewMemory.Items[vis_addr];
            listViewMemory.Update();
        }


        /// ************************  function for setting of UI controls values  ************************ ////
        /// set of functions in order to set value of some controls of UI from other threads
         
        // set string value in some register (label describing this register)
        private void Change_REG_Value(string value, Label register, ChangeGUIObjectHandler func)
        {
            if (register.InvokeRequired)
            {

                register.Invoke(func, value);

                return;

            }
            register.Text = value;
        }


        //  register A
        public void Change_A_Value(string value)
        {

            Change_REG_Value(value, labelRegA, new ChangeGUIObjectHandler(Change_A_Value));
              
        }

        //  register MBR
        public void Change_MBR_Value(string value)
        {
            Change_REG_Value(value, labelRegMBR, new ChangeGUIObjectHandler(Change_MBR_Value));
              
        }

        //  register PC
        public void Change_PC_Value(string value)
        {
            Change_REG_Value(value, labelRegPC, new ChangeGUIObjectHandler(Change_PC_Value));
             
        }

        //  register MAR
        public void Change_MAR_Value(string value)
        {
            Change_REG_Value(value, labelRegMAR, new ChangeGUIObjectHandler(Change_MAR_Value));
              
        }

        //  register X
        public void Change_X_Value(string value)
        {
            Change_REG_Value(value, labelRegX, new ChangeGUIObjectHandler(Change_X_Value));
             
        }

        //  register ICODE
        public void Change_ICODE_Value(string value)
        {
            Change_REG_Value(value, labelRegICODE, new ChangeGUIObjectHandler(Change_ICODE_Value));
              
        }

        //  register IR command
        public void Change_IRCom_Value(string value)
        {
            Change_REG_Value(value, labelIRCom, new ChangeGUIObjectHandler(Change_IRCom_Value));
             
        }

        //  register IR addressing mode
        public void Change_IRAm_Value(string value)
        {
            Change_REG_Value(value, labelIRAm, new ChangeGUIObjectHandler(Change_IRAm_Value));
              
        }

        //  register IR address
        public void Change_IRAddr_Value(string value)
        {
            Change_REG_Value(value, labelRegIRAddr, new ChangeGUIObjectHandler(Change_IRAddr_Value));
              
        }

        //  register M
        public void Change_M_Value(string value)
        {
            Change_REG_Value(value, labelRegM, new ChangeGUIObjectHandler(Change_M_Value));
              
        }


        //  register E
        public void Change_E_Value(string value)
        {
            Change_REG_Value(value, labelRegE, new ChangeGUIObjectHandler(Change_E_Value));
             
        }

        //  register F
        public void Change_F_Value(string value)
        {
            Change_REG_Value(value, labelRegF, new ChangeGUIObjectHandler(Change_F_Value));
              
        }

        //  register S
        public void Change_S_Value(string value)
        {
            Change_REG_Value(value, labelRegS, new ChangeGUIObjectHandler(Change_S_Value));
              
        }

        //  register C
        public void Change_C_Value(string value)
        {
            Change_REG_Value(value, labelRegC, new ChangeGUIObjectHandler(Change_C_Value));
              
        }

        //  register O 
        public void Change_O_Value(string value)
        {
            Change_REG_Value(value, labelRegO, new ChangeGUIObjectHandler(Change_O_Value));
              
        }

        //  register Z 
        public void Change_Z_Value(string value)
        {
            Change_REG_Value(value, labelRegZ, new ChangeGUIObjectHandler(Change_Z_Value));
             
        }

        //  register A in ALU 
        public void Change_ABin_Value(string value)
        {
            Change_REG_Value(value, labelRegABin, new ChangeGUIObjectHandler(Change_ABin_Value));
              
        }

        //  register MBR in ALU 
        public void Change_MBRBin_Value(string value)
        {
            Change_REG_Value(value, labelRegMBRinALU, new ChangeGUIObjectHandler(Change_MBRBin_Value));
             
        }

        //  register Result in ALU 
        public void Change_ResultBin_Value(string value)
        {
            Change_REG_Value(value, labelResultALU, new ChangeGUIObjectHandler(Change_ResultBin_Value));
             
        }

        // port 0
        public void Change_Port0_Value(string value)
        {
            Change_REG_Value(value, labelPort0, new ChangeGUIObjectHandler(Change_Port0_Value));
             
        }

        // port 1
        public void Change_Port1_Value(string value)
        {
            Change_REG_Value(value, labelPort1, new ChangeGUIObjectHandler(Change_Port1_Value));
             
        }

        // port 2
        public void Change_Port2_Value(string value)
        {
            Change_REG_Value(value, labelPort2, new ChangeGUIObjectHandler(Change_Port2_Value));
              
        }

        // port 3
        public void Change_Port3_Value(string value)
        {
            Change_REG_Value(value, labelPort3, new ChangeGUIObjectHandler(Change_Port3_Value));
             
        }

        // R/W bus to I/O
        public void Change_RWBus_Value(string value)
        {
            Change_REG_Value(value, labelRWBus, new ChangeGUIObjectHandler(Change_RWBus_Value));
             
        }

        // R/W bus to memory
        public void Change_RWBusM_Value(string value)
        {
            Change_REG_Value(value, labelRWBusM, new ChangeGUIObjectHandler(Change_RWBusM_Value));
             
        }

        // address bus to I/O
        public void Change_AddrBus_Value(string value)
        {
            Change_REG_Value(value, labelAddrBus, new ChangeGUIObjectHandler(Change_AddrBus_Value));
              
        }

        // address bus to memory
        public void Change_AddrBusM_Value(string value)
        {
            Change_REG_Value(value, labelAddrBusM, new ChangeGUIObjectHandler(Change_AddrBusM_Value));
             
        }

        // data bus to I/O
        public void Change_DataBus_Value(string value)
        {
            Change_REG_Value(value, labelDataBus, new ChangeGUIObjectHandler(Change_DataBus_Value));
              
        }

        // data bus to memory
        public void Change_DataBusM_Value(string value)
        {
            Change_REG_Value(value, labelDataBusM, new ChangeGUIObjectHandler(Change_DataBusM_Value));
              
        }

        // current operation
        public void Change_CurOper_Value(string value)
        {
            Change_REG_Value(value, labelCurOper, new ChangeGUIObjectHandler(Change_CurOper_Value));
             
        }

        // current operation
        public void Change_RunStop_Value(string value)
        {
                      
            if (buttonRunStop.InvokeRequired)
            {

                buttonRunStop.Invoke(new ChangeGUIObjectHandler(Change_RunStop_Value), value);

                return;

            }
            buttonRunStop.Text = value;
               
        }

        private void Change_Enable_Value(bool value, Button button, ChangeUserObjectHandler func)
        {
            if (button.InvokeRequired)
            {

                button.Invoke(func, value);

                return;

            }
            button.Enabled = value;

        }

        // enable/disable Edit Code  button
        public void Change_EditCode_Value(bool value)
        {
            Change_Enable_Value(value, buttonLoadToEditor, new ChangeUserObjectHandler(Change_EditCode_Value));
                 
        }

        // enable/disable Memory clear button
        public void Change_MemClear_Value(bool value)
        {
            Change_Enable_Value(value, buttonClearMem, new ChangeUserObjectHandler(Change_MemClear_Value));
                
        }

        // set enabled/disabled of some text box
        private void Change_Enable_TextBox_Value(bool value,TextBox t_box, ChangeUserObjectHandler func)
        {
            if (t_box.InvokeRequired)
            {

                t_box.Invoke(func, value);

                return;

            }
            t_box.Enabled = value;

        }

        // enable/disable "from" label
        public void Change_From_Value(bool value)
        {
            Change_Enable_TextBox_Value(value, textBoxFrom, new ChangeUserObjectHandler(Change_From_Value));
                 
        }



        // enable/disable "to" label
        public void Change_To_Value(bool value)
        {
            Change_Enable_TextBox_Value(value, textBoxTo, new ChangeUserObjectHandler(Change_To_Value));
                 
        }

        // enable/disable fast run check box
        public void Change_Fast_Value(bool value)
        {

            if (checkBoxFastRun.InvokeRequired)
            {

                checkBoxFastRun.Invoke(new ChangeUserObjectHandler(Change_Fast_Value), value);

                return;

            }
            checkBoxFastRun.Enabled = value;
        }


        // change background color of a control;
        // safe to call from the running thread
        public void SetColor(Control control, Color color)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(new ChangeColorHandler(SetColor), control, color);
                return;
            }
            control.BackColor = color;
        }


        // add line to report (output) list box
        public void Add_Line_To_Report(string value)
        {

            if (listBoxOutput.InvokeRequired)
            {

                listBoxOutput.Invoke(new ChangeGUIObjectHandler(Add_Line_To_Report), value);

                return;

            }
            int item=listBoxOutput.Items.Add(value);
            if(!run.IfFastRun)
                listBoxOutput.SetSelected(item, true);
        }

        

        // set color of some line in list memory 
        // value - index in list view
        // color - color of line
        // text - text for this line
        public void Change_MemList_Value(UInt16 value, Color color, string text)
        {

            if (listViewMemory.InvokeRequired)
            {

                listViewMemory.Invoke(new ChangeMemListObjectHandler(Change_MemList_Value), value,color,text);

                return;

            }
            ListViewItem lvi1 = listViewMemory.Items[value];
            lvi1.SubItems[0].BackColor = color;
            if (text != "null")
                lvi1.SubItems[1].Text = text;
            listViewMemory.Items[value].EnsureVisible();
            listViewMemory.Update();
        }


        // set value 0/1 of some line in interrupt list 
        // value - index in list view        
        // text - text for this line
        public void Change_IntList_Value(UInt16 value, string text)
        {

            if (listViewINT.InvokeRequired)
            {
                listViewINT.Invoke(new ChangeIntListObjectHandler(Change_IntList_Value), value, text);

                return;
            }
            ListViewItem lvi1 = listViewINT.Items[value];
            lvi1.SubItems[1].Text = text;
            listViewINT.Items[value].EnsureVisible();
            listViewINT.Update();
        }


        // clear memory cells
        private void buttonClearMem_Click(object sender, EventArgs e)
        {
           ushort from = Convert.ToUInt16(textBoxFrom.Text);
           ushort to = Convert.ToUInt16(textBoxTo.Text);

           buttonClearMem.Enabled = false;

            computer.memory.Reset(from,to);

           for (ushort i = from; i <= to; i++)
           {
               listViewMemory.Items[i].SubItems[1].Text = "";
               Change_MemList_Value(i, Color.White, "null");
           }

           buttonClearMem.Enabled = true;
        }

        // enable/disable some user controls
        public void SetControlsEnable(bool en)
        {
            Change_MemClear_Value(en);
            Change_From_Value(en);
            Change_To_Value(en);
            Change_Fast_Value(en);
            Change_EditCode_Value(en);
        }

        // initiate program run thread values
        void InitRunThread()
        {
            run.StartAddress = (ushort)Convert.ToInt16(textBoxFrom.Text);
            run.EndAddress = (ushort)Convert.ToInt16(textBoxTo.Text);
            run.IfFastRun = checkBoxFastRun.Checked;
            if (run.IfFastRun)
                ResetColors();
            run.delay = (ushort)trackBarSpeed.Value;
        }

        // press on Run/Pause button
        private void buttonRunStop_Click(object sender, EventArgs e)
        {
        
            if (run.state == RunState.Pause)  // pause
            {
                InitRunThread();
                SetControlsEnable(false);
                run.state = RunState.Run; // resume running
                run.PauseEvent.Set();
                buttonRunStop.Text = "Pause";
            }
            else if (run.state == RunState.Run)  // running some program
            {
                SetControlsEnable(true);
                run.PauseEvent.Reset();   // the thread stops at its next step
                run.state = RunState.Pause; // pause running
                buttonRunStop.Text = "Run";
            }
            else if(run.state == RunState.Stop) // stopped - no running
            {
                InitRunThread();
                SetControlsEnable(false);
                RunThread = null;
                RunThread = new Thread(run.RunProgram);
                RunThread.IsBackground = true;  // must not keep the process alive
                RunThread.Start();
                buttonRunStop.Text = "Pause";
            }

        }

        // scroling of track bar to set new delay
        private void trackBarSpeed_Scroll(object sender, EventArgs e)
        {
            run.delay = (ushort)trackBarSpeed.Value;
        }

        // this function is invoked when main frame is closed
        private void MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopRunThread();
        }

        // stop the running thread (running or paused) and wait for its end;
        // the UI thread keeps processing messages while waiting, because the
        // running thread updates the UI with Control.Invoke and would block otherwise
        void StopRunThread()
        {
            if (RunThread == null) return;

            run.IfClose = true;
            run.PauseEvent.Set();   // release the thread if it is paused
            while (RunThread.IsAlive)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            RunThread = null;
        }

        // set original color to all the elements of computer panel
        void ResetColors()
        {
            Color backColor = new Color();
            backColor = Color.LightSkyBlue;
            labelRegA.BackColor = backColor;
            labelAddrBus.BackColor = backColor;
            labelAddrBusM.BackColor = backColor;
            labelRegC.BackColor = backColor;
            labelDataBus.BackColor = backColor;
            labelDataBusM.BackColor = backColor;
            labelRegE.BackColor = backColor;
            labelRegF.BackColor = backColor;
            labelRegICODE.BackColor = backColor;
            labelRegIRAddr.BackColor = backColor;
            labelIRAm.BackColor = backColor;
            labelIRCom.BackColor = backColor;
            labelRegMAR.BackColor = backColor;
            labelRegMBR.BackColor = backColor;
            labelRegO.BackColor = backColor;
            labelRegPC.BackColor = backColor;
            labelPort0.BackColor = backColor;
            labelPort1.BackColor = backColor;
            labelPort2.BackColor = backColor;
            labelPort3.BackColor = backColor;
            labelRWBus.BackColor = backColor;
            labelRWBusM.BackColor = backColor;
            labelRegS.BackColor = backColor;
            labelRegX.BackColor = backColor;
            labelRegZ.BackColor = backColor;
            labelRegM.BackColor = backColor;
            labelRegABin.BackColor = backColor;
            labelRegMBRinALU.BackColor = backColor;
            labelResultALU.BackColor = backColor;


            // main memory
            for (int i = 0; i < 32768; i++)
            {
                ListViewItem lvi1 = listViewMemory.Items[i];
                if (lvi1.SubItems[0].BackColor != Color.White)
                    lvi1.SubItems[0].BackColor = Color.White;
            }
            listViewMemory.Update();

            // INT register
            for (int i = 0; i < 256; i++)
            {

                ListViewItem lvi1 = listViewINT.Items[i];
               
                if (lvi1.SubItems[0].BackColor != Color.LightSkyBlue)
                    lvi1.SubItems[0].BackColor = Color.LightSkyBlue;

            }
            listViewINT.Update();

        }

        // reset (set to 0) all the computer elements
        void ResetAll()
        {           
            Change_A_Value("0");           
            Change_AddrBus_Value("0");            
            Change_AddrBusM_Value("0");            
            Change_C_Value("0");            
            Change_CurOper_Value("");
            Change_DataBus_Value("0");            
            Change_DataBusM_Value("0");            
            Change_E_Value("0");            
            Change_F_Value("0");            
            Change_ICODE_Value("0");            
            Change_IRAddr_Value("0");           
            Change_IRAm_Value("0");
            Change_IRCom_Value("0");            
            Change_MAR_Value("0");            
            Change_MBR_Value("0");           
            Change_O_Value("0");           
            Change_PC_Value("0");            
            Change_Port0_Value("0");           
            Change_Port1_Value("0");            
            Change_Port2_Value("0");            
            Change_Port3_Value("0");            
            Change_RWBus_Value("0");           
            Change_RWBusM_Value("0");           
            Change_S_Value("0");            
            Change_X_Value("0");
            Change_Z_Value("0");           
            Change_M_Value("0");           
            Change_ABin_Value("000000000000000000000000");            
            Change_MBRBin_Value("000000000000000000000000");            
            Change_ResultBin_Value("000000000000000000000000");
            

            //  code for reseting of INT list view   
            for (int i = 0; i < 256; i++)
            {

                ListViewItem lvi1 = listViewINT.Items[i];
                lvi1.SubItems[1].Text = "0"; 
                

            }
            listViewINT.Update();

            ResetColors();
        }

        // clicking on 'New Run' menu item,
        // stop running of assembly code (if runs), reset all the values and colors
        private void newRunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewRun();  
        }

        // stop running of assembly code (if runs), reset all the values and colors
        void NewRun()
        {
            StopRunThread();   // running or paused

            run.state = RunState.Stop;

            computer.ResetAll();
            ResetAll();
            listBoxOutput.Items.Clear();
            SetControlsEnable(true);
            buttonRunStop.Text = "Run";

        }


        // clicking on menu item 'Save Report'
        // saving created report in file in format 'txt'
        private void saveReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listBoxOutput.Items.Count == 0 || run.state == RunState.Run) return;

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.DefaultExt = "txt";
            saveDialog.AddExtension = true;
            saveDialog.FileName = "Report";
           
            saveDialog.OverwritePrompt = true;
            saveDialog.Title = "Save Report";
            saveDialog.ValidateNames = true;

            DialogResult dr = saveDialog.ShowDialog();

            if (dr == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                {
                    for (ushort i = 0; i < listBoxOutput.Items.Count; i++)
                    {                      
                        writer.WriteLine(listBoxOutput.Items[i].ToString());                         
                    }
                    writer.Close();
                }
            }
        }

        // clicking on button "Edit Code"
        // loading code from certain addresses of main memory to
        // 'Assembly Editor' dialog box for editting
        private void buttonLoadToEditor_Click(object sender, EventArgs e)
        {
            if (run.state == RunState.Run) return;

            string commands="; Add start address \r\n\r\n; Add number of lines \r\n\r\n";
            ushort StartAddress = (ushort)Convert.ToInt16(textBoxFrom.Text);
            ushort EndAddress = (ushort)Convert.ToInt16(textBoxTo.Text);

            for (ushort i = StartAddress; i <= EndAddress; i++)
            {
                if (listViewMemory.Items[i].SubItems[1].Text.Length > 0)
                {
                    commands += listViewMemory.Items[i].SubItems[0].Text;
                    commands += " ";
                    commands += listViewMemory.Items[i].SubItems[1].Text;
                    commands += "\r\n";
                }
            }

            AssemblerEditor aEditor = new AssemblerEditor();
            aEditor.textBoxCode.Text = commands;
            aEditor.ShowDialog();
            if (aEditor.IfMustBeLoaded)
            {
                NewRun();
                compiledProgram.Clear();
                compiledProgram = aEditor.compiledProgram.ToList();
                setProgramToMemory();
                textBoxFrom.Text = aEditor.StartAddress.ToString();
                textBoxTo.Text = "32767";
            }
            aEditor = null;
        }

        // clicking on "Set Events" menu item
        // invokes "Events" dialog box
        private void setEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Events eventsDlg = new Events();
            eventsDlg.mainFrame = this;
            eventsDlg.ShowDialog();
        }

        // clicking on "Set Events" button
        // invokes events that were set through using 'Events' dialog box
        private void buttonSetEvents_Click(object sender, EventArgs e)
        {
            if (b_int1 == true)
            {
                computer.INTreg.bits[int1] = 1;
                Change_IntList_Value(int1, "1");
            }
            if (b_int2 == true)
            {
                computer.INTreg.bits[int2] = 1;
                Change_IntList_Value(int2, "1");
            }
            if (b_int3 == true)
            {
                computer.INTreg.bits[int3] = 1;
                Change_IntList_Value(int3, "1");
            }
            if (b_int4 == true)
            {
                computer.INTreg.bits[int4] = 1;
                Change_IntList_Value(int4, "1");
            }

            if (b_port0 == true)
            {
                computer.port0.SetNumber((int)port0);
                Change_Port0_Value(port0.ToString());
            }
            if (b_port1 == true)
            {
                computer.port1.SetNumber((int)port1);
                Change_Port1_Value(port1.ToString());
            }
            if (b_port2 == true)
            {
                computer.port2.SetNumber((int)port2);
                Change_Port2_Value(port2.ToString());
            }
            if (b_port3 == true)
            {
                computer.port3.SetNumber((int)port3);
                Change_Port3_Value(port3.ToString());
            }

            short min = computer.INTreg.GetMinOneBit();
            if (min > -1)
            {
                computer.ICODE.SetNumber(min);
                Change_ICODE_Value(computer.ICODE.GetNumber().ToString());
            }
        }


        // Group of functions that are invoked by clicking on some object
        // of main frame, invoke Help.chm file with page describing
        // clicked object

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
             Help.ShowHelp(this, HelpFile, HelpNavigator.Topic,"Title.htm");
        }

        private void labelRegA_MouseClick(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterA.htm");
        }

        private void listViewMemory_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "MainMemory.htm");

            }
            else
            {

                int ind = listViewMemory.SelectedIndices[0];
                ListViewItem lvi1 = listViewMemory.Items[ind];
                string com = lvi1.SubItems[1].Text;
                AssemblyLineEditor ale = new AssemblyLineEditor();
                ale.textBoxAsLine.Text = com;
                ale.ShowDialog();

                if (ale.compiledProgramLine != null)
                {
                    setLineToMemory(ale.compiledProgramLine, (ushort)ind);
                     
                }
            }
            listViewMemory.SelectedIndices.Clear();

        }

        private void labelRegMBR_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterMBR.htm");
        }

        

        private void panelALU_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "ALU.htm");
        }

        private void labelRegPC_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterPC.htm");
        }

        private void labelRegMAR_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterMAR.htm");
        }

        private void labelRegX_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterX.htm");
        }

        private void labelRegICODE_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterICODE.htm");
        }

        private void labelRegABin_MouseClick(object sender, MouseEventArgs e)
        {
            panelALU_MouseClick(sender, e);
        }

        private void labelRegMBRinALU_MouseClick(object sender, MouseEventArgs e)
        {
            panelALU_MouseClick(sender, e);
        }

        private void labelResultALU_MouseClick(object sender, MouseEventArgs e)
        {
            panelALU_MouseClick(sender, e);
        }

        private void listViewINT_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterINT.htm");
        }

        private void labelRegE_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterEF.htm");
        }

        private void labelRegF_MouseClick(object sender, MouseEventArgs e)
        {
             labelRegE_MouseClick(sender, e);
        }

        private void labelRegM_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterSW.htm");
        }

        private void labelRegZ_MouseClick(object sender, MouseEventArgs e)
        {
            labelRegM_MouseClick(sender, e);
        }

        private void labelRegC_MouseClick(object sender, MouseEventArgs e)
        {
            labelRegM_MouseClick(sender, e);
        }

        private void labelRegS_MouseClick(object sender, MouseEventArgs e)
        {
            labelRegM_MouseClick(sender, e);
        }

        private void labelRegO_MouseClick(object sender, MouseEventArgs e)
        {
            labelRegM_MouseClick(sender, e);
        }

        private void panelCPU_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "CPU.htm");
        }

        private void labelIRCom_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "RegisterIR.htm");
        }

        private void labelIRAm_MouseClick(object sender, MouseEventArgs e)
        {
            labelIRCom_MouseClick( sender,  e);
        }

        private void labelRegIRAddr_MouseClick(object sender, MouseEventArgs e)
        {
            labelIRCom_MouseClick(sender, e);
        }

        private void labelRWBusM_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "Bus.htm");
        }

        private void labelAddrBusM_MouseClick(object sender, MouseEventArgs e)
        {
            labelRWBusM_MouseClick(sender, e);
        }

        private void labelDataBusM_MouseClick(object sender, MouseEventArgs e)
        {
            labelRWBusM_MouseClick(sender, e);
        }

        private void labelRWBus_MouseClick(object sender, MouseEventArgs e)
        {
            labelRWBusM_MouseClick(sender, e);
        }

        private void labelAddrBus_MouseClick(object sender, MouseEventArgs e)
        {
            labelRWBusM_MouseClick(sender, e);
        }

        private void labelDataBus_MouseClick(object sender, MouseEventArgs e)
        {
            labelRWBusM_MouseClick(sender, e);
        }

        private void panelIO_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "IO.htm");
        }

        private void labelPort0_MouseClick(object sender, MouseEventArgs e)
        {
            panelIO_MouseClick(sender, e);
        }

        private void labelPort1_MouseClick(object sender, MouseEventArgs e)
        {
            panelIO_MouseClick(sender, e);
        }

        private void labelPort2_MouseClick(object sender, MouseEventArgs e)
        {
            panelIO_MouseClick(sender, e);
        }

        private void labelPort3_MouseClick(object sender, MouseEventArgs e)
        {
            panelIO_MouseClick(sender, e);
        }


        private void listBoxOutput_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "ReportWindow.htm");
        }

        private void ControlPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                Help.ShowHelp(this, HelpFile, HelpNavigator.Topic, "ControlPanel.htm");
        }


        private void buttonRunStop_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick( sender, e);
        }

        private void buttonClearMem_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void buttonLoadToEditor_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void buttonSetEvents_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void checkBoxFastRun_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void trackBarSpeed_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void labelDelay_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void labelFrom_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }

        private void labelTo_MouseUp(object sender, MouseEventArgs e)
        {
            ControlPanel_MouseClick(sender, e);
        }


    }  // end class MainFrame

}
