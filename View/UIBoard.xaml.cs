using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;
using Windows.UI.Xaml.Shapes;

// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace BuscaMinas.View
{
    public sealed partial class UIBoard : UserControl
    {
        public event EventHandler OnGameOver;
        public event EventHandler OnWin;

        private DispatcherTimer timer; //variable per controlar el temsp
        public UIBoard()
        {
            this.InitializeComponent();
        }


        public int MarkedMinesNumber
        {
            get { return (int)GetValue(MarkedMinesNumberProperty); }
            set { SetValue(MarkedMinesNumberProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MarkedMinesNumber.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MarkedMinesNumberProperty =
            DependencyProperty.Register("MarkedMinesNumber", typeof(int), typeof(UIBoard), new PropertyMetadata(0));




        public int Seconds
        {
            get { return (int)GetValue(SecondsProperty); }
            set { SetValue(SecondsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Seconds.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SecondsProperty =
            DependencyProperty.Register("Seconds", typeof(int), typeof(UIBoard), new PropertyMetadata(0));


        private int casellesDestapades;

        public int CasellesDestapades
        {
            get { return casellesDestapades; }
            set
            {

                casellesDestapades = value;
                if (casellesDestapades >= COLUMNAS * FILAS - MINAS)
                {
                    Mode = MODE.WIN;
                }
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Mode = MODE.READY;
        }
        public enum MODE
        {
            READY,
            IN_GAME,
            GAME_OVER,
            WIN
        }

        private MODE mode;

        public MODE Mode
        {
            get { return mode; }
            set
            {

                switch (value)
                {
                    case MODE.READY:
                        //reiniciar el temps
                        if (timer != null) timer.Stop();
                        Seconds = 0;
                        MarkedMinesNumber = 0;
                        CasellesDestapades = 0;

                        initTauler();
                        showTauler();
                        break;
                    case MODE.IN_GAME:
                        if (Mode != MODE.IN_GAME)
                        {
                            if (timer != null) timer.Stop();
                            timer = new DispatcherTimer();
                            timer.Tick += Timer_Tick;
                            timer.Interval = TimeSpan.FromSeconds(1);
                            timer.Start();
                        }
                        break;

                    case MODE.GAME_OVER:
                        timer.Stop();
                        OnGameOver?.Invoke(this, EventArgs.Empty);
                        break;
                    case MODE.WIN:
                        timer.Stop();
                        OnWin?.Invoke(this, EventArgs.Empty);
                        break;
                }
                mode = value;
            }
        }

        private void Timer_Tick(object sender, object e)
        {
            Seconds++;
        }

        private static readonly int COLUMNAS = 16;
        private const int FILAS = 16;
        private const int CELL_SIZE = 32;
        private const int MINAS = 40;
        private const int MINA = 9;

        private int[,] tauler;
        private Dictionary<Punt, Image> imageList;

        private void initTauler()
        {
            tauler = new int[FILAS, COLUMNAS];
            int minas = 0;
            while (minas < MINAS)
            {
                int f = new Random().Next(FILAS);
                int c = new Random().Next(COLUMNAS);
                if (tauler[f, c] != MINA)
                {
                    for (int k = -1; k < 2; k++)
                    {
                        for (int h = -1; h < 2; h++)
                        {
                            if (f + k < 0 || f + k >= FILAS) continue;
                            if (c + h < 0 || c + h >= COLUMNAS) continue;
                            if (tauler[f + k, c + h] != MINA)
                                tauler[f + k, c + h]++;
                        }
                    }
                    tauler[f, c] = MINA;
                }
                minas++;
            }
        }


        private void showTauler()
        {
            if (grid.RowDefinitions.Count == 0)
            {
                for (int f = 0; f < FILAS; f++)
                {
                    RowDefinition rowDef = new RowDefinition();
                    rowDef.Height = new GridLength(CELL_SIZE);
                    grid.RowDefinitions.Add(rowDef);
                }
                for (int c = 0; c < COLUMNAS; c++)
                {
                    ColumnDefinition columnDef = new ColumnDefinition();
                    columnDef.Width = new GridLength(CELL_SIZE);
                    grid.ColumnDefinitions.Add(columnDef);
                }
            }
            int mineNumber = 0;

            grid.Children.Clear(); //Netejar Grid
                                   //----------------------------------------------
                                   //Dibuixar linies horizontals
            Canvas cnv = new Canvas();

            //cnv.Children.Clear();// Netejar Canvas

            int x1 = 0;
            int x2 = COLUMNAS * CELL_SIZE;

            for (int files = 0; files <= FILAS; files++)
            {
                int y = files * CELL_SIZE;
                Line l = new Line();
                l.X1 = x1;
                l.Y1 = y;
                l.X2 = x2;
                l.Y2 = y;
                l.Stroke = new SolidColorBrush(Colors.Gray);
                cnv.Children.Add(l);

                l = new Line();
                l.Y1 = x1;
                l.X1 = y;
                l.Y2 = x2;
                l.X2 = y;
                l.Stroke = new SolidColorBrush(Colors.Gray);
                cnv.Children.Add(l);
            }
            //--------------------------------------------
            //Reiniciar l'image List
            imageList = new Dictionary<Punt, Image>();

            //----------------------------------------------
            //Dibuixar minas i numeros
            for (int f = 0; f < FILAS; f++)
            {
                for (int c = 0; c < COLUMNAS; c++)
                {
                    TextBlock b = new TextBlock();
                    Grid.SetColumn(b, c);
                    Grid.SetRow(b, f);
                    b.FontFamily = new FontFamily("MINE-SWEEPER");
                    grid.Children.Add(b);
                    mineNumber = tauler[f, c];

                    b.Text = getTextFromNumber(mineNumber);
                    b.Foreground = getColorFromNumber(mineNumber);
                    b.FontSize = 15;
                    b.VerticalAlignment = VerticalAlignment.Center;
                    b.HorizontalAlignment = HorizontalAlignment.Center;
                    b.Padding = new Thickness(0);
                    //b.Visibility = Visibility.Collapsed;

                    Image im = new Image();
                    BitmapImage i = new BitmapImage();
                    i.UriSource = new Uri("ms-appx://BuscaMinas/Assets/tile.png");
                    im.Source = i;
                    //im.Opacity = 0.5;
                    Grid.SetColumn(im, c);
                    Grid.SetRow(im, f);
                    grid.Children.Add(im);

                    im.Tapped += Im_Tapped;
                    im.RightTapped += Im_RightTapped;

                    Punt p = new Punt(f, c);
                    p.isFlagged = false;
                    p.MinaText = b;
                    im.Tag = p;
                    imageList.Add(p, im);

                }
            }
        }

        private void Im_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            if (Mode == MODE.GAME_OVER || Mode == MODE.WIN) return;

            Mode = MODE.IN_GAME;

            Image tapa = sender as Image;
            Punt p = (Punt)tapa.Tag;
            BitmapImage i = new BitmapImage();
            p.MinaText.Visibility = Visibility.Collapsed;

            if (p.isFlagged)
            {
                i.UriSource = new Uri("ms-appx://BuscaMinas/Assets/tile.png");
                MarkedMinesNumber--;
            }
            else
            {
                i.UriSource = new Uri("ms-appx://BuscaMinas/Assets/flag.png");
                MarkedMinesNumber++;
            }
            p.isFlagged = !p.isFlagged;

            tapa.Source = i;

        }

        private void Im_Tapped(object sender, TappedRoutedEventArgs e)
        {
            if (Mode == MODE.GAME_OVER || Mode == MODE.WIN) return;

            Mode = MODE.IN_GAME;

            Image i = sender as Image;
            Punt p = (Punt)i.Tag;
            if (p.isFlagged) return; //no podem clicar sobre banderes

            i.Visibility = Visibility.Collapsed;

            p.MinaText.Visibility = Visibility.Visible;
            int valor = tauler[p.F, p.C];

            if (valor == MINA)
            {
                Mode = MODE.GAME_OVER;
            }
            else
            {
                destapa(p);
            }
        }

        private void destapa(Punt p)
        {
            if (p.F < 0 || p.F >= FILAS || p.C < 0 || p.C >= COLUMNAS) return;

            CasellesDestapades++;
            if (p.isFlagged) { MarkedMinesNumber--; }

            imageList[p].Visibility = Visibility.Collapsed;
            p.MinaText.Visibility = Visibility.Visible;

            if (tauler[p.F, p.C] > 0) return;

            int[,] mods = { { 0, 1 },
                            { 0, -1 },
                            { -1, 0 },
                            { 1, 0 },
                            { 1, 1 },
                            { -1, 1 },
                            { 1, -1 },
                            { -1, -1 } };


            for (int i = 0; i < mods.GetLength(0); i++)
            {
                Punt n = new Punt(p.F + mods[i, 0], p.C + mods[i, 1]);
                if (imageList.ContainsKey(n) && imageList[n].Visibility != Visibility.Visible) continue;

                if (imageList.ContainsKey(n))
                {
                    Punt complet = imageList[n].Tag as Punt;
                    destapa(complet);
                }

            }
        }

        private string getTextFromNumber(int mineNumber)
        {
            switch (mineNumber)
            {
                case 0: return "";
                case MINA: return "*";
                default: return mineNumber + "";
            }
        }

        private Brush getColorFromNumber(int mineNumber)
        {
            Color c;
            switch (mineNumber)
            {
                case 1: c = Colors.Blue; break;
                case 2: c = Colors.Green; break;
                case MINA: c = Colors.Black; break;
                default: c = Colors.Red; break;
            }
            return new SolidColorBrush(c);
        }
    }
}
