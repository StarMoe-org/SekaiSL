using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The time of each of the last frames (real time, so pauses count), for the remote control's live frames: finds the
	/// hitches around the live's pause and resume.
	/// </summary>
	public sealed class SLFrameLog : MonoBehaviour
	{
		private const int Size = 4096;

		private static readonly float[] ends = new float[Size];

		private static readonly float[] lengths = new float[Size];

		/// <summary>The live's music time at the end of each frame (NaN outside a live), for the remote's live clock.</summary>
		private static readonly float[] music = new float[Size];

		/// <summary>The song time CRI reported in each frame (ms), beside the live's own (music).</summary>
		private static readonly long[] cri = new long[Size];

		private static int count;

		private float last;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			var go = new GameObject("SLFrameLog") { hideFlags = HideFlags.HideAndDontSave };
			DontDestroyOnLoad(go);
			go.AddComponent<SLFrameLog>();
		}

		private void LateUpdate()
		{
			float now = Time.realtimeSinceStartup;
			if (last > 0f)
			{
				ends[count % Size] = now;
				lengths[count % Size] = now - last;
				music[count % Size] = SLKeys.MusicTime ?? float.NaN;
				cri[count % Size] = AudioSyncedUnityTimer.LastCriTime;
				count++;
			}
			last = now;
		}

		/// <summary>
		/// How the live's music time moved frame by frame over the last <paramref name="seconds"/>: frames, frames where it
		/// stood still, frames where it jumped, the largest step (ms of music) and music seconds per real second.
		/// </summary>
		public static (int frames, int still, int jumps, float maxStepMs, float rate) Clock(float seconds)
		{
			float now = Time.realtimeSinceStartup;
			int frames = 0, still = 0, jumps = 0;
			float maxStep = 0f, firstT = float.NaN, lastT = float.NaN, firstEnd = 0f, lastEnd = 0f;
			for (int i = count - 1; i >= 1 && i >= count - Size + 1; i--)
			{
				if (now - ends[i % Size] > seconds) break;
				float a = music[(i - 1) % Size], b = music[i % Size];
				if (float.IsNaN(a) || float.IsNaN(b)) continue;
				frames++;
				float step = (b - a) * 1000f;
				if (Mathf.Abs(step) < 0.0001f) still++;
				// A step of music more than twice the frame's own length (and 8 ms more): the notes jump.
				if (step > 2f * lengths[i % Size] * 1000f + 8f) jumps++;
				if (step > maxStep) maxStep = step;
				if (float.IsNaN(lastT)) { lastT = b; lastEnd = ends[i % Size]; }
				firstT = a;
				firstEnd = ends[(i - 1) % Size];
			}
			float rate = lastEnd > firstEnd ? (lastT - firstT) / (lastEnd - firstEnd) : 0f;
			return (frames, still, jumps, maxStep, rate);
		}

		/// <summary>Each frame of the last <paramref name="seconds"/>: its end (seconds before now), the live's music time (s) and CRI's song time (ms).</summary>
		public static System.Collections.Generic.List<(float ago, float music, long cri)> Raw(float seconds)
		{
			var list = new System.Collections.Generic.List<(float, float, long)>();
			float now = Time.realtimeSinceStartup;
			for (int i = count - 1; i >= 0 && i >= count - Size; i--)
			{
				float ago = now - ends[i % Size];
				if (ago > seconds) break;
				list.Add((ago, music[i % Size], cri[i % Size]));
			}
			list.Reverse();
			return list;
		}

		/// <summary>Frames of the last <paramref name="seconds"/> longer than <paramref name="overMs"/>: (seconds before now, ms).</summary>
		public static System.Collections.Generic.List<(float ago, float ms)> Slow(float seconds, float overMs, out int frames, out float worstMs)
		{
			var list = new System.Collections.Generic.List<(float, float)>();
			float now = Time.realtimeSinceStartup;
			frames = 0;
			worstMs = 0f;
			for (int i = count - 1; i >= 0 && i >= count - Size; i--)
			{
				float ago = now - ends[i % Size];
				if (ago > seconds) break;
				frames++;
				float ms = lengths[i % Size] * 1000f;
				if (ms > worstMs) worstMs = ms;
				if (ms > overMs) list.Add((ago, ms));
			}
			list.Reverse();
			return list;
		}
	}
}
