using System;
using System.IO;

class DebugFolderSync
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string baseSource = @"\\10.40.7.58\SharedData";
        string abakDebug = @"C:\Abak\debug";
        string rootDebug = @"C:\debug";

        Console.WriteLine("DebugFolderSync started...\n");

        try
        {
            for (int i = 1; i <= 10; i++)
            {
                string kassa = $"Kassa{i:00}";
                string kassaPath = Path.Combine(baseSource, kassa);
                string sourceDebug = Path.Combine(kassaPath, "debug");
                string doneFile = Path.Combine(kassaPath, "done.ok");

                if (!Directory.Exists(sourceDebug))
                    continue;

                if (File.Exists(doneFile))
                {
                    Console.WriteLine($"⏭ {kassa} artıq emal olunub (done.ok var)");
                    continue;
                }

                Console.WriteLine($"📂 Debug tapıldı: {sourceDebug}");

                // 1️⃣ C:\Abak\debug yenilənir
                if (Directory.Exists(abakDebug))
                    Directory.Delete(abakDebug, true);

                CopyDirectory(sourceDebug, abakDebug);
                Console.WriteLine("✅ Debug C:\\Abak\\debug-ə kopyalandı");

                File.WriteAllText(doneFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                Console.WriteLine($"🧠 done.ok yaradıldı ({kassa})\n");

                // ⏸ USER QƏRARI
                Console.WriteLine("⏸ Davam etmək üçün 'davam et' yaz:");
                Console.Write("> ");

                while (Console.ReadLine()?.Trim().ToLower() != "davam et")
                {
                    Console.Write("⚠️ Yalnız 'davam et' yaz: ");
                }

                // 2️⃣ AZS.exe.config yenilənir
                UpdateAzsConfig(rootDebug, abakDebug);

                // 3️⃣ Deploy
                DeployToRootDebug(abakDebug, rootDebug);

                Console.WriteLine("\n🎉 Proses uğurla tamamlandı.");
                return;
            }

            Console.WriteLine("⚠️ Emal ediləcək debug tapılmadı.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ XƏTA:");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("\nFinished.");
    }

    // ================= AZS CONFIG =================
    static void UpdateAzsConfig(string sourceDir, string targetDir)
    {
        string fileName = "AZS.exe.config";
        string sourceFile = Path.Combine(sourceDir, fileName);
        string targetFile = Path.Combine(targetDir, fileName);

        if (!File.Exists(sourceFile))
        {
            Console.WriteLine("⚠️ AZS.exe.config C:\\debug-də tapılmadı");
            return;
        }

        if (File.Exists(targetFile))
            File.Delete(targetFile);

        File.Copy(sourceFile, targetFile);
        Console.WriteLine("🧩 AZS.exe.config C:\\debug → C:\\Abak\\debug yeniləndi");
    }

    // ================= DEPLOY =================
    static void DeployToRootDebug(string abakDebug, string rootDebug)
    {
        if (Directory.Exists(rootDebug))
        {
            string archived = @"C:\debug_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            Directory.Move(rootDebug, archived);
            Console.WriteLine($"📦 Köhnə debug arxivləndi: {archived}");
        }

        CopyDirectory(abakDebug, rootDebug);
        Console.WriteLine("🚀 Yeni debug C:\\debug olaraq deploy olundu");
    }

    // ================= COPY =================
    static void CopyDirectory(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(file));
            File.Copy(file, dest, true);
        }

        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(dir));
            CopyDirectory(dir, dest);
        }
    }
}
