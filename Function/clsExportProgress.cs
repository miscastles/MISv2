using System.Threading;

namespace MIS.Function
{
    public sealed class clsExportProgress
    {
        private readonly object gate = new object();
        private long total = -1, processed;
        private string stage = "Preparing export", sheet = "";
        public void SetTotal(long value) { Interlocked.Exchange(ref total, value); }
        public void RecordWritten() { Interlocked.Increment(ref processed); }
        public void Stage(string value, string worksheet)
        { lock (gate) { stage = value; sheet = worksheet; } }
        public void Read(out long done, out long count, out string status, out string worksheet)
        {
            lock (gate) { status = stage; worksheet = sheet; }
            done = Interlocked.Read(ref processed);
            count = Interlocked.Read(ref total);
        }
    }
}
