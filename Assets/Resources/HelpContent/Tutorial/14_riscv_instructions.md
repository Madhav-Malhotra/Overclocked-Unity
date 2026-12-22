---
title: Reading opcodes
category: Computer Architecture
icon: console
order: 22
keywords: opcode, instruction, assembly, arguments, operands, immediate, add, addi, sub, and, lw, sw, beq, bne, blt, branch, load, store
---
Every instruction is written as an **opcode** followed by its **arguments**:

```
add x5, x1, x2
```

- The **opcode** (`add`) says which operation to do.
- The **arguments** say what to do it with: here, add the values in registers `x1` and `x2`, and put the answer in `x5`.

## Reading the arguments
The first register is usually the **destination** (`rd`), where the result goes. The rest are **sources** (`rs1`, `rs2`), the values read in.

Some instructions use an **immediate** instead of a second source register: a number written straight into the instruction, like the `1` in `addi x5, x0, 1`.

## Kinds of instruction
- **Arithmetic and logic** - do maths on register values: `add`, `sub`, `and`, `addi`.
- **Loads and stores** - move data between registers and memory: `lw`, `sw`.
- **Branches** - jump to a different instruction if a condition is true: `beq`, `bne`, `blt`.

## Quick reference
- `add rd, rs1, rs2` - rd = rs1 + rs2
- `sub rd, rs1, rs2` - rd = rs1 - rs2
- `and rd, rs1, rs2` - rd = rs1 AND rs2, bit by bit
- `addi rd, rs1, imm` - rd = rs1 + imm
- `lw rd, imm(rs1)` - load rd from memory at address rs1 + imm
- `sw rs2, imm(rs1)` - store rs2 into memory at address rs1 + imm
- `beq rs1, rs2, offset` - jump by offset bytes if rs1 equals rs2
- `bne rs1, rs2, offset` - jump by offset bytes if rs1 does not equal rs2
- `blt rs1, rs2, offset` - jump by offset bytes if rs1 < rs2

## Jargon
- **Opcode** - the part of an instruction that names the operation.
- **Arguments (operands)** - the registers and numbers an instruction works on.
- **Immediate** - a constant number written inside the instruction itself.
- **Assembly** - the human-readable text form of instructions.

[RISC-V registers](topic:riscv-registers)
[The ALU](topic:alu)
