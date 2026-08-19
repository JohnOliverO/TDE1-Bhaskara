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

            double dDelta = Math.Pow(dB,2.0)-(4.0*dA*dC);

            if(dDelta == 0)
            {
                Resposta.Children.Clear();

                var Resp = new Label { Text = $"∆: {dDelta}", FontSize = (double)App.Current.Resources["LargeSize"] };

                Resposta.Add(Resp);

                double iRaiz = Convert.ToInt32(-dB / (2 * dA));

                Resp = new Label { Text = $"Raiz Dupla: {iRaiz}", FontSize = (double)App.Current.Resources["LargeSize"] };

                Resposta.Add(Resp);
            }
            else if (dDelta > 0)
            {
                Resposta.Children.Clear();
                var container = new VerticalStackLayout { Padding = new Thickness(2), Spacing = 10 };

                var header = new Label { Text = $"∆: {dDelta}", FontSize = (double)App.Current.Resources["LargeSize"] };
                container.Add(header);

                double iRaiz1 = Convert.ToInt32((-dB + Math.Sqrt(dDelta)) / (2.0 * dA));
                var rRaiz1 = new Label { Text = $"Raiz 1: {iRaiz1}", FontSize = (double)App.Current.Resources["LargeSize"] };
                container.Add(rRaiz1);

                double iRaiz2 = Convert.ToInt32((-dB - Math.Sqrt(dDelta)) / (2.0 * dA));
                var rRaiz2 = new Label { Text = $"Raiz 2: {iRaiz2}", FontSize = (double)App.Current.Resources["LargeSize"] };
                container.Add(rRaiz2);

                Resposta.Add(container);
            }
            else
            {
                Resposta.Children.Clear();

                var Resp = new Label { Text = "A equação não possui\r\nraízes reais", FontSize = (double)App.Current.Resources["MediumSize"] };

                Resposta.Add(Resp);
            }
        }
    }
}
