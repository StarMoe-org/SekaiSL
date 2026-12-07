using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class MusicSelectFilterDialog : MusicSelectFilterSortDialogBase
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("filterGroup")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup clearFilterGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] mvFilterTypeCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup musicFilterGroup;

		protected override void Awake()
		{
			base.Awake();
			clearFilterGroup.OnSelectedIndexChanged = OnClearFilterSelectedIndexChanged;
			musicFilterGroup.OnSelectedIndexChanged = OnMusicFilterSelectedIndexChanged;
		}

		public void Setup(MusicSelectSortFilterData filterData)
		{
			MusicSelectClearFilterType clearFilterType = filterData.ClearFilterType;
			data.ClearFilterType = clearFilterType;
			MusicSelectMusicFilterType musicFilterType = filterData.MusicFilterType;
			data.MusicFilterType = musicFilterType;
			MusicSelectMVFilterType[] unCheckedFilterMVTypes = filterData.UnCheckedFilterMVTypes;
			data.UnCheckedFilterMVTypes = unCheckedFilterMVTypes;
			SetupExistCustomScoreToggle(filterData.EnableExistCustomMusicScoreFilter);
			SetupMVFilterType();
			StartCoroutine(InitializeComponent());
		}

		private void SetupExistCustomScoreToggle(bool enable)
		{
			global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup = musicFilterGroup;
			if (enable)
			{
				customIndexToggleGroup.EnableToggle(3);
			}
			else
			{
				customIndexToggleGroup.DisableToggle(3);
			}
		}

		public void Setup(SettingData settingData)
		{
			data = settingData;
			SetupMVFilterType();
			StartCoroutine(InitializeComponent());
		}

		private global::System.Collections.IEnumerator InitializeComponent()
		{
			MusicSelectFilterDialog musicSelectFilterDialog = this;
			musicSelectFilterDialog.clearFilterGroup.SelectedIndex = (int)((SettingData)musicSelectFilterDialog.data).ClearFilterType;
			musicSelectFilterDialog.musicFilterGroup.SelectedIndex = (int)((SettingData)musicSelectFilterDialog.data).MusicFilterType;
			yield return null;
		}

		protected override void OnClickOK()
		{
			MusicSelectMVFilterType[] unCheckedMVTypes = GetUnCheckedMVTypes();
			data.UnCheckedFilterMVTypes = unCheckedMVTypes;
			base.OnClickOK();
		}

		private void OnClearFilterSelectedIndexChanged(int index)
		{
			data.ClearFilterType = (MusicSelectClearFilterType)index;
		}

		private void OnMusicFilterSelectedIndexChanged(int index)
		{
			data.MusicFilterType = (MusicSelectMusicFilterType)index;
		}

		private MusicSelectMVFilterType[] GetUnCheckedMVTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicSelectMVFilterType> list = new global::System.Collections.Generic.List<global::Sekai.MusicSelectMVFilterType>();
			UIPartsCheckBox[] array = mvFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (!array[(nint)num2].Check)
				{
					list.Add((MusicSelectMVFilterType)num);
					array = mvFilterTypeCheckBoxes;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}

		private void SetupMVFilterType()
		{
			int i = 0;
			UIPartsCheckBox[] array = mvFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				MusicSelectMVFilterType[] unCheckedFilterMVTypes = ((SettingData)data).UnCheckedFilterMVTypes;
				array[(nint)num2].Check = unCheckedFilterMVTypes.ToList().All((MusicSelectMVFilterType type) => i != (int)type);
				int num4 = i;
				i = num4 + 1;
				array = mvFilterTypeCheckBoxes;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
