using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PlayerFrameSelectedPartsVisibleItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _partsNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		private int _partsIndex;

		public void Setup(int partsIndex, global::System.Action<int> onClick)
		{
			_partsIndex = partsIndex;
			_partsNameText.SetWordingText("WORD_PLAYER_FRAME_PART", _partsIndex + 1);
			_button.RemoveAllAndAddListener(() =>
			{
				onClick?.Invoke(_partsIndex);
			});
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}
	}
}
