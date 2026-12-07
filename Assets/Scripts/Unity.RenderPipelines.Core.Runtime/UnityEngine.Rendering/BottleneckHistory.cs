using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	internal class BottleneckHistory
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.PerformanceBottleneck> m_Bottlenecks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.PerformanceBottleneck>();

		internal BottleneckHistogram Histogram;

		public BottleneckHistory(int initialCapacity)
		{
			m_Bottlenecks.Capacity = initialCapacity;
		}

		internal void DiscardOldSamples(int historySize)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.PerformanceBottleneck> bottlenecks = m_Bottlenecks;
			while (bottlenecks.Count >= historySize)
			{
				bottlenecks.RemoveAt(0);
				bottlenecks = m_Bottlenecks;
			}
			bottlenecks.Capacity = historySize;
		}

		internal void AddBottleneckFromAveragedSample(FrameTimeSample frameHistorySampleAverage)
		{
			PerformanceBottleneck item = DetermineBottleneck(frameHistorySampleAverage);
			m_Bottlenecks.Add(item);
		}

		internal void ComputeHistogram()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.PerformanceBottleneck> bottlenecks = m_Bottlenecks;
			int num = 0;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			int count;
			while (true)
			{
				count = bottlenecks.Count;
				if (num >= count)
				{
					break;
				}
				PerformanceBottleneck performanceBottleneck = bottlenecks[num];
				if ((uint)(performanceBottleneck + -1) <= 3u)
				{
					switch (performanceBottleneck + -1)
					{
					case PerformanceBottleneck.GPU:
						num5++;
						break;
					case PerformanceBottleneck.CPU:
						num4++;
						break;
					case PerformanceBottleneck.PresentLimited:
						num3++;
						break;
					default:
						num2++;
						break;
					}
				}
				bottlenecks = m_Bottlenecks;
				num++;
			}
			Histogram = new BottleneckHistogram
			{
				PresentLimited = num2 / (float)count,
				CPU = num3 / (float)count,
				GPU = num4 / (float)count,
				Balanced = num5 / (float)count
			};
		}

		private static PerformanceBottleneck DetermineBottleneck(FrameTimeSample s)
		{
			if (s.GPUFrameTime != 0f && s.MainThreadCPUFrameTime != 0f)
			{
				if (s.GPUFrameTime > s.FullFrameTime * 0.8f && s.MainThreadCPUFrameTime < s.FullFrameTime * 0.8f && s.RenderThreadCPUFrameTime < s.FullFrameTime * 0.8f)
				{
					return PerformanceBottleneck.GPU;
				}
				if (s.GPUFrameTime < s.FullFrameTime * 0.8f)
				{
					if (s.MainThreadCPUFrameTime > s.FullFrameTime * 0.8f || s.RenderThreadCPUFrameTime > s.FullFrameTime * 0.8f)
					{
						return PerformanceBottleneck.CPU;
					}
					if (s.RenderThreadCPUFrameTime < s.FullFrameTime * 0.8f && s.MainThreadCPUFrameTime < s.FullFrameTime * 0.8f && s.MainThreadCPUPresentWaitTime > 0.5f)
					{
						return PerformanceBottleneck.PresentLimited;
					}
				}
				return PerformanceBottleneck.Balanced;
			}
			return PerformanceBottleneck.Indeterminate;
		}

		internal void Clear()
		{
			m_Bottlenecks.Clear();
			Histogram = default;
		}
	}
}
