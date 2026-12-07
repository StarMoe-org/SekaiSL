using System;
using System.Collections.Generic;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	internal static class UnityResolveryResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, object> formatterMap = new global::System.Collections.Generic.Dictionary<global::System.Type, object>
		{
			{
				typeof(global::UnityEngine.Vector2),
				new Vector2Formatter()
			},
			{
				typeof(global::UnityEngine.Vector3),
				new Vector3Formatter()
			},
			{
				typeof(global::UnityEngine.Vector4),
				new Vector4Formatter()
			},
			{
				typeof(global::UnityEngine.Quaternion),
				new QuaternionFormatter()
			},
			{
				typeof(global::UnityEngine.Color),
				new ColorFormatter()
			},
			{
				typeof(global::UnityEngine.Bounds),
				new BoundsFormatter()
			},
			{
				typeof(global::UnityEngine.Rect),
				new RectFormatter()
			},
			{
				typeof(global::UnityEngine.Vector2?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Vector2>(new Vector2Formatter())
			},
			{
				typeof(global::UnityEngine.Vector3?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Vector3>(new Vector3Formatter())
			},
			{
				typeof(global::UnityEngine.Vector4?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Vector4>(new Vector4Formatter())
			},
			{
				typeof(global::UnityEngine.Quaternion?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Quaternion>(new QuaternionFormatter())
			},
			{
				typeof(global::UnityEngine.Color?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Color>(new ColorFormatter())
			},
			{
				typeof(global::UnityEngine.Bounds?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Bounds>(new BoundsFormatter())
			},
			{
				typeof(global::UnityEngine.Rect?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Rect>(new RectFormatter())
			},
			{
				typeof(global::UnityEngine.Vector2[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector2>()
			},
			{
				typeof(global::UnityEngine.Vector3[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector3>()
			},
			{
				typeof(global::UnityEngine.Vector4[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector4>()
			},
			{
				typeof(global::UnityEngine.Quaternion[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Quaternion>()
			},
			{
				typeof(global::UnityEngine.Color[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Color>()
			},
			{
				typeof(global::UnityEngine.Bounds[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Bounds>()
			},
			{
				typeof(global::UnityEngine.Rect[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Rect>()
			},
			{
				typeof(global::UnityEngine.Vector2?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector2?>()
			},
			{
				typeof(global::UnityEngine.Vector3?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector3?>()
			},
			{
				typeof(global::UnityEngine.Vector4?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector4?>()
			},
			{
				typeof(global::UnityEngine.Quaternion?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Quaternion?>()
			},
			{
				typeof(global::UnityEngine.Color?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Color?>()
			},
			{
				typeof(global::UnityEngine.Bounds?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Bounds?>()
			},
			{
				typeof(global::UnityEngine.Rect?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Rect?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector2>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector2>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector3>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector3>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector4>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector4>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Quaternion>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Quaternion>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Color>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Color>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Bounds>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Bounds>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Rect>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Rect>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector2?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector2?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector3?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector3?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector4?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector4?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Quaternion?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Quaternion?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Color?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Color?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Bounds?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Bounds?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Rect?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Rect?>()
			},
			{
				typeof(global::UnityEngine.AnimationCurve),
				new AnimationCurveFormatter()
			},
			{
				typeof(global::UnityEngine.RectOffset),
				new RectOffsetFormatter()
			},
			{
				typeof(global::UnityEngine.Gradient),
				new GradientFormatter()
			},
			{
				typeof(global::UnityEngine.WrapMode),
				new WrapModeFormatter()
			},
			{
				typeof(global::UnityEngine.GradientMode),
				new GradientModeFormatter()
			},
			{
				typeof(global::UnityEngine.Keyframe),
				new KeyframeFormatter()
			},
			{
				typeof(global::UnityEngine.Matrix4x4),
				new Matrix4x4Formatter()
			},
			{
				typeof(global::UnityEngine.GradientColorKey),
				new GradientColorKeyFormatter()
			},
			{
				typeof(global::UnityEngine.GradientAlphaKey),
				new GradientAlphaKeyFormatter()
			},
			{
				typeof(global::UnityEngine.Color32),
				new Color32Formatter()
			},
			{
				typeof(global::UnityEngine.LayerMask),
				new LayerMaskFormatter()
			},
			{
				typeof(global::UnityEngine.WrapMode?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.WrapMode>(new WrapModeFormatter())
			},
			{
				typeof(global::UnityEngine.GradientMode?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.GradientMode>(new GradientModeFormatter())
			},
			{
				typeof(global::UnityEngine.Keyframe?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Keyframe>(new KeyframeFormatter())
			},
			{
				typeof(global::UnityEngine.Matrix4x4?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Matrix4x4>(new Matrix4x4Formatter())
			},
			{
				typeof(global::UnityEngine.GradientColorKey?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.GradientColorKey>(new GradientColorKeyFormatter())
			},
			{
				typeof(global::UnityEngine.GradientAlphaKey?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.GradientAlphaKey>(new GradientAlphaKeyFormatter())
			},
			{
				typeof(global::UnityEngine.Color32?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Color32>(new Color32Formatter())
			},
			{
				typeof(global::UnityEngine.LayerMask?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.LayerMask>(new LayerMaskFormatter())
			},
			{
				typeof(global::UnityEngine.AnimationCurve[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.AnimationCurve>()
			},
			{
				typeof(global::UnityEngine.RectOffset[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.RectOffset>()
			},
			{
				typeof(global::UnityEngine.Gradient[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Gradient>()
			},
			{
				typeof(global::UnityEngine.WrapMode[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.WrapMode>()
			},
			{
				typeof(global::UnityEngine.GradientMode[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientMode>()
			},
			{
				typeof(global::UnityEngine.Keyframe[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Keyframe>()
			},
			{
				typeof(global::UnityEngine.Matrix4x4[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Matrix4x4>()
			},
			{
				typeof(global::UnityEngine.GradientColorKey[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientColorKey>()
			},
			{
				typeof(global::UnityEngine.GradientAlphaKey[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientAlphaKey>()
			},
			{
				typeof(global::UnityEngine.Color32[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Color32>()
			},
			{
				typeof(global::UnityEngine.LayerMask[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.LayerMask>()
			},
			{
				typeof(global::UnityEngine.WrapMode?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.WrapMode?>()
			},
			{
				typeof(global::UnityEngine.GradientMode?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientMode?>()
			},
			{
				typeof(global::UnityEngine.Keyframe?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Keyframe?>()
			},
			{
				typeof(global::UnityEngine.Matrix4x4?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Matrix4x4?>()
			},
			{
				typeof(global::UnityEngine.GradientColorKey?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientColorKey?>()
			},
			{
				typeof(global::UnityEngine.GradientAlphaKey?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.GradientAlphaKey?>()
			},
			{
				typeof(global::UnityEngine.Color32?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Color32?>()
			},
			{
				typeof(global::UnityEngine.LayerMask?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.LayerMask?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.AnimationCurve>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.AnimationCurve>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.RectOffset>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.RectOffset>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Gradient>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Gradient>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.WrapMode>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.WrapMode>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientMode>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientMode>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Keyframe>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Keyframe>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Matrix4x4>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientColorKey>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientColorKey>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientAlphaKey>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientAlphaKey>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Color32>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Color32>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.LayerMask>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.LayerMask>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.WrapMode?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.WrapMode?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientMode?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientMode?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Keyframe?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Keyframe?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Matrix4x4?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientColorKey?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientColorKey?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.GradientAlphaKey?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.GradientAlphaKey?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Color32?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Color32?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.LayerMask?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.LayerMask?>()
			},
			{
				typeof(global::UnityEngine.Vector2Int),
				new Vector2IntFormatter()
			},
			{
				typeof(global::UnityEngine.Vector3Int),
				new Vector3IntFormatter()
			},
			{
				typeof(global::UnityEngine.RangeInt),
				new RangeIntFormatter()
			},
			{
				typeof(global::UnityEngine.RectInt),
				new RectIntFormatter()
			},
			{
				typeof(global::UnityEngine.BoundsInt),
				new BoundsIntFormatter()
			},
			{
				typeof(global::UnityEngine.Vector2Int?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Vector2Int>(new Vector2IntFormatter())
			},
			{
				typeof(global::UnityEngine.Vector3Int?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.Vector3Int>(new Vector3IntFormatter())
			},
			{
				typeof(global::UnityEngine.RangeInt?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.RangeInt>(new RangeIntFormatter())
			},
			{
				typeof(global::UnityEngine.RectInt?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.RectInt>(new RectIntFormatter())
			},
			{
				typeof(global::UnityEngine.BoundsInt?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::UnityEngine.BoundsInt>(new BoundsIntFormatter())
			},
			{
				typeof(global::UnityEngine.Vector2Int[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector2Int>()
			},
			{
				typeof(global::UnityEngine.Vector3Int[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector3Int>()
			},
			{
				typeof(global::UnityEngine.RangeInt[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.RangeInt>()
			},
			{
				typeof(global::UnityEngine.RectInt[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.RectInt>()
			},
			{
				typeof(global::UnityEngine.BoundsInt[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.BoundsInt>()
			},
			{
				typeof(global::UnityEngine.Vector2Int?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector2Int?>()
			},
			{
				typeof(global::UnityEngine.Vector3Int?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.Vector3Int?>()
			},
			{
				typeof(global::UnityEngine.RangeInt?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.RangeInt?>()
			},
			{
				typeof(global::UnityEngine.RectInt?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.RectInt?>()
			},
			{
				typeof(global::UnityEngine.BoundsInt?[]),
				new global::MessagePack.Formatters.ArrayFormatter<global::UnityEngine.BoundsInt?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector2Int>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector2Int>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector3Int>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector3Int>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.RangeInt>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.RangeInt>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.RectInt>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.RectInt>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.BoundsInt>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.BoundsInt>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector2Int?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector2Int?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.Vector3Int?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.Vector3Int?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.RangeInt?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.RangeInt?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.RectInt?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.RectInt?>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::UnityEngine.BoundsInt?>),
				new global::MessagePack.Formatters.ListFormatter<global::UnityEngine.BoundsInt?>()
			}
		};

		internal static object GetFormatter(global::System.Type t)
		{
			object value;
			return (!formatterMap.TryGetValue(t, out value)) ? null : value;
		}
	}
}
