using System.Collections.Generic;
using UnityEngine;

namespace CPE.Live
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "ExpressionLimitData", menuName = "ScriptableObjects/ExpressionLimitData")]
	public class ExpressionLimitData : global::UnityEngine.ScriptableObject
	{
		public bool isUseLimit;

		public global::System.Collections.Generic.List<global::CPE.Live.ExpressionPresetData.BlendShapeData> limitBlendShapeData;
	}
}
