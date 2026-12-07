using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public interface IVolumeDebugSettings2 : IVolumeDebugSettings
	{
		global::System.Type targetRenderPipeline { get; }

		global::System.Collections.Generic.List<(string, global::System.Type)> volumeComponentsPathAndType { get; }
	}
}
