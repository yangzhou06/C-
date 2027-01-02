using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 异步编程基础
{

    interface IMyAsncInterface
    {
        /// <summary>
        /// 在继承异步接口时 需要通过一部签名实现同步方法
        /// </summary>
        /// <returns></returns>
        Task<int> GetValueAysnc();

        /// <summary>
        /// 这是一个已经完成的缓存任务
        /// </summary>
        /// <returns></returns>
        Task DoSomethingAsync();

        /// <summary>
        /// Task.FromResult只为成功的结果提供已完成的任务，若需要具有不同结果的任务，比如通过NotImplementedException完成的任务 则可以用Task.FromException
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        Task<T> NotImplementedAsync<T>();

        /// <summary>
        /// 已经从给定的CancellationToke中取消任务，可以用Task,.FromCanceled
        /// </summary>
        /// <returns></returns>
        Task<int> DoSomethingAsync1(CancellationToken token);


        /// <summary>
        /// 捕捉异常
        /// </summary>
        /// <returns></returns>
        Task DoSomethingAsync2();
    }

    public partial class 返回已完成的任务 : Form, IMyAsncInterface
    {

        public 返回已完成的任务()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        public Task DoSomethingAsync()
        {
            return Task.CompletedTask;
        }

        public Task<int> DoSomethingAsync1(CancellationToken token)
        {
            if (token.IsCancellationRequested)
                return Task.FromCanceled<int>(token);
            else
            {
                return Task.FromResult(12);
            }

        }

        public Task DoSomethingAsync2()
        {
            try
            {
                throw new Exception("抛出异常111111111");
                // return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                return Task.FromException(ex);

            }
        }

        public Task<int> GetValueAysnc()
        {
            return Task.FromResult(13);
        }

        public Task<T> NotImplementedAsync<T>()
        {
            return Task.FromException<T>(new NotImplementedException("异常2222222222222222"));
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            Task.Run(async () =>
            {
                int i = await GetValueAysnc();
                MessageBox.Show(i.ToString());

                await DoSomethingAsync();
            });

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                try
                {

                    throw await NotImplementedAsync<NotImplementedException>();

                }
                catch (NotImplementedException ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {



            Task.Run(async () =>
            {
                CancellationToken token = new CancellationToken(true);

                token.Register(() =>
                {
                    MessageBox.Show("取消当前任务了，在委托里");
                });


                int i = await DoSomethingAsync1(token);
                label1.Text = i.ToString();



            });

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var s = DoSomethingAsync2();
            MessageBox.Show(s.Exception.ToString());
        }


        async Task DeadLockFF()
        {
            await Task.Delay(1);
        }

        async Task DeadLock()
        {
            await DeadLockFF();

        }
        private void button5_Click(object sender, EventArgs e)
        {
            DeadLock().Wait();
            MessageBox.Show("死锁解开");
        }


        private static readonly Task<int> zeroTask = Task.FromResult(0);
        Task<int> GetValueAsync()
        {
            return zeroTask;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                int i = await GetValueAsync();
                MessageBox.Show(i.ToString());
            });
        }
    }
}
