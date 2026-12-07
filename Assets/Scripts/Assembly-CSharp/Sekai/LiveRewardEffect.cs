using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveRewardEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image2;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		public void SetUp(string rankText = "c")
		{
			if (image1 != null && image2 != null)
			{
				image1.SpriteName = "icon_" + rankText + "scoreAchievement";
				image2.SpriteName = "icon_" + rankText + "scoreAchievement";
			}
		}

		public void Play()
		{
			gameObject.SetActive(value: true);
			global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(this, Remove, currentAnimatorStateInfo.length);
		}

		public void Remove()
		{
			gameObject.SetActive(value: false);
		}
	}
}
