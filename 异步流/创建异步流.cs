using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace 异步流
{
    public partial class 创建异步流 : Form
    {
        public 创建异步流()
        {
            InitializeComponent();
        }

        async IAsyncEnumerable<int> GetValuesAsync1([EnumeratorCancellation] CancellationToken token)
        {
            if (!token.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                yield return 1;
            }
            else
            {

                Trace.WriteLine("第一步超时");
            }


            if (!token.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                yield return 2;

            }
            else
            {
                Trace.WriteLine("第二步超时");
            }

        }


        async IAsyncEnumerable<string> GetValuesAsync2(HttpClient client, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            int offset = 0;
            const int limit = 10;
            while (true)
            {
                string result = await client.GetStringAsync($"https://www.baidu.com");
                string[] valuesOnThisPage = result.Split('\n');

                foreach (string value in valuesOnThisPage)
                {
                    yield return value;
                }

                if (valuesOnThisPage.Length != limit)
                    break;

                offset += limit;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                CancellationTokenSource token = new CancellationTokenSource(TimeSpan.FromSeconds(4));

                CancellationToken cancellationToken = token.Token;

                cancellationToken.Register(() =>
                {
                    Trace.WriteLine("超时执行的");
                });

                await foreach (var item in GetValuesAsync2(new HttpClient()))
                {
                    Trace.WriteLine(item);
                }

                await foreach (var item in GetValuesAsync1(cancellationToken))
                {
                    Trace.WriteLine(item);

                }
            });
        }
    }
}
