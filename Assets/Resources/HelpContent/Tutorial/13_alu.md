---
title: The ALU
category: Computer Architecture
icon: sparkle
order: 23
keywords: alu, arithmetic, logic, add, subtract, and, or, compare, execute
---
The **ALU** (arithmetic logic unit) is the calculator inside the CPU. It adds, subtracts, compares and does bitwise logic on the numbers it is given, then hands back the answer.

For example `addi x5, x0, 1` asks the ALU to add 1 to the value of `x0` (which is 0). The CPU then stores the answer, 1, in register `x5`.

The ALU helps with more than maths instructions:
- **Loads and stores** - it adds the register and offset in `lw x5, 0(x2)` to work out the memory address.
- **Branches** - it adds the offset in `blt` or `bne` to the program counter to work out where to jump. A separate comparator decides *whether* to jump.

## Jargon
- **Bitwise** - operating on each binary digit (bit) separately.
- **Operand** - one of the numbers the ALU works on.

[RISC-V registers](topic:riscv-registers)
