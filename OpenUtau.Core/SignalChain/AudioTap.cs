using System.Threading;

namespace OpenUtau.Core.SignalChain {
    /// <summary>Latest output samples, for the visualizer. Tearing is harmless here.</summary>
    public static class AudioTap {
        public static readonly float[] Samples = new float[1024];
        private static int cursor;
        private static int version;
        public static int Version => Volatile.Read(ref version);

        public static void Write(float[] buffer, int offset, int count) {
            for (int i = offset; i + 1 < offset + count; i += 2) {
                Samples[cursor] = (buffer[i] + buffer[i + 1]) * 0.5f;
                cursor = (cursor + 1) % Samples.Length;
            }
            Volatile.Write(ref version, version + 1);
        }
    }
}
