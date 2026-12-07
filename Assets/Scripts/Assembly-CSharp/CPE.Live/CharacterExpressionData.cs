using UnityEngine;

namespace CPE.Live
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "CharacterExpressionData", menuName = "ScriptableObjects/CharacterExpressionData")]
	public class CharacterExpressionData : global::UnityEngine.ScriptableObject
	{
		public ExpressionPresetData expressionPresetData;

		public ExpressionLimitData expressionLimitData;
	}
}
