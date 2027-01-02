using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 异步编程基础
{
    public partial class 创建ValueTask : Form
    {
        public 创建ValueTask()
        {
            InitializeComponent();
        }

        public async ValueTask<int> MethodAsync()
        {
            await Task.Delay(1);
            return 13;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                int num = await MethodAsync();
                MessageBox.Show(num.ToString());
            });
        }

        bool CanBehaveSynchronously;
        public ValueTask<int> MethodAsync1()
        {

            if (CanBehaveSynchronously)
                return new ValueTask<int>(12);
            return new ValueTask<int>(SlowMethodAsync());
        }

        private Task<int> SlowMethodAsync()
        {
            return Task<ValueTask<int>>.FromResult(1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CanBehaveSynchronously = !CanBehaveSynchronously;
            Task.Run(async () =>
            {
                int num = await MethodAsync1();
                MessageBox.Show(num.ToString());
            });
        }


        private Func<Task<int>> _disposeLogic;

        public ValueTask<int> DisposeAsync()
        {
            if (_disposeLogic == null)
                return default;

            Func<Task<int>> logic = _disposeLogic;
            _disposeLogic = null;
            ValueTask<int> vt = new ValueTask<int>(logic());
            return vt;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            _disposeLogic = () =>
            {
                return Task.FromResult(222);
            };
            Task.Run(async () =>
            {
                ValueTask<int> num = DisposeAsync();
                MessageBox.Show(num.Result.ToString());
            });
        }



        ValueTask<int> MethodAsync2()
        {
            return new ValueTask<int>(Task.FromResult(111));
        }
        async Task<int> ConsumingMethodAsync()
        {
            int value = await MethodAsync2();
            return value;
        }

        async Task<int> ConsumingMethodAsync1()
        {
            ValueTask<int> valueTask = MethodAsync2();
            int value = await valueTask;
            return value;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                int result = await ConsumingMethodAsync();
                MessageBox.Show(result.ToString());

                result = await ConsumingMethodAsync1();
                MessageBox.Show(result.ToString());
            });

        }

        ValueTask<int> MethodAsync3()
        {
            return new ValueTask<int>(333);
        }
        async Task ConsumingMethodAsync2()
        {
            Task<int> task = MethodAsync3().AsTask();
            int value = await task;
            int value1 = await task;

        }
        private void button5_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                await ConsumingMethodAsync2();
            });
        }


        ValueTask<int> MethodAsync4()
        {
            return new ValueTask<int>(444);
        }
        async Task ConsumingMethodAsync3()
        {
            Task<int> task1 = MethodAsync4().AsTask();
            Task<int> task2 = MethodAsync4().AsTask();

            int[] result = await Task.WhenAll(task1, task2);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await ConsumingMethodAsync3();
            });
        }
    }
}
