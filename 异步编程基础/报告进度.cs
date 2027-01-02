using Nito.AsyncEx;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 异步编程基础
{
    public partial class 报告进度 : Form
    {
        public 报告进度()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        double percentComplete = 0;
        bool done = false;
        async Task MyMethodAsync(IProgress<double> progress = null)
        {
            while (!done)
            {
                if (percentComplete > 100)
                {
                    break;
                }
                percentComplete++;
                progress.Report(percentComplete);

            }
        }

        async Task CallMyMethodAsync()
        {
            var progress = new Progress<double>();
            progress.ProgressChanged += (sender, e) =>
            {
                Console.WriteLine(e.ToString());
            };
            await MyMethodAsync(progress);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                percentComplete = 0;
                await CallMyMethodAsync();
            });


        }

        async Task<Task> ExceuteTaskWhenALl()
        {
            Task task1 = Task.Delay(TimeSpan.FromSeconds(1));
            Task task2 = Task.Delay(TimeSpan.FromSeconds(2));
            Task task3 = Task.Delay(TimeSpan.FromSeconds(3));

            return Task.WhenAll(task1, task2, task3);
        }


        async Task<int[]> ExceuteTaskWhenALlInt()
        {
            Task<int> task1 = Task.FromResult(1);
            Task<int> task2 = Task.FromResult(2);
            Task<int> task3 = Task.FromResult(3);
            int[] ints = await Task.WhenAll(task1, task2, task3);
            return ints;
        }
        private void button2_Click(object sender, EventArgs e)
        {

            Task.Run(async () =>
            {
                await ExceuteTaskWhenALl();

                int[] ints = await ExceuteTaskWhenALlInt();

                for (int i = 0; i < ints.Length; i++)
                {
                    MessageBox.Show(ints[i].ToString());
                }
            });

        }


        async Task<string> DownloadAllAsync(HttpClient client, IEnumerable<string> urls)
        {
            var downloads = urls.Select(url => client.GetStringAsync(url));

            Task<string>[] downloadTasks = downloads.ToArray();

            string[] htmlPages = await Task.WhenAll(downloadTasks);
            return string.Concat(htmlPages);

        }



        private void button3_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                string str = await DownloadAllAsync(new HttpClient(), new List<string>() { "https://www.yituyu.com/", "http://www.baidu.com" });
                MessageBox.Show(str);
            });

        }

        async Task ThrowNotImplementdExceptionAsync()
        {
            throw new NotImplementedException();
        }
        async Task ThrowInvalidOperationExceptionAsync()
        {
            throw new InvalidOperationException();
        }

        async Task ObserveOneExceptionAsync()
        {
            var task1 = ThrowNotImplementdExceptionAsync();
            var task2 = ThrowInvalidOperationExceptionAsync();

            try
            {
                await Task.WhenAll(task1, task2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetType().ToString());
            }

        }

        async Task ObserveAllExceptionAsync()
        {
            var task1 = ThrowNotImplementdExceptionAsync();
            var task2 = ThrowInvalidOperationExceptionAsync();

            Task allTasks = Task.WhenAll(task1, task2);

            try
            {
                await allTasks;
            }
            catch
            {
                AggregateException allExceptions = allTasks.Exception;

                MessageBox.Show(string.Concat(allExceptions.InnerExceptions.Select(x => x.Message + "\n\r").ToArray()));
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await ObserveOneExceptionAsync();

                await ObserveAllExceptionAsync();
            });
        }



        async Task<string> FirstRespondUrlAsync(HttpClient client, string urlA, string urlB)
        {
            Task<byte[]> downloadTaskA = client.GetByteArrayAsync(urlA);
            Task<byte[]> downloadTaskB = client.GetByteArrayAsync(urlB);

            Task<byte[]> completedTask = await Task.WhenAny(downloadTaskA, downloadTaskB);

            byte[] data = await completedTask;

            return string.Concat(data.ToArray());
        }


        private void button5_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                string str = await FirstRespondUrlAsync(new HttpClient(), "https://www.yituyu.com/", "http://www.baidu.com");
                MessageBox.Show(str);
            });
        }




        async Task<int> DelayAndReturnAsync(int value)
        {
            await Task.Delay(TimeSpan.FromSeconds(value));
            return value;
        }


        async Task ProcessTasksAsync()
        {
            //Task<int> taskA = DelayAndReturnAsync(2);
            //Task<int> taskB = DelayAndReturnAsync(7);
            //Task<int> taskC = DelayAndReturnAsync(1);

            //Task<int>[] tasks = new[] { taskA, taskB, taskC };

            //foreach (Task<int> task in tasks)
            //{
            //    var result = await task;
            //    Trace.WriteLine(result);
            //}



            //Task<int> taskA1 = DelayAndReturnAsync(2);
            //Task<int> taskB1 = DelayAndReturnAsync(3);
            //Task<int> taskC1 = DelayAndReturnAsync(4);

            //Task<int>[] tasks1 = new[] { taskA1, taskB1, taskC1 };
            //IEnumerable<Task> taskQuery = from t in tasks1 select AwaitAndProcessAsync(t);
            //Task[] processingTasks = taskQuery.ToArray();
            //await Task.WhenAll(processingTasks);


            Task<int> taskA2 = DelayAndReturnAsync(2);
            Task<int> taskB2 = DelayAndReturnAsync(3);
            Task<int> taskC2 = DelayAndReturnAsync(4);

            Task<int>[] tasks2 = new[] { taskA2, taskB2, taskC2 };
            Task[] processingTasks1 = tasks2.Select(async t =>
            {
                await AwaitAndProcessAsync(t);
            }).ToArray();

            await Task.WhenAll(processingTasks1);
        }


        async Task AwaitAndProcessAsync(Task<int> task)
        {
            int result = await task;
            Trace.WriteLine(result);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await ProcessTasksAsync();
            });
        }


        async Task<int> DelayAndReturnAsync1(int value)
        {
            await Task.Delay(TimeSpan.FromSeconds(value));
            return value;
        }

        async Task UseOderByCompletionAsync()
        {
            Task<int> taskA = DelayAndReturnAsync1(2);
            Task<int> taskB = DelayAndReturnAsync1(3);
            Task<int> taskC = DelayAndReturnAsync1(1);
            Task<int>[] tasks = new[] { taskA, taskB, taskC };

            foreach (Task<int> task in tasks.OrderByCompletion())
            {
                int result = await task;
                Trace.WriteLine(result);
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await UseOderByCompletionAsync();
            });
        }
    }
}
