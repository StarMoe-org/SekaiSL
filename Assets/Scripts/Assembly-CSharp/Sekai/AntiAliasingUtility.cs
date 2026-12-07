using System;
using UnityEngine.Rendering.Universal;

namespace Sekai
{
	public static class AntiAliasingUtility
	{
		public static global::UnityEngine.Rendering.Universal.AntialiasingMode GetAntialiasingMode(MVQualityType quality, LivePlayMode liveMode)
		{
			object actualValue;
			string paramName;
			if ((uint)liveMode <= 6u)
			{
				if (liveMode != LivePlayMode.MusicVideo)
				{
					return global::UnityEngine.Rendering.Universal.AntialiasingMode.None;
				}
				if ((uint)quality < 3u)
				{
					return quality switch
					{
						MVQualityType.Default => global::UnityEngine.Rendering.Universal.AntialiasingMode.None, 
						MVQualityType.High => global::UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing, 
						_ => global::UnityEngine.Rendering.Universal.AntialiasingMode.None, 
					};
				}
				actualValue = quality;
				paramName = "quality";
			}
			else
			{
				actualValue = liveMode;
				paramName = "liveMode";
			}
			throw new global::System.ArgumentOutOfRangeException(paramName, actualValue, null);
		}
	}
}
