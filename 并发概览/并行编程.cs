using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 并发概览
{
    public partial class 并行编程 : Form
    {
        public 并行编程()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.ResetText();
            label2.ResetText();
            label3.ResetText();

            Matrix matrix = new Matrix(10f, 10f, 20f, 20f, 30f, 30f);

            List<Matrix> matrices = new List<Matrix>()
            {
                matrix
            };

            RotateMatrices(matrices, 270f);


            int[] ints = new int[6] { 1, 2, 3, 4, 5, 6 };
            IEnumerable<BoolStr> result = PrimalityTest(ints);
            foreach (BoolStr item in result)
            {
                label2.Text += item.Int + " 大于4 : " + item.Bool.ToString() + "\n\r";
            }

            ProcessArray(new double[] { 1, 2, 3, 4, 5, 6, 7, 8 });

        }

        void RotateMatrices(IEnumerable<Matrix> matrices, float degrees)
        {
            Parallel.ForEach(matrices, matrice =>
            {
                matrice.Rotate(degrees);
                label1.Text = matrice.Elements[0].ToString();
                label1.Text += Environment.NewLine + matrice.Elements[1].ToString();
                label1.Text += Environment.NewLine + matrice.Elements[2].ToString();
                label1.Text += Environment.NewLine + matrice.Elements[3].ToString();
                label1.Text += Environment.NewLine + matrice.Elements[4].ToString();
                label1.Text += Environment.NewLine + matrice.Elements[5].ToString();
            });
        }

        IEnumerable<BoolStr> PrimalityTest(IEnumerable<int> values)
        {
            return values.AsParallel().Select(value => IsPrime(value));
        }

        void ProcessArray(double[] array)
        {
            Parallel.Invoke(
                () => ProcessPartialArray(array, 0, array.Length),
                () => ProcessPartialArray(array, array.Length / 2, array.Length)
                );


        }

        private void ProcessPartialArray(double[] array, int v, int length)
        {
            for (int i = v; i < length; i++)
            {
                label3.Text += "\t" + array[i] + "\n\r";
            }
            label3.Text += "\r\n";
        }

        private BoolStr IsPrime(int value)
        {
            if (value > 4)
            {
                return new BoolStr()
                {
                    Bool = true,
                    Int = value
                };
            }
            else
            {
                return new BoolStr()
                {
                    Bool = false,
                    Int = value
                };
            }
        }
        class BoolStr
        {
            public bool Bool { get; set; }
            public int Int { get; set; }
        }
    }
}
