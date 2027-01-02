using System;
using System.Windows.Forms;
using 异步编程基础;

namespace 并发概览
{
    public class 开始
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);
            Application.Run(new 返回已完成的任务());
        }
    }
}
