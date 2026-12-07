using System;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class InputTimeEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage noteFrame;

		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI timeText;

		[global::UnityEngine.SerializeField]
		private float lifeTime = 1f;

		private global::DG.Tweening.Tweener tweener;

		public float inputTime { get; private set; }

		public global::Sekai.UI.CustomImage NoteFrame => noteFrame;

		public void SetEffect(float inputTime, float judgeTime)
		{
			global::TMPro.TextMeshProUGUI textMeshProUGUI = timeText;
			this.inputTime = inputTime;
			float num3;
			if (!(judgeTime / (1f / 60f) * 10f >= 0f))
			{
				if ((((double)(judgeTime / (1f / 60f) * 10f) != global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)) ? ((double)(judgeTime / (1f / 60f) * 10f) - global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)) : (((double)(judgeTime / (1f / 60f) * 10f) == 0.0) ? ((double)(judgeTime / (1f / 60f) * 10f)) : ((!((double)(judgeTime / (1f / 60f) * 10f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num = -1f;
					double num2 = global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f) + num) : ((float)global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)));
				}
				else
				{
					num3 = (float)global::System.Math.Ceiling(judgeTime / (1f / 60f) * 10f + -0.5f);
				}
			}
			else if ((((double)(judgeTime / (1f / 60f) * 10f) != global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)) ? ((double)(judgeTime / (1f / 60f) * 10f) - global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)) : (((double)(judgeTime / (1f / 60f) * 10f) == 0.0) ? ((double)(judgeTime / (1f / 60f) * 10f)) : ((!((double)(judgeTime / (1f / 60f) * 10f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num = 1f;
				double num4 = global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f) + num) : ((float)global::System.Math.Truncate(judgeTime / (1f / 60f) * 10f)));
			}
			else
			{
				num3 = (float)global::System.Math.Floor(judgeTime / (1f / 60f) * 10f + 0.5f);
			}
			textMeshProUGUI.text = $"{num3 / 10f:0.0#}";
			tweener.SafeKill(callOnComplete: true);
			gameObject.SetActive(value: true);
			gameObject.transform.SetAsLastSibling();
			(global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription) previewJudgeResult = global::Sekai.Live.LiveConfig.GetPreviewJudgeResult(judgeTime);
			if ((uint)(previewJudgeResult.Item1 + -7) <= 1u)
			{
				noteFrame.color = ColorUtility.WHITE_ALPHA_1;
			}
			else if (previewJudgeResult.Item2 != global::Sekai.Live.NoteResultDescription.Late)
			{
				if (previewJudgeResult.Item2 == global::Sekai.Live.NoteResultDescription.Fast)
				{
					noteFrame.color = ColorUtility.COLOR_FAST;
				}
			}
			else
			{
				noteFrame.color = ColorUtility.COLOR_LATE;
			}
			tweener = noteFrame.DOFade(0f, lifeTime).OnKill(() =>
			{
				gameObject.SetActive(value: false);
			});
		}

		private void OnDisable()
		{
			tweener.SafeKill(callOnComplete: true);
		}
	}
}
