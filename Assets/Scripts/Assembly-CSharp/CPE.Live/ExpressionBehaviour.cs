using System;
using UnityEngine;
using UnityEngine.Playables;

namespace CPE.Live
{
	[global::System.SerializableAttribute]
	public class ExpressionBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CharacterExpressionData characterExpressionData;

		public CharacterExpressionData CharacterExpressionPresetData
		{
			get
			{
				return characterExpressionData;
			}
			set
			{
				characterExpressionData = value;
			}
		}
	}
}
