using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;



namespace Simulator
{

    // state of assembly code running
    public enum RunState
    {
      Run,       // running
      Pause,     // suspended
      Stop       // no running
    }
   
    //  class performing running of assembly code in main memory
    public class Running
    {
        public UInt16 StartAddress;          // start address of running
        public UInt16 EndAddress;            // end address of running
        public AssemblerLine assemblerLine;  // assembler line to be performed
        public MainFrame MainForm;           // main form of program
        public Computer computer;            // logic computer
        public UInt16 delay;                 // delay for running (ms)
        public bool IfFastRun;               // if fast (without UI updating ) running
        public volatile RunState state;      // state of running process (read by UI thread)
        string cur_oper_string;              // string for current operation value
        Color backColor;                     // default color of computer elements
        public volatile bool IfClose;        // if running thread is closed (set by UI thread)

        // signaled = running, non-signaled = paused;
        // the running thread waits on it at every step
        public ManualResetEvent PauseEvent = new ManualResetEvent(true);


        // constructor of the class
        public Running(MainFrame UI)
        {
            // some initializations
            MainForm = UI;
            computer = UI.computer;
            delay = 2000;
            StartAddress = 0;
            EndAddress = 0;
            IfFastRun = false;
            state = RunState.Stop;
        }


        // delay of assembly code run process
        void Delay()
        {
            if (!IfFastRun)
                 Thread.Sleep(delay);
            PauseEvent.WaitOne();   // blocks here while paused
            if (IfClose == true)
            {
                Exception ex = new Exception("Close application");
                throw ex;
            }
        }

