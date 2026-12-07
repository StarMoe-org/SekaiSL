using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TeamInfoView : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_WIN_COUNT_VIEW = 99;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage teamIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh partyNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject winCountRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh winCount;

		public float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public void Refresh(int eventId, int teamId, string partyName, int winCount)
		{
			teamIconImage.texture = EventUtility.GetTeamFlagTexture(eventId, teamId, out var _);
			partyNameText.text = partyName;
			winCountRoot.SetActive(winCount > 1);
			this.winCount.SetText(((winCount >= 99) ? 99 : winCount).ToString());
		}
	}
}
