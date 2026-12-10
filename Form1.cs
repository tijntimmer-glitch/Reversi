namespace Reversi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int aantal_vakken = 6;

        float cube_width = 60;
        float cube_height = 60;

        public int[] bord;

        private void label1_Paint(object sender, PaintEventArgs pea)
        {
            Graphics gr = pea.Graphics;
            for (int x = 0; x < aantal_vakken; x++)
            {
                for (int y = 0; y < aantal_vakken; y++)
                {
                    gr.FillRectangle(Brushes.Black, (x / aantal_vakken * label1.Width), (y / aantal_vakken * label1.Width), cube_width, cube_height);
                }
            }

        }

        private void label1_MouseClick(object sender, MouseEventArgs e)
        {

        }
    }
}
