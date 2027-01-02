using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace 异步流
{
    public partial class 异步流及器取消操作 : Form
    {
        public 异步流及器取消操作()
        {
            InitializeComponent();
        }

        async IAsyncEnumerable<int> SlowRange()
        {
            for (int i = 0; i != 10; i++)
            {
                await Task.Delay(i * 100);
                yield return i;
            }
        }


        private async IAsyncEnumerable<int> SlowRange([EnumeratorCancellation] CancellationToken token = default)
        {

            for (int i = 0; i != 10; i++)
            {
                await Task.Delay(100, token);
                yield return i;

            }
        }

        async Task ConsumSequence(IAsyncEnumerable<int> items)
        {
            using var cts = new CancellationTokenSource(800);
            CancellationToken token = cts.Token;
            await foreach (int result in items.WithCancellation(token).ConfigureAwait(false))
            {
                Trace.WriteLine(result);
            }
        }

        async IAsyncEnumerable<int> SlowRange1([EnumeratorCancellation] CancellationToken token = default)
        {
            for (int i = 0; i != 10; i++)
            {
                await Task.Delay(i * 100, token);
                yield return i;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                //await foreach (int result in SlowRange())
                //{
                //    Trace.WriteLine(result);
                //    if (result >= 8)
                //        break;
                //}


                //using var cts = new CancellationTokenSource(500);
                //CancellationToken token = cts.Token;

                //token.Register(() =>
                //{
                //    Trace.WriteLine("取消异步时出现");
                //});

                //await foreach (int result in SlowRange(token))
                //{
                //    Trace.WriteLine(result);
                //}


                await ConsumSequence(SlowRange1());

            });


        }


    }
}
