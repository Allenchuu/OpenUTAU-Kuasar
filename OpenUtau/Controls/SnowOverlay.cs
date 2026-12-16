using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace OpenUtau.App.Controls {
    /// <summary>Falling snow, drawn only while a festive theme is active.</summary>
    public class SnowOverlay : Control {
        private readonly (double x, double y, double r, double speed, double phase)[] flakes;
        private readonly DispatcherTimer timer;
        private double time;

        public SnowOverlay() {
            IsHitTestVisible = false;
            var random = new Random();
            flakes = new (double, double, double, double, double)[90];
            for (int i = 0; i < flakes.Length; i++) {
                double r = 1 + random.NextDouble() * 2.5;
                flakes[i] = (random.NextDouble(), random.NextDouble(), r,
                    0.01 + r * 0.012, random.NextDouble() * Math.PI * 2);
            }
            bool wasSnowing = false;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
            timer.Tick += (_, _) => {
                bool snowing = IsSnowing();
                if (snowing) {
                    time += 0.04;
                }
                if (snowing || wasSnowing) {
                    InvalidateVisual();
                }
                wasSnowing = snowing;
            };
        }

        private static bool IsSnowing() => Core.Util.Preferences.Default.SnowEnabled
            && !Core.Util.Preferences.Default.ReduceAnimations
            && Core.Util.Preferences.Default.ThemeName is "PixelHolly" or "PixelCandyCane" or "PixelFrost";

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
            base.OnAttachedToVisualTree(e);
            timer.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
            timer.Stop();
            base.OnDetachedFromVisualTree(e);
        }

        public override void Render(DrawingContext context) {
            if (!IsSnowing()) {
                return;
            }
            var color = Core.Util.Preferences.Default.ThemeName == "PixelCandyCane"
                ? Color.FromArgb(150, 110, 150, 200) : Color.FromArgb(170, 255, 255, 255);
            var brush = new SolidColorBrush(color);
            foreach (var f in flakes) {
                double x = f.x * Bounds.Width + Math.Sin(time + f.phase) * 12;
                double y = (f.y + time * f.speed) % 1.0 * Bounds.Height;
                context.DrawEllipse(brush, null, new Point(x, y), f.r, f.r);
            }
        }
    }
}
