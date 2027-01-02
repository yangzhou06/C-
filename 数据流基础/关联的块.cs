using System.Diagnostics;
using System.Threading.Tasks.Dataflow;

namespace 数据流基础
{
    public partial class 关联的块 : Form
    {
        public 关联的块()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                var multiplyBlock = new TransformBlock<int, int>(item =>
                {
                    return item * 2;
                });
                var subtractBlock = new TransformBlock<int, int>(item =>
                 {
                     return item - 2;
                 });



                var options = new DataflowLinkOptions { PropagateCompletion = true };

                multiplyBlock.LinkTo(subtractBlock, options);

                multiplyBlock.Complete();

                await subtractBlock.Completion;



            });

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                try
                {
                    var block = new TransformBlock<int, int>(item =>
                    {
                        if (item == 1)
                        {
                            throw new InvalidOperationException("Item等于1");
                        }
                        return item * 2;
                    });

                    block.Post(1);
                    await block.Completion;
                }
                catch (InvalidOperationException ex)
                {
                    Trace.WriteLine("消息：" + ex.Message);
                }
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                try
                {
                    var multiplyBlock = new TransformBlock<int, int>(item =>
                    {
                        if (item == 1)
                            throw new InvalidOperationException("停止11111");
                        return item * 2;
                    });

                    var subtractBlock = new TransformBlock<int, int>(item =>
                    {
                        return item - 2;
                    });

                    multiplyBlock.LinkTo(subtractBlock, new DataflowLinkOptions { PropagateCompletion = true });

                    multiplyBlock.Post(1);

                    await subtractBlock.Completion;
                }
                catch (AggregateException ex)
                {

                    Trace.WriteLine("错误类型:" + ex.Flatten());
                }
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                var multiplyBlock = new TransformBlock<int, int>(item =>
                {
                    return item * 2;
                });
                var subtractBlock = new TransformBlock<int, int>(item =>
                {
                    return item - 2;
                });

                IDisposable link = multiplyBlock.LinkTo(subtractBlock, new DataflowLinkOptions { Append = true, PropagateCompletion = true });
                multiplyBlock.Post(1);
                multiplyBlock.Post(2);



                await subtractBlock.Completion;
                link.Dispose();
            });
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                var sourceBlock = new BufferBlock<int>();
                var options = new DataflowBlockOptions { BoundedCapacity = 1 };
                var targetBlockA = new BufferBlock<int>(options);
                var targetBlockB = new BufferBlock<int>(options);

                sourceBlock.LinkTo(targetBlockA);
                sourceBlock.LinkTo(targetBlockB);
                sourceBlock.Post(2);
                sourceBlock.Post(3);
                int a = targetBlockA.Receive();
                int b = targetBlockB.Receive();

            });
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                var multiplyBlock = new TransformBlock<int, int>(item =>
                {
                    return item * 2;
                },
                new ExecutionDataflowBlockOptions
                {
                    MaxDegreeOfParallelism = DataflowBlockOptions.Unbounded
                });

                var subtractBlock = new TransformBlock<int, int>(item => item - 2);


                multiplyBlock.LinkTo(subtractBlock, new DataflowLinkOptions { PropagateCompletion = true });

                multiplyBlock.Post(4);

                int a = subtractBlock.Receive();

                Trace.WriteLine(a);

            });
        }

        public IPropagatorBlock<int, int> CreateMyCustomBlock()
        {
            var multiplyBlock = new TransformBlock<int, int>(item => item * 2);
            var addBlock = new TransformBlock<int, int>(item => item + 2);
            var divideBlock = new TransformBlock<int, int>(item => item / 2);

            var flowCompletion = new DataflowLinkOptions { PropagateCompletion = true };
            multiplyBlock.LinkTo(addBlock, flowCompletion);
            addBlock.LinkTo(divideBlock, flowCompletion);

            return DataflowBlock.Encapsulate(multiplyBlock, divideBlock);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            IPropagatorBlock<int, int> s = CreateMyCustomBlock();
        }
    }
}
