using System;
using MessagePack;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateIconShapeData : global::System.IEquatable<global::Sekai.CustomProfile.GenerateIconShapeData>
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public int colorId;

		[global::MessagePack.KeyAttribute(2)]
		public float alpha;

		public GenerateIconShapeData(int id, int colorId, float alpha)
		{
			this.id = id;
			this.colorId = colorId;
			this.alpha = alpha;
		}

		public GenerateIconShapeData(IconShapeData data)
		{
			int num = data.id;
			int num2 = data.colorId;
			id = num;
			colorId = num2;
			alpha = data.alpha;
		}

		

		public GenerateIconShapeData()
		{
			id = 0;
			colorId = 0;
			alpha = 0f;
		}

		public bool Equals(GenerateIconShapeData other)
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
				float num = alpha;
				float num2 = other.alpha;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				return global::System.Math.Abs(num2 - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f));
			}
			return false;
		}
	}
}
