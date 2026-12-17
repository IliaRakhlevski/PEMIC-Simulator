namespace Simulator
{
    partial class MainFrame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrame));
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.assemblerEditorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newRunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ControlPanel = new System.Windows.Forms.Panel();
            this.buttonSetEvents = new System.Windows.Forms.Button();
            this.buttonLoadToEditor = new System.Windows.Forms.Button();
            this.buttonClearMem = new System.Windows.Forms.Button();
            this.textBoxTo = new System.Windows.Forms.TextBox();
            this.textBoxFrom = new System.Windows.Forms.TextBox();
            this.labelTo = new System.Windows.Forms.Label();
            this.labelFrom = new System.Windows.Forms.Label();
            this.label5000 = new System.Windows.Forms.Label();
            this.label500 = new System.Windows.Forms.Label();
            this.labelDelay = new System.Windows.Forms.Label();
            this.buttonRunStop = new System.Windows.Forms.Button();
            this.checkBoxFastRun = new System.Windows.Forms.CheckBox();
            this.trackBarSpeed = new System.Windows.Forms.TrackBar();
            this.ComputerPanel = new System.Windows.Forms.Panel();
            this.labelCurOper = new System.Windows.Forms.Label();
            this.labelDataM = new System.Windows.Forms.Label();
            this.labelAddrM = new System.Windows.Forms.Label();
            this.labelRWM = new System.Windows.Forms.Label();
            this.labelDataBusM = new System.Windows.Forms.Label();
            this.labelAddrBusM = new System.Windows.Forms.Label();
            this.labelRWBusM = new System.Windows.Forms.Label();
            this.labelData = new System.Windows.Forms.Label();
            this.labelAddr = new System.Windows.Forms.Label();
            this.labelRW = new System.Windows.Forms.Label();
            this.labelDataBus = new System.Windows.Forms.Label();
            this.labelAddrBus = new System.Windows.Forms.Label();
            this.labelRWBus = new System.Windows.Forms.Label();
            this.labelIO = new System.Windows.Forms.Label();
            this.panelIO = new System.Windows.Forms.Panel();
            this.labelP3 = new System.Windows.Forms.Label();
            this.labelPort3 = new System.Windows.Forms.Label();
            this.labelP2 = new System.Windows.Forms.Label();
            this.labelPort2 = new System.Windows.Forms.Label();
            this.labelP1 = new System.Windows.Forms.Label();
            this.labelPort1 = new System.Windows.Forms.Label();
            this.labelP0 = new System.Windows.Forms.Label();
            this.labelPort0 = new System.Windows.Forms.Label();
            this.labelCPU = new System.Windows.Forms.Label();
            this.listViewMemory = new System.Windows.Forms.ListView();
            this.panelCPU = new System.Windows.Forms.Panel();
            this.labelS = new System.Windows.Forms.Label();
            this.labelRegS = new System.Windows.Forms.Label();
            this.labelC = new System.Windows.Forms.Label();
            this.labelRegC = new System.Windows.Forms.Label();
            this.labelO = new System.Windows.Forms.Label();
            this.labelRegO = new System.Windows.Forms.Label();
            this.labelZ = new System.Windows.Forms.Label();
            this.labelRegZ = new System.Windows.Forms.Label();
            this.labelM = new System.Windows.Forms.Label();
            this.labelRegM = new System.Windows.Forms.Label();
            this.labelICODE = new System.Windows.Forms.Label();
            this.labelRegICODE = new System.Windows.Forms.Label();
            this.labelIR = new System.Windows.Forms.Label();
            this.labelIRCom = new System.Windows.Forms.Label();
            this.labelIRAm = new System.Windows.Forms.Label();
            this.labelRegIRAddr = new System.Windows.Forms.Label();
            this.labelX = new System.Windows.Forms.Label();
            this.labelRegX = new System.Windows.Forms.Label();
            this.labelF = new System.Windows.Forms.Label();
            this.labelRegF = new System.Windows.Forms.Label();
            this.labelE = new System.Windows.Forms.Label();
            this.labelRegE = new System.Windows.Forms.Label();
            this.labelPC = new System.Windows.Forms.Label();
            this.labelRegPC = new System.Windows.Forms.Label();
            this.labelMAR = new System.Windows.Forms.Label();
            this.labelINT = new System.Windows.Forms.Label();
            this.listViewINT = new System.Windows.Forms.ListView();
            this.labelMBR = new System.Windows.Forms.Label();
            this.labelRegMBR = new System.Windows.Forms.Label();
            this.labelA = new System.Windows.Forms.Label();
            this.labelALU = new System.Windows.Forms.Label();
            this.panelALU = new System.Windows.Forms.Panel();
            this.labelRes = new System.Windows.Forms.Label();
            this.labelResultALU = new System.Windows.Forms.Label();
            this.labelRegMBRinALU = new System.Windows.Forms.Label();
            this.labelMBRinALU = new System.Windows.Forms.Label();
            this.labelAinALU = new System.Windows.Forms.Label();
            this.labelRegABin = new System.Windows.Forms.Label();
            this.labelRegMAR = new System.Windows.Forms.Label();
            this.labelRegA = new System.Windows.Forms.Label();
            this.labelMemory = new System.Windows.Forms.Label();
            this.listBoxOutput = new System.Windows.Forms.ListBox();
            this.MainMenu.SuspendLayout();
            this.ControlPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).BeginInit();
            this.ComputerPanel.SuspendLayout();
            this.panelIO.SuspendLayout();
            this.panelCPU.SuspendLayout();
            this.panelALU.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainMenu
            // 
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.assemblerEditorToolStripMenuItem,
            this.newRunToolStripMenuItem,
            this.saveReportToolStripMenuItem,
            this.setEventsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Size = new System.Drawing.Size(956, 24);
            this.MainMenu.TabIndex = 0;
            this.MainMenu.Text = "menuStrip1";
            // 
            // assemblerEditorToolStripMenuItem
            // 
            this.assemblerEditorToolStripMenuItem.Name = "assemblerEditorToolStripMenuItem";
            this.assemblerEditorToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.assemblerEditorToolStripMenuItem.Text = "Assembly Editor";
            this.assemblerEditorToolStripMenuItem.Click += new System.EventHandler(this.assemblerEditorToolStripMenuItem_Click);
            // 
            // newRunToolStripMenuItem
            // 
            this.newRunToolStripMenuItem.Name = "newRunToolStripMenuItem";
            this.newRunToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
            this.newRunToolStripMenuItem.Text = "New Run";
            this.newRunToolStripMenuItem.Click += new System.EventHandler(this.newRunToolStripMenuItem_Click);
            // 
            // saveReportToolStripMenuItem
            // 
            this.saveReportToolStripMenuItem.Name = "saveReportToolStripMenuItem";
            this.saveReportToolStripMenuItem.Size = new System.Drawing.Size(79, 20);
            this.saveReportToolStripMenuItem.Text = "Save Report";
            this.saveReportToolStripMenuItem.Click += new System.EventHandler(this.saveReportToolStripMenuItem_Click);
            // 
            // setEventsToolStripMenuItem
            // 
            this.setEventsToolStripMenuItem.Name = "setEventsToolStripMenuItem";
            this.setEventsToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.setEventsToolStripMenuItem.Text = "Set Events";
            this.setEventsToolStripMenuItem.Click += new System.EventHandler(this.setEventsToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Click += new System.EventHandler(this.helpToolStripMenuItem_Click);
            // 
            // ControlPanel
            // 
            this.ControlPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ControlPanel.Controls.Add(this.buttonSetEvents);
            this.ControlPanel.Controls.Add(this.buttonLoadToEditor);
            this.ControlPanel.Controls.Add(this.buttonClearMem);
            this.ControlPanel.Controls.Add(this.textBoxTo);
            this.ControlPanel.Controls.Add(this.textBoxFrom);
            this.ControlPanel.Controls.Add(this.labelTo);
            this.ControlPanel.Controls.Add(this.labelFrom);
            this.ControlPanel.Controls.Add(this.label5000);
            this.ControlPanel.Controls.Add(this.label500);
            this.ControlPanel.Controls.Add(this.labelDelay);
            this.ControlPanel.Controls.Add(this.buttonRunStop);
            this.ControlPanel.Controls.Add(this.checkBoxFastRun);
            this.ControlPanel.Controls.Add(this.trackBarSpeed);
            this.ControlPanel.Location = new System.Drawing.Point(12, 39);
            this.ControlPanel.Name = "ControlPanel";
            this.ControlPanel.Size = new System.Drawing.Size(236, 433);
            this.ControlPanel.TabIndex = 1;
            this.ControlPanel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ControlPanel_MouseClick);
            // 
            // buttonSetEvents
            // 
            this.buttonSetEvents.Location = new System.Drawing.Point(121, 385);
            this.buttonSetEvents.Name = "buttonSetEvents";
            this.buttonSetEvents.Size = new System.Drawing.Size(70, 38);
            this.buttonSetEvents.TabIndex = 12;
            this.buttonSetEvents.Text = "Set Events";
            this.buttonSetEvents.UseVisualStyleBackColor = true;
            this.buttonSetEvents.Click += new System.EventHandler(this.buttonSetEvents_Click);
            this.buttonSetEvents.MouseUp += new System.Windows.Forms.MouseEventHandler(this.buttonSetEvents_MouseUp);
            // 
            // buttonLoadToEditor
            // 
            this.buttonLoadToEditor.Location = new System.Drawing.Point(33, 388);
            this.buttonLoadToEditor.Name = "buttonLoadToEditor";
            this.buttonLoadToEditor.Size = new System.Drawing.Size(70, 38);
            this.buttonLoadToEditor.TabIndex = 11;
            this.buttonLoadToEditor.Text = "Edit Code";
            this.buttonLoadToEditor.UseVisualStyleBackColor = true;
            this.buttonLoadToEditor.Click += new System.EventHandler(this.buttonLoadToEditor_Click);
            this.buttonLoadToEditor.MouseUp += new System.Windows.Forms.MouseEventHandler(this.buttonLoadToEditor_MouseUp);
            // 
            // buttonClearMem
            // 
            this.buttonClearMem.Location = new System.Drawing.Point(33, 336);
            this.buttonClearMem.Name = "buttonClearMem";
            this.buttonClearMem.Size = new System.Drawing.Size(70, 38);
            this.buttonClearMem.TabIndex = 10;
            this.buttonClearMem.Text = "Clear Memory";
            this.buttonClearMem.UseVisualStyleBackColor = true;
            this.buttonClearMem.Click += new System.EventHandler(this.buttonClearMem_Click);
            this.buttonClearMem.MouseUp += new System.Windows.Forms.MouseEventHandler(this.buttonClearMem_MouseUp);
            // 
            // textBoxTo
            // 
            this.textBoxTo.Location = new System.Drawing.Point(80, 295);
            this.textBoxTo.Name = "textBoxTo";
            this.textBoxTo.Size = new System.Drawing.Size(51, 20);
            this.textBoxTo.TabIndex = 9;
            this.textBoxTo.Text = "32767";
            this.textBoxTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxTo_KeyPress);
            // 
            // textBoxFrom
            // 
            this.textBoxFrom.Location = new System.Drawing.Point(80, 251);
            this.textBoxFrom.Name = "textBoxFrom";
            this.textBoxFrom.Size = new System.Drawing.Size(51, 20);
            this.textBoxFrom.TabIndex = 8;
            this.textBoxFrom.Text = "32767";
            this.textBoxFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxFrom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFrom_KeyPress);
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(30, 302);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(20, 13);
            this.labelTo.TabIndex = 7;
            this.labelTo.Text = "To";
            this.labelTo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.labelTo_MouseUp);
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.Location = new System.Drawing.Point(26, 253);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(30, 13);
            this.labelFrom.TabIndex = 6;
            this.labelFrom.Text = "From";
            this.labelFrom.MouseUp += new System.Windows.Forms.MouseEventHandler(this.labelFrom_MouseUp);
            // 
            // label5000
            // 
            this.label5000.AutoSize = true;
            this.label5000.Location = new System.Drawing.Point(137, 94);
            this.label5000.Name = "label5000";
            this.label5000.Size = new System.Drawing.Size(31, 13);
            this.label5000.TabIndex = 5;
            this.label5000.Text = "5000";
            // 
            // label500
            // 
            this.label500.AutoSize = true;
            this.label500.Location = new System.Drawing.Point(28, 92);
            this.label500.Name = "label500";
            this.label500.Size = new System.Drawing.Size(25, 13);
            this.label500.TabIndex = 4;
            this.label500.Text = "500";
            // 
            // labelDelay
            // 
            this.labelDelay.AutoSize = true;
            this.labelDelay.Location = new System.Drawing.Point(57, 21);
            this.labelDelay.Name = "labelDelay";
            this.labelDelay.Size = new System.Drawing.Size(56, 13);
            this.labelDelay.TabIndex = 3;
            this.labelDelay.Text = "Delay (ms)";
            this.labelDelay.MouseUp += new System.Windows.Forms.MouseEventHandler(this.labelDelay_MouseUp);
            // 
            // buttonRunStop
            // 
            this.buttonRunStop.Location = new System.Drawing.Point(36, 165);
            this.buttonRunStop.Name = "buttonRunStop";
            this.buttonRunStop.Size = new System.Drawing.Size(70, 38);
            this.buttonRunStop.TabIndex = 2;
            this.buttonRunStop.Text = "Pause";
            this.buttonRunStop.UseVisualStyleBackColor = true;
            this.buttonRunStop.Click += new System.EventHandler(this.buttonRunStop_Click);
            this.buttonRunStop.MouseUp += new System.Windows.Forms.MouseEventHandler(this.buttonRunStop_MouseUp);
            // 
            // checkBoxFastRun
            // 
            this.checkBoxFastRun.AutoSize = true;
            this.checkBoxFastRun.Location = new System.Drawing.Point(37, 124);
            this.checkBoxFastRun.Name = "checkBoxFastRun";
            this.checkBoxFastRun.Size = new System.Drawing.Size(69, 17);
            this.checkBoxFastRun.TabIndex = 1;
            this.checkBoxFastRun.Text = "Fast Run";
            this.checkBoxFastRun.UseVisualStyleBackColor = true;
            this.checkBoxFastRun.MouseUp += new System.Windows.Forms.MouseEventHandler(this.checkBoxFastRun_MouseUp);
            // 
            // trackBarSpeed
            // 
            this.trackBarSpeed.Location = new System.Drawing.Point(27, 58);
            this.trackBarSpeed.Name = "trackBarSpeed";
            this.trackBarSpeed.Size = new System.Drawing.Size(140, 45);
            this.trackBarSpeed.TabIndex = 0;
            this.trackBarSpeed.Scroll += new System.EventHandler(this.trackBarSpeed_Scroll);
            this.trackBarSpeed.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBarSpeed_MouseUp);
            // 
            // ComputerPanel
            // 
            this.ComputerPanel.BackColor = System.Drawing.Color.Lavender;
            this.ComputerPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ComputerPanel.Controls.Add(this.labelCurOper);
            this.ComputerPanel.Controls.Add(this.labelDataM);
            this.ComputerPanel.Controls.Add(this.labelAddrM);
            this.ComputerPanel.Controls.Add(this.labelRWM);
            this.ComputerPanel.Controls.Add(this.labelDataBusM);
            this.ComputerPanel.Controls.Add(this.labelAddrBusM);
            this.ComputerPanel.Controls.Add(this.labelRWBusM);
            this.ComputerPanel.Controls.Add(this.labelData);
            this.ComputerPanel.Controls.Add(this.labelAddr);
            this.ComputerPanel.Controls.Add(this.labelRW);
            this.ComputerPanel.Controls.Add(this.labelDataBus);
            this.ComputerPanel.Controls.Add(this.labelAddrBus);
            this.ComputerPanel.Controls.Add(this.labelRWBus);
            this.ComputerPanel.Controls.Add(this.labelIO);
            this.ComputerPanel.Controls.Add(this.panelIO);
            this.ComputerPanel.Controls.Add(this.labelCPU);
            this.ComputerPanel.Controls.Add(this.listViewMemory);
            this.ComputerPanel.Controls.Add(this.panelCPU);
            this.ComputerPanel.Controls.Add(this.labelMemory);
            this.ComputerPanel.Location = new System.Drawing.Point(254, 40);
            this.ComputerPanel.Name = "ComputerPanel";
            this.ComputerPanel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ComputerPanel.Size = new System.Drawing.Size(695, 421);
            this.ComputerPanel.TabIndex = 2;
            // 
            // labelCurOper
            // 
            this.labelCurOper.AutoSize = true;
            this.labelCurOper.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.labelCurOper.ForeColor = System.Drawing.Color.DarkRed;
            this.labelCurOper.Location = new System.Drawing.Point(6, 394);
            this.labelCurOper.Name = "labelCurOper";
            this.labelCurOper.Size = new System.Drawing.Size(153, 20);
            this.labelCurOper.TabIndex = 20;
            this.labelCurOper.Text = "Current Operation";
            // 
            // labelDataM
            // 
            this.labelDataM.AutoSize = true;
            this.labelDataM.Location = new System.Drawing.Point(574, 368);
            this.labelDataM.Name = "labelDataM";
            this.labelDataM.Size = new System.Drawing.Size(30, 13);
            this.labelDataM.TabIndex = 19;
            this.labelDataM.Text = "Data";
            // 
            // labelAddrM
            // 
            this.labelAddrM.AutoSize = true;
            this.labelAddrM.Location = new System.Drawing.Point(569, 322);
            this.labelAddrM.Name = "labelAddrM";
            this.labelAddrM.Size = new System.Drawing.Size(45, 13);
            this.labelAddrM.TabIndex = 18;
            this.labelAddrM.Text = "Address";
            // 
            // labelRWM
            // 
            this.labelRWM.AutoSize = true;
            this.labelRWM.Location = new System.Drawing.Point(561, 266);
            this.labelRWM.Name = "labelRWM";
            this.labelRWM.Size = new System.Drawing.Size(63, 13);
            this.labelRWM.TabIndex = 17;
            this.labelRWM.Text = "Read/Write";
            // 
            // labelDataBusM
            // 
            this.labelDataBusM.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelDataBusM.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelDataBusM.Location = new System.Drawing.Point(564, 383);
            this.labelDataBusM.Name = "labelDataBusM";
            this.labelDataBusM.Size = new System.Drawing.Size(60, 20);
            this.labelDataBusM.TabIndex = 16;
            this.labelDataBusM.Text = "1";
            this.labelDataBusM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelDataBusM.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelDataBusM_MouseClick);
            // 
            // labelAddrBusM
            // 
            this.labelAddrBusM.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelAddrBusM.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelAddrBusM.Location = new System.Drawing.Point(564, 343);
            this.labelAddrBusM.Name = "labelAddrBusM";
            this.labelAddrBusM.Size = new System.Drawing.Size(60, 20);
            this.labelAddrBusM.TabIndex = 15;
            this.labelAddrBusM.Text = "1";
            this.labelAddrBusM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelAddrBusM.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelAddrBusM_MouseClick);
            // 
            // labelRWBusM
            // 
            this.labelRWBusM.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRWBusM.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRWBusM.Location = new System.Drawing.Point(564, 294);
            this.labelRWBusM.Name = "labelRWBusM";
            this.labelRWBusM.Size = new System.Drawing.Size(60, 20);
            this.labelRWBusM.TabIndex = 14;
            this.labelRWBusM.Text = "1";
            this.labelRWBusM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRWBusM.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRWBusM_MouseClick);
            // 
            // labelData
            // 
            this.labelData.AutoSize = true;
            this.labelData.Location = new System.Drawing.Point(26, 344);
            this.labelData.Name = "labelData";
            this.labelData.Size = new System.Drawing.Size(30, 13);
            this.labelData.TabIndex = 13;
            this.labelData.Text = "Data";
            // 
            // labelAddr
            // 
            this.labelAddr.AutoSize = true;
            this.labelAddr.Location = new System.Drawing.Point(21, 298);
            this.labelAddr.Name = "labelAddr";
            this.labelAddr.Size = new System.Drawing.Size(45, 13);
            this.labelAddr.TabIndex = 12;
            this.labelAddr.Text = "Address";
            // 
            // labelRW
            // 
            this.labelRW.AutoSize = true;
            this.labelRW.Location = new System.Drawing.Point(28, 253);
            this.labelRW.Name = "labelRW";
            this.labelRW.Size = new System.Drawing.Size(63, 13);
            this.labelRW.TabIndex = 11;
            this.labelRW.Text = "Read/Write";
            // 
            // labelDataBus
            // 
            this.labelDataBus.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelDataBus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelDataBus.Location = new System.Drawing.Point(16, 359);
            this.labelDataBus.Name = "labelDataBus";
            this.labelDataBus.Size = new System.Drawing.Size(60, 20);
            this.labelDataBus.TabIndex = 10;
            this.labelDataBus.Text = "1";
            this.labelDataBus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelDataBus.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelDataBus_MouseClick);
            // 
            // labelAddrBus
            // 
            this.labelAddrBus.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelAddrBus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelAddrBus.Location = new System.Drawing.Point(16, 319);
            this.labelAddrBus.Name = "labelAddrBus";
            this.labelAddrBus.Size = new System.Drawing.Size(60, 20);
            this.labelAddrBus.TabIndex = 9;
            this.labelAddrBus.Text = "1";
            this.labelAddrBus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelAddrBus.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelAddrBus_MouseClick);
            // 
            // labelRWBus
            // 
            this.labelRWBus.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRWBus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRWBus.Location = new System.Drawing.Point(16, 270);
            this.labelRWBus.Name = "labelRWBus";
            this.labelRWBus.Size = new System.Drawing.Size(60, 20);
            this.labelRWBus.TabIndex = 8;
            this.labelRWBus.Text = "1";
            this.labelRWBus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRWBus.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRWBus_MouseClick);
            // 
            // labelIO
            // 
            this.labelIO.AutoSize = true;
            this.labelIO.Location = new System.Drawing.Point(24, 15);
            this.labelIO.Name = "labelIO";
            this.labelIO.Size = new System.Drawing.Size(23, 13);
            this.labelIO.TabIndex = 7;
            this.labelIO.Text = "I/O";
            // 
            // panelIO
            // 
            this.panelIO.BackColor = System.Drawing.Color.Wheat;
            this.panelIO.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelIO.Controls.Add(this.labelP3);
            this.panelIO.Controls.Add(this.labelPort3);
            this.panelIO.Controls.Add(this.labelP2);
            this.panelIO.Controls.Add(this.labelPort2);
            this.panelIO.Controls.Add(this.labelP1);
            this.panelIO.Controls.Add(this.labelPort1);
            this.panelIO.Controls.Add(this.labelP0);
            this.panelIO.Controls.Add(this.labelPort0);
            this.panelIO.Location = new System.Drawing.Point(2, 52);
            this.panelIO.Name = "panelIO";
            this.panelIO.Size = new System.Drawing.Size(83, 177);
            this.panelIO.TabIndex = 6;
            this.panelIO.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelIO_MouseClick);
            // 
            // labelP3
            // 
            this.labelP3.AutoSize = true;
            this.labelP3.Location = new System.Drawing.Point(22, 130);
            this.labelP3.Name = "labelP3";
            this.labelP3.Size = new System.Drawing.Size(35, 13);
            this.labelP3.TabIndex = 8;
            this.labelP3.Text = "Port 3";
            // 
            // labelPort3
            // 
            this.labelPort3.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelPort3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelPort3.Location = new System.Drawing.Point(9, 148);
            this.labelPort3.Name = "labelPort3";
            this.labelPort3.Size = new System.Drawing.Size(60, 20);
            this.labelPort3.TabIndex = 7;
            this.labelPort3.Text = "16655898";
            this.labelPort3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPort3.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelPort3_MouseClick);
            // 
            // labelP2
            // 
            this.labelP2.AutoSize = true;
            this.labelP2.Location = new System.Drawing.Point(22, 84);
            this.labelP2.Name = "labelP2";
            this.labelP2.Size = new System.Drawing.Size(35, 13);
            this.labelP2.TabIndex = 6;
            this.labelP2.Text = "Port 2";
            // 
            // labelPort2
            // 
            this.labelPort2.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelPort2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelPort2.Location = new System.Drawing.Point(9, 102);
            this.labelPort2.Name = "labelPort2";
            this.labelPort2.Size = new System.Drawing.Size(60, 20);
            this.labelPort2.TabIndex = 5;
            this.labelPort2.Text = "16655898";
            this.labelPort2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPort2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelPort2_MouseClick);
            // 
            // labelP1
            // 
            this.labelP1.AutoSize = true;
            this.labelP1.Location = new System.Drawing.Point(22, 41);
            this.labelP1.Name = "labelP1";
            this.labelP1.Size = new System.Drawing.Size(32, 13);
            this.labelP1.TabIndex = 4;
            this.labelP1.Text = "Port1";
            // 
            // labelPort1
            // 
            this.labelPort1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelPort1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelPort1.Location = new System.Drawing.Point(9, 59);
            this.labelPort1.Name = "labelPort1";
            this.labelPort1.Size = new System.Drawing.Size(60, 20);
            this.labelPort1.TabIndex = 3;
            this.labelPort1.Text = "-16655898";
            this.labelPort1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPort1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelPort1_MouseClick);
            // 
            // labelP0
            // 
            this.labelP0.AutoSize = true;
            this.labelP0.Location = new System.Drawing.Point(25, 2);
            this.labelP0.Name = "labelP0";
            this.labelP0.Size = new System.Drawing.Size(38, 13);
            this.labelP0.TabIndex = 2;
            this.labelP0.Text = "Port 0 ";
            // 
            // labelPort0
            // 
            this.labelPort0.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelPort0.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelPort0.Location = new System.Drawing.Point(12, 18);
            this.labelPort0.Name = "labelPort0";
            this.labelPort0.Size = new System.Drawing.Size(60, 20);
            this.labelPort0.TabIndex = 1;
            this.labelPort0.Text = "16655898";
            this.labelPort0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPort0.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelPort0_MouseClick);
            // 
            // labelCPU
            // 
            this.labelCPU.AutoSize = true;
            this.labelCPU.Location = new System.Drawing.Point(284, 9);
            this.labelCPU.Name = "labelCPU";
            this.labelCPU.Size = new System.Drawing.Size(29, 13);
            this.labelCPU.TabIndex = 5;
            this.labelCPU.Text = "CPU";
            // 
            // listViewMemory
            // 
            this.listViewMemory.FullRowSelect = true;
            this.listViewMemory.GridLines = true;
            this.listViewMemory.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listViewMemory.Location = new System.Drawing.Point(598, 56);
            this.listViewMemory.MultiSelect = false;
            this.listViewMemory.Name = "listViewMemory";
            this.listViewMemory.Size = new System.Drawing.Size(95, 207);
            this.listViewMemory.TabIndex = 2;
            this.listViewMemory.UseCompatibleStateImageBehavior = false;
            this.listViewMemory.View = System.Windows.Forms.View.List;
            this.listViewMemory.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewMemory_MouseClick);
            // 
            // panelCPU
            // 
            this.panelCPU.BackColor = System.Drawing.Color.Wheat;
            this.panelCPU.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelCPU.Controls.Add(this.labelS);
            this.panelCPU.Controls.Add(this.labelRegS);
            this.panelCPU.Controls.Add(this.labelC);
            this.panelCPU.Controls.Add(this.labelRegC);
            this.panelCPU.Controls.Add(this.labelO);
            this.panelCPU.Controls.Add(this.labelRegO);
            this.panelCPU.Controls.Add(this.labelZ);
            this.panelCPU.Controls.Add(this.labelRegZ);
            this.panelCPU.Controls.Add(this.labelM);
            this.panelCPU.Controls.Add(this.labelRegM);
            this.panelCPU.Controls.Add(this.labelICODE);
            this.panelCPU.Controls.Add(this.labelRegICODE);
            this.panelCPU.Controls.Add(this.labelIR);
            this.panelCPU.Controls.Add(this.labelIRCom);
            this.panelCPU.Controls.Add(this.labelIRAm);
            this.panelCPU.Controls.Add(this.labelRegIRAddr);
            this.panelCPU.Controls.Add(this.labelX);
            this.panelCPU.Controls.Add(this.labelRegX);
            this.panelCPU.Controls.Add(this.labelF);
            this.panelCPU.Controls.Add(this.labelRegF);
            this.panelCPU.Controls.Add(this.labelE);
            this.panelCPU.Controls.Add(this.labelRegE);
            this.panelCPU.Controls.Add(this.labelPC);
            this.panelCPU.Controls.Add(this.labelRegPC);
            this.panelCPU.Controls.Add(this.labelMAR);
            this.panelCPU.Controls.Add(this.labelINT);
            this.panelCPU.Controls.Add(this.listViewINT);
            this.panelCPU.Controls.Add(this.labelMBR);
            this.panelCPU.Controls.Add(this.labelRegMBR);
            this.panelCPU.Controls.Add(this.labelA);
            this.panelCPU.Controls.Add(this.labelALU);
            this.panelCPU.Controls.Add(this.panelALU);
            this.panelCPU.Controls.Add(this.labelRegMAR);
            this.panelCPU.Controls.Add(this.labelRegA);
            this.panelCPU.Location = new System.Drawing.Point(91, 43);
            this.panelCPU.Name = "panelCPU";
            this.panelCPU.Size = new System.Drawing.Size(452, 338);
            this.panelCPU.TabIndex = 4;
            this.panelCPU.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelCPU_MouseClick);
            // 
            // labelS
            // 
            this.labelS.AutoSize = true;
            this.labelS.Location = new System.Drawing.Point(171, 178);
            this.labelS.Name = "labelS";
            this.labelS.Size = new System.Drawing.Size(14, 13);
            this.labelS.TabIndex = 33;
            this.labelS.Text = "S";
            // 
            // labelRegS
            // 
            this.labelRegS.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegS.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegS.Location = new System.Drawing.Point(171, 198);
            this.labelRegS.Name = "labelRegS";
            this.labelRegS.Size = new System.Drawing.Size(15, 20);
            this.labelRegS.TabIndex = 32;
            this.labelRegS.Text = "0";
            this.labelRegS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegS.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegS_MouseClick);
            // 
            // labelC
            // 
            this.labelC.AutoSize = true;
            this.labelC.Location = new System.Drawing.Point(136, 147);
            this.labelC.Name = "labelC";
            this.labelC.Size = new System.Drawing.Size(14, 13);
            this.labelC.TabIndex = 31;
            this.labelC.Text = "C";
            // 
            // labelRegC
            // 
            this.labelRegC.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegC.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegC.Location = new System.Drawing.Point(136, 171);
            this.labelRegC.Name = "labelRegC";
            this.labelRegC.Size = new System.Drawing.Size(15, 20);
            this.labelRegC.TabIndex = 30;
            this.labelRegC.Text = "0";
            this.labelRegC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegC.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegC_MouseClick);
            // 
            // labelO
            // 
            this.labelO.AutoSize = true;
            this.labelO.Location = new System.Drawing.Point(218, 143);
            this.labelO.Name = "labelO";
            this.labelO.Size = new System.Drawing.Size(15, 13);
            this.labelO.TabIndex = 29;
            this.labelO.Text = "O";
            // 
            // labelRegO
            // 
            this.labelRegO.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegO.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegO.Location = new System.Drawing.Point(217, 163);
            this.labelRegO.Name = "labelRegO";
            this.labelRegO.Size = new System.Drawing.Size(15, 20);
            this.labelRegO.TabIndex = 28;
            this.labelRegO.Text = "0";
            this.labelRegO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegO.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegO_MouseClick);
            // 
            // labelZ
            // 
            this.labelZ.AutoSize = true;
            this.labelZ.Location = new System.Drawing.Point(82, 121);
            this.labelZ.Name = "labelZ";
            this.labelZ.Size = new System.Drawing.Size(14, 13);
            this.labelZ.TabIndex = 27;
            this.labelZ.Text = "Z";
            // 
            // labelRegZ
            // 
            this.labelRegZ.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegZ.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegZ.Location = new System.Drawing.Point(83, 160);
            this.labelRegZ.Name = "labelRegZ";
            this.labelRegZ.Size = new System.Drawing.Size(15, 20);
            this.labelRegZ.TabIndex = 26;
            this.labelRegZ.Text = "0";
            this.labelRegZ.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegZ.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegZ_MouseClick);
            // 
            // labelM
            // 
            this.labelM.AutoSize = true;
            this.labelM.Location = new System.Drawing.Point(31, 111);
            this.labelM.Name = "labelM";
            this.labelM.Size = new System.Drawing.Size(16, 13);
            this.labelM.TabIndex = 25;
            this.labelM.Text = "M";
            // 
            // labelRegM
            // 
            this.labelRegM.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegM.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegM.Location = new System.Drawing.Point(32, 143);
            this.labelRegM.Name = "labelRegM";
            this.labelRegM.Size = new System.Drawing.Size(15, 20);
            this.labelRegM.TabIndex = 24;
            this.labelRegM.Text = "0";
            this.labelRegM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegM.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegM_MouseClick);
            // 
            // labelICODE
            // 
            this.labelICODE.AutoSize = true;
            this.labelICODE.Location = new System.Drawing.Point(343, 263);
            this.labelICODE.Name = "labelICODE";
            this.labelICODE.Size = new System.Drawing.Size(40, 13);
            this.labelICODE.TabIndex = 23;
            this.labelICODE.Text = "ICODE";
            // 
            // labelRegICODE
            // 
            this.labelRegICODE.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegICODE.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegICODE.Location = new System.Drawing.Point(321, 297);
            this.labelRegICODE.Name = "labelRegICODE";
            this.labelRegICODE.Size = new System.Drawing.Size(38, 20);
            this.labelRegICODE.TabIndex = 22;
            this.labelRegICODE.Text = "256";
            this.labelRegICODE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegICODE.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegICODE_MouseClick);
            // 
            // labelIR
            // 
            this.labelIR.AutoSize = true;
            this.labelIR.Location = new System.Drawing.Point(256, 236);
            this.labelIR.Name = "labelIR";
            this.labelIR.Size = new System.Drawing.Size(18, 13);
            this.labelIR.TabIndex = 21;
            this.labelIR.Text = "IR";
            // 
            // labelIRCom
            // 
            this.labelIRCom.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelIRCom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelIRCom.Location = new System.Drawing.Point(210, 260);
            this.labelIRCom.Name = "labelIRCom";
            this.labelIRCom.Size = new System.Drawing.Size(41, 20);
            this.labelIRCom.TabIndex = 20;
            this.labelIRCom.Text = "LDSW";
            this.labelIRCom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelIRCom.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelIRCom_MouseClick);
            // 
            // labelIRAm
            // 
            this.labelIRAm.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelIRAm.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelIRAm.Location = new System.Drawing.Point(257, 260);
            this.labelIRAm.Name = "labelIRAm";
            this.labelIRAm.Size = new System.Drawing.Size(15, 20);
            this.labelIRAm.TabIndex = 19;
            this.labelIRAm.Text = "1";
            this.labelIRAm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelIRAm.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelIRAm_MouseClick);
            // 
            // labelRegIRAddr
            // 
            this.labelRegIRAddr.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegIRAddr.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegIRAddr.Location = new System.Drawing.Point(278, 260);
            this.labelRegIRAddr.Name = "labelRegIRAddr";
            this.labelRegIRAddr.Size = new System.Drawing.Size(50, 20);
            this.labelRegIRAddr.TabIndex = 18;
            this.labelRegIRAddr.Text = "32767";
            this.labelRegIRAddr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegIRAddr.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegIRAddr_MouseClick);
            // 
            // labelX
            // 
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(133, 229);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(14, 13);
            this.labelX.TabIndex = 17;
            this.labelX.Text = "X";
            // 
            // labelRegX
            // 
            this.labelRegX.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegX.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegX.Location = new System.Drawing.Point(123, 260);
            this.labelRegX.Name = "labelRegX";
            this.labelRegX.Size = new System.Drawing.Size(50, 20);
            this.labelRegX.TabIndex = 16;
            this.labelRegX.Text = "32676";
            this.labelRegX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegX.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegX_MouseClick);
            // 
            // labelF
            // 
            this.labelF.AutoSize = true;
            this.labelF.Location = new System.Drawing.Point(50, 4);
            this.labelF.Name = "labelF";
            this.labelF.Size = new System.Drawing.Size(13, 13);
            this.labelF.TabIndex = 15;
            this.labelF.Text = "F";
            // 
            // labelRegF
            // 
            this.labelRegF.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegF.Location = new System.Drawing.Point(48, 32);
            this.labelRegF.Name = "labelRegF";
            this.labelRegF.Size = new System.Drawing.Size(15, 20);
            this.labelRegF.TabIndex = 14;
            this.labelRegF.Text = "1";
            this.labelRegF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegF.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegF_MouseClick);
            // 
            // labelE
            // 
            this.labelE.AutoSize = true;
            this.labelE.Location = new System.Drawing.Point(21, 4);
            this.labelE.Name = "labelE";
            this.labelE.Size = new System.Drawing.Size(14, 13);
            this.labelE.TabIndex = 13;
            this.labelE.Text = "E";
            // 
            // labelRegE
            // 
            this.labelRegE.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegE.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegE.Location = new System.Drawing.Point(27, 32);
            this.labelRegE.Name = "labelRegE";
            this.labelRegE.Size = new System.Drawing.Size(15, 20);
            this.labelRegE.TabIndex = 12;
            this.labelRegE.Text = "0";
            this.labelRegE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegE.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegE_MouseClick);
            // 
            // labelPC
            // 
            this.labelPC.AutoSize = true;
            this.labelPC.Location = new System.Drawing.Point(152, 81);
            this.labelPC.Name = "labelPC";
            this.labelPC.Size = new System.Drawing.Size(21, 13);
            this.labelPC.TabIndex = 11;
            this.labelPC.Text = "PC";
            // 
            // labelRegPC
            // 
            this.labelRegPC.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegPC.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegPC.Location = new System.Drawing.Point(136, 108);
            this.labelRegPC.Name = "labelRegPC";
            this.labelRegPC.Size = new System.Drawing.Size(50, 20);
            this.labelRegPC.TabIndex = 10;
            this.labelRegPC.Text = "32676";
            this.labelRegPC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegPC.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegPC_MouseClick);
            // 
            // labelMAR
            // 
            this.labelMAR.AutoSize = true;
            this.labelMAR.Location = new System.Drawing.Point(45, 260);
            this.labelMAR.Name = "labelMAR";
            this.labelMAR.Size = new System.Drawing.Size(31, 13);
            this.labelMAR.TabIndex = 9;
            this.labelMAR.Text = "MAR";
            // 
            // labelINT
            // 
            this.labelINT.AutoSize = true;
            this.labelINT.Location = new System.Drawing.Point(382, 233);
            this.labelINT.Name = "labelINT";
            this.labelINT.Size = new System.Drawing.Size(25, 13);
            this.labelINT.TabIndex = 8;
            this.labelINT.Text = "INT";
            // 
            // listViewINT
            // 
            this.listViewINT.BackColor = System.Drawing.Color.LightSkyBlue;
            this.listViewINT.FullRowSelect = true;
            this.listViewINT.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewINT.Location = new System.Drawing.Point(385, 260);
            this.listViewINT.MultiSelect = false;
            this.listViewINT.Name = "listViewINT";
            this.listViewINT.Size = new System.Drawing.Size(25, 74);
            this.listViewINT.TabIndex = 7;
            this.listViewINT.UseCompatibleStateImageBehavior = false;
            this.listViewINT.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewINT_MouseClick);
            // 
            // labelMBR
            // 
            this.labelMBR.AutoSize = true;
            this.labelMBR.Location = new System.Drawing.Point(362, 29);
            this.labelMBR.Name = "labelMBR";
            this.labelMBR.Size = new System.Drawing.Size(31, 13);
            this.labelMBR.TabIndex = 6;
            this.labelMBR.Text = "MBR";
            // 
            // labelRegMBR
            // 
            this.labelRegMBR.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegMBR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegMBR.Location = new System.Drawing.Point(351, 59);
            this.labelRegMBR.Name = "labelRegMBR";
            this.labelRegMBR.Size = new System.Drawing.Size(60, 20);
            this.labelRegMBR.TabIndex = 5;
            this.labelRegMBR.Text = "ADD 1 32767";
            this.labelRegMBR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegMBR.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegMBR_MouseClick);
            // 
            // labelA
            // 
            this.labelA.AutoSize = true;
            this.labelA.Location = new System.Drawing.Point(286, 9);
            this.labelA.Name = "labelA";
            this.labelA.Size = new System.Drawing.Size(14, 13);
            this.labelA.TabIndex = 4;
            this.labelA.Text = "A";
            // 
            // labelALU
            // 
            this.labelALU.AutoSize = true;
            this.labelALU.Location = new System.Drawing.Point(295, 97);
            this.labelALU.Name = "labelALU";
            this.labelALU.Size = new System.Drawing.Size(28, 13);
            this.labelALU.TabIndex = 3;
            this.labelALU.Text = "ALU";
            // 
            // panelALU
            // 
            this.panelALU.BackColor = System.Drawing.Color.Bisque;
            this.panelALU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelALU.Controls.Add(this.labelRes);
            this.panelALU.Controls.Add(this.labelResultALU);
            this.panelALU.Controls.Add(this.labelRegMBRinALU);
            this.panelALU.Controls.Add(this.labelMBRinALU);
            this.panelALU.Controls.Add(this.labelAinALU);
            this.panelALU.Controls.Add(this.labelRegABin);
            this.panelALU.Location = new System.Drawing.Point(259, 121);
            this.panelALU.Name = "panelALU";
            this.panelALU.Size = new System.Drawing.Size(186, 109);
            this.panelALU.TabIndex = 2;
            this.panelALU.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelALU_MouseClick);
            // 
            // labelRes
            // 
            this.labelRes.AutoSize = true;
            this.labelRes.Location = new System.Drawing.Point(5, 84);
            this.labelRes.Name = "labelRes";
            this.labelRes.Size = new System.Drawing.Size(37, 13);
            this.labelRes.TabIndex = 23;
            this.labelRes.Text = "Result";
            // 
            // labelResultALU
            // 
            this.labelResultALU.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelResultALU.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelResultALU.Location = new System.Drawing.Point(23, 57);
            this.labelResultALU.Name = "labelResultALU";
            this.labelResultALU.Size = new System.Drawing.Size(158, 15);
            this.labelResultALU.TabIndex = 22;
            this.labelResultALU.Text = "000000000000000000000000";
            this.labelResultALU.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelResultALU.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelResultALU_MouseClick);
            // 
            // labelRegMBRinALU
            // 
            this.labelRegMBRinALU.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegMBRinALU.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegMBRinALU.Location = new System.Drawing.Point(27, 29);
            this.labelRegMBRinALU.Name = "labelRegMBRinALU";
            this.labelRegMBRinALU.Size = new System.Drawing.Size(158, 15);
            this.labelRegMBRinALU.TabIndex = 21;
            this.labelRegMBRinALU.Text = "000000000000000000000000";
            this.labelRegMBRinALU.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegMBRinALU.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegMBRinALU_MouseClick);
            // 
            // labelMBRinALU
            // 
            this.labelMBRinALU.AutoSize = true;
            this.labelMBRinALU.Location = new System.Drawing.Point(-3, 38);
            this.labelMBRinALU.Name = "labelMBRinALU";
            this.labelMBRinALU.Size = new System.Drawing.Size(31, 13);
            this.labelMBRinALU.TabIndex = 20;
            this.labelMBRinALU.Text = "MBR";
            // 
            // labelAinALU
            // 
            this.labelAinALU.AutoSize = true;
            this.labelAinALU.Location = new System.Drawing.Point(3, 9);
            this.labelAinALU.Name = "labelAinALU";
            this.labelAinALU.Size = new System.Drawing.Size(14, 13);
            this.labelAinALU.TabIndex = 5;
            this.labelAinALU.Text = "A";
            // 
            // labelRegABin
            // 
            this.labelRegABin.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegABin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegABin.Location = new System.Drawing.Point(23, 9);
            this.labelRegABin.Name = "labelRegABin";
            this.labelRegABin.Size = new System.Drawing.Size(158, 16);
            this.labelRegABin.TabIndex = 0;
            this.labelRegABin.Text = "0000000000000000000000000";
            this.labelRegABin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegABin.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegABin_MouseClick);
            // 
            // labelRegMAR
            // 
            this.labelRegMAR.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegMAR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegMAR.Location = new System.Drawing.Point(32, 297);
            this.labelRegMAR.Name = "labelRegMAR";
            this.labelRegMAR.Size = new System.Drawing.Size(50, 20);
            this.labelRegMAR.TabIndex = 1;
            this.labelRegMAR.Text = "32676";
            this.labelRegMAR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegMAR.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegMAR_MouseClick);
            // 
            // labelRegA
            // 
            this.labelRegA.BackColor = System.Drawing.Color.LightSkyBlue;
            this.labelRegA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelRegA.Location = new System.Drawing.Point(278, 32);
            this.labelRegA.Name = "labelRegA";
            this.labelRegA.Size = new System.Drawing.Size(60, 20);
            this.labelRegA.TabIndex = 0;
            this.labelRegA.Text = "-16655898";
            this.labelRegA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRegA.MouseClick += new System.Windows.Forms.MouseEventHandler(this.labelRegA_MouseClick);
            // 
            // labelMemory
            // 
            this.labelMemory.AutoSize = true;
            this.labelMemory.Location = new System.Drawing.Point(560, 11);
            this.labelMemory.Name = "labelMemory";
            this.labelMemory.Size = new System.Drawing.Size(55, 13);
            this.labelMemory.TabIndex = 3;
            this.labelMemory.Text = "MEMORY";
            // 
            // listBoxOutput
            // 
            this.listBoxOutput.FormattingEnabled = true;
            this.listBoxOutput.Location = new System.Drawing.Point(257, 468);
            this.listBoxOutput.Name = "listBoxOutput";
            this.listBoxOutput.Size = new System.Drawing.Size(429, 30);
            this.listBoxOutput.TabIndex = 3;
            this.listBoxOutput.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxOutput_MouseDown);
            // 
            // MainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(956, 525);
            this.Controls.Add(this.listBoxOutput);
            this.Controls.Add(this.ComputerPanel);
            this.Controls.Add(this.ControlPanel);
            this.Controls.Add(this.MainMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.MaximizeBox = false;
            this.Name = "MainFrame";
            this.Text = "PEMIC Simulator";
            this.Load += new System.EventHandler(this.MainFrame_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrame_FormClosing);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.ControlPanel.ResumeLayout(false);
            this.ControlPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).EndInit();
            this.ComputerPanel.ResumeLayout(false);
            this.ComputerPanel.PerformLayout();
            this.panelIO.ResumeLayout(false);
            this.panelIO.PerformLayout();
            this.panelCPU.ResumeLayout(false);
            this.panelCPU.PerformLayout();
            this.panelALU.ResumeLayout(false);
            this.panelALU.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.Panel ControlPanel;
        private System.Windows.Forms.Panel ComputerPanel;
        private System.Windows.Forms.Label labelMemory;
        private System.Windows.Forms.Panel panelCPU;
        private System.Windows.Forms.Label labelCPU;
        private System.Windows.Forms.Panel panelIO;
        private System.Windows.Forms.Label labelIO;
        private System.Windows.Forms.Panel panelALU;
        private System.Windows.Forms.Label labelALU;
        private System.Windows.Forms.Label labelA;
        private System.Windows.Forms.Label labelMBR;
        private System.Windows.Forms.Label labelINT;
        private System.Windows.Forms.Label labelMAR;
        private System.Windows.Forms.Label labelPC;
        private System.Windows.Forms.Label labelE;
        private System.Windows.Forms.Label labelF;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.Label labelIR;
        private System.Windows.Forms.Label labelICODE;
        private System.Windows.Forms.Label labelM;
        private System.Windows.Forms.Label labelZ;
        private System.Windows.Forms.Label labelO;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.Label labelS;
        private System.Windows.Forms.Label labelRW;
        private System.Windows.Forms.Label labelAddr;
        private System.Windows.Forms.Label labelData;
        private System.Windows.Forms.Label labelDataM;
        private System.Windows.Forms.Label labelAddrM;
        private System.Windows.Forms.Label labelRWM;
        private System.Windows.Forms.Label labelAinALU;
        private System.Windows.Forms.Label labelMBRinALU;
        private System.Windows.Forms.Label labelRes;
        private System.Windows.Forms.Label labelP0;
        private System.Windows.Forms.Label labelP1;
        private System.Windows.Forms.Label labelP2;
        private System.Windows.Forms.Label labelP3;
        private System.Windows.Forms.TrackBar trackBarSpeed;
        private System.Windows.Forms.CheckBox checkBoxFastRun;
        private System.Windows.Forms.Button buttonRunStop;
        private System.Windows.Forms.Label labelDelay;
        private System.Windows.Forms.Label label500;
        private System.Windows.Forms.Label label5000;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.TextBox textBoxFrom;
        private System.Windows.Forms.TextBox textBoxTo;
        private System.Windows.Forms.ToolStripMenuItem assemblerEditorToolStripMenuItem;
        private System.Windows.Forms.Button buttonClearMem;
        public System.Windows.Forms.ListView listViewMemory;
        public System.Windows.Forms.Label labelDataBusM;
        public System.Windows.Forms.Label labelAddrBusM;
        public System.Windows.Forms.Label labelRWBusM;
        public System.Windows.Forms.Label labelRegA;
        public System.Windows.Forms.Label labelRegMAR;
        public System.Windows.Forms.Label labelRegMBR;
        public System.Windows.Forms.ListView listViewINT;
        public System.Windows.Forms.Label labelRegPC;
        public System.Windows.Forms.Label labelRegE;
        public System.Windows.Forms.Label labelRegF;
        public System.Windows.Forms.Label labelRegX;
        public System.Windows.Forms.Label labelRegIRAddr;
        public System.Windows.Forms.Label labelIRCom;
        public System.Windows.Forms.Label labelIRAm;
        public System.Windows.Forms.Label labelRegICODE;
        public System.Windows.Forms.Label labelRegZ;
        public System.Windows.Forms.Label labelRegO;
        public System.Windows.Forms.Label labelRegC;
        public System.Windows.Forms.Label labelRegS;
        public System.Windows.Forms.Label labelRWBus;
        public System.Windows.Forms.Label labelAddrBus;
        public System.Windows.Forms.Label labelDataBus;
        public System.Windows.Forms.Label labelRegABin;
        public System.Windows.Forms.Label labelRegMBRinALU;
        public System.Windows.Forms.Label labelResultALU;
        public System.Windows.Forms.Label labelPort0;
        public System.Windows.Forms.Label labelPort1;
        public System.Windows.Forms.Label labelPort2;
        public System.Windows.Forms.Label labelPort3;
        public System.Windows.Forms.Label labelCurOper;
        public System.Windows.Forms.ListBox listBoxOutput;
        private System.Windows.Forms.ToolStripMenuItem newRunToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveReportToolStripMenuItem;
        private System.Windows.Forms.Button buttonLoadToEditor;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        public System.Windows.Forms.Label labelRegM;
        private System.Windows.Forms.ToolStripMenuItem setEventsToolStripMenuItem;
        private System.Windows.Forms.Button buttonSetEvents;
    }
}

