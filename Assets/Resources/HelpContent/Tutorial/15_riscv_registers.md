---
title: RISC-V registers
category: Computer Architecture
icon: cards
order: 24
keywords: register, registers, x0, x1, x2, rd, rs1, rs2, destination, source, stack pointer, sp, dependency, hazard
---
A RISC-V CPU has 32 **registers**, named `x0` to `x31`. Each holds one 32-bit number. Most instructions read their inputs from registers and write their result into one.

- `x0` is special: it always reads as 0, and writing to it does nothing. That makes `addi x5, x0, 1` a quick way to put 1 into `x5`.
- In an instruction, `rd` is the **destination** register (written) and `rs1` / `rs2` are **source** registers (read).
- Registers are fast but few, so programs use `lw` and `sw` to move data between them and memory.

## Nicknames
Programmers give some registers standard jobs. For example `x2` is the **stack pointer** (`sp`), which holds a memory address. In `lw x5, 0(x2)`, the CPU loads from wherever `x2` points.

## Registers and the pipeline
When one instruction writes a register and the next one reads it, the second **depends** on the first. Handling these dependencies is why pipelines need forwarding and, sometimes, stalls.

## Jargon
- **Register** - a tiny, very fast storage slot inside the CPU.
- **Destination register (rd)** - where an instruction writes its result.
- **Source register (rs1, rs2)** - where an instruction reads its inputs.
- **Stack pointer (sp)** - register `x2`, which by convention points into memory.

[Registers and memory](topic:registers-memory)
[Reading RISC-V instructions](topic:riscv-instructions)
[The five pipeline stages](topic:pipeline)
