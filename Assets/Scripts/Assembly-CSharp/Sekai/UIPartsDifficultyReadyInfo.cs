using System;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsDifficultyReadyInfo : global::UnityEngine.MonoBehaviour
	{
		public enum ReadyType
		{
			Preparation,
			Ready,
			Wait,
			None
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _readyText;

		private ReadyType _readyType = ReadyType.None;

		public void Setup(ReadyType ready)
		{
			if (_readyType == ready)
			{
				return;
			}
			string text = default;
			string text2;
			global::System.Exception ex3;
			try
			{
				_readyType = ready;
				string empty = string.Empty;
				switch (ready)
				{
				case ReadyType.Preparation:
				{
					text = empty;
					text2 = WordingManager.Get("WORD_PREPARING");
					global::Sekai.UI.CustomImage baseImage3 = _baseImage;
					text = text2;
					global::UnityEngine.Color color3 = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_gr);
					text = text2;
					text = text2;
					baseImage3.color = color3;
					text = text2;
					TweenScale component3 = GetComponent<TweenScale>();
					text = text2;
					text = text2;
					component3.Play(TweenBase.PlayDirection.Forward);
					break;
				}
				default:
				{
					text = empty;
					text = empty;
					object actualValue = ready;
					text = empty;
					text = empty;
					text = empty;
					text = empty;
					global::System.ArgumentOutOfRangeException ex = new global::System.ArgumentOutOfRangeException("ReadyType", actualValue, null);
					text = empty;
					text = empty;
					throw ex;
				}
				case ReadyType.Ready:
				{
					text = empty;
					text2 = WordingManager.Get("WORD_MATCHING_READY");
					global::Sekai.UI.CustomImage baseImage2 = _baseImage;
					text = text2;
					global::UnityEngine.Color color2 = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_pk);
					text = text2;
					text = text2;
					baseImage2.color = color2;
					text = text2;
					TweenScale component2 = GetComponent<TweenScale>();
					text = text2;
					text = text2;
					component2.Play(TweenBase.PlayDirection.Forward);
					break;
				}
				case ReadyType.Wait:
				{
					text = empty;
					text2 = WordingManager.Get("WORD_WAITING");
					global::Sekai.UI.CustomImage baseImage = _baseImage;
					text = text2;
					global::UnityEngine.Color color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_pk);
					text = text2;
					text = text2;
					baseImage.color = color;
					text = text2;
					TweenScale component = GetComponent<TweenScale>();
					text = text2;
					text = text2;
					component.Play(TweenBase.PlayDirection.Forward);
					break;
				}
				}
			}
			catch (global::System.Exception exception)
			{
				try
				{
					global::CP.LogUtility.LogException(exception);
				}
				catch (global::System.Exception ex2)
				{
					ex3 = ex2;
					text2 = text;
					goto IL_02e5;
				}
				text2 = text;
				ex3 = null;
				goto IL_02e5;
			}
			ex3 = null;
			IL_02e5:
			_readyText.SetText(text2);
			if (ex3 == null)
			{
				return;
			}
			throw ex3;
		}

		public void Show()
		{
			_baseImage.SetActive(active: true);
		}

		public void Hide()
		{
			_baseImage.SetActive(active: false);
		}
	}
}
