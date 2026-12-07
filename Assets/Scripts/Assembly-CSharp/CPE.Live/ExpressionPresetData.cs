using System;
using System.Collections.Generic;
using UnityEngine;

namespace CPE.Live
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "ExpressionPresetData", menuName = "ScriptableObjects/ExpressionPresetData")]
	public class ExpressionPresetData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class BlendShapeData
		{
			[global::UnityEngine.SerializeField]
			private int blendShapeIndex;

			[global::UnityEngine.SerializeField]
			private float weight;

			public int BlendShapeIndex
			{
				get
				{
					return blendShapeIndex;
				}
				set
				{
					blendShapeIndex = value;
				}
			}

			public float Weight
			{
				get
				{
					return weight;
				}
				set
				{
					weight = value;
				}
			}
		}

		[global::UnityEngine.SerializeField]
		private ExpressionType expressionType;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::CPE.Live.ExpressionPresetData.BlendShapeData> blendShapeDataProperty;

		public ExpressionType ExpressionType
		{
			get
			{
				return expressionType;
			}
			set
			{
				expressionType = value;
			}
		}

		public global::System.Collections.Generic.List<global::CPE.Live.ExpressionPresetData.BlendShapeData> BlendShapeDataProperty
		{
			get
			{
				return blendShapeDataProperty;
			}
			set
			{
				blendShapeDataProperty = value;
			}
		}
	}
}
