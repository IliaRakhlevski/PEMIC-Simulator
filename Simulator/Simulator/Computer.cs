using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Simulator
{


    // base class for computer element
    public abstract class ComputerElement
    {
       // pointer to function that sets current value of this element
       // into matching control of user inteface
          public delegate void  SetUIValue();

    }

    // describes some container with data that is used to create registers
    public class Data : ComputerElement
    {
        bool IfUnsigned;         // indicates if the value is unsigned number
        public string sbits;     // string contains values of bits[]
        byte [] bits;            // array of 1,0 
        public byte LengthReg;   // number of bits in register
        Int32 number;            // value of register (number)
        public int sign_bit;            // index of sign bit - last bit
        public Int32 MinVal, MaxVal;    // minimal and maximal values

        public Data(byte length,bool unsigned)
        {
            IfUnsigned = unsigned;
            bits = new byte[length];
            LengthReg = length;
            number = 0;
            sign_bit = length - 1;
            if (!IfUnsigned) // signed number 
            {
                MaxVal = (int)(Math.Pow(2, length) / 2) - 1;
                MinVal = -(int)(Math.Pow(2, length) / 2);
            }
            else // unsigned
            {
                MinVal = 0;
                MaxVal = (int)(Math.Pow(2, length)) - 1;
            }
           
        }

        // set some bits to 0
        public void ClearBits(ushort start, ushort end)
        {
            if (start > sign_bit || end > sign_bit) return;
            for (ushort i = start; i <= end; i++)
                bits[i] = 0;
            GetNumberFromBits();
        }

        // set number in container
        public void SetNumber(Int32 num)
        {
            if (num >= MinVal && num <= MaxVal)
            {
                number = num;
                GetBitsFromNumber();
                ConvertToString();
            }
        }

        // return bits - binary presentation of number 
        public byte[] GetBits()
        {
            return bits;
        }

        // update container:
        // get number from bits and convert it to string
        public void Update()
        {
            GetNumberFromBits();
            ConvertToString();
        }

        // return number 
        public Int32 GetNumber()
        {
            return number;
        }

        // convert bits to string
        public void ConvertToString()
        {
            sbits = "";
            for (int i = sign_bit; i >= 0; i--)
            {
                if (bits[i] == 0)
                         sbits += "0";
                else
                    sbits += "1";
            }
        }


        // change sign of number
        void InvertNumber()
        {
            int i;

            if (IfUnsigned) return; // this function for signed numbers only

            for (i = 0; i <= sign_bit; i++)
            {
                if (bits[i] == 0) {continue; }
                else if(bits[i] == 1) 
                { 
                  break;
                }
            }
            i++;

            for (;i <= sign_bit; i++)
            {
                if (bits[i] == 0) 
                            bits[i] = 1;
                else if(bits[i] == 1) 
                { 
                  bits[i] = 0;
                }
            }

        } // InvertNumber()
 

        // set all the bits to 0
        void ClearBits()
        {
            for (ushort i=0; i <= sign_bit; i++)
            {               
               bits[i] = 0;              
            }

        }

        // convert number to array of bits
        void GetBitsFromNumber()
        {
            Int32 num=0;
            if (number < 0)
                num = -(number);
            else
                num = number;

            ClearBits();
            int i = 0;
            while (true)
            {
                bits[i] = (byte)(num % 2);
                num = num / 2;
                i++;
                if (num == 0) break;
            }

            if (number < 0) InvertNumber();

        }

        // get number from array of bits
        public void GetNumberFromBits()
        {
            bool IfNegativ = false;
            if (bits[sign_bit] == 1 && IfUnsigned==false)  // signed negative number
            {
                IfNegativ = true;
                InvertNumber();
            }

            int num_of_bits ;

            if(IfUnsigned)
                    num_of_bits = sign_bit+1;
            else
                    num_of_bits = sign_bit;
            number = 0;
            for (int i = 0; i < num_of_bits; i++)
            {
                number += (bits[i] * ((int)Math.Pow(2,i)));
            }

            if (IfNegativ)
            {
                InvertNumber();
                number = number * (-1);
                if (number == 0)
                    number = MinVal;
            }
        }

    }  // end Data class


    // class describing memory cell
    public class MemoryCell : ComputerElement
    {
        public AssemblerLine AssLine;   // compiled assembler line
        public string AssLineString;    // string contains assembler line

        public MemoryCell()
        {
            AssLine = null;
            AssLineString = "";
        }

        public void Reset()
        {
            AssLine = null;
            AssLineString = "";
        }

    }

    // class describing memory
    public class Memory : ComputerElement
    {
        public MemoryCell [] memcells;  // memory cells

        public Memory()
        {
            memcells = new MemoryCell[32768];

            for (int i = 0; i < 32768; i++)
            {
                memcells[i] = new MemoryCell();
            }
        } // end constructor

        public void Reset(ushort from, ushort to)
        {
            for (int i = from; i < to; i++)
            {
                memcells[i].Reset();
            }
        }

    }

    // class describing bus
    public class Bus : ComputerElement
    {
        public Data data;

        public Bus(byte width,bool unsigned)
        {
            // set width of bus - number of bits of information that can be passed through this bus
            data = new Data(width, unsigned);
        }

    }


    // class describing interrupt register
    public class IntReg : ComputerElement
    {
        public byte [] bits;


        public IntReg()
        {
            bits = new byte[256];
            for (int i = 0; i < 256; i++)
            {
                bits[i] = 0;
            }
        }

        public short GetMinOneBit()
        {
            for (short i = 0; i < 256; i++)
            {
                if (bits[i] == 1)
                {
                    return i;
                }
            }
            return -1;
        }

        public bool IfZero()
        {
            if (GetMinOneBit() > -1) return false;
            else return true;
        }

    }

    // class that hekps to perform some operations with data in ALU
    public class DataOperation
    {
        public Int32 mbr,a,min,max;  // values in MBR and A registers
        public Data Result,d_mbr,d_a;          // result of operation
        public byte Z, O, C, S;      // flags

        public DataOperation(Int32 _mbr,Int32 _a,Int32 _min, Int32 _max)
        {
            Result = new Data(24, false);
            mbr = _mbr;
            a = _a;
            min = _min;
            max = _max;
        }


        // SHL operation
        public void operationSHL()
        {
            d_a = new Data(24, false);           
            d_a.SetNumber(a);            
            byte[] res_bits = Result.GetBits();
            Z = 1;

            for (ushort i = 23; i > 0; i--)
            {
                res_bits[i] = (byte)((byte)d_a.GetBits()[i-1]);
                if (res_bits[i] == 1) Z = 0;
            }
            res_bits[0] = 0;

            // set overflow flag
            if ((a * 2) > max || (a * 2) < min)
                O = 1;
            else
                O = 0;

            // set carry flag
            C = d_a.GetBits()[23];

            // set sign flag
            S = Result.GetBits()[Result.sign_bit - 1];

        }

        // AND operation
        public void operationAND()
        {
            d_a = new Data(24, false);
            d_mbr = new Data(24, false);

            d_a.SetNumber(a);
            d_mbr.SetNumber(mbr);
            byte[] res_bits = Result.GetBits();
            Z = 1;

            for (ushort i = 0; i < 24; i++)
            {
                res_bits[i] = (byte)((byte)d_a.GetBits()[i] & (byte)d_mbr.GetBits()[i]);
                if (res_bits[i] == 1) Z = 0;
            }


            // set overflow flag
            O = 0;

            // set carry flag
            C = 0;

            // set sign flag
            S = Result.GetBits()[Result.sign_bit - 1];

        }

        // OR operation
        public void operationOR()
        {
            d_a = new Data(24, false);
            d_mbr = new Data(24, false);

            d_a.SetNumber(a);
            d_mbr.SetNumber(mbr);
            byte[] res_bits = Result.GetBits();
            Z = 1;

            for (ushort i = 0; i < 24; i++)
            {
                res_bits[i] = (byte)((byte)d_a.GetBits()[i] | (byte)d_mbr.GetBits()[i]);
                if (res_bits[i] == 1) Z = 0;
            }


            // set overflow flag
            O = 0;

            // set carry flag
            C = 0;

            // set sign flag
            S = Result.GetBits()[Result.sign_bit - 1];

        }

        // CMP comparing operation
        public void operationCMP()
        {
            operationSUB();
        }

        // ADD adding operation
        public void operationADD()
        {
            byte carry=0;
            d_a = new Data(24, false);
            d_mbr = new Data(24, false);

            d_a.SetNumber(a);
            d_mbr.SetNumber(mbr);
            byte[] res_bits = Result.GetBits();
            Z = 1;

            for (ushort i = 0; i < 24; i++)
            {
                byte r = (byte)((byte)d_a.GetBits()[i] + (byte)d_mbr.GetBits()[i] + carry);
                if (r == 0 || r == 1)
                {
                    res_bits[i] = r;
                    carry = 0;
                    if (r == 1)
                           Z = 0;
                }
                else if (r == 2)
                {
                    res_bits[i] = 0;
                    carry = 1;
                }
                else if (r == 3)
                {
                    res_bits[i] = 1;
                    carry = 1;
                    Z = 0;
                }
            }

            // set overflow flag
            if ((a + mbr) > max || (a + mbr) < min)
                O = 1;
            else
                O = 0;

            // set carry flag
            C = carry;

            // set sign flag
            S = Result.GetBits()[Result.sign_bit - 1];

        }

        // SUB subtract operation
        public void operationSUB()
        {
            byte carry = 0;
            d_a = new Data(24, false);
            d_mbr = new Data(24, false);

            d_a.SetNumber(a);
            d_mbr.SetNumber(mbr);
            byte[] res_bits = Result.GetBits();
            Z = 1;

            for (ushort i = 0; i < 24; i++)
            {
                byte r = (byte)((byte)d_a.GetBits()[i] - (byte)d_mbr.GetBits()[i]);
                if (r == 1 || r == 0)
                {
                    res_bits[i] = r;
                    if (r == 1)
                        Z = 0;
                }
                else
                {
                    ushort j = (ushort)(i + 1);

                    while (true)
                    {
                        if (j == 24)
                        {
                            res_bits[j-1] = 0;
                            carry = 1;
                            break;
                        }
                        if (d_a.GetBits()[j] == 1)
                        {
                            d_a.GetBits()[j] = 0;
                            break;
                        }
                        else
                        {
                            d_a.GetBits()[j++] = 1;
                        }

                    } // end while
                    res_bits[i] = 1;               
                    Z = 0;

                }
               
            }  // end for
            

            // set overflow flag
            if ((a - mbr) > max || (a - mbr) < min)
                O = 1;
            else
                O = 0;

            // set carry flag
            C = carry;

            // set sign flag
            S = Result.GetBits()[Result.sign_bit - 1];

        }

    }


    


    // class describing logic computer
    public class Computer
    {
        public Memory memory;   // memory

        // registers
        public Data A, MBR, PC, X, MAR, ICODE, E, F, M, Z, O, S, C, RES;

        public Data SW;

        // INT register
        public IntReg INTreg;

        // Busses to memory 
        public Bus MEM_RW, MEM_Data, MEM_Add;

        // Busses to I/O 
        public Bus IO_RW, IO_Data, IO_Add; 

        // I/O ports
        public Data port0, port1, port2, port3;


        public Computer()
        {
            memory = new Memory();

            A = new Data(24, false);
            MBR = new Data(24, false);
            RES = new Data(24, false);

            PC = new Data(15, true);
            X = new Data(15, true);
            MAR = new Data(15, true);

            ICODE = new Data(8, true);

            E = new Data(1, true);
            F = new Data(1, true);
            M = new Data(1, true);
            Z = new Data(1, true);
            O = new Data(1, true);
            C = new Data(1, true);
            S = new Data(1, true);

            INTreg = new IntReg();

            MEM_RW = new Bus(1, true);
            MEM_Data = new Bus(24, false);
            MEM_Add = new Bus(15, true);

            IO_RW = new Bus(1, true);
            IO_Data = new Bus(24, false);
            IO_Add = new Bus(15, true);

            port0 = new Data(8, true);
            port1 = new Data(8, true);
            port2 = new Data(8, true);
            port3 = new Data(8, true);

            SW = new Data(5, true);

        }

        // reset (set to 0) all the computer elements
        public void ResetAll()
        {
            A.SetNumber(0);
            MBR.SetNumber(0); 
            PC.SetNumber(0); 
            X.SetNumber(0); 
            MAR.SetNumber(0); 
            ICODE.SetNumber(0); 
            E.SetNumber(0); 
            F.SetNumber(0); 
            M.SetNumber(0); 
            Z.SetNumber(0); 
            O.SetNumber(0); 
            S.SetNumber(0); 
            C.SetNumber(0);
            RES.SetNumber(0);

            MEM_RW.data.SetNumber(0); 
            MEM_Data.data.SetNumber(0);
            MEM_Add.data.SetNumber(0); 

            IO_RW.data.SetNumber(0);  
            IO_Data.data.SetNumber(0);
            IO_Add.data.SetNumber(0);

            port0.SetNumber(0);
            port1.SetNumber(0);  
            port2.SetNumber(0);
            port3.SetNumber(0);

            for (int i = 0; i < 256; i++)
            {
                INTreg.bits[i] = 0;
            }

        }

        // perform ALU operations
        public void PerformALUOperation(AssemblerCommand ac)
        {
            DataOperation data_oper = new DataOperation(this.MBR.GetNumber(), this.A.GetNumber(),
                                                        this.MBR.MinVal, this.MBR.MaxVal);
            if (ac == AssemblerCommand.ADD)
            {
                data_oper.operationADD();
            }
            else if (ac == AssemblerCommand.SUB)
            {
                data_oper.operationSUB();
            }
            else if (ac == AssemblerCommand.AND)
            {
                data_oper.operationAND();
            }
            else if (ac == AssemblerCommand.OR)
            {
                data_oper.operationOR();
            }
            else if (ac == AssemblerCommand.CMP)
            {
                data_oper.operationCMP();
            }
            else if (ac == AssemblerCommand.SHL)
            {
                data_oper.operationSHL();
            }

            byte[] res_bits = this.RES.GetBits(); // RES ALU bits
            byte[] result_bits = data_oper.Result.GetBits(); // Result bits of DataOperation object

            for(ushort i = 0; i < 24; i++)
            {
              res_bits[i] = result_bits[i];
            }
            this.RES.GetNumberFromBits();
            RES.ConvertToString();
            this.S.SetNumber((int)data_oper.S);
            this.C.SetNumber((int)data_oper.C);
            this.Z.SetNumber((int)data_oper.Z);
            this.O.SetNumber((int)data_oper.O);

        }

    }  //  end of class 'Computer'


}
