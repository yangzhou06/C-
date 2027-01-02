using Nito.AsyncEx;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace 异步编程基础
{
    public partial class 避免延续的上下文 : Form
    {
        public 避免延续的上下文()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        async Task<string> ResumeOnContextAsync()
        {
            await Task.Delay(TimeSpan.FromMilliseconds(1));
            //该方法在同一上下文中恢复
            Trace.WriteLine("该方法在同一上下文中恢复");
            label3.Text = "该方法在同一上下文中恢复";

            return label3.Text;
        }

        async Task ResumeWithoutContextAsync()
        {
            await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
            //该方法在恢复时丢弃其上下文
            Trace.WriteLine("该方法在恢复时丢弃其上下文");
            label4.Text = "该方法在恢复时丢弃其上下文";
        }

        async Task AwaitTask(Task<string> task)
        {
            var result = await task;
            Trace.WriteLine(result);
        }
        private void button1_Click(object sender, System.EventArgs e)
        {
            Task.Run(async () =>
            {
                await ResumeOnContextAsync();

                Task<string> t = ResumeOnContextAsync();
                Task<string> t1 = ResumeOnContextAsync();
                Task<string> t2 = ResumeOnContextAsync();
                Task<string> t3 = ResumeOnContextAsync();
                Task<string> t4 = ResumeOnContextAsync();
                Task<string> t5 = ResumeOnContextAsync();

                Task<string>[] tasks = new[] { t, t1, t2, t3, t4, t5 };

                IEnumerable<Task<string>> tasks1 = tasks.ToArray();

                IEnumerable<Task> tasksall = from task in tasks1 select AwaitTask(task);

                await Task.WhenAll(tasksall);

                await ResumeWithoutContextAsync();
            });
        }


        async Task ThrowExceptionAsync()
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            throw new InvalidOperationException("测试1111111");
        }
        async Task TestAsync()
        {
            try
            {
                await ThrowExceptionAsync();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        async Task TestAsync1()
        {
            Task task = ThrowExceptionAsync();
            try
            {
                await task;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                await TestAsync1();

            });
        }


        sealed class MyAsyncCommand : ICommand
        {
            public event EventHandler CanExecuteChanged;
            async void ICommand.Execute(object param)
            {

                await Exexute(param);
            }

            private void MyAsyncCommand_CanExecuteChanged(object sender, EventArgs e)
            {
                MessageBox.Show("你好");
            }

            public async Task Exexute(object param)
            {
                CanExecuteChanged += MyAsyncCommand_CanExecuteChanged;

                CanExecuteChanged.Invoke(this, null);
                MessageBox.Show("此处为异常命令的实现:" + param.ToString());
            }

            public bool CanExecute(object parameter)
            {
                return true;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                MyAsyncCommand myAsyncCommand = new MyAsyncCommand();
                await myAsyncCommand.Exexute("nihao");
            });
        }



        static async void MainAsync(string args)
        {

            throw new InvalidOperationException(args);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            SynchronizationContext synchronizationContext = SynchronizationContext.Current;
            MessageBox.Show(SynchronizationContext.Current.ToString());
            try
            {
                AsyncContext.Run(() =>
                {
                    MessageBox.Show(AsyncContext.Current.Id + ":" + AsyncContext.Current.ToString());
                    MainAsync("你好");

                });
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
