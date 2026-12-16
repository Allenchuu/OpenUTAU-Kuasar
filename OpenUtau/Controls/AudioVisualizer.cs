using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using OpenUtau.Core.SignalChain;

namespace OpenUtau.App.Controls {
    /// <summary>Rounded spectrum bars along the bottom of the window.</summary>
    public class AudioVisualizer : Control {
        private const int Bands = 32;
        private readonly double[] levels = new double[Bands];
        private readonly DispatcherTimer timer;
        private int lastVersion;

        public AudioVisualizer() {
            IsHitTestVisible = false;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
            timer.Tick += (_, _) => Update();
        }

        private void Update() {
            int version = AudioTap.Version;
            bool live = version != lastVersion && Core.Util.Preferences.Default.ShowVisualizer;
            lastVersion = version;
            bool visible = false;
            for (int b = 0; b < Bands; b++) {
                // Goertzel filter at log-spaced frequencies, 60 Hz to 8 kHz.
                double target = 0;
                if (live) {
                    double freq = 60 * Math.Pow(8000.0 / 60, b / (Bands - 1.0));
                    double k = 2 * Math.Cos(2 * Math.PI * freq / 44100), s1 = 0, s2 = 0;
                    foreach (float x in AudioTap.Samples) {
                        double s0 = x + k * s1 - s2;
                        s2 = s1;
                        s1 = s0;
                    }
                    double power = s1 * s1 + s2 * s2 - k * s1 * s2;
                    target = Math.Clamp(Math.Sqrt(Math.Max(0, power)) / 40, 0, 1);
                }
                visible |= levels[b] > 0.005;
                levels[b] = Math.Max(target, levels[b] * 0.85);
                if (levels[b] < 0.005) {
                    levels[b] = 0;
                }
                visible |= levels[b] > 0;
            }
            if (visible) {
                InvalidateVisual();
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
            base.OnAttachedToVisualTree(e);
            timer.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
            timer.Stop();
            base.OnDetachedFromVisualTree(e);
        }

        public override void Render(DrawingContext context) {
            double slot = Bounds.Width / Bands, width = slot * 0.6;
            using var _ = context.PushOpacity(0.45);
            for (int b = 0; b < Bands; b++) {
                double h = levels[b] * Bounds.Height;
                if (h > 0) {
                    var rect = new Rect(b * slot + slot * 0.2, Bounds.Height - h, width, h);
                    double r = Math.Min(width, h) / 2;
                    context.DrawRectangle(ThemeManager.NoteBrush, null, rect, r, r);
                }
            }
        }
    }
}
