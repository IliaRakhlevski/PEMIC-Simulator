# PEMIC Simulator

A visual simulator of **PEMIC** (Pedagogical Model of Instruction Computer), a teaching model of a
von Neumann computer used to explain computer structure and assembly language.
The simulator shows the whole machine on one screen (CPU registers and flags, ALU, memory and I/O buses,
I/O ports, interrupt register and 32K of main memory) and executes PEMIC assembly programs step by step:
every value that moves between the elements is shown on screen, together with a textual explanation
of the current micro-operation.

B.Sc. final project in Software Engineering, Afeka Academic College, 2008–2009. Written in C# (.NET 3.5, Windows Forms).

![A counting loop loaded at address 100, paused during the fetch of the first instruction: the command travels from memory over the data bus to register MBR, the current memory cell is marked and the log explains each micro-operation](docs/images/main-window.png)

---

## Features

- **Assembler and compiler.** 20 instructions: `LDA`, `STA`, `LDX`, `STX`, `ADD`, `SUB`, `AND`, `OR`, `SHL`, `CMP`,
  `JMP`, `JE`, `JG`, `JL`, `IN`, `OUT`, `LDSW`, `STSW`, `IRET`, `HLT`, with direct and indexed (indirect)
  addressing. Compilation errors are listed in the editor's output pane.
- **Step-by-step execution with visualization.** Fetch and execute cycles are shown on the CPU panel:
  register and bus values change on screen, the current memory cell is highlighted, and a text pane
  explains each step.
- **Adjustable speed.** Delay between steps from 500 to 5000 ms, or *Fast Run* without screen updates.
- **Interrupts and I/O.** Up to four interrupts with codes 0–255 and input values for four I/O ports,
  set from the *Events* dialog.
- **Run control.** Run and pause, new run; an address range (*From* / *To*) for execution and for clearing
  memory; save an execution report to a file.
- **Assembler editor.** Write, load and save programs, compile them and load them into the simulator's memory.

| Assembler editor | Events: interrupts and port values |
|---|---|
| ![Assembler editor with an interrupt example](docs/images/assembler-editor.jpg) | ![Events dialog](docs/images/events-dialog.jpg) |

### Example program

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

---

## Design

| Class / file | Responsibility |
|---|---|
| `Computer` (`Computer.cs`) | logical model of the machine: registers, flags, buses, ports, interrupt register, memory |
| `Data`, `DataOperation` | 24-bit data words and ALU operations on their bits |
| `Compiler` | parses and validates assembly text, produces command and data lines |
| `AssemblerLine`, `CommandLine`, `DataLine` | compiled program lines |
| `Running` | executes the program on a worker thread: fetch, decode, execute, interrupts, step delay |
| `MainFrame` | main window; UI updates from the worker thread are marshalled with `Control.Invoke` |
| `AssemblerEditor`, `AssemblyLineEditor`, `Events` | editor and dialogs |

The machine model is separate from the UI: `Running` drives the model and reports every change to the
main window through delegates, so the same execution can run with full visualization or in fast mode.

---

## Building

The original solution was created in Visual Studio 2008 for .NET Framework 3.5.
The project still builds with current MSBuild and runs on Windows 11:

    msbuild Simulator\Simulator\Simulator.csproj /p:Configuration=Release

or open `Simulator\Simulator\Simulator.csproj` in Visual Studio. .NET Framework 3.5 must be enabled in
Windows Features.

---

## Notes

The code is published as it was submitted in 2009, without modernization.
In 2016 I started rewriting the simulator with a C++ core and a WPF user interface; that version is not part of this repository.
