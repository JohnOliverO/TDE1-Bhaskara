using static System.Net.Mime.MediaTypeNames;

namespace Aplicativo_Bhaskara_John_Oliver
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            double dA = Convert.ToSingle(txA.Text);
            double dB = Convert.ToSingle(txB.Text);
            double dC = Convert.ToSingle(txC.Text);

            double dDelta = Math.Pow(dB,2)-(4*dA*dC);

            if(dDelta == 0)
            {
                var Resp = new Label { Text = "\"A equação não possui\r\nraízes reais\"", FontSize = (double)App.Current.Resources["MediumSize"] };

                Resposta.Add(Resp);
            }
            else if (dDelta > 0)
            {
                var Resp = new Label { Text = "\"A equação não possui\r\nraízes reais\"", FontSize = (double)App.Current.Resources["MediumSize"] };

                Resposta.Add(Resp);
            }
            else
            {

            }
        }
    }
}
