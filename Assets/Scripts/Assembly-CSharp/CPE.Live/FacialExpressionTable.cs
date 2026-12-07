using System;
using System.Collections.Generic;
using UnityEngine;

namespace CPE.Live
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "FacialExpressionTable", menuName = "ScriptableObjects/FacialExpressionTable", order = 1)]
	public class FacialExpressionTable : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public struct FacialExpressionSet
		{
			public CharacterExpressionData expression;

			public global::System.Collections.Generic.List<global::CPE.Live.CharacterExpressionData> expressionBlinkList;
		}

		[global::System.SerializableAttribute]
		public class ExpressionSet
		{
			public int key;

			public FacialExpressionSet facialExpressionSet;
		}

		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::CPE.Live.FacialExpressionTable.ExpressionSet> expressionSetList;
	}
}
