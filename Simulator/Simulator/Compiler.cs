using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Simulator
{
   // type of operand (command, parameter of command)
    public enum OperType
    {
        Number,                       // can be number 
        NumberAddress,                // can be both number and address  0 - 32767
        NumberAddressAddressing,      // can be number, address and addressing mode 0 or 1
        Command,                      // command
        Unknown                       // unknown command
    }

    // describes operand
    public struct Operand
    {
        public OperType opType;            // type of operand
        public string op;                  // string of operand
    }

    // this class is used to perform compilation of program
    public static class Compiler
    {

        public static string Error;          // string describes an compilation error
        public static string AllErrors;      // string contains all the compilation errors
        public static UInt16 StartAddress;   // start address of assembly program
        public static UInt16 NumLines;       // number of lines in assembly code
        public static short  errors;         // number of compilation errors


        // compilation of assembly code
        public static List<AssemblerLine> CompileProgram(string program)
        {
            AllErrors = "";
            List<AssemblerLine> compiled_program = null;
            errors = 0;

            // devide program into lines
            char[] delimiterChars = { '\r','\n' };
            string[] lines = program.Split(delimiterChars);
            List<string> as_lines = new List<string>();


            foreach (string s in lines)
            {
                // check if all the charackters in string are spaces or 
                // this line is comment (comments start with ';')
                bool spaces = true;
                char [] ca = s.ToCharArray();
                for(int x=0; x < ca.Length; x++) 
                {
                    if (ca[x] != ' ')
                    {
                        // this line is comment
                        if (ca[x] == ';')
                            spaces = true;
                        else
                            spaces = false;
                        break;
                    }
                }
                
                // not empty line, spaces or comment
                if (s != "" && s != "\r" && s != "\n" && !spaces)
                { 
                    // the line can be assembly line, add it to 
                    // assembly lines list
                    as_lines.Add(s);
                }
            }

            if (as_lines.Count >= 3) // minimal program is 3 lines
            {

                as_lines[0] = as_lines[0].Trim();
                if (IfAddress(as_lines[0]))
                {
                    StartAddress = Convert.ToUInt16(as_lines[0]);
                }
                else
                {
                    Error = "First line of program must be start address";
                    AllErrors += Error;
                    errors++;
                    return compiled_program;
                }

                as_lines[1] = as_lines[1].Trim();
                if (IfAddress(as_lines[1]))
                {
                    NumLines = Convert.ToUInt16(as_lines[1]);
                }
                else
                {
                    Error = "Secong line of program must be number of lines in program";
                    AllErrors += Error;
                    errors++;
                    return compiled_program;
                }

                compiled_program = new List<AssemblerLine>();

                for (int i = 2; i < as_lines.Count; i++)
                {
                    AssemblerLine al = CompileAssemblerLineWithLocation(as_lines[i]);

                    if (al == null || al.type_line == TypeOfLine.Unknown) // compilation error
                    {
                        if (errors == 0)
                        {
                            compiled_program.Clear();
                            compiled_program = null;
                        }

                        string er = "";
                        er = String.Format("Error, line '{0}': {1} \n", as_lines[i], Error);
                        AllErrors += er;
                        errors++;
                    }
                    else
                    {
                        if (errors == 0)
                        {
                            compiled_program.Add(al);
                        }
                    }
                }

            }
            else
            {
                AllErrors = "Program must be have minimum 3 lines of code";
                return compiled_program;
            }

            if (NumLines != (as_lines.Count - 2))
            {
                string er = "";
                er = String.Format("Error: Number of lines doesn't match the second line parameter \n");
                AllErrors += er;

            }

            return compiled_program;

        }  // end of CompileProgram




        // compile assembler line that contains allocation address
        public static AssemblerLine CompileAssemblerLineWithLocation(string line)
        {
            AssemblerLine compiled_line  = null;
            string location = null;
            string ass_line = "";

            Error = "";

            char[] delimiterChars = {' '};
            string[] parameters = line.Split(delimiterChars);

            bool f_found = false;
            for (int i = 0; i < parameters.Count(); i++)
            {
                if (parameters[i] != null && parameters[i] != "")
                {
                    if (!f_found)
                    {
                        location = parameters[i];
                        f_found = true;
                    }
                    else
                    {
                        ass_line += parameters[i];
                        ass_line += " ";
                    }
                }               
            }

            if (location != null)
            {
                if (IfAddress(location) || IfAddressing(location))
                {
                    compiled_line = CompileAssemblerLineWithoutLocation(ass_line);
                    if (compiled_line != null)
                        compiled_line.location = Convert.ToUInt16(location);
                }
                else Error = "Command location error";
            }
            else
                Error = "Command location error";

            return compiled_line;
        }



        // compile assembler line that doesn't contain allocation address
        public static AssemblerLine CompileAssemblerLineWithoutLocation(string line)
        {
            List<Operand> opers = new List<Operand>();
            AssemblerLine compiled_line = null;

            char[] delimiterChars = { ' ' };
            string[] parameters = line.Split(delimiterChars);

            Error = "";

            // find operands and their types
            for (int i = 0; i < parameters.Count(); i++)
            {
                if (parameters[i] != null && parameters[i] != "")
                {
                    Operand op = new Operand();
                    if (IfNumber(parameters[i]))  // if number
                    {
                        if (IfAddress(parameters[i]))
                        {
                            if (IfAddressing(parameters[i]))  // can be addressing and addressing mode 
                            {
                                op.opType = OperType.NumberAddressAddressing;
                            }
                            else  // address or number 
                            {
                                op.opType = OperType.NumberAddress;
                            }
                        }
                        else // number only 
                        {
                            op.opType = OperType.Number;
                        }
                    }
                    else if (IfCommand(parameters[i]))  // command
                    {
                        op.opType = OperType.Command;
                    }
                    else  // unknown operand
                        op.opType = OperType.Unknown;

                    op.op = parameters[i];
                    opers.Add(op);
                }
            }  // end for

            Operand oper,oper1,oper2;
            // 1 operand
            if (opers.Count == 1)
            {
                oper = opers[0];
                if (oper.opType == OperType.Number ||
                    oper.opType == OperType.NumberAddress ||
                    oper.opType == OperType.NumberAddressAddressing)
                {
                    // data must fit into a 24-bit signed word
                    Int32 value;
                    if (!Int32.TryParse(oper.op, out value) || value < -8388608 || value > 8388607)
                    {
                        Error = "Data value must be in range -8388608 ... 8388607";
                        return null;
                    }
                    DataLine dl = new DataLine();
                    dl.type_line = TypeOfLine.Data;
                    dl.number = value;
                    compiled_line = dl;
                    return compiled_line;
                }
                else if (oper.opType == OperType.Command)
                {
                    if (oper.op == "HLT" || oper.op == "IRET" || oper.op == "SHL")
                    {
                        CommandLine cl = new CommandLine();
                        cl.type_line = TypeOfLine.Command;
                        cl.assembler_command = GetCommand(oper.op);
                        cl.addressing = Addressing.Direct;
                        cl.address = 0;
                        compiled_line = cl;
                        return compiled_line;
                    }
                    else
                        Error = "Command has parameters";
                }
                else
                    Error = "Operand must be number or command that has no parameters";
            }

            // 2 operands
            else if (opers.Count == 2)
            {
                oper = opers[0];
                oper1 = opers[1];
                if (oper.opType == OperType.Command)
                {
                    if (oper.op != "HLT" && oper.op != "IRET" && oper.op != "SHL")
                    {
                        if (oper1.opType == OperType.NumberAddress ||
                           oper1.opType == OperType.NumberAddressAddressing)
                        {
                            CommandLine cl = new CommandLine();
                            cl.type_line = TypeOfLine.Command;
                            cl.assembler_command = GetCommand(oper.op);
                            cl.addressing = Addressing.Direct;
                            cl.address = Convert.ToUInt16(oper1.op);
                            compiled_line = cl;
                            return compiled_line;
                        }
                        else
                            Error = "Second operand must be address";
                    }
                    else
                        Error = "Command has no parameters";
                }
                else
                   Error = "First operand must be command";
            }

            // 3 operands
            else if (opers.Count == 3)
            {
                oper = opers[0];
                oper1 = opers[1];
                oper2 = opers[2];

                if (oper.opType == OperType.Command)
                {
                    if (oper.op != "HLT" && oper.op != "IRET" && oper.op != "SHL")
                    {
                        if (oper.op != "JMP" && oper.op != "JL" && oper.op != "JG" && oper.op != "JE"
                            && oper.op != "IN" && oper.op != "OUT")
                        {
                            if (oper1.opType == OperType.NumberAddressAddressing)
                            {
                                if (oper2.opType == OperType.NumberAddress ||
                                    oper2.opType == OperType.NumberAddressAddressing)
                                {
                                    CommandLine cl = new CommandLine();
                                    cl.type_line = TypeOfLine.Command;
                                    cl.assembler_command = GetCommand(oper.op);
                                    if (oper1.op == "0")
                                        cl.addressing = Addressing.Direct;
                                    else
                                        cl.addressing = Addressing.Indirect;
                                    cl.address = Convert.ToUInt16(oper2.op);
                                    compiled_line = cl;
                                    return compiled_line;
                                }
                                else
                                    Error = "Third operand must be address";
                            }
                            else
                                Error = "Second operand must be addressing mode 0 or 1";
                        }
                        else 
                             Error = "Command has one parameter only";
                    }
                    else
                        Error = "Command has no parameters";
                }
                else
                    Error = "First operand must be command";
            }
            else 
                Error = "Wrong number of operands";
 
            return compiled_line;
        }


        // check if string can be number
        static bool IfNumber(string line)
        {
            short start = 0;
            if (line[0] == '-') // negative number
            {
                if (line.Length == 1) return false;
                start = 1;
            }
            for (short i = start; i < line.Length; i++)
            {
                if (line[i] < '0' || line[i] > '9') return false;
            }
            return true;
        }

        // check if string can be address 0 - 32767
        static bool IfAddress(string line)
        {
            Int32 number;
            if (IfNumber(line) && Int32.TryParse(line, out number))
            {
                if (number >= 0 && number <= 32767)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        // check if string can be addressing mode 0, 1
        static bool IfAddressing(string line)
        {
            Int32 number;
            if (IfNumber(line) && Int32.TryParse(line, out number))
            {
                if (number == 0 || number == 1)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        // check if string can be command
        static bool IfCommand(string line)
        {
            AssemblerCommand as_com = GetCommand(line);
            if(as_com != AssemblerCommand.UNK) return true;
            else return false;
        }

        // define if string is command
        static AssemblerCommand GetCommand(string line)
        {
            AssemblerCommand as_com = new AssemblerCommand();
            if (line == "ADD") as_com = AssemblerCommand.ADD;
            else if (line == "AND") as_com = AssemblerCommand.AND;
            else if (line == "CMP") as_com = AssemblerCommand.CMP;
            else if (line == "HLT") as_com = AssemblerCommand.HLT;
            else if (line == "IN")  as_com = AssemblerCommand.IN;
            else if (line == "IRET") as_com = AssemblerCommand.IRET;
            else if (line == "JE") as_com = AssemblerCommand.JE;
            else if (line == "JG") as_com = AssemblerCommand.JG;
            else if (line == "JL") as_com = AssemblerCommand.JL;
            else if (line == "JMP") as_com = AssemblerCommand.JMP;
            else if (line == "LDA") as_com = AssemblerCommand.LDA;
            else if (line == "LDX") as_com = AssemblerCommand.LDX;
            else if (line == "LDSW") as_com = AssemblerCommand.LDSW;
            else if (line == "OR") as_com = AssemblerCommand.OR;
            else if (line == "OUT") as_com = AssemblerCommand.OUT;
            else if (line == "SHL") as_com = AssemblerCommand.SHL;
            else if (line == "STA") as_com = AssemblerCommand.STA;
            else if (line == "STSW") as_com = AssemblerCommand.STSW;
            else if (line == "STX") as_com = AssemblerCommand.STX;
            else if (line == "SUB") as_com = AssemblerCommand.SUB;
            else if (line == "UNK") as_com = AssemblerCommand.UNK;
            else as_com = AssemblerCommand.UNK;

            return as_com;
        }


    } // end of class Compiler

}
