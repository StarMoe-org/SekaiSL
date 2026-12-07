using System;
using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class StoryReadConfirmDialog : Common1ButtonDialog
	{
		public enum ConfirmResult
		{
			None,
			Cancel,
			WithoutVoice,
			WithVoice
		}

		private const float ACTIVE_CHARACTER_GROUP_VOICE_INFO_WIDTH = 1040f;

		private const float NON_ACTIVE_CHARACTER_GROUP_VOICE_INFO_WIDTH = 560f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh noneVoiceSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh existVoiceSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh warningText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton noneVoiceButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton existVoiceButton;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox checkbox;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject consecutiveCheckBoxRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterRootObject;

		[global::UnityEngine.SerializeField]
		private DialogSetting setting;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _voiceInfoRoot;

		private global::System.Threading.CancellationTokenSource cancellationTokenSource;

		public bool EnableConsecutivePlayStory;

		private ConfirmResult _confirmResult;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryReadConfirmDialog.ConfirmResult> SetupAsync(StoryType storyType, int episodeId, string scenarioId, string scenarioBundleName, string voiceBundleName, bool isUseConsecutiveScenario)
		{
			long noneVoiceSize = 0L;
			long existVoiceSize = 0L;
			ConfirmResult result;
			{
				DestroyMyself();
			}
			result = ConfirmResult.Cancel;
			return result;
		}

		protected override void OnClosed()
		{
			
		}

		private void SetupCore(long noneVoiceSize, long existVoiceSize)
		{
			_confirmResult = ConfirmResult.None;
			global::System.Delegate obj = global::System.Delegate.Combine(onClickOK, (global::System.Action)(() =>
			{
				_confirmResult = ConfirmResult.Cancel;
			}));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onClickOK = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onClickOK = null;
			}
			if (noneVoiceSize != 0L)
			{
				double num = global::System.Math.Round(global::System.Math.Ceiling((double)noneVoiceSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
				global::Sekai.UI.CustomTextMesh customTextMesh = noneVoiceSizeText;
				object[] array = new object[1];
				object obj2 = num;
				if (obj2 != null)
				{
					array[0] = obj2;
					customTextMesh.SetWordingText("MSG_AROUND_MB", array);
				}
				else
				{
					array[0] = obj2;
					customTextMesh.SetWordingText("MSG_AROUND_MB", array);
				}
			}
			else
			{
				noneVoiceSizeText.SetWordingText("MSG_NONE_DOWNLOAD");
			}
			if (existVoiceSize > 0L)
			{
				double num2 = global::System.Math.Round(global::System.Math.Ceiling((double)existVoiceSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
				global::Sekai.UI.CustomTextMesh customTextMesh2 = existVoiceSizeText;
				object[] array2 = new object[1];
				object obj3 = num2;
				if (obj3 != null)
				{
					array2[0] = obj3;
					customTextMesh2.SetWordingText("MSG_AROUND_MB", array2);
				}
				else
				{
					array2[0] = obj3;
					customTextMesh2.SetWordingText("MSG_AROUND_MB", array2);
				}
			}
			else
			{
				existVoiceSizeText.SetWordingText("MSG_NONE_DOWNLOAD");
			}
			noneVoiceButton.RemoveAllAndAddListener(OnClickNoneVoiceRead);
			existVoiceButton.RemoveAllAndAddListener(OnClickExistVoiceRead);
			checkbox.OnCheckValueChanged = (bool ckeck) =>
			{
				EnableConsecutivePlayStory = ckeck;
			};
		}

		private void SetContentSize(bool showsCharacters)
		{
			setting.SetSize((!showsCharacters) ? DialogSize.Medium : DialogSize.Large);
			contentLayoutGroup.padding.top = ((!showsCharacters) ? (-12) : 24);
			contentLayoutGroup.spacing = ((!showsCharacters) ? 48f : 64f);
		}

		private void SetVoiceInfoSize(bool showsCharacters)
		{
			global::UnityEngine.Vector2 sizeDelta = _voiceInfoRoot.sizeDelta;
			_voiceInfoRoot.sizeDelta = new global::UnityEngine.Vector2
			{
				x = ((!showsCharacters) ? 560f : 1040f),
				y = sizeDelta.y
			};
		}

		private void OnClickNoneVoiceRead()
		{
			_confirmResult = ConfirmResult.WithoutVoice;
			Close();
		}

		private void OnClickExistVoiceRead()
		{
			_confirmResult = ConfirmResult.WithVoice;
			Close();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		protected override void CloseAnimation()
		{
			base.CloseAnimation();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				global::System.Threading.CancellationTokenSource cancellationTokenSource2 = this.cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					this.cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			this.cancellationTokenSource = null;
		}
	}
}
