using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class TextureParameter : VolumeParameter<global::UnityEngine.Texture>
	{
		public TextureDimension dimension;

		public TextureParameter(global::UnityEngine.Texture value, bool overrideState = false)
			: this(value, TextureDimension.Any, overrideState)
		{
		}

		public TextureParameter(global::UnityEngine.Texture value, TextureDimension dimension, bool overrideState = false)
			: base(value, overrideState)
		{
			this.dimension = dimension;
		}

		public override int GetHashCode()
		{
			int result = base.GetHashCode();
			if (value != null)
			{
				result = CoreUtils.GetTextureHash(value) * 23;
			}
			return result;
		}
	}
}