        /************************* COMMAND  EXECUTION ****************************/
        // this function is dispatcher: it invokes certain function according 
        // to command must be executed
        void ExecuteAssemblyLine()
        {
            if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.LDX)
                commandLDX();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.STX)
                commandSTX();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.LDSW)
                commandLDSW();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.STSW)
                commandSTSW();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.ADD)
                PerformALUCommand(AssemblerCommand.ADD, "Execute ADD command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.SUB)
                PerformALUCommand(AssemblerCommand.SUB, "Execute SUB command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.SHL)
                PerformALUCommand(AssemblerCommand.SHL, "Execute SHL command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.CMP)
                PerformALUCommand(AssemblerCommand.CMP, "Execute CMP command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.AND)
                PerformALUCommand(AssemblerCommand.AND, "Execute AND command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.OR)
                PerformALUCommand(AssemblerCommand.OR, "Execute OR command");
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.LDA)
                commandLDA();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.STA)
                commandSTA();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.JMP)
                Jump();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.JE)
                commandJE();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.JG)
                commandJG();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.JL)
                commandJL();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.HLT)
                commandHLT();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.OUT)
                commandOUT();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.IN)
                commandIN();
            else if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.IRET)
            {
                commandIRET();
                short min = computer.INTreg.GetMinOneBit();
                if (min > -1)
                {
                    computer.ICODE.SetNumber(min);
                    MainForm.Change_ICODE_Value(computer.ICODE.GetNumber().ToString());
                }
                else
                {
                    computer.ICODE.SetNumber(0);
                    MainForm.Change_ICODE_Value("0");
                }
            }

            
            SetE(0);
            if (computer.M.GetNumber() == 1 || computer.INTreg.IfZero()) 
                SetF(1);
            SetString("    ", "End of command execution");
            

            if (((CommandLine)assemblerLine).assembler_command == AssemblerCommand.IRET)
            {
                SetString("", "End of interrupt");                
            }

        }


        // write to current operation and report line about start of execution of some operation
        void StartCommandExecution(string str)
        {
            SetString("    ", str);
            
        }

        // preparation for performing interrupt
        void PerformInt()
        {
            StartCommandExecution("Copy PC value in address 256 of main memory - saving next assembly line address");
            
            Set256ToMAR();            

            // copy value from PC to MBR
            cur_oper_string = String.Format("Copy value {0} from register 'PC' to register 'MBR'", computer.PC.GetNumber());
            CopyDataFromRegToReg(computer.PC.GetNumber(), MainForm.labelRegPC, MainForm.labelRegMBR,
                                        new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);
            

            // save PC in address 256 of main memory
            MoveDatafromMBRToMem();

            SetM(1);

            computer.INTreg.bits[computer.ICODE.GetNumber()] = 0;
            MainForm.Change_IntList_Value((ushort)computer.ICODE.GetNumber(), "0");


            // Go to interrupt procedure
            SetString("    ", "Go to interrupt procedure");
             

            // Set value of ICODE (index of interrupt) in MAR
            cur_oper_string = String.Format("Copy value {0} from register 'ICODE' to register 'MAR'", computer.ICODE.GetNumber());
            CopyDataFromRegToReg(computer.ICODE.GetNumber(), MainForm.labelRegICODE, MainForm.labelRegMAR,
                                              new ChangeGUIObjectHandler(MainForm.Change_MAR_Value), computer.MAR);
            

            // move address of interrupt procedure 
            MoveDatafromMemToMBR();

            // move interrupt address from MBR to PC
            cur_oper_string = String.Format("Copy value {0} from register 'MBR' to register 'PC'", computer.MBR.GetNumber());
            CopyDataFromRegToReg(computer.MBR.GetNumber(), MainForm.labelRegMBR, MainForm.labelRegPC,
                                     new ChangeGUIObjectHandler(MainForm.Change_PC_Value), computer.PC);
            
            SetF(1);

            SetString("    ", "Performing of interrupt procedure");           

        }

        // IRET command executing
        void commandIRET()
        {
            StartCommandExecution("Execute IRET command");            

            Set256ToMAR();
            
            SetM(0);
            MoveDatafromMemToMBR();

            // copy value (15 bits) from MBR to PC
            Int32 temp = computer.MBR.GetNumber();
            computer.MBR.ClearBits(15, 23);
            computer.MBR.GetNumberFromBits();
            Int32 val = computer.MBR.GetNumber();
            computer.MBR.SetNumber(temp);
            cur_oper_string = String.Format("Copy value {0} from register 'MBR' (first 15 bits) to register 'PC'", val);
            
            CopyDataFromRegToReg(val, MainForm.labelRegMBR, MainForm.labelRegPC,
                                           new ChangeGUIObjectHandler(MainForm.Change_PC_Value), computer.PC);
                
             
        }


        // set value 256 to MAR register
        void Set256ToMAR()
        {
            cur_oper_string = String.Format("Set value 256 to register MAR");
            SetRegisterValue(256, MainForm.labelRegMAR, new ChangeGUIObjectHandler(MainForm.Change_MAR_Value), computer.MAR);
                
        }


        // command HTL - stop computer working
        void commandHLT()
        {
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("Execute HLT command");
            MainForm.Add_Line_To_Report("    Execute HLT command");
            Delay();
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("HLT command: Stop counter");
            Delay();
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");

            Exception ex = new Exception("HLT command: Stop counter");
            throw ex;

        }


        // jump address - JMP operation
        void Jump()
        {
            StartCommandExecution("Execute JMP command");            

            SetPC(((CommandLine)assemblerLine).address);
        }


        // jump if A value is les than MBR value
        void commandJL()
        {
            StartCommandExecution("Execute JL command");
             

            if ((computer.O.GetNumber() != computer.S.GetNumber())
                     &&
                (computer.Z.GetNumber() == 0)
                )
            {
                cur_oper_string = String.Format("O is not equal S and Z = 0: Perform jump to address {0}", ((CommandLine)assemblerLine).address);
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Add_Line_To_Report("    " + cur_oper_string);
                Delay();
                SetPC(((CommandLine)assemblerLine).address);
            }
            else
            {
                cur_oper_string = "";
                bool flag = false;
                if (computer.O.GetNumber() == computer.S.GetNumber())
                {
                    cur_oper_string = "O is equal to Z";
                    flag = true;
                }
                if (computer.Z.GetNumber() == 1)
                {
                    if (flag)
                        cur_oper_string += ", ";
                    cur_oper_string += "Z = 1";
                }
                cur_oper_string += ": NOT perform jump";
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Add_Line_To_Report("    " + cur_oper_string);
                Delay();
            }
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");
            Delay();

        }


        // jump if A value is greater than MBR value
        void commandJG()
        {
            StartCommandExecution("Execute JG command");            

            if ((computer.O.GetNumber() == computer.S.GetNumber())
                     && 
                (computer.Z.GetNumber() == 0)
                )
            {
                cur_oper_string = String.Format("O = S and Z = 0: Perform jump to address {0}", ((CommandLine)assemblerLine).address);
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Add_Line_To_Report("    " + cur_oper_string);
                Delay();
                SetPC(((CommandLine)assemblerLine).address);
            }
            else
            {
                cur_oper_string = "";
                bool flag = false;
                if (computer.O.GetNumber() != computer.S.GetNumber())
                {
                    cur_oper_string = "O is not equal to Z";
                    flag = true;
                }
                if(computer.Z.GetNumber() == 1)
                {
                    if(flag)
                        cur_oper_string += ", ";
                    cur_oper_string += "Z = 1";
                }
                cur_oper_string += ": NOT perform jump";
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Add_Line_To_Report("    " + cur_oper_string);
                Delay();
            }
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");
            Delay();

        }


        // jump if equal
        void commandJE()
        {
            StartCommandExecution("Execute JE command");
            

            if (computer.Z.GetNumber() == 1)
            {
                cur_oper_string = String.Format("Z = 1: Perform jump to address {0}", ((CommandLine)assemblerLine).address);
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Add_Line_To_Report("    " + cur_oper_string);
                Delay();
                SetPC(((CommandLine)assemblerLine).address);          
            }
            else
            {
                if (!IfFastRun)
                    MainForm.Change_CurOper_Value("Z = 0: NOT perform jump");
                MainForm.Add_Line_To_Report("    Z = 0: NOT perform jump");
                Delay();
            }
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");
            Delay();

        }


        // command LDSW - load value from memory to register SW
        void commandLDSW()
        {
            StartCommandExecution("Execute LDSW command");
             
           
            SetMAR();
            MoveDatafromMemToMBR();

            // copy value from MBR to SW
            cur_oper_string = String.Format("Copy value {0} (first 5 bits) from register 'MBR' to register 'SW'", computer.MBR.GetNumber());
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.SetColor(MainForm.labelRegMBR, Color.Blue);
                Delay();
                MainForm.SetColor(MainForm.labelRegO, Color.Red);
                MainForm.SetColor(MainForm.labelRegS, Color.Red);
                MainForm.SetColor(MainForm.labelRegC, Color.Red);
                MainForm.SetColor(MainForm.labelRegZ, Color.Red);
                MainForm.SetColor(MainForm.labelRegM, Color.Red);
                Delay();
            }
            // copy value (5 bits) from MBR to SW
            Int32 temp = computer.MBR.GetNumber();
            computer.MBR.ClearBits(5, 23);
            computer.MBR.GetNumberFromBits();
            Int32 val = computer.MBR.GetNumber();
            computer.MBR.SetNumber(temp);
            computer.SW.SetNumber(val);
            computer.S.GetBits()[0] = computer.SW.GetBits()[0];
            computer.S.GetNumberFromBits();
            computer.C.GetBits()[0] = computer.SW.GetBits()[1];
            computer.C.GetNumberFromBits();
            computer.O.GetBits()[0] = computer.SW.GetBits()[2];
            computer.O.GetNumberFromBits();
            computer.Z.GetBits()[0] = computer.SW.GetBits()[3];
            computer.Z.GetNumberFromBits();
            computer.M.GetBits()[0] = computer.SW.GetBits()[4];
            computer.M.GetNumberFromBits();
           
            MainForm.Change_O_Value(computer.O.GetNumber().ToString());
            MainForm.Change_S_Value(computer.S.GetNumber().ToString());
            MainForm.Change_C_Value(computer.C.GetNumber().ToString());
            MainForm.Change_Z_Value(computer.Z.GetNumber().ToString());
            MainForm.Change_M_Value(computer.M.GetNumber().ToString());

            if (!IfFastRun)
            {
                Delay();
                MainForm.SetColor(MainForm.labelRegMBR, backColor);
                MainForm.SetColor(MainForm.labelRegO, backColor);
                MainForm.SetColor(MainForm.labelRegS, backColor);
                MainForm.SetColor(MainForm.labelRegC, backColor);
                MainForm.SetColor(MainForm.labelRegZ, backColor);
                MainForm.SetColor(MainForm.labelRegM, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

        }


        // command STA store value from register A in memory
        void commandSTSW()
        {
            StartCommandExecution("Execute STSW command");
            
            SetMAR();

            computer.SW.GetBits()[0] = computer.S.GetBits()[0];
            computer.SW.GetBits()[1] = computer.C.GetBits()[0];
            computer.SW.GetBits()[2] = computer.O.GetBits()[0];
            computer.SW.GetBits()[3] = computer.Z.GetBits()[0];
            computer.SW.GetBits()[4] = computer.M.GetBits()[0];
            computer.SW.GetNumberFromBits();

            cur_oper_string = String.Format("Copy value {0} from register 'SW' to register 'MBR'", computer.SW.GetNumber());
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.SetColor(MainForm.labelRegO, Color.Blue);
                MainForm.SetColor(MainForm.labelRegS, Color.Blue);
                MainForm.SetColor(MainForm.labelRegC, Color.Blue);
                MainForm.SetColor(MainForm.labelRegZ, Color.Blue);
                MainForm.SetColor(MainForm.labelRegM, Color.Blue);
                Delay();
                MainForm.SetColor(MainForm.labelRegMBR, Color.Red);
                Delay();
            }
            computer.MBR.SetNumber(computer.SW.GetNumber());
            MainForm.Change_MBR_Value(computer.MBR.GetNumber().ToString());
            if (!IfFastRun)
            {
                Delay();
                MainForm.SetColor(MainForm.labelRegMBR, backColor);
                MainForm.SetColor(MainForm.labelRegO, backColor);
                MainForm.SetColor(MainForm.labelRegS, backColor);
                MainForm.SetColor(MainForm.labelRegC, backColor);
                MainForm.SetColor(MainForm.labelRegZ, backColor);
                MainForm.SetColor(MainForm.labelRegM, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

            MoveDatafromMBRToMem();

        }


        // command STA store value from register A in memory
        void commandSTA()
        {
            StartCommandExecution("Execute STA command");            
 
            SetMAR();

            cur_oper_string = String.Format("Copy value {0} from register 'A' to register 'MBR'", computer.A.GetNumber());
            CopyDataFromRegToReg(computer.A.GetNumber(), MainForm.labelRegA, MainForm.labelRegMBR,
                                 new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);            

            MoveDatafromMBRToMem();
        }


        // command IN loads value from I/O port to register A 
        void commandIN()
        {
            StartCommandExecution("Execute IN command");
            

            SetMAR();

            MoveDatafromIOToMBR();

            Int32 temp = computer.MBR.GetNumber();
            computer.MBR.ClearBits(8, 23);
            computer.MBR.GetNumberFromBits();
            Int32 val = computer.MBR.GetNumber();
            computer.MBR.SetNumber(temp);
            cur_oper_string = String.Format("Copy value {0} (first 8 bits) from register 'MBR' to register 'A'", val);

            CopyDataFromRegToReg(val, MainForm.labelRegMBR, MainForm.labelRegA,
                                 new ChangeGUIObjectHandler(MainForm.Change_A_Value), computer.A);
                

        }



        // command OUT stores value from register A in I/O port
        void commandOUT()
        {
            StartCommandExecution("Execute OUT command");
            

            SetMAR();

            Int32 temp = computer.A.GetNumber();
            computer.A.ClearBits(8, 23);
            computer.A.GetNumberFromBits();
            Int32 val = computer.A.GetNumber();                    
            computer.A.SetNumber(temp);
            cur_oper_string = String.Format("Copy value {0} (first 8 bits) from register 'A' to register 'MBR'", val);
            CopyDataFromRegToReg(val, MainForm.labelRegA, MainForm.labelRegMBR,
                                new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);
             

            MoveDatafromMBRToIO();
        }




        // command STX store value from register X in memory
        void commandSTX()
        {
            StartCommandExecution("Execute STX command");
            

            SetMAR();

            cur_oper_string = String.Format("Copy value {0} from register 'X' to register 'MBR'", computer.X.GetNumber());
            CopyDataFromRegToReg(computer.X.GetNumber(), MainForm.labelRegX, MainForm.labelRegMBR,
                                  new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);
            

            MoveDatafromMBRToMem();

        }


        // command LDX - load value from memory to register X
        void commandLDX()
        {
            StartCommandExecution("Execute LDX command");
            

            SetMAR();
            MoveDatafromMemToMBR();

            // copy value (15 bits) from MBR to X
            Int32 temp= computer.MBR.GetNumber();
            computer.MBR.ClearBits(15, 23);
            computer.MBR.GetNumberFromBits();
            Int32 val = computer.MBR.GetNumber();
            computer.MBR.SetNumber(temp);
            cur_oper_string = String.Format("Copy value {0} from register 'MBR' (first 15 bits) to register 'X'", val);
            CopyDataFromRegToReg(val, MainForm.labelRegMBR, MainForm.labelRegX,
                                new ChangeGUIObjectHandler(MainForm.Change_X_Value), computer.X);
            

        }

        // command LDA - load value from memory to register A
        void commandLDA()
        {
            StartCommandExecution("Execute LDA command");
            
         
            SetMAR();
            MoveDatafromMemToMBR();

            // copy value from MBR to A
            cur_oper_string = String.Format("Copy value {0} from register 'MBR' to register 'A'", computer.MBR.GetNumber());
            CopyDataFromRegToReg(computer.MBR.GetNumber(), MainForm.labelRegMBR, MainForm.labelRegA,
                                           new ChangeGUIObjectHandler(MainForm.Change_A_Value), computer.A);
                 

        }

       // perform commands, that must be executed in ALU:
       // CMP, ADD, AND, SUB, SHL
        void PerformALUCommand(AssemblerCommand ac, string mes)
        {
            if (!IfFastRun)
                MainForm.Change_CurOper_Value(mes);
            MainForm.Add_Line_To_Report("    " + mes);
            Delay();
            
            if (ac != AssemblerCommand.SHL)
            {
                SetMAR();
                MoveDatafromMemToMBR();
                MoveDataFromMBRToAluMBR();
            }
            MoveDataFromAToAluA();
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("Performing of " + ac.ToString() + " command");
            MainForm.Add_Line_To_Report("        Performing of " + ac.ToString() + " command");
            Delay();
            computer.PerformALUOperation(ac);            
            MainForm.Change_ResultBin_Value(computer.RES.sbits);
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");
            Delay();
            if(ac != AssemblerCommand.CMP)
                              MoveDataFromAluResToA();
            SetC((ushort)computer.C.GetNumber());
            SetS((ushort)computer.S.GetNumber());
            SetZ((ushort)computer.Z.GetNumber());
            SetO((ushort)computer.O.GetNumber());
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("");
            Delay();

        }

        // copy data from MBR to ALU in MBR
        void MoveDataFromMBRToAluMBR()
        {
            // set command to MBR
            cur_oper_string = String.Format("Copy value {0} from 'MBR' to register 'ALU MBR' in ALU",
                                               computer.MBR.GetNumber().ToString());

           
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            SetTwoRegistersColors(MainForm.labelRegMBR, MainForm.labelRegMBRinALU, true);
            

            MainForm.Change_MBRBin_Value(computer.MBR.sbits);
            SetTwoRegistersColors(MainForm.labelRegMBR, MainForm.labelRegMBRinALU, false);
            
        }

        // copy data from A to A in ALU
        void MoveDataFromAToAluA()
        {
            // set command to MBR
            cur_oper_string = String.Format("Copy value {0} from 'A' to register 'ALU A' in A",
                                               computer.A.GetNumber().ToString());

              
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            SetTwoRegistersColors(MainForm.labelRegA, MainForm.labelRegABin, true);
            
            MainForm.Change_ABin_Value(computer.A.sbits);
            SetTwoRegistersColors(MainForm.labelRegA, MainForm.labelRegABin, false);
            
        }

        // copy data from A in ALU to A
        void MoveDataFromAluResToA()
        {
            
            cur_oper_string = String.Format("Copy value {0} from register 'ALU RES' to register 'A'",
                                               computer.RES.GetNumber().ToString());
            CopyDataFromRegToReg(computer.RES.GetNumber(), MainForm.labelResultALU, MainForm.labelRegA,
                         new ChangeGUIObjectHandler(MainForm.Change_A_Value), computer.A);
                

        }



        // copy data from I/O port to MBR 
        void MoveDatafromIOToMBR()
        {
            SetRWandAddressBusIO(1);
            // set command from memory to data bus
            ushort addr = (ushort)computer.IO_Add.data.GetNumber();

            cur_oper_string = String.Format("Copy value {0} (first 8 bits) from port {1} to I/O data bus",
                                               computer.MBR.GetNumber().ToString(),addr);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                
                if (addr == 0)
                    MainForm.SetColor(MainForm.labelPort0, Color.Blue);
                else if (addr == 1)
                    MainForm.SetColor(MainForm.labelPort1, Color.Blue);
                else if (addr == 2)
                    MainForm.SetColor(MainForm.labelPort2, Color.Blue);
                else if (addr == 3)
                    MainForm.SetColor(MainForm.labelPort3, Color.Blue);
                Delay();
                MainForm.SetColor(MainForm.labelDataBus, Color.Red);                
            }

            Delay();

            // port 0
            if (addr == 0)
            {
                computer.IO_Data.data.SetNumber(computer.port0.GetNumber());
                MainForm.Change_DataBus_Value(computer.IO_Data.data.GetNumber().ToString());
            }
            // port 1
            else if (addr == 1)
            {
                computer.IO_Data.data.SetNumber(computer.port1.GetNumber());
                MainForm.Change_DataBus_Value(computer.IO_Data.data.GetNumber().ToString());
            }
            // port 2
            else if (addr == 2)
            {
                computer.IO_Data.data.SetNumber(computer.port2.GetNumber());
                MainForm.Change_DataBus_Value(computer.IO_Data.data.GetNumber().ToString());
            }
            // port 3
            else if (addr == 3)
            {
                computer.IO_Data.data.SetNumber(computer.port2.GetNumber());
                MainForm.Change_DataBus_Value(computer.IO_Data.data.GetNumber().ToString());
            }

            if (!IfFastRun)
            {

                Delay();
                if (addr == 0)
                    MainForm.SetColor(MainForm.labelPort0, backColor);
                else if (addr == 1)
                    MainForm.SetColor(MainForm.labelPort1, backColor);
                else if (addr == 2)
                    MainForm.SetColor(MainForm.labelPort2, backColor);
                else if (addr == 3)
                    MainForm.SetColor(MainForm.labelPort3, backColor);

                MainForm.SetColor(MainForm.labelDataBus, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

            cur_oper_string = String.Format("Copy value {0} (first 8 bits) from I/O data bus to register 'MBR'",
                                               computer.IO_Data.data.GetNumber().ToString());
            CopyDataFromRegToReg(computer.IO_Data.data.GetNumber(), MainForm.labelDataBus, MainForm.labelRegMBR,
                       new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);
                

        }


        // copy data from MBR to I/O 
        void MoveDatafromMBRToIO()
        {
            SetRWandAddressBusIO(0);

            // set command from memory to data bus
            ushort addr = (ushort)computer.IO_Add.data.GetNumber();

            cur_oper_string = String.Format("Copy value {0} (first 8 bits) from register 'MBR' to I/O data bus",
                                               computer.MBR.GetNumber().ToString());
            CopyDataFromRegToReg(computer.MBR.GetNumber(), MainForm.labelRegMBR, MainForm.labelDataBus,
                new ChangeGUIObjectHandler(MainForm.Change_DataBus_Value), computer.IO_Data.data);
                

            cur_oper_string = String.Format("Copy value {0} from I/O data bus to port {1}",
                                               computer.IO_Data.data.GetNumber().ToString(),addr);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.SetColor(MainForm.labelDataBus, Color.Blue);
                Delay();
                if (addr == 0)
                    MainForm.SetColor(MainForm.labelPort0, Color.Red);
                else if (addr == 1)
                    MainForm.SetColor(MainForm.labelPort1, Color.Red);
                else if (addr == 2)
                    MainForm.SetColor(MainForm.labelPort2, Color.Red);
                else if (addr == 3)
                    MainForm.SetColor(MainForm.labelPort3, Color.Red);
            }

            Delay();

            // port 0
            if (addr == 0)
            {
                computer.port0.SetNumber(computer.IO_Data.data.GetNumber());
                MainForm.Change_Port0_Value(computer.port0.GetNumber().ToString());
            }
            // port 1
            else if (addr == 1)
            {
                computer.port1.SetNumber(computer.IO_Data.data.GetNumber());
                MainForm.Change_Port1_Value(computer.port1.GetNumber().ToString());
            }
            // port 2
            else if (addr == 2)
            {
                computer.port2.SetNumber(computer.IO_Data.data.GetNumber());
                MainForm.Change_Port2_Value(computer.port2.GetNumber().ToString());
            }
            // port 3
            else if (addr == 3)
            {
                computer.port3.SetNumber(computer.IO_Data.data.GetNumber());
                MainForm.Change_Port3_Value(computer.port3.GetNumber().ToString());
            }
         

            if (!IfFastRun)
            {

                Delay();
                if (addr == 0)
                    MainForm.SetColor(MainForm.labelPort0, backColor);
                else if (addr == 1)
                    MainForm.SetColor(MainForm.labelPort1, backColor);
                else if (addr == 2)
                    MainForm.SetColor(MainForm.labelPort2, backColor);
                else if (addr == 3)
                    MainForm.SetColor(MainForm.labelPort3, backColor);

                MainForm.SetColor(MainForm.labelDataBus, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

        }


        // copy data from MBR to main memory 
        void MoveDatafromMBRToMem()
        {
            SetRWandAddressBus(0);

            // set command from memory to data bus
            ushort addr = (ushort)computer.MEM_Add.data.GetNumber();

            cur_oper_string = String.Format("Copy value {0} from register 'MBR' to memory data bus",
                                               computer.MBR.GetNumber().ToString());

            CopyDataFromRegToReg(computer.MBR.GetNumber(), MainForm.labelRegMBR, MainForm.labelDataBusM,
                   new ChangeGUIObjectHandler(MainForm.Change_DataBusM_Value), computer.MEM_Data.data);
                 

            cur_oper_string = String.Format("Copy value {0} from memory data bus to memory ",
                                               computer.MEM_Data.data.GetNumber().ToString());
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.SetColor(MainForm.labelDataBusM, Color.Blue);
                Delay();
                MainForm.Change_MemList_Value(addr, Color.Red, "null");                
                Delay();
            }
          
            
            computer.memory.memcells[addr].AssLine = null;
            computer.memory.memcells[addr].AssLine = new DataLine();
            ((AssemblerLine)(computer.memory.memcells[addr].AssLine)).location = addr;
            ((AssemblerLine)(computer.memory.memcells[addr].AssLine)).type_line = TypeOfLine.Data;
            ((DataLine)(computer.memory.memcells[addr].AssLine)).number = computer.MEM_Data.data.GetNumber();
            computer.memory.memcells[addr].AssLineString = computer.MEM_Data.data.GetNumber().ToString();

            if (!IfFastRun)
                MainForm.Change_MemList_Value(addr, Color.Red, computer.memory.memcells[addr].AssLineString);
            else
                MainForm.Change_MemList_Value(addr, Color.White, computer.memory.memcells[addr].AssLineString);
            
            if (!IfFastRun)
            {
                
                Delay();
                MainForm.Change_MemList_Value(addr, Color.White, "null");
                MainForm.SetColor(MainForm.labelDataBusM, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }


        }


        // copy data from memory to MBR
        void MoveDatafromMemToMBR()
        {      
            SetRWandAddressBus(1);

            // set command from memory to data bus
            ushort addr = (ushort)computer.MEM_Add.data.GetNumber();


            if (computer.memory.memcells[addr].AssLine == null)
            {
                Exception ex = new Exception("ERROR: Empty assembly line");
                throw ex;
            }
            else if (computer.memory.memcells[addr].AssLine.type_line == TypeOfLine.Command)
            {
                Exception ex = new Exception("ERROR: This line is command line and contains no data");
                throw ex;
            }
            cur_oper_string = String.Format("Copy value {0} from memory to memory data bus",
                                               computer.memory.memcells[addr].AssLineString);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Change_MemList_Value(addr, Color.Blue, "null");
                Delay();
                MainForm.SetColor(MainForm.labelDataBusM, Color.Red);
                Delay();
            }
            computer.MEM_Data.data.SetNumber(
                ((DataLine)(computer.memory.memcells[addr].AssLine)).number);
            MainForm.Change_DataBusM_Value(computer.memory.memcells[addr].AssLineString);
            if (!IfFastRun)
            {
                Delay();
                MainForm.Change_MemList_Value(addr, Color.White, "null");
                MainForm.SetColor(MainForm.labelDataBusM, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

            // set data from memory data bus to MBR
            cur_oper_string = String.Format("Copy value {0} from memory data bus to register 'MBR'",
                                               computer.MEM_Data.data.GetNumber());
            CopyDataFromRegToReg(computer.MEM_Data.data.GetNumber(), MainForm.labelDataBusM, MainForm.labelRegMBR,
                 new ChangeGUIObjectHandler(MainForm.Change_MBR_Value), computer.MBR);
                 

        }

        // set address from command parameter to register MAR
        void SetMAR()
        {
            ushort mar_address;
            if (((CommandLine)assemblerLine).addressing == Addressing.Direct)
            {
                mar_address = ((CommandLine)assemblerLine).address;
                cur_oper_string = String.Format("Direct addressing mode: Set value IR[AD] = {0} in register 'MAR'", mar_address);
            }
            else
            {
                mar_address = (ushort)((ushort)((CommandLine)assemblerLine).address + (ushort)computer.X.GetNumber());
                cur_oper_string = 
                    String.Format("Indirect addressing mode: 'X' = {0}, IR[AD] = {1}, Set value {0} + {1} = {2} in register 'MAR'",
                           computer.X.GetNumber(), ((CommandLine)assemblerLine).address, mar_address);

            }

            SetRegisterValue(mar_address, MainForm.labelRegMAR, new ChangeGUIObjectHandler(MainForm.Change_MAR_Value),
                                   computer.MAR);         

        }



        // set address (from MAR) in I/O address  bus and read(1)/write(0) 
        // flag in read/write bus
        void SetRWandAddressBusIO(ushort value)
        {

            // set address to address bus
            cur_oper_string = String.Format("Copy value {0} from register 'MAR' to I/O address bus", computer.MAR.GetNumber());
            CopyDataFromRegToReg(computer.MAR.GetNumber(), MainForm.labelRegMAR, MainForm.labelAddrBus,
                new ChangeGUIObjectHandler(MainForm.Change_AddrBus_Value), computer.IO_Add.data);
                 

            // set read '1' ('0' write) flag to read/write I/O bus
            if (value == 1)
                cur_oper_string = "Set '1' (read) to I/O read/write bus";
            else
                cur_oper_string = "Set '0' (write) to I/O read/write bus";
            MainForm.Change_CurOper_Value(cur_oper_string);
            SetRegisterValue(value, MainForm.labelRWBus, new ChangeGUIObjectHandler(MainForm.Change_RWBus_Value), computer.IO_RW.data);
         

        }



        // set address (from MAR) in address  bus and read(1)/write(0) 
        // flag in read/write bus
        void SetRWandAddressBus(ushort value)
        {
     
            // set address to address bus
            cur_oper_string = String.Format("Copy value {0} from register 'MAR' to memory address bus", computer.MAR.GetNumber());
            CopyDataFromRegToReg(computer.MAR.GetNumber(), MainForm.labelRegMAR, MainForm.labelAddrBusM,
                new ChangeGUIObjectHandler(MainForm.Change_AddrBusM_Value), computer.MEM_Add.data);
                 

            // set read '1' ('0' write) flag to read/write bus
            if (value == 1)
                cur_oper_string = "Set '1' (read) to memory read/write bus";
            else
                cur_oper_string = "Set '0' (write) to memory read/write bus";
            MainForm.Change_CurOper_Value(cur_oper_string);

            SetRegisterValue(value, MainForm.labelRWBusM, new ChangeGUIObjectHandler(MainForm.Change_RWBusM_Value), computer.MEM_RW.data);
                 

        }

        // copy assembly command line from memory to register IR
        void MoveCommandFromMemToIR()
        {
            StartCommandExecution("Copy assembly command from memory to register 'IR'");
                        

            // copy value from PC to MAR
            cur_oper_string = String.Format("Copy value {0} from register 'PC' to register 'MAR'", computer.PC.GetNumber());
            CopyDataFromRegToReg(computer.PC.GetNumber(), MainForm.labelRegPC, MainForm.labelRegMAR,
                          new ChangeGUIObjectHandler(MainForm.Change_MAR_Value), computer.MAR);
                

            SetRWandAddressBus(1);
            

            // set command from memory to data bus
            ushort addr = (ushort)computer.MEM_Add.data.GetNumber();
            cur_oper_string = String.Format("Copy command '{0}' from memory to memory data bus",
                                               computer.memory.memcells[addr].AssLineString);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {                
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.Change_MemList_Value(addr, Color.Blue, "null");
                Delay();
                MainForm.SetColor(MainForm.labelDataBusM, Color.Red);
                Delay();
            }
            MainForm.Change_DataBusM_Value(computer.memory.memcells[addr].AssLineString);
            if (!IfFastRun)
            {
                Delay();
                MainForm.Change_MemList_Value(addr, Color.Orange, "null");
                MainForm.SetColor(MainForm.labelDataBusM, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }

            // set command from memory data bus to MBR
            cur_oper_string = String.Format("Copy command '{0}' from memory data bus to register 'MBR'",
                                               computer.memory.memcells[addr].AssLineString);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            SetTwoRegistersColors(MainForm.labelDataBusM, MainForm.labelRegMBR, true);
            
            // in this case doesn't set MBR in computer object because of value is command
            MainForm.Change_MBR_Value(computer.memory.memcells[addr].AssLineString);
            SetTwoRegistersColors(MainForm.labelDataBusM, MainForm.labelRegMBR, false);
            

            // increment PC value
            computer.PC.SetNumber(computer.PC.GetNumber() + 1);
            if (!IfFastRun)
                MainForm.Change_CurOper_Value("Increment value of register 'PC'");
            MainForm.Add_Line_To_Report("        Increment value of register 'PC'");
            Delay();
            SetPC((ushort)computer.PC.GetNumber());

            // set command to IR
            cur_oper_string = String.Format("Copy command '{0}' from register 'MBR' to register 'IR'",
                                               computer.memory.memcells[addr].AssLineString);
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {                
                MainForm.Change_CurOper_Value(cur_oper_string);
                MainForm.SetColor(MainForm.labelRegMBR, Color.Blue);
                Delay();
                MainForm.SetColor(MainForm.labelIRAm, Color.Red);
                MainForm.SetColor(MainForm.labelIRCom, Color.Red);
                MainForm.SetColor(MainForm.labelRegIRAddr, Color.Red);
                Delay();
            }
            char[] delimiterChars = { ' ' };
            string[] parameters = computer.memory.memcells[addr].AssLineString.Split(delimiterChars);
            MainForm.Change_IRCom_Value(parameters[0].ToString());

            if (parameters.Count() == 1)
            {
                MainForm.Change_IRAm_Value("0");
                MainForm.Change_IRAddr_Value("0");
            }
            else if (parameters.Count() == 2)
            {
                MainForm.Change_IRAm_Value("0");
                MainForm.Change_IRAddr_Value(parameters[1].ToString());
            }
            else if (parameters.Count() == 3)
            {
                MainForm.Change_IRAm_Value(parameters[1].ToString());
                MainForm.Change_IRAddr_Value(parameters[2].ToString());
            }


            if (!IfFastRun)
            {
                Delay();
                MainForm.SetColor(MainForm.labelRegMBR, backColor);
                MainForm.SetColor(MainForm.labelIRAm, backColor);
                MainForm.SetColor(MainForm.labelIRCom, backColor);
                MainForm.SetColor(MainForm.labelRegIRAddr, backColor);
                MainForm.Change_CurOper_Value("");
                Delay();
            }
           
                SetE(1);
                SetF(0);

                SetString("    ", "End of assembly command copy from memory to register 'IR'");
             
        }

        // set colors of 2 registers
        void SetTwoRegistersColors(Label fromReg, Label toReg, bool ifBeg)
        {
            if (!IfFastRun)
            {               
                if (ifBeg)
                {
                    MainForm.Change_CurOper_Value(cur_oper_string);
                    fromReg.BackColor = Color.Blue;
                    Delay();
                    toReg.BackColor = Color.Red;
                    Delay();                   
                }
                else
                {
                    Delay();
                    fromReg.BackColor = backColor;
                    toReg.BackColor = backColor;
                    MainForm.Change_CurOper_Value("");
                    Delay();
                }
                
            }
        }


        // copy data from one register to another
        void CopyDataFromRegToReg(int i, Label registerFrom,Label registerTo,
                                                       ChangeGUIObjectHandler handlerTo, Data d_reg_to)
        {
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            SetTwoRegistersColors(registerFrom, registerTo, true);
           
            d_reg_to.SetNumber(i);
            handlerTo(i.ToString());
            SetTwoRegistersColors(registerFrom, registerTo, false);
            
        }

        // Set PC value
        void SetPC(ushort i)
        {
            // set new value to PC 
            cur_oper_string = String.Format("Set value {0} to register PC",i);
            SetRegisterValue(i, MainForm.labelRegPC, new ChangeGUIObjectHandler(MainForm.Change_PC_Value), computer.PC);
             
        }

        // set value of some register
        void SetRegisterValue(ushort i, Label register, ChangeGUIObjectHandler handler,Data d_reg)
        {
            // set new value to PC 
            MainForm.Add_Line_To_Report("        " + cur_oper_string);
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value(cur_oper_string);
                register.BackColor = Color.Red;
                Delay();
            }
            d_reg.SetNumber((int)i);
            handler(d_reg.GetNumber().ToString());
          
            if (!IfFastRun)
            {
           
                Delay();
                register.BackColor = backColor;
                MainForm.Change_CurOper_Value("");
                Delay();
            }

        }

        // set value in register E
        void SetE(ushort i)
        {
          
            cur_oper_string = String.Format("Set value  {0} in register 'E'", i);
            SetRegisterValue(i, MainForm.labelRegE,
                new ChangeGUIObjectHandler(MainForm.Change_E_Value),  computer.E);
            
        }

        // set value in register F
        void SetF(ushort i)
        {
          
            cur_oper_string = String.Format("Set value  {0} in register 'F'", i);
            SetRegisterValue(i, MainForm.labelRegF,
                new ChangeGUIObjectHandler(MainForm.Change_F_Value),  computer.F);
            
        }

        // set value in register Z
        void SetZ(ushort i)
        {
          
            cur_oper_string = String.Format("Set value  {0} in register 'Z'", i);
            SetRegisterValue(i, MainForm.labelRegZ,
                new ChangeGUIObjectHandler(MainForm.Change_Z_Value),  computer.Z);
             
        }

        // set value in register S
        void SetS(ushort i)
        {
         
            cur_oper_string = String.Format("Set value  {0} in register 'S'", i);
            SetRegisterValue(i, MainForm.labelRegS,
                new ChangeGUIObjectHandler(MainForm.Change_S_Value), computer.S);
             
        }

        // set value in register C
        void SetC(ushort i)
        {
         
            cur_oper_string = String.Format("Set value  {0} in register 'C'", i);
            SetRegisterValue(i, MainForm.labelRegC,
                new ChangeGUIObjectHandler(MainForm.Change_C_Value),  computer.C);
            
        }

        // set value in register O
        void SetO(ushort i)
        {
         
            cur_oper_string = String.Format("Set value  {0} in register 'O'", i);
            SetRegisterValue(i, MainForm.labelRegO,
                new ChangeGUIObjectHandler(MainForm.Change_O_Value), computer.O);
             
        }

        // set value in register M
        void SetM(ushort i)
        {
          
            cur_oper_string = String.Format("Set value  {0} in register 'M'", i);
            SetRegisterValue(i, MainForm.labelRegM,
                new ChangeGUIObjectHandler(MainForm.Change_M_Value),  computer.M);
             
        }

        // set string in output line (computer panel) and
        // add it to report window
        // main_string - string must be added
        // extra_string - some spaces before main string
        void SetString(string extra_string, string main_string)
        {
            if (!IfFastRun)
                MainForm.Change_CurOper_Value(main_string);
            MainForm.Add_Line_To_Report(extra_string + main_string);
            Delay();
            if (!IfFastRun)
            {
                MainForm.Change_CurOper_Value("");
                Delay();
            }

        }


        // function performing running of assembly code
        public void RunProgram()
        {
            IfClose = false;
            PauseEvent.Set();
            state = RunState.Run;
            backColor = new Color();
            backColor = MainForm.labelRegMBR.BackColor;

            try
            {
                SetString("", "Start of running");
                
                SetString("", "Perform some initializations");
                 
            ushort i = StartAddress;
            SetString("    ", "Set start address in register 'PC'");
                 
            SetPC(i);
            SetString("    ", "Set Execution and Fetch flags");
                
            SetE(0);
            SetF(1);
            
                while (true)
                {
                    i = (ushort)computer.PC.GetNumber();
                    cur_oper_string = String.Format("Executing of assembly line at address {0}", i);
                    SetString("", cur_oper_string);
                    
                    assemblerLine = computer.memory.memcells[i].AssLine;
                    if (assemblerLine == null)
                    {
                        SetString("", "Current assembly line is NULL. End of program running");
                        
                        break;
                    }
                    if (assemblerLine.type_line == TypeOfLine.Data)
                    {
                        SetString("", "Current assembly line is DATA line. End of program running");
                         
                        break;
                    }
                    if (!IfFastRun)
                        MainForm.Change_MemList_Value(i, Color.Orange, "null");

                    
                    MoveCommandFromMemToIR();                    
                    Delay();
                    ExecuteAssemblyLine();
                    Delay();

                    if (!IfFastRun)
                        MainForm.Change_MemList_Value(i, Color.White, "null");

                    // ask for interrupt
                    if (!computer.INTreg.IfZero() && computer.M.GetNumber() == 0)
                    {
                        SetString("", "Perform an interrupt");
                         
                        PerformInt();
                    }


                    if (i == EndAddress)
                    {
                        MainForm.Add_Line_To_Report("Current assembly line is last address of running. End of program running");
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                if (e.Message == "Close application")
                {
                    state = RunState.Stop;
                    return;
                }
                MainForm.Add_Line_To_Report(e.Message.ToString());
            }
            MainForm.Change_CurOper_Value("End of running");
            MainForm.Add_Line_To_Report("End of running");
            MainForm.Change_RunStop_Value("Run");
            MainForm.SetControlsEnable(true);
            state = RunState.Stop;
        } // end RunProgram()


    }

}
