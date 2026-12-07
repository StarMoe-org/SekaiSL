using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Legacy/LegacyDof")]
	public class LegacyDof : global::UnityEngine.Rendering.VolumeComponent
	{
		private global::UnityEngine.Rendering.BoolParameter enable = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public void SetActive(bool isActive)
		{
			enable.value = isActive;
		}

		public bool IsActive()
		{
			return enable.value;
		}
	}
}
