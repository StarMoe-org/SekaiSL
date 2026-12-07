using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHighScoreBadge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _highScoreText;

		public void Setup(int highScore)
		{
			_highScoreText.SetText(((int)highScore).ToString());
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
