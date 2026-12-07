using UnityEngine;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public interface IShaderProperty
	{
		global::UnityEngine.Color Color { get; set; }

		float Intensity { get; set; }
	}
}
