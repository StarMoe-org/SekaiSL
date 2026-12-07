using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering
{
	public class DebugFrameTiming
	{
		private const string k_FpsFormatString = "{0:F1}";

		private const string k_MsFormatString = "{0:F2}ms";

		private const float k_RefreshRate = 0.2f;

		internal FrameTimeSampleHistory m_FrameHistory;

		internal BottleneckHistory m_BottleneckHistory;

		private FrameTimeSample m_Sample;

		public int bottleneckHistorySize { get; set; } = 60;

		public int sampleHistorySize { get; set; } = 30;

		private global::UnityEngine.FrameTiming[] m_Timing = new global::UnityEngine.FrameTiming[1];

		public DebugFrameTiming()
		{
			m_FrameHistory = new FrameTimeSampleHistory(sampleHistorySize);
			m_BottleneckHistory = new BottleneckHistory(bottleneckHistorySize);
		}

		public void UpdateFrameTiming()
		{
			global::UnityEngine.FrameTiming[] timing = m_Timing;
			if (timing.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			timing[0] = default;
			m_Sample = default;
			global::UnityEngine.FrameTimingManager.CaptureFrameTimings();
			uint latestTimings = global::UnityEngine.FrameTimingManager.GetLatestTimings(1u, m_Timing);
			global::UnityEngine.FrameTiming[] timing2 = m_Timing;
			if (timing2.Length != 0)
			{
				global::UnityEngine.FrameTiming frameTiming = timing2.First();
				m_Sample.FramesPerSecond = ((!((float)frameTiming.cpuFrameTime > 0f)) ? 0f : (1000f / (float)frameTiming.cpuFrameTime));
				m_Sample.FullFrameTime = (float)frameTiming.cpuFrameTime;
				global::UnityEngine.FrameTiming frameTiming2 = m_Timing.First();
				global::UnityEngine.FrameTiming[] timing3 = m_Timing;
				m_Sample.MainThreadCPUFrameTime = (float)frameTiming2.cpuMainThreadFrameTime;
				global::UnityEngine.FrameTiming frameTiming3 = timing3.First();
				global::UnityEngine.FrameTiming[] timing4 = m_Timing;
				m_Sample.MainThreadCPUPresentWaitTime = (float)frameTiming3.cpuMainThreadPresentWaitTime;
				global::UnityEngine.FrameTiming frameTiming4 = timing4.First();
				global::UnityEngine.FrameTiming[] timing5 = m_Timing;
				m_Sample.RenderThreadCPUFrameTime = (float)frameTiming4.cpuRenderThreadFrameTime;
				global::UnityEngine.FrameTiming frameTiming5 = timing5.First();
				m_Sample.GPUFrameTime = (float)frameTiming5.gpuFrameTime;
			}
			m_FrameHistory.DiscardOldSamples(sampleHistorySize);
			m_FrameHistory.Add(m_Sample);
			m_FrameHistory.ComputeAggregateValues();
			m_BottleneckHistory.DiscardOldSamples(bottleneckHistorySize);
			FrameTimeSampleHistory frameHistory = m_FrameHistory;
			m_BottleneckHistory.AddBottleneckFromAveragedSample(frameHistory.SampleAverage);
			m_BottleneckHistory.ComputeHistogram();
		}

		public void RegisterDebugUI(global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> list)
		{
			DebugUI.Foldout foldout = new DebugUI.Foldout();
			foldout.displayName = "Frame Stats";
			foldout.opened = true;
			foldout.columnLabels = new string[3] { "Avg", "Min", "Max" };
			ObservableList<DebugUI.Widget> children = foldout.children;
			DebugUI.ValueTuple valueTuple = new DebugUI.ValueTuple();
			valueTuple.displayName = "Frame Rate (FPS)";
			DebugUI.Value[] array = new DebugUI.Value[3];
			DebugUI.Value value = new DebugUI.Value();
			value.refreshRate = 0.2f;
			value.formatString = "{0:F1}";
			value.getter = () => m_FrameHistory.SampleAverage.FramesPerSecond;
			array[0] = value;
			DebugUI.Value value2 = new DebugUI.Value();
			value2.refreshRate = 0.2f;
			value2.formatString = "{0:F1}";
			value2.getter = () => m_FrameHistory.SampleMin.FramesPerSecond;
			array[1] = value2;
			DebugUI.Value value3 = new DebugUI.Value();
			value3.refreshRate = 0.2f;
			value3.formatString = "{0:F1}";
			value3.getter = () => m_FrameHistory.SampleMax.FramesPerSecond;
			array[2] = value3;
			valueTuple.values = array;
			children.Add(valueTuple);
			ObservableList<DebugUI.Widget> children2 = foldout.children;
			DebugUI.ValueTuple valueTuple2 = new DebugUI.ValueTuple();
			valueTuple2.displayName = "Frame Time";
			DebugUI.Value[] array2 = new DebugUI.Value[3];
			DebugUI.Value value4 = new DebugUI.Value();
			value4.refreshRate = 0.2f;
			value4.formatString = "{0:F2}ms";
			value4.getter = () => m_FrameHistory.SampleAverage.FullFrameTime;
			array2[0] = value4;
			DebugUI.Value value5 = new DebugUI.Value();
			value5.refreshRate = 0.2f;
			value5.formatString = "{0:F2}ms";
			value5.getter = () => m_FrameHistory.SampleMin.FullFrameTime;
			array2[1] = value5;
			DebugUI.Value value6 = new DebugUI.Value();
			value6.refreshRate = 0.2f;
			value6.formatString = "{0:F2}ms";
			value6.getter = () => m_FrameHistory.SampleMax.FullFrameTime;
			array2[2] = value6;
			valueTuple2.values = array2;
			children2.Add(valueTuple2);
			ObservableList<DebugUI.Widget> children3 = foldout.children;
			DebugUI.ValueTuple valueTuple3 = new DebugUI.ValueTuple();
			valueTuple3.displayName = "CPU Main Thread Frame";
			DebugUI.Value[] array3 = new DebugUI.Value[3];
			DebugUI.Value value7 = new DebugUI.Value();
			value7.refreshRate = 0.2f;
			value7.formatString = "{0:F2}ms";
			value7.getter = () => m_FrameHistory.SampleAverage.MainThreadCPUFrameTime;
			array3[0] = value7;
			DebugUI.Value value8 = new DebugUI.Value();
			value8.refreshRate = 0.2f;
			value8.formatString = "{0:F2}ms";
			value8.getter = () => m_FrameHistory.SampleMin.MainThreadCPUFrameTime;
			array3[1] = value8;
			DebugUI.Value value9 = new DebugUI.Value();
			value9.refreshRate = 0.2f;
			value9.formatString = "{0:F2}ms";
			value9.getter = () => m_FrameHistory.SampleMax.MainThreadCPUFrameTime;
			array3[2] = value9;
			valueTuple3.values = array3;
			children3.Add(valueTuple3);
			ObservableList<DebugUI.Widget> children4 = foldout.children;
			DebugUI.ValueTuple valueTuple4 = new DebugUI.ValueTuple();
			valueTuple4.displayName = "CPU Render Thread Frame";
			DebugUI.Value[] array4 = new DebugUI.Value[3];
			DebugUI.Value value10 = new DebugUI.Value();
			value10.refreshRate = 0.2f;
			value10.formatString = "{0:F2}ms";
			value10.getter = () => m_FrameHistory.SampleAverage.RenderThreadCPUFrameTime;
			array4[0] = value10;
			DebugUI.Value value11 = new DebugUI.Value();
			value11.refreshRate = 0.2f;
			value11.formatString = "{0:F2}ms";
			value11.getter = () => m_FrameHistory.SampleMin.RenderThreadCPUFrameTime;
			array4[1] = value11;
			DebugUI.Value value12 = new DebugUI.Value();
			value12.refreshRate = 0.2f;
			value12.formatString = "{0:F2}ms";
			value12.getter = () => m_FrameHistory.SampleMax.RenderThreadCPUFrameTime;
			array4[2] = value12;
			valueTuple4.values = array4;
			children4.Add(valueTuple4);
			ObservableList<DebugUI.Widget> children5 = foldout.children;
			DebugUI.ValueTuple valueTuple5 = new DebugUI.ValueTuple();
			valueTuple5.displayName = "CPU Present Wait";
			DebugUI.Value[] array5 = new DebugUI.Value[3];
			DebugUI.Value value13 = new DebugUI.Value();
			value13.refreshRate = 0.2f;
			value13.formatString = "{0:F2}ms";
			value13.getter = () => m_FrameHistory.SampleAverage.MainThreadCPUPresentWaitTime;
			array5[0] = value13;
			DebugUI.Value value14 = new DebugUI.Value();
			value14.refreshRate = 0.2f;
			value14.formatString = "{0:F2}ms";
			value14.getter = () => m_FrameHistory.SampleMin.MainThreadCPUPresentWaitTime;
			array5[1] = value14;
			DebugUI.Value value15 = new DebugUI.Value();
			value15.refreshRate = 0.2f;
			value15.formatString = "{0:F2}ms";
			value15.getter = () => m_FrameHistory.SampleMax.MainThreadCPUPresentWaitTime;
			array5[2] = value15;
			valueTuple5.values = array5;
			children5.Add(valueTuple5);
			ObservableList<DebugUI.Widget> children6 = foldout.children;
			DebugUI.ValueTuple valueTuple6 = new DebugUI.ValueTuple();
			valueTuple6.displayName = "GPU Frame";
			DebugUI.Value[] array6 = new DebugUI.Value[3];
			DebugUI.Value value16 = new DebugUI.Value();
			value16.refreshRate = 0.2f;
			value16.formatString = "{0:F2}ms";
			value16.getter = () => m_FrameHistory.SampleAverage.GPUFrameTime;
			array6[0] = value16;
			DebugUI.Value value17 = new DebugUI.Value();
			value17.refreshRate = 0.2f;
			value17.formatString = "{0:F2}ms";
			value17.getter = () => m_FrameHistory.SampleMin.GPUFrameTime;
			array6[1] = value17;
			DebugUI.Value value18 = new DebugUI.Value();
			value18.refreshRate = 0.2f;
			value18.formatString = "{0:F2}ms";
			value18.getter = () => m_FrameHistory.SampleMax.GPUFrameTime;
			array6[2] = value18;
			valueTuple6.values = array6;
			children6.Add(valueTuple6);
			list.Add(foldout);
			DebugUI.Foldout foldout2 = new DebugUI.Foldout();
			foldout2.displayName = "Bottlenecks";
			ObservableList<DebugUI.Widget> children7 = foldout2.children;
			DebugUI.ProgressBarValue progressBarValue = new DebugUI.ProgressBarValue();
			progressBarValue.displayName = "CPU";
			progressBarValue.getter = () => m_BottleneckHistory.Histogram.CPU;
			children7.Add(progressBarValue);
			ObservableList<DebugUI.Widget> children8 = foldout2.children;
			DebugUI.ProgressBarValue progressBarValue2 = new DebugUI.ProgressBarValue();
			progressBarValue2.displayName = "GPU";
			progressBarValue2.getter = () => m_BottleneckHistory.Histogram.GPU;
			children8.Add(progressBarValue2);
			ObservableList<DebugUI.Widget> children9 = foldout2.children;
			DebugUI.ProgressBarValue progressBarValue3 = new DebugUI.ProgressBarValue();
			progressBarValue3.displayName = "Present limited";
			progressBarValue3.getter = () => m_BottleneckHistory.Histogram.PresentLimited;
			children9.Add(progressBarValue3);
			ObservableList<DebugUI.Widget> children10 = foldout2.children;
			DebugUI.ProgressBarValue progressBarValue4 = new DebugUI.ProgressBarValue();
			progressBarValue4.displayName = "Balanced";
			progressBarValue4.getter = () => m_BottleneckHistory.Histogram.Balanced;
			children10.Add(progressBarValue4);
			list.Add(foldout2);
		}

		internal void Reset()
		{
			m_BottleneckHistory.Clear();
			m_FrameHistory.Clear();
		}
	}
}
