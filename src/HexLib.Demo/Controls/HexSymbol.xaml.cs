using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HexLib.Demo.Controls
{
    public partial class HexSymbol : UserControl
    {
        public HexSymbol()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                    nameof(Size),
                    typeof(int),
                    typeof(HexSymbol),
                    new PropertyMetadata()
                );
        public int Size
        {
            get => (int)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty HexStyleProperty =
            DependencyProperty.Register(
                    nameof(HexStyle),
                    typeof(Hex.Style),
                    typeof(HexSymbol),
                    new PropertyMetadata()

                );
        public Hex.Style HexStyle
        {
            get => (Hex.Style)GetValue(HexStyleProperty);
            set => SetValue(HexStyleProperty, value);
        }

        private void HexCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            var edges = Hex.GetHex(new(Size, Size), HexStyle);
            foreach (var edge in edges)
            {
                Line line = new()
                {
                    Stroke = new SolidColorBrush(Colors.Black),
                    X1 = edge.A.X,
                    Y1 = edge.A.Y,
                    X2 = edge.B.X,
                    Y2 = edge.B.Y,
                    StrokeThickness = 0.5
                };
                HexCanvas.Children.Add(line);
            }
        }
    }
}
