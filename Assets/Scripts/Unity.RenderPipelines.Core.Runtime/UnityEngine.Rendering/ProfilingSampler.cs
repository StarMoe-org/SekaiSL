using System;
using Unity.Profiling;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering
{
	[global::Unity.Profiling.IgnoredByDeepProfilerAttribute]
	public class ProfilingSampler
	{
		private global::UnityEngine.Profiling.Recorder m_Recorder;

		private global::UnityEngine.Profiling.Recorder m_InlineRecorder;

		internal global::UnityEngine.Profiling.CustomSampler sampler { get; private set; }

		internal global::UnityEngine.Profiling.CustomSampler inlineSampler { get; private set; }

		public string name { get; private set; }

		public bool enableRecording
		{
			set
			{
				m_Recorder.enabled = value;
				m_InlineRecorder.enabled = value;
			}
		}

		public float gpuElapsedTime
		{
			get
			{
				if (!m_Recorder.enabled)
				{
					return 0f;
				}
				return (float)m_Recorder.gpuElapsedNanoseconds / 1000000f;
			}
		}

		public int gpuSampleCount
		{
			get
			{
				if (m_Recorder.enabled)
				{
					return m_Recorder.gpuSampleBlockCount;
				}
				return 0;
			}
		}

		public float cpuElapsedTime
		{
			get
			{
				if (!m_Recorder.enabled)
				{
					return 0f;
				}
				return (float)m_Recorder.elapsedNanoseconds / 1000000f;
			}
		}

		public int cpuSampleCount
		{
			get
			{
				if (m_Recorder.enabled)
				{
					return m_Recorder.sampleBlockCount;
				}
				return 0;
			}
		}

		public float inlineCpuElapsedTime
		{
			get
			{
				if (!m_InlineRecorder.enabled)
				{
					return 0f;
				}
				return (float)m_InlineRecorder.elapsedNanoseconds / 1000000f;
			}
		}

		public int inlineCpuSampleCount
		{
			get
			{
				if (m_InlineRecorder.enabled)
				{
					return m_InlineRecorder.sampleBlockCount;
				}
				return 0;
			}
		}

		public static ProfilingSampler Get<TEnum>(TEnum marker) where TEnum : global::System.Enum
		{
			bool flag = TProfilingSampler<TEnum>.samples.TryGetValue(marker, out var value);
			return value;
		}

		public ProfilingSampler(string name)
		{
			sampler = global::UnityEngine.Profiling.CustomSampler.Create(name, collectGpuData: true);
			inlineSampler = global::UnityEngine.Profiling.CustomSampler.Create("Inl_" + name);
			this.name = name;
			m_Recorder = sampler.GetRecorder();
			m_Recorder.enabled = false;
			m_InlineRecorder = inlineSampler.GetRecorder();
			m_InlineRecorder.enabled = false;
		}

		public void Begin(CommandBuffer cmd)
		{
			if (cmd == null)
			{
				return;
			}
			global::UnityEngine.Profiling.CustomSampler customSampler = sampler;
			if (customSampler != null)
			{
				if (!customSampler.isValid)
				{
					cmd.BeginSample(name);
				}
				else
				{
					cmd.BeginSample(sampler);
				}
			}
			else
			{
				cmd.BeginSample(name);
			}
		}

		public void End(CommandBuffer cmd)
		{
			if (cmd == null)
			{
				return;
			}
			global::UnityEngine.Profiling.CustomSampler customSampler = sampler;
			if (customSampler != null)
			{
				if (!customSampler.isValid)
				{
					cmd.EndSample(name);
				}
				else
				{
					cmd.EndSample(sampler);
				}
			}
			else
			{
				cmd.EndSample(name);
			}
		}

		internal bool IsValid()
		{
			if (sampler != null)
			{
				return inlineSampler != null;
			}
			return false;
		}

		private ProfilingSampler()
		{
		}
	}
}
