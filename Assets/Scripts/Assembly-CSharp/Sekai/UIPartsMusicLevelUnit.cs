using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicLevelUnit : global::UnityEngine.MonoBehaviour
	{
		public enum CellSize
		{
			SizeM,
			SizeL
		}

		[global::UnityEngine.SerializeField]
		private UIPartsMusicDifficultyLabel uiPartsMusicDifficulty;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh levelText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject dotObj;

		private global::System.Collections.Generic.Dictionary<global::Sekai.UIPartsMusicLevelUnit.CellSize, float> cellSizeX = new global::System.Collections.Generic.Dictionary<global::Sekai.UIPartsMusicLevelUnit.CellSize, float>
		{
			{
				CellSize.SizeM,
				160f
			},
			{
				CellSize.SizeL,
				190f
			}
		};

		public void Setup(MusicDifficulty difficulty, int musicLevel, int cellNum)
		{
			global::UnityEngine.RectTransform component = transform.GetComponent<global::UnityEngine.RectTransform>();
			float x = cellSizeX[(CellSize)(((cellNum < 6) ? 1 : 0) & 1)];
			global::UnityEngine.Vector2 sizeDelta = component.sizeDelta;
			component.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = sizeDelta.y
			};
			global::UnityEngine.RectTransform component2 = uiPartsMusicDifficulty.GetComponent<global::UnityEngine.RectTransform>();
			float x2 = cellSizeX[(CellSize)(((cellNum < 6) ? 1 : 0) & 1)];
			global::UnityEngine.Vector2 sizeDelta2 = component2.sizeDelta;
			component2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x2,
				y = sizeDelta2.y
			};
			if (difficulty == MusicDifficulty.append)
			{
				global::UnityEngine.Vector2 sizeDelta3 = component.sizeDelta;
				component.sizeDelta = new global::UnityEngine.Vector2
				{
					x = 200f,
					y = sizeDelta3.y
				};
			}
			uiPartsMusicDifficulty.Setup(difficulty);
			dotObj.SetActive(difficulty == MusicDifficulty.append);
			levelText.text = string.Concat(str1: ((int)musicLevel).ToString(), str0: (difficulty != MusicDifficulty.append) ? "" : "<size=20>APD</size>");
		}
	}
}
