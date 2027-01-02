using System;
using System.Diagnostics;
using System.Reactive.Linq;
using System.Windows.Forms;

namespace 并发概览
{
    public partial class 响应式编程Observable : Form
    {
        public 响应式编程Observable()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Observable.Interval(TimeSpan.FromSeconds(1)).Timestamp().Where(x => x.Value % 2 == 0).Select(x => x.Timestamp).Subscribe
                (
                    x =>
                    {
                        Trace.WriteLine(x);
                    }
                );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IObservable<DateTimeOffset> timestamps = Observable.Interval(TimeSpan.FromSeconds(1)).Timestamp().Where(x => x.Value % 2 == 0).Select(x => x.Timestamp);
            timestamps.Subscribe(x => Trace.WriteLine(x));
            timestamps.Next();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Observable.Interval(TimeSpan.FromSeconds(1)).Timestamp().Where(x => x.Value % 0 == 0).Select(x => x.Timestamp).Subscribe(x =>
            {
                Trace.WriteLine(x);// throw new Exception("抛出错误");
            },
            ex =>
            {
                Trace.WriteLine(ex);
            }
            );
        }
    }
}
