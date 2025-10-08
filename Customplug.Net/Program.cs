using System;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Customplug.Net.adb;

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
                Console.WriteLine("请选择要运行的应用：");
                Console.WriteLine("1. 运行安卓adb 终端");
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

                else
                {
                    Console.WriteLine("当前输入的选择无效, 重新填入指定选项");
                    Console.WriteLine("");
                    Thread.Sleep(900);
                    break;
                    
                }
            }
        }
    }
}