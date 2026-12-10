using System;
using System.IO;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Writes a song as CRI ADX (the standard 4-bit ADPCM, 18-byte frames, version 4 header), the one format the game's
	/// sound engine plays from memory through its ordinary voices that is simple enough to make here.
	/// </summary>
	public sealed class SLAdx
	{
		private const int FrameSamples = 32, FrameBytes = 18, HeaderBytes = 0x30;

		private readonly int channels;
		private readonly int rate;
		private readonly int c1, c2;
		private readonly int[] h1, h2;
		private readonly int[] pending;
		private readonly byte[] frame = new byte[FrameBytes];
		private readonly int[] nibbles = new int[FrameSamples], best = new int[FrameSamples];
		private readonly MemoryStream output = new MemoryStream();
		private int pendingCount;
		private long samples;

		public long Samples => samples;

		public SLAdx(int channels, int rate)
		{
			this.channels = channels;
			this.rate = rate;
			h1 = new int[channels];
			h2 = new int[channels];
			pending = new int[FrameSamples * channels];
			double a = Math.Sqrt(2.0) - Math.Cos(2.0 * Math.PI * 500 / rate), b = Math.Sqrt(2.0) - 1.0;
			double c = (a - Math.Sqrt((a + b) * (a - b))) / b;
			c1 = (int)Math.Floor(c * 8192.0);
			c2 = (int)Math.Floor(c * c * -4096.0);
			output.Write(new byte[HeaderBytes], 0, HeaderBytes);
		}

		public void Silence(long count)
		{
			for (long i = 0; i < count * channels; i++) Put(0);
		}

		/// <summary>Interleaved samples, −1 to 1.</summary>
		public void Add(float[] interleaved, int count)
		{
			for (int i = 0; i < count; i++)
			{
				float v = interleaved[i] * 32767f;
				Put(v >= 32767f ? 32767 : v <= -32768f ? -32768 : (int)Math.Round(v));
			}
		}

		private void Put(int sample)
		{
			pending[pendingCount++] = sample;
			if (pendingCount == pending.Length) Flush();
		}

		private void Flush()
		{
			samples += pendingCount / channels;
			Array.Clear(pending, pendingCount, pending.Length - pendingCount);
			pendingCount = 0;
			for (int ch = 0; ch < channels; ch++) Encode(ch);
		}

		private void Encode(int ch)
		{
			// The range from the predictions out of the real samples, then the decoder's own, which carry the rounding on.
			int p1 = h1[ch], p2 = h2[ch], max = 0;
			for (int i = 0; i < FrameSamples; i++)
			{
				int x = pending[i * channels + ch];
				max = Math.Max(max, Math.Abs(x - ((c1 * p1 + c2 * p2) >> 12)));
				p2 = p1;
				p1 = x;
			}
			int first = Math.Max(1, Math.Min(0x2000, (max + 6) / 7)), bestScale = first;
			long bestError = long.MaxValue;
			int end1 = 0, end2 = 0;
			for (int t = 0; t < 3; t++)
			{
				int scale = Math.Min(0x2000, first + first * t / 8);
				if (t > 0 && scale == Math.Min(0x2000, first + first * (t - 1) / 8)) break;
				long error = 0;
				int r1 = h1[ch], r2 = h2[ch];
				for (int i = 0; i < FrameSamples; i++)
				{
					int x = pending[i * channels + ch];
					int p = (c1 * r1 + c2 * r2) >> 12;
					int d = x - p;
					int n = (d >= 0 ? d + scale / 2 : d - scale / 2) / scale;
					n = n > 7 ? 7 : n < -8 ? -8 : n;
					int s = n * scale + p;
					s = s > 32767 ? 32767 : s < -32768 ? -32768 : s;
					error += (long)(s - x) * (s - x);
					nibbles[i] = n;
					r2 = r1;
					r1 = s;
				}
				if (error >= bestError) continue;
				bestError = error;
				bestScale = scale;
				end1 = r1;
				end2 = r2;
				Array.Copy(nibbles, best, FrameSamples);
			}
			h1[ch] = end1;
			h2[ch] = end2;
			frame[0] = (byte)((bestScale - 1) >> 8);
			frame[1] = (byte)(bestScale - 1);
			for (int i = 0; i < FrameSamples; i += 2) frame[2 + i / 2] = (byte)(((best[i] & 15) << 4) | (best[i + 1] & 15));
			output.Write(frame, 0, FrameBytes);
		}

		public byte[] Finish()
		{
			if (pendingCount > 0) Flush();
			output.Write(new byte[] { 0x80, 0x01, 0x00, 0x0E }, 0, 4);
			output.Write(new byte[14], 0, 14);
			byte[] d = output.ToArray();
			Array.Clear(d, 0, HeaderBytes);
			d[0] = 0x80;
			d[3] = HeaderBytes - 4; // where the marker ends and the frames begin
			d[4] = 3; // standard ADX
			d[5] = FrameBytes;
			d[6] = 4;
			d[7] = (byte)channels;
			Big(d, 8, rate);
			Big(d, 12, (int)samples);
			d[16] = 500 >> 8;
			d[17] = 500 & 0xFF;
			d[18] = 4;
			for (int i = 0; i < 6; i++) d[HeaderBytes - 6 + i] = (byte)"(c)CRI"[i];
			return d;
		}

		private static void Big(byte[] d, int at, int v)
		{
			d[at] = (byte)(v >> 24);
			d[at + 1] = (byte)(v >> 16);
			d[at + 2] = (byte)(v >> 8);
			d[at + 3] = (byte)v;
		}

		/// <summary>What <see cref="Finish"/> wrote: channels, rate and length; false when it is not such a file.</summary>
		public static bool Info(byte[] d, out int channels, out int rate, out long samples)
		{
			channels = rate = 0;
			samples = 0;
			if (d.Length < HeaderBytes + FrameBytes || d[0] != 0x80 || d[3] != HeaderBytes - 4 || d[4] != 3) return false;
			channels = d[7];
			rate = (d[8] << 24) | (d[9] << 16) | (d[10] << 8) | d[11];
			samples = ((long)d[12] << 24) | ((long)d[13] << 16) | ((long)d[14] << 8) | d[15];
			return channels > 0 && rate > 0;
		}
	}
}
