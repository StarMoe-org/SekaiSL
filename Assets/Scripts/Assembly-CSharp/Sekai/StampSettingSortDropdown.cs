using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomDropdown))]
	public class StampSettingSortDropdown : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown dropdown;

		private static global::System.Collections.Generic.Dictionary<global::Sekai.StampUtility.StampSortMode, string> SortWordDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.StampUtility.StampSortMode, string> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.StampUtility.StampSortMode, string>();
				dictionary.Add(StampUtility.StampSortMode.Default, WordingManager.Get("WORD_DEFAULT"));
				dictionary.Add(StampUtility.StampSortMode.Get, WordingManager.Get("WORD_GET_ORDER"));
				return dictionary;
			}
		}

		public void Setup(StampUtility.StampSortMode defaultSortKey, global::System.Action<global::Sekai.StampUtility.StampSortMode> onCallback)
		{
			dropdown.onValueChanged.RemoveAllListeners();
			dropdown.ClearOptions();
			global::System.Collections.Generic.List<string> options = SortWordDictionary.Select((global::System.Collections.Generic.KeyValuePair<global::Sekai.StampUtility.StampSortMode, string> x) => x.Value).ToList();
			dropdown.AddOptions(options);
			dropdown.value = SortWordDictionary.ToList().FindIndex((global::System.Collections.Generic.KeyValuePair<global::Sekai.StampUtility.StampSortMode, string> x) => defaultSortKey == x.Key);
			dropdown.onValueChanged.AddListener((int x) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				onCallback?.Invoke((StampUtility.StampSortMode)x);
			});
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
