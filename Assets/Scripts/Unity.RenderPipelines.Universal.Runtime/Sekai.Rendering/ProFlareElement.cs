using System;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public class ProFlareElement
	{
		public enum Type
		{
			Single,
			Multi
		}

		public bool Editing;

		public bool Visible = true;

		public int elementTextureID;

		public string SpriteName;

		public ProFlare flare;

		public ProFlareAtlas flareAtlas;

		public float Brightness = 1f;

		public float Scale = 1f;

		public float ScaleRandom;

		public float ScaleFinal = 1f;

		public global::UnityEngine.Vector4 RandomColorAmount;

		public float position;

		public bool useRangeOffset;

		public float SubElementPositionRange_Min;

		public float SubElementPositionRange_Max;

		public float SubElementAngleRange_Min;

		public float SubElementAngleRange_Max;

		public global::UnityEngine.Vector3 OffsetPosition;

		public global::UnityEngine.Vector3 Anamorphic;

		public global::UnityEngine.Vector3 OffsetPostion;

		public float angle;

		public float FinalAngle;

		public bool useRandomAngle;

		public bool useStarRotation;

		public float AngleRandom_Min;

		public float AngleRandom_Max;

		public bool OrientToSource;

		public bool rotateToFlare;

		public float rotationSpeed;

		public float rotationOverTime;

		public bool useColorRange;

		public global::UnityEngine.Color ElementFinalColor;

		public global::UnityEngine.Color ElementTint;

		public global::UnityEngine.Color SubElementColor_Start;

		public global::UnityEngine.Color SubElementColor_End;

		public bool useScaleCurve;

		public global::UnityEngine.AnimationCurve ScaleCurve;

		public bool OverrideDynamicEdgeBoost;

		public float DynamicEdgeBoostOverride;

		public bool OverrideDynamicCenterBoost;

		public float DynamicCenterBoostOverride;

		public bool OverrideDynamicEdgeBrightness;

		public float DynamicEdgeBrightnessOverride;

		public bool OverrideDynamicCenterBrightness;

		public float DynamicCenterBrightnessOverride;

		public SubElement[] subElements;

		public global::UnityEngine.Vector2 size;

		public Type type;

		public ProFlareElement()
		{
			global::UnityEngine.Vector4 zero = global::UnityEngine.Vector4.zero;
			SubElementPositionRange_Min = -1f;
			SubElementPositionRange_Max = 1f;
			SubElementAngleRange_Min = -180f;
			SubElementAngleRange_Max = 180f;
			RandomColorAmount = zero;
			Anamorphic = global::UnityEngine.Vector3.zero;
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			OffsetPostion.x = x;
			OffsetPostion.y = y;
			ElementTint = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 0.33f
			};
			SubElementColor_Start = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			OffsetPostion.z = z;
			SubElementColor_End = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[3];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(0f, 0.1f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(0.5f, 1f);
			int num = array.Length;
			array[1] = keyframe2;
			global::UnityEngine.Keyframe keyframe3 = default;
			keyframe3 = new global::UnityEngine.Keyframe(1f, 0.1f);
			int num2 = array.Length;
			array[2] = keyframe3;
			ScaleCurve = new global::UnityEngine.AnimationCurve(array);
			DynamicEdgeBoostOverride = 1f;
			DynamicCenterBoostOverride = 1f;
			DynamicEdgeBrightnessOverride = 0.4f;
			DynamicCenterBrightnessOverride = 0.4f;
			size = global::UnityEngine.Vector2.one;
		}
	}
}
