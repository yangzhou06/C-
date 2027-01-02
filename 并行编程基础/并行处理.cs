using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace 并行编程基础
{
    public partial class 并行处理 : Form
    {
        public 并行处理()
        {
            InitializeComponent();
        }

        void RotateMatrices(IEnumerable<Matrix> matrices, float degrees)
        {
            Parallel.ForEach(matrices, matrice => matrice.Rotate(degrees));
        }
        void InvertMatrices(IEnumerable<Matrix> matrices)
        {
            Parallel.ForEach(matrices, (matrice, state) =>
            {
                if (!matrice.IsInvertible)
                {
                    state.Stop();
                }
                else
                {
                    matrice.Invert();
                }
            });
        }

        void RotateMatrices(IEnumerable<Matrix> matrices, float degrees, CancellationToken token)
        {
            Parallel.ForEach(matrices, new ParallelOptions { CancellationToken = token }, matrice => matrice.Rotate(degrees));
        }

        int InvertMatrices1(IEnumerable<Matrix> matrices)
        {
            object mutex = new object();
            int nonInvertibleCount = 0;
            Parallel.ForEach(matrices, matrice =>
            {
                if (matrice.IsInvertible)
                {
                    matrice.Invert();
                }
                else
                {
                    lock (mutex)
                    {
                        ++nonInvertibleCount;
                    }
                }
            });
            return nonInvertibleCount;
        }

        IEnumerable<Matrix> Matrixs()
        {
            IList<Matrix> matrices = new List<Matrix>();
            matrices.Add(new Matrix());
            return matrices;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int count = InvertMatrices1(Matrixs());

            Trace.WriteLine(count);
        }



        int ParallelSum(IEnumerable<int> values)
        {
            object mutex = new object();
            int result = 0;
            Parallel.ForEach(source: values, localInit: () => 0, body: (item, state, localValue) =>
            {
                return localValue + item;
            },
            localFinally: localValue =>
            {
                lock (mutex)
                    result += localValue;
            });
            return result;
        }


        int ParallelSum1(IEnumerable<int> values)
        {
            return values.AsParallel().Sum();
        }

        int ParallelSum2(IEnumerable<int> values)
        {
            return values.AsParallel().Aggregate(seed: 0, func: (sum, item) => sum + item);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            List<int> list = new List<int>();
            list.AddRange(1, 2, 3);
            int count = ParallelSum(list);
            Trace.WriteLine(count);

            count = ParallelSum1(list);
            Trace.WriteLine(count);

            count = ParallelSum2(list);
            Trace.WriteLine(count);
        }


        void ProcessArray(double[] array)
        {
            Parallel.Invoke(() => ProcessParticalArray(array, 0, array.Length / 2), () => ProcessParticalArray(array, array.Length / 2, array.Length));
        }
        void ProcessParticalArray(double[] array, int begin, int end)
        {
            Trace.WriteLine("==========");
            for (int i = begin; i < end; i++)
            {
                Trace.WriteLine(array[i]);
            }
        }


        void DoAction20Times(Action action)
        {
            Action[] actions = Enumerable.Repeat(action, 2).ToArray();
            Parallel.Invoke(actions);
        }

        void DoAction20Times(Action action, CancellationToken token)
        {

            Action[] actions = Enumerable.Repeat(action, 20).ToArray();
            Parallel.Invoke(new ParallelOptions { CancellationToken = token }, actions);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double[] array = new double[] { 1, 2, 3, 4, 5 };
            DoAction20Times(() => ProcessParticalArray(array, 0, array.Length));

            CancellationToken token = new CancellationTokenSource(10).Token;
            array = new double[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            DoAction20Times(() => ProcessParticalArray(array, 0, array.Length), token);
        }



        void Traverse(Node current)
        {
            DoExpensiveActionOption(current);
            if (current.Left != null)
            {
                Task.Factory.StartNew(() => Traverse(current.Left), CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default);
            }
            if (current.Right != null)
            {
                Task.Factory.StartNew(() => Traverse(current.Right), CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default);
            }
        }

        private void DoExpensiveActionOption(Node current)
        {
            Trace.WriteLine(DateTime.Now.ToLocalTime() + ":" + current.Name);
        }

        void ProcessTask(Node root)
        {
            Task task = Task.Factory.StartNew(() => Traverse(root), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
            task.Wait();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Node node = new Node();
            node.Name = "根节点";

            node.Left = new Node();
            node.Left.Name = "根的子左节点";
            node.Left.Left = new Node();
            node.Left.Left.Name = "根的子左节点的左子节点";

            node.Left.Right = new Node();
            node.Left.Right.Name = "根的子左节点的右子节点";

            node.Right = new Node();
            node.Right.Name = "根的子右节点";
            node.Right.Right = new Node();
            node.Right.Right.Name = "根的子右节点的右子节点";

            node.Right.Left = new Node();
            node.Right.Left.Name = "根的子右节点的左子节点";

            ProcessTask(node);


            Task task = Task.Factory.StartNew(() => { Thread.Sleep(TimeSpan.FromSeconds(2)); Trace.WriteLine("延时2秒执行输出"); }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
            Task continuation = task.ContinueWith(t => Trace.WriteLine("任务紧接着执行"), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);

        }


        IEnumerable<int> MultiplyBy2(IEnumerable<int> values)
        {
            return values.AsParallel().Select(value => value * 2);
        }
        IEnumerable<int> MultiplyBy3(IEnumerable<int> values)
        {
            return values.AsParallel().AsOrdered().Select(value => value * 2);
        }

        int ParallelSum3(IEnumerable<int> values)
        {
            return values.AsParallel().Sum();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            IList<int> values = new List<int>() { 1, 2 };
            IEnumerable<int> values1 = MultiplyBy2(values);
            foreach (var item in values1)
            {
                Trace.WriteLine(item);
            }
            Trace.WriteLine("---------------");

            values1 = MultiplyBy3(values1);
            foreach (var item in values1)
            {
                Trace.WriteLine(item);
            }

            Trace.WriteLine("---------------");
            int sum = ParallelSum3(values1);
            Trace.WriteLine(sum);
        }
    }

    internal class Node
    {
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public string? Name { get; set; }
    }
}
