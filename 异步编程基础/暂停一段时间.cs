using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 异步编程基础
{
    public partial class 暂停一段时间 : Form
    {
        public 暂停一段时间()
        {
            InitializeComponent();
        }


        /// <summary>
        /// 2.1暂停一段时间
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="result"></param>
        /// <param name="delay"></param>
        /// <returns></returns>

        async Task<T> DelayResult<T>(T result, TimeSpan delay)
        {
            await Task.Delay(delay);
            return result;
        }
        private void button1_Click(object sender, System.EventArgs e)
        {
            int i = 0;
            Task.Run(async () =>
            {
                i = await DelayResult<int>(2, TimeSpan.FromMilliseconds(1));
                MessageBox.Show(i.ToString());
            });

        }

        /// <summary>
        /// 指数退避策略
        /// </summary>
        /// <param name="client"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        async Task<string> DownloadStringWithRetries(HttpClient client, string url)
        {
            TimeSpan nextDelay = TimeSpan.FromSeconds(1);
            for (int i = 0; i != 3; ++i)
            {
                try
                {
                    return await client.GetStringAsync(url);
                }
                catch
                {

                }

                await Task.Delay(nextDelay);
                nextDelay = nextDelay + nextDelay;
            }

            //最后一次尝试，允许错误m冒泡
            return await client.GetStringAsync(url);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string str;
            Task.Run(async () =>
            {
                str = await DownloadStringWithRetries(new HttpClient(), "http://www.baidu.com");
                MessageBox.Show(str);
            });
        }


        /// <summary>
        /// 软超时
        /// </summary>
        /// <param name="client"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        async Task<string> DownloadStringWithTimeout(HttpClient client, string url)
        {
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            Task<string> downloadTask = client.GetStringAsync(url);
            Task timeoutTask = Task.Delay(Timeout.InfiniteTimeSpan, cts.Token);

            Task completedTask = await Task.WhenAny(downloadTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                return null;
            }
            return await downloadTask; ;


        }
        private void button3_Click(object sender, EventArgs e)
        {
            string str;
            Task.Factory.StartNew(async () =>
            {
                str = await DownloadStringWithTimeout(new HttpClient(), "http://www.baidu.com");
                MessageBox.Show(str);
            });

        }
    }
}
