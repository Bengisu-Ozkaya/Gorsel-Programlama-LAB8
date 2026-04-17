namespace Lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GrafikAyarla();
        }

        private void GrafikAyarla()
        {
            chart1.Titles.Clear();
            chart1.Titles.Add("Maaþ Daðýlýmý");
            chart1.Titles[0].Font = new Font("Arial", 16, FontStyle.Bold);

            chart1.Series.Clear();
            chart1.Series.Add("Maas");
            chart1.Series["Maas"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            chart1.Series["Maas"].Points.Clear();

            chart1.Series["Maas"].Points.Add(15000);
            chart1.Series["Maas"].Points[0].Color = Color.Red;
            chart1.Series["Maas"].Points[0].LegendText = "Gülseren - 15000 TL";
            chart1.Series["Maas"].Points[0].Label = "Gülseren\n%#PERCENT{P0}";

            chart1.Series["Maas"].Points.Add(22000);
            chart1.Series["Maas"].Points[1].Color = Color.Orange;
            chart1.Series["Maas"].Points[1].LegendText = "Elif - 22000 TL";
            chart1.Series["Maas"].Points[1].Label = "Elif\n%#PERCENT{P0}";

            chart1.Series["Maas"].Points.Add(18000);
            chart1.Series["Maas"].Points[2].Color = Color.Blue;
            chart1.Series["Maas"].Points[2].LegendText = "Dilay - 18000 TL";
            chart1.Series["Maas"].Points[2].Label = "Dilay\n%#PERCENT{P0}";

            chart1.Series["Maas"].Points.Add(27000);
            chart1.Series["Maas"].Points[3].Color = Color.RebeccaPurple;
            chart1.Series["Maas"].Points[3].LegendText = "Bengi - 27000 TL";
            chart1.Series["Maas"].Points[3].Label = "Bengi\n%#PERCENT{P0}";

            chart1.Legends.Clear();
            chart1.Legends.Add(new System.Windows.Forms.DataVisualization.Charting.Legend());
            chart1.Legends[0].Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;





        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int sayi1, sayi2, sonuc;

                sayi1 = Convert.ToInt16(textBox1.Text);
                sayi2 = Convert.ToInt16(textBox2.Text);

                sonuc = sayi1 + sayi2;

                textBox3.Text = sonuc.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen Sayýsal Deðer Giriniz!", "UYARÝ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
            }
            catch(OverflowException)
            {
                MessageBox.Show("Lütfen Daha Küçük Deðer Giriniz!", "UYARÝ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
            }
            finally
            {
                MessageBox.Show("Finally Block Yapýsýna Ait Kod Çalýþtý!", "BÝLGÝ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
