using System.Collections;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSelectSortDialog : MusicSelectFilterSortDialogBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup sortGroup;

		protected override void Awake()
		{
			base.Awake();
			sortGroup.OnSelectedIndexChanged = OnSortSelectedIndexChanged;
		}

		public void Setup(MusicSelectSortType sortType)
		{
			data.SortType = sortType;
			StartCoroutine(InitializeComponent());
		}

		public void Setup(SettingData settingData)
		{
			data = settingData;
			StartCoroutine(InitializeComponent());
		}

		private global::System.Collections.IEnumerator InitializeComponent()
		{
			MusicSelectSortDialog musicSelectSortDialog = this;
			musicSelectSortDialog.sortGroup.SelectedIndex = (int)((SettingData)musicSelectSortDialog.data).SortType;
			yield return null;
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
		}

		private void OnSortSelectedIndexChanged(int index)
		{
			switch (sortGroup.SelectedToggle.name)
			{
			case "ReleaseDate":
				data.SortType = MusicSelectSortType.ReleaseDate;
				break;
			case "AlphabeticalOrder":
				data.SortType = MusicSelectSortType.AlphabeticalOrder;
				break;
			case "MusicLevel":
				data.SortType = MusicSelectSortType.MusicLevel;
				break;
			default:
				data.SortType = MusicSelectSortType.Default;
				break;
			case "HighScore":
				data.SortType = MusicSelectSortType.HighScore;
				break;
			case "Default":
				data.SortType = MusicSelectSortType.Default;
				break;
			}
		}
	}
}
