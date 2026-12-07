using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[global::UnityEngine.Rendering.ReloadGroupAttribute]
	public class SekaiRendererData : global::UnityEngine.Rendering.Universal.UniversalRendererData
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("useSekaiPostProcess")]
		public bool useSekaiPostProcess;

		protected override global::UnityEngine.Rendering.Universal.ScriptableRenderer Create()
		{
			return new SekaiRenderer(this);
		}
	}
}
