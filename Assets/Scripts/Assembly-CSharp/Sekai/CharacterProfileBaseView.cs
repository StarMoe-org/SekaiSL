using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CharacterProfileBaseView : global::UnityEngine.MonoBehaviour
	{
		private static readonly float BaseAlpha = 0.6f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic[] _baseGraphics;

		public void Setup(int characterId)
		{
			global::UnityEngine.Color characterColor = ColorUtility.GetCharacterColor(characterId);
			_baseGraphics.ForEach((global::UnityEngine.UI.Graphic x, int _) =>
			{
				x.color = characterColor;
				x.SetOpacity(BaseAlpha);
			});
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
