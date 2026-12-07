using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveStageBadge : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			Image,
			Font
		}

		private const int STAGE_FIRST_START = 1;

		private const int STAGE_SECOND_START = 11;

		private const int STAGE_THIRD_START = 16;

		private const int STAGE_FOURTH_START = 21;

		private const string BG_NAME_BASE = "frame_stage_";

		private const string BG_NAME_SUFFIX_SMALL = "_small";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rankText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh exText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage bgSprite;

		public void Setup(int stageNo, bool isEx = false)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = rankText;
			int stage = stageNo;
			customTextMesh.text = stage.ToString();
			rankText.gameObject.SetActive(!isEx);
			exText.gameObject.SetActive(isEx);
			bgSprite.color = ColorUtility.GetChallengeStageColor(stage, isEx);
		}
	}
}
