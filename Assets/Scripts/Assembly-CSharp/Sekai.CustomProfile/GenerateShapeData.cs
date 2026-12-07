using System;
using MessagePack;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateShapeData : global::System.IEquatable<global::Sekai.CustomProfile.GenerateShapeData>
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public int colorId;

		[global::MessagePack.KeyAttribute(2)]
		public int outlineColorId;

		[global::MessagePack.KeyAttribute(3)]
		public float alpha;

		[global::MessagePack.KeyAttribute(4)]
		public float outlineAlpha;

		[global::MessagePack.KeyAttribute(5)]
		public float outlineSize;

		public GenerateShapeData(int id, int colorId, int outlineColorId, float alpha, float outlineAlpha, float outlineSize)
		{
			this.id = id;
			this.colorId = colorId;
			this.outlineColorId = outlineColorId;
			this.alpha = alpha;
			this.outlineAlpha = outlineAlpha;
			this.outlineSize = outlineSize;
		}

		public GenerateShapeData(ShapeData data)
		{
			int num = data.id;
			int num2 = data.colorId;
			id = num;
			colorId = num2;
			outlineColorId = data.outlineColorId;
			float num3 = data.alpha;
			float num4 = data.outlineAlpha;
			alpha = num3;
			outlineAlpha = num4;
			outlineSize = data.outlineSize;
		}

		

		public GenerateShapeData()
		{
			id = 0;
			colorId = 0;
			outlineColorId = 0;
			alpha = 0f;
			outlineAlpha = 0f;
			outlineSize = 0f;
		}

		public bool Equals(GenerateShapeData other)
		{
			if (other != null)
			{
				if (id != other.id)
				{
					return false;
				}
				if (colorId != other.colorId)
				{
					return false;
				}
				if (outlineColorId != other.outlineColorId)
				{
					return false;
				}
				float num = alpha;
				float num2 = other.alpha;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(num2 - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f))))
				{
					return false;
				}
				float num3 = outlineAlpha;
				float num4 = other.outlineAlpha;
				if (!(global::System.Math.Abs(num4 - num3) < ((!(((!(global::System.Math.Abs(num3) > global::System.Math.Abs(num4))) ? global::System.Math.Abs(num4) : global::System.Math.Abs(num3)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num3) > global::System.Math.Abs(num4))) ? global::System.Math.Abs(num4) : global::System.Math.Abs(num3)) * 1E-06f))))
				{
					return false;
				}
				float num5 = outlineSize;
				float num6 = other.outlineSize;
				return global::System.Math.Abs(num6 - num5) < ((!(((!(global::System.Math.Abs(num5) > global::System.Math.Abs(num6))) ? global::System.Math.Abs(num6) : global::System.Math.Abs(num5)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num5) > global::System.Math.Abs(num6))) ? global::System.Math.Abs(num6) : global::System.Math.Abs(num5)) * 1E-06f));
			}
			return false;
		}
	}
}
