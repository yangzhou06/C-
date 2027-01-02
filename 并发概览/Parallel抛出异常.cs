using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 并发概览
{
    public partial class Parallel抛出异常 : Form
    {
        public Parallel抛出异常()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Parallel.Invoke(() =>
                {
                    throw new Exception();
                },
                () =>
                {
                    throw new Exception();
                });
            }
            catch (AggregateException ex)
            {
                ex.Handle(exception =>
                {
                    Trace.WriteLine(exception);
                    return true;
                });
            }
        }
    }
}
