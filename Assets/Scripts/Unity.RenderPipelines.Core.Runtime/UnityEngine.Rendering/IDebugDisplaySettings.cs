using System;

namespace UnityEngine.Rendering
{
	public interface IDebugDisplaySettings : IDebugDisplaySettingsQuery
	{
		void Reset();

		void ForEach(global::System.Action<global::UnityEngine.Rendering.IDebugDisplaySettingsData> onExecute);
	}
}
