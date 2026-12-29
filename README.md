# PEMIC Computer Simulator

A visual simulator of **PEMIC** (Pedagogical Model of Instruction Computer), a teaching model of a
von Neumann computer used to explain computer structure and assembly language.

The simulator shows the whole machine in one window: the CPU with its registers and flags, the ALU,
the memory and I/O buses, four I/O ports, the interrupt register and 32K of main memory.
It runs PEMIC assembly programs one micro-operation at a time. Every value that moves between
the elements is highlighted on screen, and a log explains each step in plain words, so a student
can follow how an instruction is fetched, decoded and executed.

B.Sc. final project in Software Engineering, Afeka Academic College, 2008–2009.
C#, .NET Framework 3.5, Windows Forms.

> **There is a newer simulator (2026):**
> [PEMIC Interactive Computer Simulator](https://github.com/IliaRakhlevski/PEMIC-Simulator-CPP), a new program in C++17 and Qt 6.
> It can also go back step by step, explain why a register holds its value, and show all the values as bits.

**Source of the model.** PEMIC is not my design. The machine, its instruction set and its
assembly language are described in the textbook by Dr. Arie Pikaz, *Computer Organization and
Programming* (ארגון המחשב ותכנותו, in Hebrew), vol. 1, chapter 3 "Computer Structure",
pp. 76–167, The Open University of Israel, 1999. The simulator, its assembler, the user interface,
the figures and the English help are my own work.

![A counting loop loaded at address 100, paused during the fetch of the first instruction: the command travels from memory over the data bus to register MBR, the current memory cell is marked and the log explains each micro-operation](docs/images/main-window.png)

### Demo

A full session in one take (3.5 min): a commented program is loaded into the Assembly Editor and
fails to compile; clicking the error highlights the faulty line, the line is fixed and compiled,
loaded into memory and executed step by step. Right-clicking an element (register PC, the ALU)
opens its help page. At the end Fast Run finishes the loop and the program stops at `HLT`.

▶ **[Watch the demo video](docs/media/PEMIC-Simulator-demo.mp4)**

---

## Download

A ready-to-run build (`Simulator.exe` and `Help.chm`) is attached to the
[latest release](https://github.com/IliaRakhlevski/PEMIC-Simulator/releases/latest).
Unzip and run `Simulator.exe`; .NET Framework 3.5 must be enabled in Windows Features.

---

## The machine

The machine as defined in the textbook cited above:

| Element | Size | Role |
|---|---|---|
| A | 24 bits, signed | accumulator, first ALU operand |
| MBR | 24 bits, signed | memory buffer: data read from or written to memory, second ALU operand |
| PC | 15 bits | address of the next instruction |
| MAR | 15 bits | address of the memory cell or I/O port being accessed |
| X | 15 bits | index register for indexed addressing |
| IR | 24 bits | current instruction: opcode (bits 16–23), addressing mode (bit 15), address (bits 0–14) |
| E / F | 1 bit each | cycle flags: fetch (E=0, F=1), execute (E=1, F=0), interrupt (E=0, F=0) |
| M, Z, O, C, S (SW) | 1 bit each | interrupt in progress, zero, overflow, carry, sign |
| INT | 256 bits | pending interrupt requests |
| ICODE | 8 bits | index of the interrupt being served |
| Main memory | 32768 cells × 24 bits | program and data |
| Buses | R/W 1 bit, address 15 bits, data 24 bits | CPU ↔ memory and CPU ↔ I/O |
| Ports 0–3 | 8 bits each | I/O device |

**Interrupts.** When a request bit in INT is set and no interrupt is in progress (M = 0), the CPU
saves PC in memory cell 256, sets M, and jumps to the address stored in memory cell ICODE
(cells 0–255 act as the interrupt vector table). `IRET` restores PC from cell 256.

### Instruction set

| Group | Instructions |
|---|---|
| Data transfer | `LDA`, `STA`, `LDX`, `STX`, `LDSW`, `STSW` |
| Arithmetic and logic | `ADD`, `SUB`, `AND`, `OR`, `CMP`, `SHL` |
| Jumps | `JMP`, `JE`, `JG`, `JL` (`JE`/`JG`/`JL` test Z, O and S after `CMP`) |
| I/O | `IN`, `OUT` |
| Control | `IRET`, `HLT` |

Memory operands use direct addressing (`LDA 98` or `LDA 0 98`) or indexed addressing,
where the target address is the operand plus X (`LDA 1 98`).

### Program format

    ; adds the numbers at addresses 98 and 99 and stores the result at address 100
    ; start address of the program
    101
    ; number of lines (commands and data)
    5
    98  2000
    99  1000
    101 LDA 98
    102 ADD 99
    103 STA 100

Every line starts with the memory address it is loaded to; a line is either a number
(−8388608 … 8388607) or an instruction. Lines starting with `;` are comments.

---

## Features

- **Assembler editor and compiler.** Write, load and save programs; errors are listed in the
  editor's output pane. A compiled program is loaded into the simulator's memory, and single
  memory cells can be edited in place.
- **Step-by-step visualization.** Each micro-operation (register to register, register to bus,
  bus to memory, ALU operation) is highlighted, and the log explains it.
- **Speed control.** A delay of 500–5000 ms between micro-operations, or *Fast Run* without
  screen updates.
- **Run control.** Run, pause and resume, new run; an address range (*From* / *To*) for
  execution and for clearing memory; the execution log can be saved to a file.
- **Interrupts and I/O.** The *Events* dialog raises up to four interrupts (codes 0–255) and sets
  input values for the four ports.
- **Built-in help.** *Help* opens the user guide; a right-click on any element of the machine
  (a register, a bus, the memory) opens the help page for that element.

| Assembler editor | Events: interrupts and port values |
|---|---|
| ![Assembler editor with an interrupt example](docs/images/assembler-editor.jpg) | ![Events dialog](docs/images/events-dialog.jpg) |

![Right-click on register PC opens its page in the help](docs/images/context-help.png)

---

## Design

![Architecture: the Windows Forms UI, the compiler, the worker thread that runs fetch, execute and interrupt cycles, and the machine model with registers, ALU, buses, memory, I/O and interrupts](docs/images/overview.png)

| Class / file | Responsibility |
|---|---|
| `Computer` (`Computer.cs`) | model of the machine: registers, flags, buses, ports, interrupt register, memory |
| `Data`, `DataOperation` | fixed-width binary words (two's complement) and bit-level ALU operations with Z, O, C, S flags |
| `Compiler` | parses and validates assembly text, produces command and data lines |
| `AssemblerLine`, `CommandLine`, `DataLine` | compiled program lines |
| `Running` | executes the program on a worker thread: fetch, execute, interrupt cycle, step delay |
| `MainFrame` | main window; updates from the worker thread are marshalled to the UI thread with `Control.Invoke` |
| `AssemblerEditor`, `AssemblyLineEditor`, `Events` | editor and dialogs |

The machine model does not depend on the UI. `Running` drives the model and reports every change
to the main window, so the same execution runs with full visualization or in fast mode.
The ALU works on bit arrays, as the hardware would, instead of using the host's arithmetic.

The help (`Help/`) is the HTML source of `Help.chm`, written with HTML Help Workshop.

---

## Building

    msbuild Simulator\Simulator\Simulator.csproj /p:Configuration=Release

or open `Simulator\Simulator\Simulator.csproj` in Visual Studio. The project targets
.NET Framework 3.5 and is locked to C# 3.0 (`<LangVersion>3</LangVersion>`), the language version
it was written in. `Help.chm` is copied next to the executable by the build.

---

## History

Written in 2008–2009 as my B.Sc. final project.

In 2026 I reviewed the code before publishing it and fixed the bugs I found, using only what
C# 3.0 and .NET 3.5 offered at the time:

- the sign flag S was taken from bit 22 instead of the sign bit 23, so `JL` / `JG` gave wrong
  results for values of 2^22 and above;
- *Clear Memory* left the last cell of the range in memory while showing it as empty;
- `LDX` and `IRET` copied 16 bits instead of 15 into X and PC;
- the compiler crashed on numbers that do not fit into 32 bits, and silently dropped data values
  outside the 24-bit range; both are now compilation errors;
- pause used the deprecated `Thread.Suspend` / `Resume`; *New Run* during a pause left a suspended
  thread that kept the process alive, and closing the window during a run could deadlock.
  Pause now uses a `ManualResetEvent`, the worker is a background thread, and stopping waits
  for it while still processing UI messages;
- the worker thread changed control colors directly; these calls now go through `Control.Invoke`;
- *Help* looked for `Help.chm` in the current directory instead of next to the executable.

In 2016 I started rewriting the simulator with a C++ core and a WPF user interface;
that version is not part of this repository.
