using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cysharp.Text;
using UnityEngine;
using UnityEngine.Profiling;

namespace CP
{
	public class StatsView : global::UnityEngine.MonoBehaviour
	{
		private const string ResourcePath = "Stats/StatsView";

		private static StatsView instance;

		private static bool initialized = false;

		[global::UnityEngine.SerializeField]
		public StatsParameterTMPro fps;

		[global::UnityEngine.SerializeField]
		private float frameCalcInterval = 0.2f;

		[global::UnityEngine.SerializeField]
		private StatsParameterTMPro memory;

		[global::UnityEngine.SerializeField]
		private StatsParameterTMPro mono;

		[global::UnityEngine.SerializeField]
		private float memoryProfileInterval = 0.2f;

		[global::UnityEngine.SerializeField]
		private StatsParameterTMPro executeCpuTime;

		[global::UnityEngine.SerializeField]
		private StatsParameterTMPro executeGpuTime;

		[global::UnityEngine.SerializeField]
		private StatsParameterTMPro thermalState;

		private float latestFrameCalcTime;

		private float frameCount;

		private float latestMemoryProfileTime;

		private ExecuteTimeRecorder executeTimeRecorder = new ExecuteTimeRecorder();

		private ThermalState latestThermalState = ThermalState.Critical;

		private bool _isBatchDisplayEnabled;

		private static readonly global::UnityEngine.Vector2 DefaultAnchorMin = default;

		private static readonly global::UnityEngine.Vector2 DefaultAnchorMax = default;

		private static readonly global::UnityEngine.Vector2 DefaultAnchoredPosition = new global::UnityEngine.Vector2
		{
			x = 30f,
			y = 20f
		};

		public static bool IsBatchDisplayEnabled
		{
			get
			{
				if (instance == null)
				{
					return false;
				}
				return instance._isBatchDisplayEnabled;
			}
			set
			{
				if (!(instance == null))
				{
					instance._isBatchDisplayEnabled = value;
					EnableFps = value;
					EnableMemory = instance._isBatchDisplayEnabled;
					EnableMono = instance._isBatchDisplayEnabled;
				}
			}
		}

		public static bool EnableFps
		{
			get
			{
				if (!(instance == null))
				{
					if (instance.fps == null)
					{
						return false;
					}
					return instance.fps.IsActive;
				}
				return false;
			}
			set
			{
				if (!(instance == null) && !(instance.fps == null))
				{
					instance.fps.IsActive = value;
				}
			}
		}

		public static bool EnableMemory
		{
			get
			{
				if (!(instance == null))
				{
					if (instance.memory == null)
					{
						return false;
					}
					return instance.memory.IsActive;
				}
				return false;
			}
			set
			{
				if (!(instance == null) && !(instance.memory == null))
				{
					instance.memory.IsActive = value;
				}
			}
		}

		public static bool EnableMono
		{
			get
			{
				if (!(instance == null))
				{
					if (instance.mono == null)
					{
						return false;
					}
					return instance.mono.IsActive;
				}
				return false;
			}
			set
			{
				if (!(instance == null) && !(instance.mono == null))
				{
					instance.mono.IsActive = value;
				}
			}
		}

		public static bool EnableExecuteTime
		{
			get
			{
				if (!(instance == null))
				{
					if (instance.executeCpuTime == null)
					{
						return false;
					}
					return instance.executeCpuTime.IsActive;
				}
				return false;
			}
			set
			{
				if (!(instance == null) && !(instance.executeCpuTime == null) && !(instance.executeGpuTime == null))
				{
					instance.executeCpuTime.IsActive = value;
					instance.executeGpuTime.IsActive = value;
				}
			}
		}

		public static bool EnableThermalState
		{
			get
			{
				if (!(instance == null))
				{
					if (instance.thermalState == null)
					{
						return false;
					}
					return instance.thermalState.IsActive;
				}
				return false;
			}
			set
			{
				if (!(instance == null) && !(instance.thermalState == null))
				{
					instance.thermalState.IsActive = value;
				}
			}
		}

