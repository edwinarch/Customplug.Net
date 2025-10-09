using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customplug.Net.android_adb.adb;

namespace Customplug.Net.android_adb.mode.adbchecks
{
    public class adbchecksClass
    {
        public static void adbchecksMain(string[] args)
        {
            // 设置 adb 命令
            var psi = new ProcessStartInfo
            {
                FileName = "adb",           // 直接写 "adb"，前提是 adb 已加入系统 PATH
                Arguments = "devices",      // 要执行的命令参数
                RedirectStandardOutput = true,  // 重定向输出，便于读取结果
                RedirectStandardError = true,
                UseShellExecute = false,        // 必须为 false 才能重定向
                CreateNoWindow = true           // 不显示命令行窗口
            };

            using (var process = Process.Start(psi))
            {
                if (process != null)
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    Console.WriteLine("=== 输出结果 ===");
                    Console.WriteLine(output);
                    Thread.Sleep(3500);
                    adbClass.adbMain(args);

                    if (!string.IsNullOrEmpty(error))
                    {
                        Console.WriteLine("=== 错误信息 ===");
                        Console.WriteLine(error);     
                        adbClass.adbMain(args);
                        //return;
                    }
                }
            }
        }
    }
}
