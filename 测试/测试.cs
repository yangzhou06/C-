using System.Diagnostics;
using System.Threading.Tasks.Dataflow;
using Xunit;
using 数据流基础;

namespace 测试
{

    //interface IMyInterface
    //{
    //    Task<int> SomethingAsync();
    //    Task<bool> SomethingAsync1();
    //}

    //class SynchronousSuccess : IMyInterface
    //{
    //    public Task<int> SomethingAsync()
    //    {
    //        return Task.FromResult(13);
    //    }

    //    public Task<bool> SomethingAsync1()
    //    {
    //        return Task.FromResult(true);
    //    }
    //}

    //class SynchronousError : IMyInterface
    //{
    //    public Task<int> SomethingAsync()
    //    {
    //        return Task.FromException<int>(new InvalidOperationException());
    //    }

    //    public Task<bool> SomethingAsync1()
    //    {
    //        return Task.FromException<bool>(new InvalidOperationException() { Source = "true" });
    //    }
    //}
    //class AsynchronousSuccess : IMyInterface
    //{
    //    public async Task<int> SomethingAsync()
    //    {
    //        await Task.Yield();
    //        return 13;
    //    }

    //    public async Task<bool> SomethingAsync1()
    //    {
    //        await Task.Yield();
    //        return true;
    //    }
    //}




    [TestClass]
    [OSCondition(OperatingSystems.Windows)]
    public partial class 测试 : Form
    {
        public 测试()
        {
            InitializeComponent();
        }

        //[TestMethod]
        //public async Task MyMethofAsync_ReturnFalse()
        //{
        //    var objectUnderTest = new SynchronousSuccess();

        //    bool result = await objectUnderTest.SomethingAsync1();
        //    Assert.IsFalse(result);
        //}

        //[TestMethod]
        //public async Task MyMethofAsync_ReturnFalse1()
        //{
        //    AsyncContext.Run(async () =>
        //     {
        //         var objectUnderTest = new SynchronousSuccess();
        //         bool result = await objectUnderTest.SomethingAsync1();
        //         Assert.IsFalse(result);
        //     });
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            //Task.Run(async () =>
            //{
            //    await MyMethofAsync_ReturnFalse();
            //});

        }

        [TestMethod]
        //[ExpectedException(typeof(DivideByZeroException))]
        public async Task Divide_WhenDenominatorIsZero_ThrowDivideByZero()
        {
            await MyClass.DivideAsync(4, 0);
        }

        [Fact]
        public async Task Divide_WhenDenomintorIsZero_ThrowsDivideByZero()
        {
            await Assert.ThrowsAsync<DivideByZeroException>(async () =>
            {
                await MyClass.DivideAsync(4, 0);
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await Divide_WhenDenominatorIsZero_ThrowDivideByZero();
                await Divide_WhenDenomintorIsZero_ThrowsDivideByZero();
            });
        }



        public static async Task<TException> ThrowsAsync<TException>(Func<Task> action, bool allowDerivedTypes = true) where TException : Exception
        {
            try
            {
                await action();
                var name = typeof(Exception).Name;
                Assert.Fail($"委托没抛出异常 {name}");
                return null;
            }
            catch (Exception ex)
            {
                if (allowDerivedTypes && !(ex is TException))
                {
                    Assert.Fail($"异常类型：{ex.GetType().Name}   {typeof(TException).Name}");

                }

                if (!allowDerivedTypes && ex.GetType() != typeof(TException))
                {
                    Assert.Fail($"异常类型：{ex.GetType().Name}   {typeof(TException).Name}");

                }

                return (TException)ex;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {

                await ThrowsAsync<DivideByZeroException>(Divide_WhenDenomintorIsZero_ThrowsDivideByZero);
            });
        }

        internal class MyClass
        {
            internal static async Task DivideAsync(int v1, int v2)
            {
                Trace.WriteLine(v1 + v2);
            }
        }

        关联的块 关联的块1 = new 关联的块();
        [TestMethod]
        public async Task MyCustomBlock_AddsOneToDataItems()
        {
            var myCustomBlock = 关联的块1.CreateMyCustomBlock();

            myCustomBlock.Post(3);
            myCustomBlock.Post(13);
            myCustomBlock.Complete();

            Assert.AreEqual(4, myCustomBlock.Receive());
            Assert.AreEqual(14, myCustomBlock.Receive());

            await myCustomBlock.Completion;

        }
        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await MyCustomBlock_AddsOneToDataItems();
            });
        }


        [TestMethod]
        public async Task MyCustomBlock_AddsOneToDataItems1()
        {
            var myCustomBlock = 关联的块1.CreateMyCustomBlock();

            myCustomBlock.Post(3);
            myCustomBlock.Post(13);

            (myCustomBlock as IDataflowBlock).Fault(new InvalidOperationException("测试异常"));

            try
            {
                await myCustomBlock.Completion;
            }
            catch (AggregateException ex)
            {
                AssertException<InvalidOperationException>(ex.Flatten().InnerException, false);
            }
        }
        private void AssertException<T>(Exception? innerException, bool v)
        {
            Trace.WriteLine(innerException!.Message + v);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                await MyCustomBlock_AddsOneToDataItems1();
            });
        }


    }
}