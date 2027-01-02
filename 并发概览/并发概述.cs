using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 并发概览
{
    public partial class 并发概述 : Form
    {
        public 并发概述()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        async Task WaitAsync()
        {
            label1.Text += Environment.NewLine + "进入WaitAsync\n";
            await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
            label1.Text += Environment.NewLine + "完成WaitAsync\n";
        }

        async Task DeadLock()
        {
            label1.Text = "执行\n";
            await WaitAsync().ConfigureAwait(false);
            label1.Text += Environment.NewLine + "全部完成\n";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                label1.ResetText();
            });


            DeadLock().Wait();

        }
    }
}