		public static bool IsActive
		{
			set
			{
				if (!(instance == null))
				{
					instance.gameObject.SetActive(value);
				}
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		public static void Init()
		{
			if (!initialized)
			{
				instance = GameObjectUtility.Instantiate<StatsView>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Stats/StatsView"), null);
				UnityEngine.Object.DontDestroyOnLoad(instance.gameObject);
				IsBatchDisplayEnabled = true;
				EnableExecuteTime = false;
				EnableThermalState = false;
				initialized = true;
			}
		}

		public void SwitchBatchDisplay()
		{
			IsBatchDisplayEnabled = !IsBatchDisplayEnabled;
		}

		public static void SetPosition(global::UnityEngine.Vector2 anchorMin, global::UnityEngine.Vector2 anchorMax, global::UnityEngine.Vector2 anchoredPosition)
		{
			if (instance == null)
			{
				return;
			}
			global::UnityEngine.RectTransform component = instance.GetComponent<global::UnityEngine.RectTransform>();
			if (component != null && component.childCount >= 1)
			{
				global::UnityEngine.Transform child = component.GetChild(0);
				global::UnityEngine.RectTransform rectTransform = ((child is null) ? null : (child as global::UnityEngine.RectTransform));
				if (rectTransform != null)
				{
					rectTransform.anchorMin = anchorMin;
					rectTransform.anchorMax = anchorMax;
					rectTransform.anchoredPosition = anchoredPosition;
				}
			}
		}

		public static void ResetPosition()
		{
			SetPosition(DefaultAnchorMin, DefaultAnchorMax, DefaultAnchoredPosition);
		}

		private void Update()
		{
			if (instance == null)
			{
				return;
			}
			if (EnableFps)
			{
				UpdateFps();
			}
			if (!EnableMemory)
			{
				if (EnableMono)
				{
					UpdateMemory();
				}
			}
			else
			{
				UpdateMemory();
			}
			UpdateThermalState();
		}

		private void FixedUpdate()
		{
			if (!(instance == null) && EnableExecuteTime)
			{
				UpdateExecuteTime();
			}
		}

		private void UpdateFps()
		{
			frameCount++;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float num = latestFrameCalcTime;
			if (realtimeSinceStartup - num >= frameCalcInterval)
			{
				fps.SetValue(frameCount / (realtimeSinceStartup - num));
				frameCount = 0f;
				latestFrameCalcTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
		}

		private void UpdateMemory()
		{
			if (!(global::UnityEngine.Time.realtimeSinceStartup - latestMemoryProfileTime > memoryProfileInterval))
			{
				return;
			}
			global::Cysharp.Text.Utf16ValueStringBuilder value = global::Cysharp.Text.ZString.CreateStringBuilder();
			try
			{
				long num = (long)((ulong)global::UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() >> 10 << 10) >> 10;
				long num2 = (long)((ulong)global::UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 10 << 10) >> 10;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				value.AppendFormat("{0}MB / {1}MB", (long)((ulong)((num2 >= 0L) ? num2 : (num2 + 1023L)) >> 10 << 10) >> 10, (long)((ulong)((num >= 0L) ? num : (num + 1023L)) >> 10 << 10) >> 10);
				memory.SetValue(value);
				long monoHeapSizeLong = global::UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong();
				long monoUsedSizeLong = global::UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
				if (monoUsedSizeLong > 0L)
				{
					long num3 = (long)((ulong)monoHeapSizeLong >> 10 << 10) >> 10;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
					value.Clear();
					value.AppendFormat("{0}MB / {1}MB", (long)((ulong)monoUsedSizeLong >> 20), (long)((ulong)((num3 >= 0L) ? num3 : (num3 + 1023L)) >> 10 << 10) >> 10);
					mono.SetValue(value);
				}
				else
				{
					mono.IsActive = false;
				}
				latestMemoryProfileTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				value.Dispose();
			}
		}

		private void UpdateThermalState()
		{
			if (latestThermalState == ThermalState.Nominal)
			{
				return;
			}
			global::Cysharp.Text.Utf16ValueStringBuilder value = global::Cysharp.Text.ZString.CreateStringBuilder();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
			try
			{
				value.Append(ThermalState.Nominal);
				thermalState.SetValue(value);
				latestThermalState = ThermalState.Nominal;
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				value.Dispose();
			}
		}

		private long ByteToMb(long b)
		{
			long num = (long)((ulong)b >> 10 << 10) >> 10;
			return (long)((ulong)((num >= 0L) ? num : (num + 1023L)) >> 10 << 10) >> 10;
		}

		private void UpdateExecuteTime()
		{
			executeTimeRecorder.UpdateFrame();
			global::Cysharp.Text.Utf16ValueStringBuilder value = global::Cysharp.Text.ZString.CreateStringBuilder();
			try
			{
				float cpuTime = executeTimeRecorder._cpuTime.Average;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				value.AppendFormat("{0:F2} ms", cpuTime);
				executeCpuTime.SetValue(value);
				value.Clear();
				value.AppendFormat("{0:F2} ms", executeTimeRecorder._gpuTime.Average);
				executeGpuTime.SetValue(value);
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				value.Dispose();
			}
		}
	}
}
