using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace EmbeddedGoLoader
{
    class Program
    {
        // Import kernel32 functions for process creation
        [DllImport("kernel32.dll")]
        static extern bool CreateProcess(
            string lpApplicationName,
            string lpCommandLine,
            IntPtr lpProcessAttributes,
            IntPtr lpThreadAttributes,
            bool bInheritHandles,
            uint dwCreationFlags,
            IntPtr lpEnvironment,
            string lpCurrentDirectory,
            ref STARTUPINFO lpStartupInfo,
            out PROCESS_INFORMATION lpProcessInformation
        );

        [StructLayout(LayoutKind.Sequential)]
        struct STARTUPINFO
        {
            public int cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public int dwX;
            public int dwY;
            public int dwXSize;
            public int dwYSize;
            public int dwXCountChars;
            public int dwYCountChars;
            public int dwFillAttribute;
            public int dwFlags;
            public short wShowWindow;
            public short cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public int dwProcessId;
            public int dwThreadId;
        }

        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("[+] Starting Go executable loader...");

                // Extract embedded EXE
                byte[] goExeBytes = ExtractEmbeddedExe();

                // Write to temp file
                string tempPath = Path.Combine(Path.GetTempPath(), "go_app_" + Guid.NewGuid().ToString() + ".exe");
                File.WriteAllBytes(tempPath, goExeBytes);

                // Optional: Set file attributes to hidden
                File.SetAttributes(tempPath, FileAttributes.Hidden | FileAttributes.Temporary);

                // Execute the Go executable
                ExecuteGoExe(tempPath, args);

                // Cleanup
                Cleanup(tempPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Error: {ex.Message}");
            }
        }

        private static byte[] ExtractEmbeddedExe()
        {
            // Get the embedded resource (you'll need to add your Go .exe as an embedded resource)
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = "mfscan_csharp.mfscan.exe"; // Change to your resource name

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new FileNotFoundException($"Embedded resource '{resourceName}' not found.");

                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);
                return buffer;
            }
        }

        private static void ExecuteGoExe(string exePath, string[] args)
        {
            // Method 1: Using Process.Start (simpler)
            Console.WriteLine($"[+] Executing: {exePath}");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = string.Join(" ", args),
                    UseShellExecute = false,
                    CreateNoWindow = false, // Set to true to hide window
                    RedirectStandardOutput = false
                }
            };

            process.Start();
            process.WaitForExit(); // Optional: wait for completion

            Console.WriteLine($"[+] Go executable completed with exit code: {process.ExitCode}");
        }

        private static void Cleanup(string tempFilePath)
        {
            try
            {
                // Wait a bit then delete the temp file
                System.Threading.Thread.Sleep(1000);
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                    Console.WriteLine($"[+] Cleaned up temporary file: {tempFilePath}");
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}