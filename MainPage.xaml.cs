namespace inf04_2025_Czerwiec
{
    public partial class MainPage : ContentPage
    {
        int R = 255;
        int G = 255;
        int B = 255;

        public MainPage()
        {
            InitializeComponent();
            displayBox.BackgroundColor = Color.FromRgb(R, G, B);
            displayCode.Text = " " + R + ", " + G + ", " + B + " ";
            displayCode.BackgroundColor = Color.FromRgb(R, G, B);
        }
        //*****************************************
        //Nazwa funkcji: downloadButtonClicked
        //opis funkcji: Funkcja obsługuje zdarzenie kliknięcia przycisku
        //parametry: objekt wywołujący funkcje
        //zwracany typ: brak
        //Autor: Bartosz Semczuk
        //*****************************************

        private void downloadButtonClicked(object sender, EventArgs e)
        {
           displayCode.Text = " " + R + ", " + G + ", " + B + " ";
           displayCode.BackgroundColor = Color.FromRgb(R, G, B);
        }
        //*****************************************
        //Nazwa funkcji: handleColorChange
        //opis funkcji: Funkcja obsługuje zdarzenie przesunięcia paska koloru
        //parametry: objekt wywołujący funkcje
        //zwracany typ: brak
        //Autor: Bartosz Semczuk
        //*****************************************

        private void handleColorChange(object sender, ValueChangedEventArgs e)
        {
            switch( ((Slider)sender).ClassId.ToString() )
            {
                case "R": {
                        R = Convert.ToInt16(((Slider)sender).Value);
                        displayR.Text = R.ToString();
                        break;
                    }
                case "G": {
                        G = Convert.ToInt16(((Slider)sender).Value);
                        displayG.Text = G.ToString();
                        break;
                    }
                case "B": {
                        B = Convert.ToInt16(((Slider)sender).Value);
                        displayB.Text = B.ToString();
                        break;
                    }
            }
            displayBox.BackgroundColor = Color.FromRgb(R, G, B);
        }
    }

}
