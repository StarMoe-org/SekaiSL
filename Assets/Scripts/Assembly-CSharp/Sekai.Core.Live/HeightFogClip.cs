using System;
using Sekai.Rendering;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class HeightFogClip : global::Sekai.Timeline.Common.ReferenceClipBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend fogIntensity = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogAxisMode> axisMode = new global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogAxisMode>(global::Sekai.Rendering.HeightFogEnums.FogAxisMode.YAxis);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogLayersMode> fogMode = new global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogLayersMode>(global::Sekai.Rendering.HeightFogEnums.FogLayersMode.MultiplyDistanceAndHeight);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend distanceColorStart = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend distanceColorEnd = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend distanceColorDuo = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend distanceStart = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend distanceEnd = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend lightIntensity = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend heightStart = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend heightEnd = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend farDistanceHeight = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend farDistanceOffset = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FogIntensity => fogIntensity;

		public global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogAxisMode> AxisMode => axisMode;

		public global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogLayersMode> FogMode => fogMode;

		public global::Sekai.Timeline.Common.ReferenceColorBlend DistanceColorStart => distanceColorStart;

		public global::Sekai.Timeline.Common.ReferenceColorBlend DistanceColorEnd => distanceColorEnd;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DistanceColorDuo => distanceColorDuo;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DistanceStart => distanceStart;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DistanceEnd => distanceEnd;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend LightIntensity => lightIntensity;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend HeightStart => heightStart;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend HeightEnd => heightEnd;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FarDistanceHeight => farDistanceHeight;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FarDistanceOffset => farDistanceOffset;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}

		private void OnDestroy()
		{
		}
	}
}
