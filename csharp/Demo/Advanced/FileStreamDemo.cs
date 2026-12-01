// Module: file stream & binary I/O demo
// Purpose: low-level FileStream, BinaryWriter, BinaryReader, MemoryStream
// Description: raw byte manipulation, seeking, typed binary storage, and
//   in-memory streams.
// Original Author: dhairya

using System.IO;
using System.Text;

namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Binary side of evidence uploads: magic-byte headers, compact typed
/// records, RAM buffering before disk. Text helpers live in FileOpsDemo;
/// this file is the byte-level companion. Longer process flow below since
/// four stages run back to back.
/// </summary>
public static class FileStreamDemo
{
    #region Public Methods

    /// <summary>
    /// Runs four stages in order. Called from Program.cs, once at startup.
    /// Process: 1) FileStream writes an "APEV" header + payload, seeks back
    /// to verify, 2) BinaryWriter/Reader round-trip a typed record in exact
    /// order, 3) MemoryStream buffers bytes in RAM, 4) FileInfo prints
    /// metadata. Temp folder is removed in finally.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Streams (FileStream, BinaryReader/Writer, MemoryStream)");

        // Scratch folder for the demo, e.g. /tmp/appraisal_streams.
        var tempDir = Path.Combine(Path.GetTempPath(), "appraisal_streams");
        Directory.CreateDirectory(tempDir);
        var binaryPath = Path.Combine(tempDir, "contribution_evidence.bin");

        try
        {
            // 1. FileStream: raw byte stream write, seek, and read
            // Real-life use: writing custom binary evidence headers or reading magic bytes (e.g. %PDF-)
            using (var fs = new FileStream(binaryPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {
                // Write a 4-byte magic signature "APEV" (Appraisal Portal EVidence)
                byte[] magicSignature = Encoding.ASCII.GetBytes("APEV");
                fs.Write(magicSignature, 0, magicSignature.Length);

                // Write some payload bytes
                byte[] payload = [0x10, 0x20, 0x30, 0x40];
                fs.Write(payload, 0, payload.Length);

                Console.WriteLine($"FileStream: wrote {fs.Length} bytes (cursor at {fs.Position})");

                // Seek back to beginning to verify the header signature
                fs.Seek(0, SeekOrigin.Begin);
                byte[] headerBuffer = new byte[4]; // 4-byte read window, e.g. 'APEV'
                int bytesRead = fs.Read(headerBuffer, 0, 4);
                var headerText = Encoding.ASCII.GetString(headerBuffer, 0, bytesRead);
                Console.WriteLine($"FileStream: seeked to 0, read header signature: '{headerText}'");

                // Seek forward by 2 bytes from current position
                fs.Seek(2, SeekOrigin.Current);
                int specificByte = fs.ReadByte(); // single payload byte, e.g. 0x30
                Console.WriteLine($"FileStream: seeked to payload byte: 0x{specificByte:X2}");
            } // fs is automatically flushed and closed here by using

            // 2. BinaryWriter & BinaryReader: typed binary records
            // Real-life use: store compact binary contribution records without text parsing overhead
            var typedDataPath = Path.Combine(tempDir, "contrib_record.dat");
            using (var fsWrite = new FileStream(typedDataPath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fsWrite))
            {
                // Write typed primitives directly in their binary representation
                bw.Write(101);             // int (4 bytes)
                bw.Write("ajay");          // length-prefixed string
                bw.Write(4.5m);            // decimal (16 bytes)
                bw.Write(true);            // bool (1 byte)
            }

            // Read typed primitives back in exact same order
            // Order matters: int, string, decimal, bool — mismatch corrupts the read.
            using (var fsRead = new FileStream(typedDataPath, FileMode.Open, FileAccess.Read))
            using (var br = new BinaryReader(fsRead))
            {
                int id = br.ReadInt32(); // e.g. 101
                string dev = br.ReadString(); // e.g. 'ajay'
                decimal effort = br.ReadDecimal(); // e.g. 4.5m
                bool isApproved = br.ReadBoolean(); // flag, true = approved

                Console.WriteLine($"BinaryReader: parsed id={id}, dev='{dev}', effort={effort}h, approved={isApproved}");
            }

            // 3. MemoryStream: in-memory byte buffer
            // Real-life use: buffering uploaded file bytes in RAM for validation before writing to disk
            using (var memStream = new MemoryStream())
            {
                byte[] inMemoryData = Encoding.UTF8.GetBytes("Evidence content buffered in RAM");
                memStream.Write(inMemoryData, 0, inMemoryData.Length);

                Console.WriteLine($"MemoryStream: buffered {memStream.Length} bytes in RAM (no disk IO)");
                Console.WriteLine($"MemoryStream content: '{Encoding.UTF8.GetString(memStream.ToArray())}'");
            }

            // 4. FileInfo: instance metadata (size, attributes, creation time)
            var fileInfo = new FileInfo(typedDataPath);
            Console.WriteLine($"FileInfo: name={fileInfo.Name}, size={fileInfo.Length} bytes, ext={fileInfo.Extension}");
        }
        finally
        {
            // Clean up temporary folder and files
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
                Console.WriteLine("temp stream files and directory cleaned up.");
            }
        }

        Console.WriteLine();
    }

    #endregion
}
