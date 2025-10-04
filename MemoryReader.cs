using System;
using System.Runtime.InteropServices;

public class MemoryReader
{
    // ptrace request types
    const int PTRACE_ATTACH = 16;
    const int PTRACE_DETACH = 17;
    const int PTRACE_PEEKDATA = 2;
    const int PTRACE_POKEDATA = 5;

    [DllImport("libc.so.6", SetLastError = true)]
    static extern long ptrace(int request, int pid, IntPtr addr, IntPtr data);

    [DllImport("libc.so.6")]
    static extern int waitpid(int pid, out int status, int options);

    public static void Start()
    {
        Console.WriteLine("Memory Reader using ptrace");
        Console.WriteLine("Note: You need appropriate permissions (sudo or same user)\n");

        Console.Write("Enter target PID: ");
        if (!int.TryParse(Console.ReadLine(), out int pid))
        {
            Console.WriteLine("Invalid PID");
            return;
        }

        // Attach to the process
        Console.WriteLine($"Attaching to process {pid}...");
        if (ptrace(PTRACE_ATTACH, pid, IntPtr.Zero, IntPtr.Zero) == -1)
        {
            Console.WriteLine($"Failed to attach. Error: {Marshal.GetLastWin32Error()}");
            Console.WriteLine("Try running with sudo or check if process exists");
            return;
        }

        // Wait for process to stop
        waitpid(pid, out int status, 0);
        Console.WriteLine("Attached successfully!\n");

        while (true)
        {
            Console.Write("Enter hex address (or 'q' to quit): 0x");
            string input = Console.ReadLine();
            
            if (input?.ToLower() == "q")
                break;

            if (!long.TryParse(input, System.Globalization.NumberStyles.HexNumber, null, out long address))
            {
                Console.WriteLine("Invalid hex address");
                continue;
            }

            // Read 8 bytes (long/pointer size on 64-bit)
            long value = ptrace(PTRACE_PEEKDATA, pid, new IntPtr(address), IntPtr.Zero);
            
            if (value == -1)
            {
                int error = Marshal.GetLastWin32Error();
                Console.WriteLine($"Failed to read memory. Error: {error}");
                Console.WriteLine("Address might be invalid or not accessible");
            }
            else
            {
                Console.WriteLine($"Value at 0x{address:X}: {value} (0x{value:X})");
                
                // Also show as 4-byte int
                int intValue = (int)(value & 0xFFFFFFFF);
                Console.WriteLine($"As 32-bit int: {intValue}");
                
                // Show as bytes
                byte[] bytes = BitConverter.GetBytes(value);
                Console.Write("As bytes: ");
                for (int i = 0; i < 8; i++)
                    Console.Write($"{bytes[i]:X2} ");
                Console.WriteLine("\n");
            }
        }

        // Detach from process
        Console.WriteLine("Detaching...");
        ptrace(PTRACE_DETACH, pid, IntPtr.Zero, IntPtr.Zero);
        Console.WriteLine("Done!");
    }
}