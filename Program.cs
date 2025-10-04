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

MemoryReader.Start();