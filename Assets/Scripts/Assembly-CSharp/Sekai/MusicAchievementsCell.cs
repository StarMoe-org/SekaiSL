using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class MusicAchievementsCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject clearIconObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject nonClearIconObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh comboContText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh comboWordText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		private bool isAnimationPlaying;

		private int resourceBoxId;

		public bool IsOpen { get; set; }

		private void Awake()
		{
			button.RemoveAllAndAddListener(ClickCell);
		}

		public void Setup(string text, bool isOpen, int rId)
		{
			if (!isAnimationPlaying)
			{
				animator.enabled = false;
			}
			global::Sekai.UI.CustomTextMesh customTextMesh = comboContText;
			IsOpen = isOpen;
			resourceBoxId = rId;
			customTextMesh.SetText(text);
			global::UnityEngine.Color color = PaletteUtility.GetColor((!isOpen) ? global::uPalette.Generated.ColorEntry.base_gr : global::uPalette.Generated.ColorEntry.text_pk);
			comboContText.color = color;
			comboWordText.color = color;
			if (clearIconObj != null && nonClearIconObj != null)
			{
				clearIconObj.SetActive(isOpen);
				nonClearIconObj.SetActive(!isOpen);
			}
		}

		public void Setup(bool isOpen, int rId)
		{
			if (!isAnimationPlaying)
			{
				animator.enabled = false;
			}
			global::UnityEngine.GameObject gameObject = clearIconObj;
			IsOpen = isOpen;
			resourceBoxId = rId;
			gameObject.SetActive(isOpen);
			nonClearIconObj.SetActive(!isOpen);
		}

		public void ClickCell()
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> resourcesByViewType = global::Sekai.Utility.ResourceBoxUtility.GetResourcesByViewType(resourceBoxId, "music_achievement");
			ScreenManager.Instance.Show1ButtonDialog<MusicRewardDialog>(DialogType.MusicRewardDialog, null, DisplayLayerType.Layer_Overlay).Setup(resourcesByViewType);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimation(global::System.Threading.CancellationToken ct)
		{
			animator.enabled = true;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_RESULT_ACHIEVEMENT");
			isAnimationPlaying = true;
			await animator.PlayAsync("Achieved", ct, skipAnimationOnCancel: true);
			isAnimationPlaying = false;
		}
	}
}
