---
title: Instruction bricks
category: Game Basics
icon: cartridge
order: 12
keywords: brick, instruction, spawner, start platform, end platform, deliver, goal, carry
---
Each **brick** is one instruction from the level's program, like `add x5, x1, x2`. You carry the bricks; the CPU does the work.

1. A brick appears on the glowing **start platform**. Press **E** to pick it up.
2. Carry it through the CPU's stations, pressing **E** to place it.
3. Deliver it to the **end platform** once it has been fully processed.

Finish every brick before the timer runs out.

- Bricks arrive in program order, the same order the CPU expects them.
- You can carry one brick at a time.
- The end platform only accepts a brick once the CPU has finished with it.
- The **instruction monitor** on the wall shows details about the brick you are holding.

Curious what the text on a brick means? It is RISC-V assembly: an **opcode** saying what to do, followed by the **registers** and numbers to do it with.

## Jargon
- **Instruction** - one tiny command a CPU can carry out, like "add two numbers".
- **Program** - a list of instructions executed in order.

[Reading opcodes](topic:riscv-instructions)
[RISC-V registers](topic:riscv-registers)
[Reading the HUD](topic:hud)
