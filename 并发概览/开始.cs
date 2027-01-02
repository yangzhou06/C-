using System;
using System.Windows.Forms;

namespace 并发概览
{
    public class 开始
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);
            Application.Run(new 响应式编程Observable());
        }
    }
}
