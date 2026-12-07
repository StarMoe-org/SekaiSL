using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsOfflineEventListCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh eventNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh eventNameLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh eventPeriodText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh eventPeriodLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh requiredDurationText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh requiredDurationLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle toggle;

		private global::System.Action onSelect;

		private UIPartsOfflineEventListCellViewModel viewModel;

		public int? DataIndex
		{
			get
			{
				UIPartsOfflineEventListCellViewModel uIPartsOfflineEventListCellViewModel = viewModel;
				int? num;
				if (uIPartsOfflineEventListCellViewModel != null)
				{
					int listDataIndex = uIPartsOfflineEventListCellViewModel.ListDataIndex;
					num = null;
					num = listDataIndex;
				}
				else
				{
					num = null;
				}
				return num;
			}
		}

		public void Setup(UIPartsOfflineEventListCellViewModel viewModel)
		{
			this.viewModel = viewModel;
			UserOfflineEvent userOfflineEvent = viewModel.UserOfflineEvent;
			eventNameText.SetText(userOfflineEvent.name);
			eventPeriodText.SetText(viewModel.GetEntryEvaluationPeriodMessage());
			requiredDurationText.SetText(viewModel.GetRequiredMonthMessage());
			descriptionText.SetText(viewModel.GetDescriptionText());
			eventNameLabel.SetText(WordingManager.Get("WORD_EVENT"));
			eventPeriodLabel.SetText(WordingManager.Get("WORD_ENTRY_EVALUATION_PERIOD"));
			requiredDurationLabel.SetText(WordingManager.Get("WORD_REQUIRED_CONTINUOUS_PERIOD"));
			toggle.SetIsOnWithoutNotify(value: false);
		}

		public void SetSelectCallback(global::System.Action action)
		{
			onSelect = action;
		}

		public void SetIsOnWithoutNotify(bool isOn)
		{
			toggle.SetIsOnWithoutNotify(isOn);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnSelectToggle(bool enable)
		{
			onSelect?.Invoke();
		}
	}
}
