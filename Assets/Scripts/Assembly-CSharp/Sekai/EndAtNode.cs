using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class EndAtNode : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh endAtTitle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh endAtText;

		public void UpdateView(long startAt, long progressEndAt, long closedAt)
		{
			bool flag = TimeUtility.IsWithinCurrentTime(startAt, progressEndAt);
			endAtTitle.SetWordingText((!flag) ? "WORD_REWARD_RECEIPT_DEADLINE" : "WORD_INSESSION");
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime((!flag) ? closedAt : progressEndAt);
			global::Sekai.UI.CustomTextMesh customTextMesh = endAtText;
			object[] array = new object[5] { dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, null };
			object obj = dateTime.Minute;
			if (obj != null)
			{
				array[4] = obj;
				customTextMesh.SetWordingText("MSG_DATE_LIMIT", array);
			}
			else
			{
				array[4] = obj;
				customTextMesh.SetWordingText("MSG_DATE_LIMIT", array);
			}
		}
	}
}
