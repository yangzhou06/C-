using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace 异步流
{
    public partial class 对异步流使用LINQ : Form
    {
        public 对异步流使用LINQ()
        {
            InitializeComponent();
        }

        async IAsyncEnumerable<int> SlowRange()
        {
            for (int i = 0; i != 10; ++i)
            {
                await Task.Delay(i * 100);
                yield return i;
            }
        }

        IEnumerable<int> SlowRangeTb()
        {
            for (int i = 0; i < 10; i++)
            {
                yield return i;
            }
        }

        [Obsolete]
        private void button1_Click(object sender, EventArgs e)
        {

            _ = Task.Run(async () =>
            {


                IAsyncEnumerable<int> values = SlowRange().WhereAwait(async (value, c) =>
                {
                    await Task.Delay(10);
                    return value % 2 == 0;
                });



                IAsyncEnumerable<int> values1 = SlowRange().Where(value =>
                {
                    return value % 2 == 0;
                });




                IAsyncEnumerable<int> values2 = SlowRange().Where(async (v, t) =>
                {

                    await Task.Delay(100);
                    return v % 2 != 0;
                });

                IEnumerable<int> value3 = SlowRangeTb().Where((a, t) =>
                {
                    return a % 2 == 0;
                });

                IAsyncEnumerable<int> value4 = SlowRangeTb().ToAsyncEnumerable().WhereAwait(predicate: async (v, [EnumeratorCancellation] t) =>
                {
                    return v % 2 == 0;
                });



                //await foreach (int result in values)
                //{
                //    Trace.WriteLine(result);
                //}

                //await foreach (int result in values1)
                //{
                //    Trace.WriteLine(result);
                //}


                //await foreach (int result in values2)
                //{
                //    Trace.WriteLine(result);
                //}


                //foreach (var item in value3)
                //{
                //    Trace.WriteLine(item);
                //}

                //await foreach (var item in value4)
                //{
                //    Trace.WriteLine(item);
                //}

                //int count = await SlowRange().CountAsync(v =>
                //{
                //    return v % 2 == 0;
                //});
                //Trace.WriteLine(count);


                //int count1 = await SlowRange().CountAsync(async (v, t) =>
                //{
                //    return v % 2 == 0;
                //});

                //Trace.WriteLine(count1);

                int count2 = await SlowRange().CountAwaitAsync(async v =>
                {
                    await Task.Delay(1);
                    return v < 3;
                });


                Trace.Write(count2);
            });
        }
    }
}
