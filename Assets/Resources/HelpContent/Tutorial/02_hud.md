---
title: Reading the HUD
category: Game Basics
icon: monitor
order: 11
keywords: timer, progress, hud, screen, interface, monitor, instruction monitor, program counter, pc, address, destination register, tips
---
The overlay on top of the game tells you how you are doing.

- **Timer** (top left) - time remaining. Reach zero and the level is lost.
- **Progress** (below the timer) - instructions finished out of the total.
- **Tips** button (top right) - replays this level's step-by-step guide.
- **Tip card** - shows "1 / N" with **Back** and **Next**. 
- **?** button (top right) - opens this tutorial.

There's also an **Instruction monitor**, which shows data about the instruction you're holding:
- Program counter (PC) - shows the instruction's unique 'ID'. The PC goes up as you finish more instructions in a 'program' (list of instructions).
- Instruction - shows a human readable label for the instruction.
- Address - a memory address that the instruction reads or writes.
- Destination register - where the instruction stores its result.
        
[Instruction bricks](topic:instruction-bricks)
[Registers/memory](topic:registers-memory)
[Reading opcodes](topic:riscv-instructions)
[RISC-V registers](topic:riscv-registers)
