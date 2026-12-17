using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;




namespace Simulator
{

    // type of assembler line: command or data
    public enum TypeOfLine
    {
        Command,   // command line
        Data,      // data line (some number)
        Unknown    // not recognized line
    }

    // assembler command description
    public enum AssemblerCommand
    {
        ADD,
        AND,
        CMP,
        HLT,
        IN,
        IRET,
        JE,
        JG,
        JL,
        JMP,
        LDA,
        LDX,
        LDSW,
        OR,
        OUT,
        SHL,
        STA,
        STSW,
        STX,
        SUB,
        UNK   // unknown command 
    }

    // addressing description
    public enum Addressing
    {
       Direct,  // direct addressing
       Indirect // indirect addressing
    }
 
    // base class for assembler line description
    public abstract class AssemblerLine
    {
        public UInt16 location;            // location (address) of the command
        public TypeOfLine type_line;       // type of the line
    }


    // class for description of command line
    public class CommandLine : AssemblerLine
    {
        public AssemblerCommand  assembler_command;   // type of assembler command
        public Addressing addressing;                 // first (optional) parameter
        public UInt16 address;                        // second parameter - address
        public CommandLine()
        {
            assembler_command = new AssemblerCommand();
            assembler_command = AssemblerCommand.UNK;
            addressing = new Addressing();
            addressing = Addressing.Direct;
        }
    }

    // class for description of data line
    public class DataLine : AssemblerLine
    {
        public Int32 number; // data - some signed number, described by 24 bits
    }


}
