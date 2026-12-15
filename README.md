# sales commission calculator

this is a simple C# console project for calculating a sales employee monthly salary and commission

## what the program does

the program asks for the employee name basic salary gross sales returned products and monthly target first it checks that the numbers are valid no negative numbers returns are not more than sales and target is greater than zero

after that it calculates
- net sales and target achievement percentage
- commission rate 8% 5% 2% or 0% based on target achievement
- a 50% deduction from the commission if returns are over 10%
- a 2000 EGP bonus if target achievement is 150% or more and returns are 5% or less
- final total compensation and performance status

## git tasks i practiced

- made separate commits for validation calculations and the final report
- fixed a merge conflict in Program.cs between two header branches
- used git cherry-pick to add the performance status feature
- used git revert to undo a temporary bonus change
- practiced git restore git reset and recovered a commit using git reflog

## evidence

screenshots are in the Evidence folder
- merge-conflict.png
- reflog-recovery.png1