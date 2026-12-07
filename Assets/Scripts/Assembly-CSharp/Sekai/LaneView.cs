using UnityEngine;

namespace Sekai
{
	public class LaneView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer defaultLaneBase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer defaultLaneLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer defaultJudgeLine;

		public void Setup(LiveSettingData liveSetting)
		{
			global::UnityEngine.SpriteRenderer spriteRenderer = defaultLaneBase;
			float laneTransparent = liveSetting.LaneTransparent;
			spriteRenderer.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = laneTransparent
			};
			defaultLaneBase.enabled = laneTransparent > 0f;
			defaultLaneLine.enabled = true;
			defaultJudgeLine.enabled = true;
		}
	}
}
