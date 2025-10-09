using System;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Customplug.Net.android_adb.adb;

namespace Customplug.Net
{
    public class CustomplugClass
    {
        public static void Main(string[] args)
        {
            //用于支持utf8编码输出
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
           
            [STAThread] //设置单线程单元模型
            static void ChooseApp()
            {
                string espacios = " ";
                Console.WriteLine("请选择要运行的应用："+ espacios);
                Console.WriteLine(espacios);
                Console.WriteLine("1. 运行安卓adb 终端"+espacios);
                Console.WriteLine("0. 退出应用"+espacios);
                Console.WriteLine(espacios);
            }
            ChooseApp();

            while(true)
            {
                string Choose = Console.ReadLine() ?? string.Empty;
                if (Choose == "1")
                {
                    
                    Thread.Sleep(500);
                    adbClass.adbMain(args);
                    Thread.Sleep(2000);
                    Console.WriteLine("");
                    ChooseApp();
                }
                else if(Choose == "0")
                {
                    Console.WriteLine("正在退出应用...");               
                    Thread.Sleep(300);
                    Environment.Exit(0);          
                    //break;
                }

                else
                {
                    Console.WriteLine("当前输入的选择无效, 重新填入指定选项");                 
                    Thread.Sleep(925);
                    Console.Clear();
                    Thread.Sleep(100);
                    ChooseApp();
                }
            }
        }
    }
}