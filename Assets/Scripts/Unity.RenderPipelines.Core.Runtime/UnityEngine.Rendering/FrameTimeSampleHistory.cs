using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	internal class FrameTimeSampleHistory
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.FrameTimeSample> m_Samples = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.FrameTimeSample>();

		internal FrameTimeSample SampleAverage;

		internal FrameTimeSample SampleMin;

		internal FrameTimeSample SampleMax;

		private static global::System.Func<float, float, float> s_SampleValueAdd = (float value, float other) => value + other;

		private static global::System.Func<float, float, float> s_SampleValueMin = (float value, float other) => (!(other > 0f)) ? value : ((!(value < other)) ? other : value);

		private static global::System.Func<float, float, float> s_SampleValueMax = (float value, float other) => (!(value > other)) ? other : value;

		private static global::System.Func<float, float, float> s_SampleValueCountValid = (float value, float other) => (!(other > 0f)) ? value : (value + 1f);

		private static global::System.Func<float, float, float> s_SampleValueEnsureValid = (float value, float other) => (!(other > 0f)) ? 0f : value;

		private static global::System.Func<float, float, float> s_SampleValueDivide = (float value, float other) => (!(other > 0f)) ? 0f : (value / other);

		public FrameTimeSampleHistory(int initialCapacity)
		{
			m_Samples.Capacity = initialCapacity;
		}

		internal void Add(FrameTimeSample sample)
		{
			m_Samples.Add(sample);
		}

		internal void ComputeAggregateValues()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.FrameTimeSample> samples = m_Samples;
			FrameTimeSample frameTimeSample = new FrameTimeSample
			{
				FramesPerSecond = float.MaxValue,
				FullFrameTime = float.MaxValue,
				MainThreadCPUFrameTime = float.MaxValue,
				MainThreadCPUPresentWaitTime = float.MaxValue,
				RenderThreadCPUFrameTime = float.MaxValue,
				GPUFrameTime = float.MaxValue
			};
			FrameTimeSample frameTimeSample2 = new FrameTimeSample
			{
				FramesPerSecond = float.MinValue,
				FullFrameTime = float.MinValue,
				MainThreadCPUFrameTime = float.MinValue,
				MainThreadCPUPresentWaitTime = float.MinValue,
				RenderThreadCPUFrameTime = float.MinValue,
				GPUFrameTime = float.MinValue
			};
			FrameTimeSample aggregate = default;
			FrameTimeSample aggregate2 = default;
			FrameTimeSample aggregate3 = frameTimeSample2;
			FrameTimeSample aggregate4 = frameTimeSample;
			for (int num = 0; num < samples.Count; num++)
			{
				FrameTimeSample sample = samples[num];
				ForEachSampleMember(ref aggregate4, sample, s_SampleValueMin);
				ForEachSampleMember(ref aggregate3, sample, s_SampleValueMax);
				ForEachSampleMember(ref aggregate2, sample, s_SampleValueAdd);
				ForEachSampleMember(ref aggregate, sample, s_SampleValueCountValid);
				samples = m_Samples;
			}
			ForEachSampleMember(ref aggregate4, aggregate, s_SampleValueEnsureValid);
			ForEachSampleMember(ref aggregate3, aggregate, s_SampleValueEnsureValid);
			ForEachSampleMember(ref aggregate2, aggregate, s_SampleValueDivide);
			SampleAverage = aggregate2;
			SampleMin = aggregate4;
			SampleMax = aggregate3;
			static void ForEachSampleMember(ref FrameTimeSample reference, FrameTimeSample frameTimeSample3, global::System.Func<float, float, float> func)
			{
				reference.FramesPerSecond = func(reference.FramesPerSecond, frameTimeSample3.FramesPerSecond);
				reference.FullFrameTime = func(reference.FullFrameTime, frameTimeSample3.FullFrameTime);
				reference.MainThreadCPUFrameTime = func(reference.MainThreadCPUFrameTime, frameTimeSample3.MainThreadCPUFrameTime);
				reference.MainThreadCPUPresentWaitTime = func(reference.MainThreadCPUPresentWaitTime, frameTimeSample3.MainThreadCPUPresentWaitTime);
				reference.RenderThreadCPUFrameTime = func(reference.RenderThreadCPUFrameTime, frameTimeSample3.RenderThreadCPUFrameTime);
				reference.GPUFrameTime = func(reference.GPUFrameTime, frameTimeSample3.GPUFrameTime);
			}
		}

		internal void DiscardOldSamples(int sampleHistorySize)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.FrameTimeSample> samples = m_Samples;
			while (samples.Count >= sampleHistorySize)
			{
				samples.RemoveAt(0);
				samples = m_Samples;
			}
			samples.Capacity = sampleHistorySize;
		}

		internal void Clear()
		{
			m_Samples.Clear();
		}
	}
}
