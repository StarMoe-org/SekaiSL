using System;
using UnityEngine;

namespace CP
{
	public class ExecuteTimeRecorder
	{
		internal class TimeCounter
		{
			private float _sumExecuteTime;

			private float _minExecuteTime;

			private float _maxExecuteTime;

			private int _sumCount;

			private int _currentStartSec;

			public int FPS { get; private set; }

			public float Average { get; private set; }

			public float MinTime { get; private set; }

			public float MaxTime { get; private set; }

			public TimeCounter()
			{
				_currentStartSec = 0;
				_maxExecuteTime = 0f;
				_sumCount = 0;
				_sumExecuteTime = 0f;
				_minExecuteTime = float.MaxValue;
			}

			public void StartNextSec(int startSec)
			{
				if (_currentStartSec != startSec)
				{
					int num = (FPS = _sumCount);
					Average = ((num == 0) ? 0f : (_sumExecuteTime / (float)num));
					float minExecuteTime = _minExecuteTime;
					float maxExecuteTime = _maxExecuteTime;
					_maxExecuteTime = 0f;
					_sumCount = 0;
					_currentStartSec = startSec;
					MinTime = minExecuteTime;
					MaxTime = maxExecuteTime;
					_sumExecuteTime = 0f;
					_minExecuteTime = float.MaxValue;
				}
			}

			public void AppendExecuteTime(float executeTime)
			{
				float sumExecuteTime = _sumExecuteTime;
				float minExecuteTime = _minExecuteTime;
				float maxExecuteTime = _maxExecuteTime;
				int sumCount = _sumCount;
				_sumExecuteTime = sumExecuteTime + executeTime;
				_minExecuteTime = ((!(minExecuteTime > executeTime)) ? minExecuteTime : executeTime);
				_maxExecuteTime = ((!(maxExecuteTime < executeTime)) ? maxExecuteTime : executeTime);
				_sumCount = sumCount + 1;
			}

			private void ResetInternalVariables()
			{
				_currentStartSec = 0;
				_maxExecuteTime = 0f;
				_sumCount = 0;
				_sumExecuteTime = 0f;
				_minExecuteTime = float.MaxValue;
			}
		}

		private const int FRAME_TIMING_DATA_SIZE = 10;

		internal TimeCounter _cpuTime = new TimeCounter();

		internal TimeCounter _gpuTime = new TimeCounter();

		private global::UnityEngine.FrameTiming[] _frameTimings = new global::UnityEngine.FrameTiming[10];

		public int FPS => _cpuTime.FPS;

		public float CpuAverageTime => _cpuTime.Average;

		public float CpuMinTime => _cpuTime.MinTime;

		public float CpuMaxTime => _cpuTime.MaxTime;

		public float GpuAverageTime => _gpuTime.Average;

		public float GpuMinTime => _gpuTime.MinTime;

		public float GpuMaxTime => _gpuTime.MaxTime;

		public void UpdateFrame()
		{
			global::UnityEngine.FrameTimingManager.CaptureFrameTimings();
			global::UnityEngine.FrameTiming[] frameTimings = _frameTimings;
			uint latestTimings = global::UnityEngine.FrameTimingManager.GetLatestTimings((uint)frameTimings.Length, frameTimings);
			if (latestTimings != 0)
			{
				global::UnityEngine.FrameTiming[] frameTimings2 = _frameTimings;
				TimeCounter cpuTime = _cpuTime;
				int num = frameTimings2.Length;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (cpuTime == null)
					{
						throw new global::System.NullReferenceException();
					}
					cpuTime.AppendExecuteTime((float)frameTimings2[(nint)num3].cpuFrameTime);
					TimeCounter gpuTime = _gpuTime;
					if (gpuTime == null)
					{
						throw new global::System.NullReferenceException();
					}
					gpuTime.AppendExecuteTime((float)frameTimings2[(nint)num3].gpuFrameTime);
					if (num2 + 1 >= latestTimings)
					{
						break;
					}
					num3 = num2 + 1;
					num2++;
				}
			}
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			TimeCounter cpuTime2 = _cpuTime;
			int startSec;
			if (realtimeSinceStartup == float.PositiveInfinity)
			{
				startSec = int.MinValue;
			}
			else
			{
				float num4 = realtimeSinceStartup;
				startSec = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			cpuTime2.StartNextSec(startSec);
			TimeCounter gpuTime2 = _gpuTime;
			int startSec2;
			if (realtimeSinceStartup == float.PositiveInfinity)
			{
				startSec2 = int.MinValue;
			}
			else
			{
				float num5 = realtimeSinceStartup;
				startSec2 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			gpuTime2.StartNextSec(startSec2);
		}
	}
}
