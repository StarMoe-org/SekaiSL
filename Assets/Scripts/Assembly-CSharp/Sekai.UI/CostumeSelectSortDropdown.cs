using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(CustomDropdown))]
	public class CostumeSelectSortDropdown : global::UnityEngine.MonoBehaviour
	{
		public enum CostumeSortKey
		{
			Default,
			Get,
			Rarity
		}

		[global::UnityEngine.SerializeField]
		private CustomDropdown dropdown;

		private static global::System.Collections.Generic.Dictionary<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey, string> SortWordDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey, string> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey, string>();
				dictionary.Add(CostumeSortKey.Default, global::Sekai.WordingManager.Get("WORD_DEFAULT"));
				dictionary.Add(CostumeSortKey.Get, global::Sekai.WordingManager.Get("WORD_GET_ORDER"));
				dictionary.Add(CostumeSortKey.Rarity, global::Sekai.WordingManager.Get("WORD_RARITY"));
				return dictionary;
			}
		}

		public CostumeSortKey SortKey { get; private set; }

		public void Setup(CostumeSortKey sortKey, global::System.Action<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey> onCallback)
		{
			dropdown.onValueChanged.RemoveAllListeners();
			CostumeSortKey costumeSortKey = sortKey;
			CustomDropdown customDropdown = dropdown;
			SortKey = costumeSortKey;
			customDropdown.ClearOptions();
			global::System.Collections.Generic.List<string> options = SortWordDictionary.Select((global::System.Collections.Generic.KeyValuePair<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey, string> x) => x.Value).ToList();
			dropdown.AddOptions(options);
			dropdown.value = SortWordDictionary.ToList().FindIndex((global::System.Collections.Generic.KeyValuePair<global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey, string> x) => sortKey == x.Key);
			dropdown.onValueChanged.AddListener((int x) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				onCallback?.Invoke((CostumeSortKey)x);
			});
		}
	}
}
