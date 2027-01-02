using System.Diagnostics;

namespace 异步流
{
    public partial class 消耗异步流 : Form
    {
        public 消耗异步流()
        {
            InitializeComponent();
        }

        async IAsyncEnumerable<string> GetValueAsync(HttpClient client)
        {
            string strs = await client.GetStringAsync("http://www.baidu.com");
            string[] str = strs.Split('\n');
            foreach (var item in str)
            {
                yield return item;
            }
        }

        public async Task ProcessValueAsync(HttpClient client)
        {
            await foreach (string value in GetValueAsync(client).ConfigureAwait(false))
            {
                await Task.Delay(100).ConfigureAwait(false);
                Trace.WriteLine(value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                await ProcessValueAsync(new HttpClient());
            });
        }
    }
}
