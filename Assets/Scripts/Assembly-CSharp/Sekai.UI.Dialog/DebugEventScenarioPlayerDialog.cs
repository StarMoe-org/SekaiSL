using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI.Dialog
{
	public class DebugEventScenarioPlayerDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Dropdown eventDropDown;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Dropdown scenarioDropDown;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton sortOrderChangeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh buttonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh inputField;

		private global::System.Collections.Generic.List<global::Sekai.MasterEvent> masterEvents;

		private global::System.Collections.Generic.List<global::Sekai.MasterEvent> allMasterEvents;

		

		

		private bool isAscending = true;

		public void Setup()
		{
			masterEvents = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents().ToList();
			allMasterEvents = masterEvents;
			RefreshEventDropDown(masterEvents);
			inputField.onEndEdit.AddListener(FilterFreeWord);
			inputField.onSubmit.AddListener(FilterFreeWord);
			eventDropDown.onValueChanged.AddListener(OnSelectEventStory);
			sortOrderChangeButton.RemoveAllAndAddListener(() =>
			{
				bool flag = isAscending;
				global::System.Collections.Generic.List<global::Sekai.MasterEvent> source = masterEvents;
				global::Sekai.UI.CustomTextMesh customTextMesh;
				string value;
				if (flag)
				{
					masterEvents = source.OrderByDescending((global::Sekai.MasterEvent x) => x.startAt).ToList();
					customTextMesh = buttonText;
					isAscending = false;
					value = "降順";
				}
				else
				{
					masterEvents = source.OrderBy((global::Sekai.MasterEvent x) => x.startAt).ToList();
					customTextMesh = buttonText;
					isAscending = true;
					value = "昇順";
				}
				customTextMesh.SetText(value);
				RefreshEventDropDown(masterEvents);
			});
		}

		private void FilterFreeWord(string word)
		{
			masterEvents = allMasterEvents?.Where((global::Sekai.MasterEvent eventName) => eventName.name.Contains(word)).ToList();
			RefreshEventDropDown(masterEvents);
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			SetSelectedScenario();
			
			
		}

		private void RefreshEventDropDown(global::System.Collections.Generic.List<global::Sekai.MasterEvent> master)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UI.Dropdown.OptionData> options = eventDropDown.options;
			int count = options.Count;
			options.Clear();
			foreach (global::Sekai.MasterEvent item in master)
			{
				options.Add(new global::UnityEngine.UI.Dropdown.OptionData(item.name));
			}
			eventDropDown.RefreshShownValue();
			OnSelectEventStory(0);
		}

		

		private void OnSelectEventStory(int index)
		{
			global::Sekai.MasterEvent masterEvent = masterEvents[index];
			
			
		}

		private void SetSelectedScenario()
		{
			global::UnityEngine.UI.Dropdown dropdown = eventDropDown;
			global::UnityEngine.UI.Dropdown dropdown2 = scenarioDropDown;
			global::System.Collections.Generic.List<global::Sekai.MasterEvent> list = masterEvents;
			int value = dropdown.value;
			int value2 = dropdown2.value;
			global::Sekai.MasterEvent masterEvent = list[value];
			
			
			
			string assetbundleName = masterEvent.assetbundleName;
			
		}
	}
}
