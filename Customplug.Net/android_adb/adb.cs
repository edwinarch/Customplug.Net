using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Customplug.Net.android_adb.mode.adbchecks;
using System.Security.Cryptography.X509Certificates;
using Customplug.Net;

namespace Customplug.Net.android_adb.adb
{
    public class adbClass
    {
        public static void adbMain(string[] args)
        {
            static void ChooseAdb()
            {                       
                string saltolinea=" ";
                Console.Clear();
                Thread.Sleep(400);
                Console.WriteLine("请选择要运行的 adb 命令："+saltolinea);
                Console.WriteLine("1. 检查已连接的设备");
                Console.WriteLine("0. 返回上一级菜单"+saltolinea);
                Console.WriteLine(saltolinea);
            } 
            ChooseAdb();
            
            while(true)
            {
                string Choose = Console.ReadLine() ?? string.Empty;
                if (Choose == "1")
                {
                    Thread.Sleep(400);
                    Console.Clear();
                    Thread.Sleep(400);
                    adbchecksClass.adbchecksMain(args);
                    Thread.Sleep(1000);
                    Console.WriteLine("");
                }
                else if (Choose == "0")
                {
                    Console.WriteLine("正在返回上一级菜单...");               
                    Thread.Sleep(500);
                    Console.Clear();
                    Thread.Sleep(500);
                    CustomplugClass.Main(args);
                    //break;
                }
                else
                {
                    Console.WriteLine("当前输入的选择无效, 重新填入指定选项");
                    Console.WriteLine("");
                    Thread.Sleep(900);
                    
                }
            }
        }
    }
}
