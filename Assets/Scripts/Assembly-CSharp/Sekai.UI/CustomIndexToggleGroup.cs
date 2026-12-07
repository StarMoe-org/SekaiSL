using System;
using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class CustomIndexToggleGroup : global::UnityEngine.UI.ToggleGroup
	{
		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> indexToggles = new global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>();

		[global::UnityEngine.SerializeField]
		private bool selectedOnAwake;

		protected int selectedIndex;

		protected CustomToggle selectToggle;

		protected bool initializing;

		public global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> IndexToggles => indexToggles;

		public int SelectedIndex
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> list = indexToggles;
				int num = 0;
				while (true)
				{
					if (num < list.Count)
					{
						if (list[num].isOn)
						{
							break;
						}
						list = indexToggles;
						num++;
						continue;
					}
					num = 0;
					break;
				}
				return num;
			}
			set
			{
				if ((uint)value >> 31 << 31 == 0)
				{
					global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> list = indexToggles;
					int count = list.Count;
					if (count > value)
					{
						if (count < 1)
						{
							return;
						}
						int num = 0;
						while (true)
						{
							list[num].isOn = value == num;
							list = indexToggles;
							if (num + 1 >= list.Count)
							{
								break;
							}
							num++;
						}
						return;
					}
				}
				global::CP.LogUtility.LogError($"不明なToggleIndex : {value}");
			}
		}

		public CustomToggle SelectedToggle => selectToggle;

		public global::System.Action<int> OnSelectedIndexChanged { get; set; }

		public void SetSelectedIndexWithoutNotify(int value)
		{
			if ((uint)value >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> list = indexToggles;
				int count = list.Count;
				if (count > value)
				{
					selectedIndex = value;
					if (count < 1)
					{
						return;
					}
					int num = 0;
					while (true)
					{
						list[num].SetIsOnWithoutNotify(num == selectedIndex);
						list = indexToggles;
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
					return;
				}
			}
			global::CP.LogUtility.LogError($"不明なToggleIndex : {value}");
		}

		protected override void Awake()
		{
			CollectToggles(selectedOnAwake);
		}

		[global::System.ObsoleteAttribute("廃止予定 SelectedIndexを使用してください")]
		public void InitializeSelectIndex(int index, bool callSelectedEvent = true)
		{
			initializing = true;
			SelectedIndex = index;
			if (callSelectedEvent)
			{
				global::System.Action<int> action = OnSelectedIndexChanged;
				if (action == null)
				{
					initializing = false;
					return;
				}
				action(SelectedIndex);
			}
			initializing = false;
		}

		public void CollectToggles(bool selectedOnAwake)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> list = indexToggles;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].isOn = selectedOnAwake && num == SelectedIndex;
				indexToggles[num].group = this;
				indexToggles[num].onValueChanged.AddListener(OnChanged);
				list = indexToggles;
			}
		}

		private void OnChanged(bool isOn)
		{
			if (!isOn)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> list = indexToggles;
			selectedIndex = 0;
			int num = 0;
			while (num < list.Count)
			{
				if (!list[num].isOn)
				{
					list = indexToggles;
					num++;
					continue;
				}
				list = indexToggles;
				selectedIndex = num;
				break;
			}
			selectToggle = list[selectedIndex];
			if (!initializing)
			{
				global::CP.SystemUtility.SafeCallback(OnSelectedIndexChanged, selectedIndex);
			}
		}

		public void DisableToggle(int index)
		{
			indexToggles[index].gameObject.SetActive(value: false);
		}

		public void EnableToggle(int index)
		{
			indexToggles[index].gameObject.SetActive(value: true);
		}
	}
}
