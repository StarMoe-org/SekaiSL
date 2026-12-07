using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class VignetteClip : PostEffectClipBase, IPostEffectClip<VignetteParamType>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend color = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend centerX = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend centerY = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend intensity = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		public global::Sekai.Timeline.Common.ReferenceFloatBlend smoothness = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.2f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public global::Sekai.Timeline.Common.ReferenceFloatBlend roundness = new global::Sekai.Timeline.Common.ReferenceFloatBlend(1f);

		public VignetteParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::Sekai.Timeline.Common.ReferenceColorBlend Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
			}
		}

		public global::Sekai.Timeline.Common.ReferenceFloatBlend CenterX
		{
			get
			{
				return centerX;
			}
			set
			{
				centerX = value;
			}
		}

		public global::Sekai.Timeline.Common.ReferenceFloatBlend CenterY
		{
			get
			{
				return centerY;
			}
			set
			{
				centerY = value;
			}
		}

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Smoothness
		{
			get
			{
				return smoothness;
			}
			set
			{
				smoothness = value;
			}
		}

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Roundness
		{
			get
			{
				return roundness;
			}
			set
			{
				roundness = value;
			}
		}

		public void SetParamType(VignetteParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
