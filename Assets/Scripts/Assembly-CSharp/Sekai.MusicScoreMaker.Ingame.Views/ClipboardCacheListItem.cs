using System;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ClipboardCacheListItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _pasteButton;

		[global::UnityEngine.SerializeField]
		private ClipboardCachePreview _preview;

		private global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData _cacheData;

		private global::System.Action<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData, bool> _onPasteCallback;

		private bool _isFlipHorizontal;

		public void Setup(global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cacheData, global::System.Action<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData, bool> onPaste)
		{
			_cacheData = cacheData;
			_onPasteCallback = onPaste;
			_isFlipHorizontal = false;
			UpdateDisplay();
			_pasteButton.RemoveAllAndAddListener(OnPasteButtonClicked);
		}

		public void SetFlipHorizontal(bool isFlipHorizontal)
		{
			_isFlipHorizontal = isFlipHorizontal;
			UpdateDisplay();
		}

		private void UpdateDisplay()
		{
			if (_cacheData != null && _preview != null)
			{
				_preview.UpdatePreview(_cacheData, _isFlipHorizontal);
			}
		}

		private void OnPasteButtonClicked()
		{
			global::System.Action<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData, bool> onPasteCallback = _onPasteCallback;
			if (onPasteCallback != null)
			{
				onPasteCallback(arg1: _cacheData, arg2: _isFlipHorizontal);
			}
		}
	}
}
