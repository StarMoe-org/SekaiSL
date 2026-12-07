using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BondsHonorRaityAndSizeSelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle fullSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle miniSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject toggleRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorCharacterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorWordsRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorFrameRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsBondsHonorSettingCharacter uiPartsBondsHonorSettingCharacterPrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingWord uiPartsHonorSettingWordPrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingFrame uiPartsHonorSettingFramePrefab;

		private int bondsGroupId;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsBondsHonorSettingCharacter> characterList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> wordList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingFrame> frameList;

		public global::System.Action<global::Sekai.BondsUtility.BondsHonorStruct> OnSelected { get; set; }

		

		protected override void Awake()
		{
			base.Awake();
			fullSizeToggle.isOn = true;
			miniSizeToggle.isOn = false;
			fullSizeToggle.enabled = false;
			miniSizeToggle.enabled = true;
			fullSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(fullSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
			miniSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(miniSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
		}

		private void ChangeToggle()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsBondsHonorSettingCharacter> list = characterList;
			for (int num = 0; num < list.Count; num++)
			{
				UIPartsBondsHonorSettingCharacter uIPartsBondsHonorSettingCharacter = list[num];
				bool isSelected = uIPartsBondsHonorSettingCharacter.IsSelected;
				bool isOn = fullSizeToggle.isOn;
				
				uIPartsBondsHonorSettingCharacter.IsSelected = isSelected;
				list = characterList;
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingFrame> list2 = frameList;
			int num2 = 0;
			
			while (num2 < list2.Count)
			{
				UIPartsHonorSettingFrame uIPartsHonorSettingFrame = list2[num2];
				bool isSelected2 = uIPartsHonorSettingFrame.IsSelected;
				
				uIPartsHonorSettingFrame.IsSelected = isSelected2;
				if (uIPartsHonorSettingFrame.IsSelected)
				{
					
				}
				list2 = frameList;
				num2++;
			}
			honorWordsRoot.gameObject.SetActive(fullSizeToggle.isOn);
			if (fullSizeToggle.isOn)
			{
				global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> list3 = wordList;
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					UIPartsHonorSettingWord uIPartsHonorSettingWord = list3[num3];
					bool isSelected3 = uIPartsHonorSettingWord.IsSelected;
					
					uIPartsHonorSettingWord.IsSelected = isSelected3;
					list3 = wordList;
				}
			}
		}

		private void OnToggleValueChanged(global::Sekai.UI.CustomToggle toggle, bool value)
		{
			toggle.enabled = !value;
			global::Sekai.UI.CustomToggle customToggle;
			if (toggle == fullSizeToggle)
			{
				miniSizeToggle.isOn = !value;
				customToggle = miniSizeToggle;
			}
			else
			{
				if (!(toggle == miniSizeToggle))
				{
					return;
				}
				fullSizeToggle.isOn = !value;
				customToggle = fullSizeToggle;
			}
			customToggle.enabled = value;
		}

		

		private void OnClickBondsHonor(UIPartsHonorSettingFrame obj)
		{
			frameList.ForEach((UIPartsHonorSettingFrame x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
			UIPartsHonorSettingFrame uIPartsHonorSettingFrame = frameList.First((UIPartsHonorSettingFrame v) => v.IsSelected);
			global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> list = wordList;
			MasterBondsHonor bondsHonor = uIPartsHonorSettingFrame.bondsHonor;
			foreach (UIPartsHonorSettingWord item in list)
			{
				
			}
		}

		private void OnClickSettingCharacter(UIPartsBondsHonorSettingCharacter obj)
		{
			characterList.ForEach((UIPartsBondsHonorSettingCharacter x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		private void OnClickSettingWord(UIPartsHonorSettingWord obj)
		{
			wordList.ForEach((UIPartsHonorSettingWord x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		public void ChangeDecideButtonSE(string seName)
		{
			positiveButton.ChangeOtherSE(seName);
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			
			MasterBondsHonorWord bondsHonorWord = wordList.First((UIPartsHonorSettingWord v) => v.IsSelected).bondsHonorWord;
			MasterBondsHonor bondsHonor = frameList.First((UIPartsHonorSettingFrame v) => v.IsSelected).bondsHonor;
			UserBondsHonor bondHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(bondsHonor.id);
			global::Sekai.UI.CustomToggle customToggle = fullSizeToggle;
			int id = bondsHonor.id;
			int level = bondHonor.level;
			int id2 = bondsHonorWord.id;
			bool isOn = customToggle.isOn;
			
		}
	}
}
