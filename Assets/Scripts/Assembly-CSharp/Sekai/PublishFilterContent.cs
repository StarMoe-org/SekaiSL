using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PublishFilterContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup publishedToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown adDropdown;

		private PublishedFilteredData filteredData;

		public PublishedFilteredData FilteredData
		{
			get
			{
				PublishedFilteredData publishedFilteredData = filteredData;
				long num = ((publishedFilteredData.Type != PublishedFilteredData.FilteredType.AD) ? 0L : adDropdown.value);
				publishedFilteredData.PublishedAd = publishedFilteredData.PublishedAdList[(nint)num];
				return publishedFilteredData;
			}
		}

		public void Setup(PublishedFilteredData filteredData)
		{
			this.filteredData = new PublishedFilteredData();
			this.filteredData.PublishedAdList = filteredData.PublishedAdList;
			this.filteredData.PublishedAd = filteredData.PublishedAd;
			publishedToggleGroup.OnSelectedIndexChanged = SetFilter;
			publishedToggleGroup.SelectedIndex = (int)filteredData.Type;
			this.filteredData.Type = filteredData.Type;
			SetupAdDropdown();
		}

		private void SetFilter(int index)
		{
			filteredData.Type = (PublishedFilteredData.FilteredType)index;
		}

		private void SetupAdDropdown()
		{
			adDropdown.ClearOptions();
			PublishedFilteredData publishedFilteredData = filteredData;
			adDropdown.AddOptions(publishedFilteredData.PublishedAdStringList);
			PublishedFilteredData publishedFilteredData2 = filteredData;
			adDropdown.value = publishedFilteredData2.GetPublishedAdIndex();
			adDropdown.onValueChanged.RemoveAllListeners();
			adDropdown.onValueChanged.AddListener((int _) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			});
		}
	}
}
