using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace WpfApp1.Servises
{
    public static class GenereteGradient
    {

        private static LinearGradientBrush? linearGradientBrush;
        private static GradientStopCollection? _gradientStops;

        public static LinearGradientBrush GetGradientBrush()
        {
            linearGradientBrush = new LinearGradientBrush(GetREdGradirntCollection());
            return linearGradientBrush;
        }

      
       private static GradientStopCollection GetREdGradirntCollection()
        {
             var _gradientStops = new GradientStopCollection();
            _gradientStops.Add(new GradientStop(Colors.Black, 0.0));
            _gradientStops.Add(new GradientStop(Colors.Red, 0.025));
            _gradientStops.Add(new GradientStop (Colors.Black, 0.5));
            _gradientStops.Add(new GradientStop(Colors.Red, 0.75));
            _gradientStops.Add(new GradientStop(Colors.Black, 1.0));
            return _gradientStops;
        }

    
        private static GradientStopCollection GetGreenGradirntCollection()
        {
            var _gradientStops = new GradientStopCollection();
            _gradientStops.Add(new GradientStop(Colors.Black, 0.0));
            _gradientStops.Add(new GradientStop(Colors.Green, 0.025));
            _gradientStops.Add(new GradientStop(Colors.Black, 0.5));
            _gradientStops.Add(new GradientStop(Colors.Green, 0.75));
            _gradientStops.Add(new GradientStop(Colors.Black, 1.0));
            return _gradientStops;
        }
    }
}
