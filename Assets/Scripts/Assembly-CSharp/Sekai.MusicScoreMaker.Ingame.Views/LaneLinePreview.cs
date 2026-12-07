using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class LaneLinePreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _laneLines;

		private global::UnityEngine.RectTransform _rectTransform;

		public void Setup()
		{
			if (_rectTransform is null)
			{
				_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			}
		}

		public void UpdateView(float scale, float centerX)
		{
			global::UnityEngine.Rect rect = _rectTransform.rect;
			int num = 0;
			long num2 = 0L;
			while (num <= global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount)
			{
				int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
				global::UnityEngine.Transform transform = _laneLines[(nint)num2].transform;
				global::UnityEngine.Vector3 localPosition = _rectTransform.localPosition;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = rect.width * scale * ((float)num + (float)laneCount * -0.5f) / (float)laneCount + centerX,
					y = localPosition.y
				};
				num2 = (uint)(num + 1);
				num++;
			}
		}
	}
}
