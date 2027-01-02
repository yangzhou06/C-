using System.Diagnostics;
using System.Net;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using System.Timers;


namespace SystemReactive基础
{
    public partial class 转换NET事件 : Form
    {
        public 转换NET事件()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            var progress = new Progress<int>();
            IObservable<EventPattern<int>> progressReports = Observable.FromEventPattern<int>(handler => progress.ProgressChanged += handler, handler => progress.ProgressChanged -= handler);
            progressReports.Subscribe(data => Trace.WriteLine("OnNext: " + data.EventArgs));

            progress.ToObserver<int>().OnNext(21);
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            var timer = new System.Timers.Timer(interval: 1000) { Enabled = true };

            IObservable<EventPattern<ElapsedEventArgs>> ticks = Observable.FromEventPattern<ElapsedEventHandler, ElapsedEventArgs>(
                handler => (s, a) => handler(s, a),
                hadler => timer.Elapsed += hadler,
                hadler => timer.Elapsed -= hadler
                );

            ticks.Subscribe<EventPattern<ElapsedEventArgs>>(data => Trace.WriteLine("OnNext: " + data.EventArgs.SignalTime));
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            var timer = new System.Timers.Timer(interval: 1000) { Enabled = true };

            IObservable<EventPattern<object>> ticks = Observable.FromEventPattern(timer, nameof(System.Timers.Timer.Elapsed));

            ticks.Subscribe(data => Trace.WriteLine("OnNext:" + ((ElapsedEventArgs)data.EventArgs).SignalTime));


        }
        [Obsolete]
        private void Button4_Click(object sender, EventArgs e)
        {
            var client = new WebClient();
            IObservable<EventPattern<object>> downloadedString = Observable.FromEventPattern(client, nameof(WebClient.DownloadStringCompleted));
            downloadedString.Subscribe(
                data =>
                {
                    var eventArgs = data.EventArgs as DownloadStringCompletedEventArgs;
                    if (eventArgs!.Error != null)
                    {
                        Trace.WriteLine("OnNext:(Error)" + eventArgs.Error);
                    }
                    else
                    {
                        Trace.WriteLine("OnNext:" + eventArgs.Result);
                    }
                },
                ex => Trace.WriteLine("OnError:" + ex.ToString()),
                () => MessageBox.Show("完成了")
                );

            client.DownloadStringAsync(new Uri("http://www.baidu.com"));

        }

        private void Button5_Click(object sender, EventArgs e)
        {
            Trace.WriteLine($"UI 线程是 {Environment.CurrentManagedThreadId}");
            Observable.Interval(TimeSpan.FromSeconds(0.1)).Subscribe(x => Trace.WriteLine($"Inteval {x} 在线程 {Environment.CurrentManagedThreadId} 上  "));
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            SynchronizationContext uiContex = SynchronizationContext.Current!;
            Trace.WriteLine($"UI 线程是 {Environment.CurrentManagedThreadId}");

            Observable.Interval(TimeSpan.FromSeconds(1))
                .ObserveOn(uiContex)
                .Subscribe(x => label1.Text = $"Inteval {x} 在线程 {Environment.CurrentManagedThreadId} 上  "
                );

        }

        private void Button7_Click(object sender, EventArgs e)
        {
            SynchronizationContext uiContex = SynchronizationContext.Current!;
            Trace.WriteLine($"UI 线程是 {Environment.CurrentManagedThreadId}");

            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                handler => this.MouseMove += handler,
                handler => this.MouseMove -= handler
                )
                .Select(x => x.EventArgs.Location)
                .ObserveOn(Scheduler.Default)
                .Select(x =>
                {
                    var result = x.X + ":" + x.Y;
                    return result;
                }).ObserveOn(uiContex)
                .Subscribe(x => label2.Text = $"坐标: {x}  {Environment.CurrentManagedThreadId}");

        }

        private void Button8_Click(object sender, EventArgs e)
        {
            Observable.Interval(TimeSpan.FromSeconds(0.1)).
                Buffer(2)
                .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} : Got {x[0]} and  {x[1]}"));
        }

        private void Button9_Click(object sender, EventArgs e)
        {
            Observable.Interval(TimeSpan.FromSeconds(1)).
                Window(3)
                .Subscribe(group =>
                {
                    Trace.WriteLine($"{DateTime.Now.Second} :开始新组");

                    group.Subscribe
                    (
                        x => Trace.WriteLine($"{DateTime.Now.Second} :输出 {x}"),
                        () => Trace.WriteLine($"{DateTime.Now.Second} :结束组")
                    );
                });
        }

        private void Button10_Click(object sender, EventArgs e)
        {
            //Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>
            //    (
            //    handler => (s, a) => handler(s, a),
            //    handler => this.MouseMove += handler,
            //    handler => this.MouseMove -= handler
            //    ).Buffer(TimeSpan.FromSeconds(1))
            //    .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} :Got {x.Count} items"));

            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                handler => this.MouseMove += handler,
                handler => this.MouseMove -= handler
                )
                .Window(TimeSpan.FromSeconds(4))
                .Subscribe(x =>
                {
                    x.Subscribe(y => Trace.WriteLine($"{DateTime.Now.Second} :得到 {y.EventArgs.Location} 坐标"));
                });
        }

        private void Button11_Click(object sender, EventArgs e)
        {
            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                handler => this.MouseMove += handler,
                handler => this.MouseMove -= handler
                )
                .Select(x => x.EventArgs.Location)
                .Throttle(TimeSpan.FromSeconds(0.1))
                .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} :得到 {x.X}:{x.Y} 坐标"));
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                hanlder => this.MouseMove += hanlder,
                handler => this.MouseMove -= handler
                )
                .Select(x => x.EventArgs.Location)
                .Sample(TimeSpan.FromSeconds(0.1))
                .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} :得到 {x.X}:{x.Y} 坐标"));
        }

        void GetWithTimeout(HttpClient client)
        {
            client.GetStringAsync("http://www.baidu.com").ToObservable().
                Timeout(TimeSpan.FromSeconds(0.1))
                .Subscribe(x => Trace.WriteLine($"OnNext:{DateTime.Now.Second} {x}"),
                ex => Trace.WriteLine(ex));
        }
        private void button13_Click(object sender, EventArgs e)
        {
            GetWithTimeout(new HttpClient());
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                handler => this.MouseMove += handler,
                handler => this.MouseMove -= handler
                ).Select(x => x.EventArgs.Location)
                .Timeout(TimeSpan.FromSeconds(0.1))
                .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} :得到 {x.X}:{x.Y} 坐标"),
                ex => Trace.WriteLine($"{DateTime.Now.Second} :超时"));
        }

        private void button15_Click(object sender, EventArgs e)
        {
            IObservable<Point> clicks = Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
                handler => (s, a) => handler(s, a),
                handler => this.MouseClick += handler,
                handler => this.MouseClick -= handler
                ).Select(x => x.EventArgs.Location);

            Observable.FromEventPattern<MouseEventHandler, MouseEventArgs>(
               handler => (s, a) => handler(s, a),
                handler => this.MouseMove += handler,
                handler => this.MouseMove -= handler
                )
                .Select(x => x.EventArgs.Location)
                .Timeout(TimeSpan.FromSeconds(1), clicks)
                .Subscribe(x => Trace.WriteLine($"{DateTime.Now.Second} :得到 {x.X}:{x.Y} 坐标"), ex => Trace.WriteLine(ex));

        }
    }
}
