using System;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::System.SerializableAttribute]
	public class QuantizeSettings
	{
		public enum QuantizeType
		{
			None,
			Quarter,
			Eighth,
			Sixteenth,
			ThirtySecond,
			Triplet,
			EighthTriplet,
			DottedEighth,
			DottedSixteenth
		}

		[global::UnityEngine.SerializeField]
		private QuantizeType _currentQuantizeType;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _quantizeStrength = 1f;

		public QuantizeType CurrentQuantizeType
		{
			get
			{
				return _currentQuantizeType;
			}
			set
			{
				_currentQuantizeType = value;
			}
		}

		public float QuantizeStrength
		{
			get
			{
				return _quantizeStrength;
			}
			set
			{
				float quantizeStrength;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					quantizeStrength = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					quantizeStrength = 0f;
				}
				_quantizeStrength = quantizeStrength;
			}
		}

		public float GetQuantizeDivision(float timeSignature)
		{
			QuantizeType currentQuantizeType = _currentQuantizeType;
			if ((uint)(currentQuantizeType + -1) <= 7u)
			{
				float num;
				switch (currentQuantizeType + -1)
				{
				default:
					num = timeSignature;
					break;
				case QuantizeType.None:
					num = timeSignature;
					break;
				case QuantizeType.EighthTriplet:
					num = timeSignature * 1.5f;
					break;
				case QuantizeType.Triplet:
					num = timeSignature * 6f;
					break;
				case QuantizeType.ThirtySecond:
				case QuantizeType.DottedEighth:
					num = timeSignature * 3f;
					break;
				case QuantizeType.Sixteenth:
					num = timeSignature * 8f;
					break;
				case QuantizeType.Eighth:
					num = timeSignature * 4f;
					break;
				case QuantizeType.Quarter:
					num = timeSignature + timeSignature;
					break;
				}
				return 1f / num;
			}
			return 0f;
		}
	}
}
