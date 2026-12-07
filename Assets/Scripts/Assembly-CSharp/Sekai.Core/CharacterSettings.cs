using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class CharacterSettings : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class BlendShapeData
		{
			[global::UnityEngine.SerializeField]
			private string deformerName = "BS_eye";

			[global::UnityEngine.SerializeField]
			private string targetShapeName = "eye_close";

			public string DeformerName => deformerName;

			public string TargetShapeName => targetShapeName;

			public BlendShapeData(string deformerName, string targetShapeName)
			{
				this.deformerName = deformerName;
				this.targetShapeName = targetShapeName;
			}
		}

		[global::UnityEngine.SerializeField]
		private BlendShapeData[] leftCloseEyeBlendShapes = new BlendShapeData[2]
		{
			new BlendShapeData("BS_eye", "eye_close"),
			new BlendShapeData("BS_eye", "eye_wink_L")
		};

		[global::UnityEngine.SerializeField]
		private BlendShapeData[] rightCloseEyeBlendShapes;

		public BlendShapeData[] LeftCloseEyeBlendShapeNames => leftCloseEyeBlendShapes;

		public BlendShapeData[] RightCloseEyeBlendShapeNames => rightCloseEyeBlendShapes;

		public CharacterSettings()
		{
			BlendShapeData[] array = new BlendShapeData[2]
			{
				new BlendShapeData("BS_eye", "eye_close"),
				null
			};
			BlendShapeData blendShapeData = new BlendShapeData("BS_eye", "eye_wink_R");
			if (blendShapeData != null)
			{
				array[1] = blendShapeData;
				rightCloseEyeBlendShapes = array;
			}
			else
			{
				array[1] = blendShapeData;
				rightCloseEyeBlendShapes = array;
			}
		}
	}
}
