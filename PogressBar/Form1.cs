namespace PogressBar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int contador = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (contador < 100)
            {


              //  contador++;
                //txttimer.Text = Convert.ToString(contador);
               // progressBar1.Value = (contador);
            }

            //else
            {
               // timer1.Stop();
            }

            if(progressBar1.Value<100)
            {
                progressBar1.Increment(1);
                txttimer.Text = Convert.ToString(progressBar1.Value);
            }

            else
            {
                timer1.Stop();
            }
        }

        private void btniniciar_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btndetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
