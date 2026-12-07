using System;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Text;
using UnityEngine;

namespace Sekai
{
	public sealed class LogTimeGetter : global::CP.ILogTimeGetter
	{
		public string GetTime()
		{
			global::Cysharp.Text.Utf16ValueStringBuilder utf16ValueStringBuilder = global::Cysharp.Text.ZString.CreateStringBuilder();
			try
			{
				string terminalCurrentTime = GetTerminalCurrentTime();
				string applicationCurrentTime = GetApplicationCurrentTime();
				int frameCount = global::UnityEngine.Time.frameCount;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.AppendFormat("\ncurrent {0} | server time {1} | frame count {2}", terminalCurrentTime, applicationCurrentTime, frameCount);
				return utf16ValueStringBuilder.ToString();
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.Dispose();
			}
		}

		private string GetTerminalCurrentTime()
		{
			return global::System.DateTime.Now.ToString("HH:mm:ss");
		}

		private string GetApplicationCurrentTime()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.ExistsInstance)
			{
				return TimeUtility.GetCurrentTime().ToString("yyyy-MM-dd HH:mm:ss");
			}
			return "";
		}
	}
}
