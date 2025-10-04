- The GNU Project debugger works perfect
	- ```
	  sudo gdb -p 54233
	  (gdb) x/1w 0x7FFFFF007CC4
	  0x7fffff007cc4:	2
	  (gdb) set *(int*)0x7FFFFF007CC4 = 5
	  (gdb) detach
	  (gdb) quit
	  ```
- From C# we can get the Process ID and the memory address to read from and set to from outside the program.
	- ```
	  int pid = Environment.ProcessId;  // .NET 5+
	  Console.WriteLine($"PID: {pid}");
	  Console.WriteLine(Environment.NewLine);
	  
	  unsafe
	  {
	  
	      int x = 2;
	  
	      long addr = (long)&x;
	      int* ptr = &x;
	  
	      Console.WriteLine($"Long 0x{addr:X}");
	      Console.WriteLine($"Pointer {*ptr}");
	  
	      Console.WriteLine("Pausing to maintain memory address");
	      Console.ReadLine();
	  
	      Console.WriteLine($"Long 0x{addr:X}");
	      Console.WriteLine($"Pointer {*ptr}");
	  }
	  ```