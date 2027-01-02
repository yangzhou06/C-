using System;
using System.Diagnostics;
using System.Threading.Tasks.Dataflow;
using System.Windows.Forms;

namespace 并发概览
{
    public partial class 数据流 : Form
    {
        public 数据流()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var multiplyBlock = new TransformBlock<int, int>(item =>
                {
                    if (item == 1)
                    {
                        throw new InvalidOperationException("异常1");
                    }
                    return item * 2;
                });

                var subtractBlock = new TransformBlock<int, int>(item =>
                {
                    return item - 2;
                });

                multiplyBlock.LinkTo(subtractBlock, new DataflowLinkOptions { PropagateCompletion = true });

                multiplyBlock.Post(5);

                MessageBox.Show(subtractBlock.Receive().ToString());



                //subtractBlock.Completion.Wait();

            }
            catch (AggregateException exce)
            {
                AggregateException ex = exce.Flatten();
                Trace.WriteLine(ex.InnerException);
            }
        }
    }
}
