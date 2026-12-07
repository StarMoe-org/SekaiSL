using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class CharacterFilterContent : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		internal class CharacterIconCheckboxes
		{
			[global::UnityEngine.SerializeField]
			public UnitType unitType;

			[global::UnityEngine.SerializeField]
			public UIPartsCharacterIconAndCheckBox[] characterIconCheckboxes;
		}

		private const float CHARA_BOX_ONLY_LINE_POS_X = 4f;

		private const float CHARA_BOX_ONLY_BOX_ROOT_POS_X = 12f;

		[global::UnityEngine.SerializeField]
		private bool _isGameCharacterUnit;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] buttonsRoots;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox> characterCheckBoxDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> unitCheckBoxDict;

		private int[] _fixedCharacterIds;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox allCheckBox;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox _otherCheckBox;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] unitCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] lines;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] logos;

		[global::UnityEngine.SerializeField]
		private CharacterIconCheckboxes[] _characterIconCheckboxes;

		private bool _isExistOther => _otherCheckBox != null;

		public void ApplySerializeFieldSettings()
		{
			buttonsRoots.SelectMany((global::UnityEngine.RectTransform buttonRoot) => buttonRoot.GetComponentsInChildren<UIPartsCharacterIconAndCheckBox>()).ForEach((UIPartsCharacterIconAndCheckBox checkBox) =>
			{
				checkBox.ApplySerializeFieldSetting();
			});
		}

		public void Setup(int[] enableCharacterIds, int[] fixedCharacterIds = null, bool isOtherChecked = true)
		{
			characterCheckBoxDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>();
			unitCheckBoxDict = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox>();
			UIPartsCheckBox[] array = unitCheckBoxes;
			long num = 4L;
			int num2 = 4;
			while (num + -4L < array.Length)
			{
				UnitType unitType = CharacterUtility.FilterTypeToUnitType((CardList.FilterUnit)(num2 + -3));
				int index = num2 + -4;
				UnitType unitType2 = unitType;
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = null;
				UIPartsCharacterIconAndCheckBox[] componentsInChildren = buttonsRoots[(nint)(num + -4L)].GetComponentsInChildren<UIPartsCharacterIconAndCheckBox>();
				UIPartsCheckBox[] array2 = unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num + -4L)].Check = componentsInChildren.Any((UIPartsCharacterIconAndCheckBox child) => enableCharacterIds.Any((int enableCharacterId) => child.CharacterId == enableCharacterId));
				UIPartsCheckBox[] array3 = unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> dictionary = unitCheckBoxDict;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				dictionary.Add((CardList.FilterUnit)(num2 + -3), array3[(nint)(num + -4L)]);
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = () =>
				{
					CharacterFilterContent characterFilterContent = this;
					characterFilterContent.ChangeCheckSelectedUnit(characterFilterContent.unitCheckBoxes[index].Check, unitType2);
				};
				array = unitCheckBoxes;
				num++;
				num2++;
			}
			_fixedCharacterIds = fixedCharacterIds;
			SetupCharacterCheckBox(enableCharacterIds);
			SetOtherCheckBox(isOtherChecked);
			allCheckBox.Check = IsAllCheck();
			allCheckBox.OnPointerClickAction = () =>
			{
				CharacterFilterContent characterFilterContent = this;
				characterFilterContent.ChangeCheckSelectedAll(characterFilterContent.allCheckBox.Check);
			};
			if (_isExistOther)
			{
				_otherCheckBox.OnPointerClickAction = () =>
				{
					CharacterFilterContent characterFilterContent = this;
					characterFilterContent.allCheckBox.Check = characterFilterContent.IsAllCheck();
				};
			}
		}

		public void UpdateByFilterUnit(CardList.FilterUnit filterUnit)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item in unitCheckBoxDict)
			{
				if (filterUnit != CardList.FilterUnit.All && item.Key != filterUnit && item.Key != CardList.FilterUnit.Unit6)
				{
					item.Value.transform.parent.gameObject.SetActive(value: false);
				}
				else
				{
					if (item.Value.transform.parent.gameObject.activeSelf)
					{
						continue;
					}
					item.Value.transform.parent.gameObject.SetActive(value: true);
					UnitType unitType = CharacterUtility.FilterTypeToUnitType(item.Key);
					foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item2 in characterCheckBoxDict)
					{
						if (GetUnitType(item2.Key) == unitType)
						{
							item2.Value.Check = true;
						}
					}
					item.Value.Check = true;
				}
			}
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		public void UpdateCharacterDisplayByFilterUnit(CardList.FilterUnit filterUnit)
		{
			if (filterUnit != CardList.FilterUnit.All)
			{
				UpdateCharacterDisplayBySpecificUnit(filterUnit);
			}
			else
			{
				UpdateCharacterDisplayByAllUnit();
			}
		}

		private void UpdateCharacterDisplayByAllUnit()
		{
			global::System.Collections.Generic.HashSet<global::Sekai.UnitType> visibleUnitTypes = new global::System.Collections.Generic.HashSet<global::Sekai.UnitType>(unitCheckBoxDict.Keys.Select(CharacterUtility.FilterTypeToUnitType).Distinct().ToArray());
			UpdateCharacterGroupsDisplay(visibleUnitTypes);
			UpdateUnitCheckBoxesDisplay(visibleUnitTypes);
			allCheckBox.Check = IsAllCheck();
		}

		private void UpdateCharacterDisplayBySpecificUnit(CardList.FilterUnit filterUnit)
		{
			UnitType item = CharacterUtility.FilterTypeToUnitType(filterUnit);
			global::System.Collections.Generic.HashSet<global::Sekai.UnitType> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.UnitType>();
			bool flag = hashSet.Add(item);
			bool flag2 = hashSet.Add(UnitType.piapro);
			UpdateCharacterGroupsDisplay(hashSet);
			UpdateUnitCheckBoxesDisplay(hashSet);
			allCheckBox.Check = IsAllCheck();
		}

		private void UpdateCharacterDisplay(global::System.Collections.Generic.HashSet<global::Sekai.UnitType> visibleUnitTypes)
		{
			UpdateCharacterGroupsDisplay(visibleUnitTypes);
			UpdateUnitCheckBoxesDisplay(visibleUnitTypes);
		}

		private void UpdateUnitCheckBoxesDisplay([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.HashSet<global::Sekai.UnitType> visibleUnitTypes)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item2 in unitCheckBoxDict)
			{
				global::UnityEngine.GameObject gameObject = ((!(item2.Value.transform.parent != null)) ? null : item2.Value.transform.parent.gameObject);
				if (!(gameObject == null))
				{
					UnitType item = CharacterUtility.FilterTypeToUnitType(item2.Key);
					bool flag;
					int num;
					if (visibleUnitTypes != null)
					{
						flag = visibleUnitTypes.Contains(item);
						num = (flag ? 1 : 0);
					}
					else
					{
						flag = true;
						num = 1;
					}
					bool activeSelf = gameObject.activeSelf;
					gameObject.SetActive(flag);
					if (!activeSelf && num != 0 && item2.Value.Toggle != null && item2.Value.Toggle.enabled)
					{
						item2.Value.Check = true;
					}
				}
			}
		}

		private void UpdateCharacterGroupsDisplay([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.HashSet<global::Sekai.UnitType> visibleUnitTypes)
		{
			foreach (UnitType visibleUnitType in visibleUnitTypes)
			{
				UnitType unitType = visibleUnitType;
				CharacterIconCheckboxes characterIconCheckboxes = _characterIconCheckboxes.FirstOrDefault((CharacterIconCheckboxes iconCheckboxes) => iconCheckboxes.unitType == unitType);
				if (characterIconCheckboxes != null)
				{
					UIPartsCharacterIconAndCheckBox[] characterIconCheckboxes2 = characterIconCheckboxes.characterIconCheckboxes;
					if (characterIconCheckboxes2 != null && characterIconCheckboxes2.Length != 0)
					{
						bool flag = characterIconCheckboxes2.Any((UIPartsCharacterIconAndCheckBox checkbox) =>
						{
							CharacterFilterContent characterFilterContent = this;
							int characterId = checkbox.CharacterId;
							return visibleUnitTypes.Contains(characterFilterContent.GetUnitType(characterId));
						});
						global::UnityEngine.GameObject gameObject = characterIconCheckboxes2[0].gameObject;
						bool activeInHierarchy = gameObject.activeInHierarchy;
						gameObject.SetActive(flag);
						if (!activeInHierarchy && flag)
						{
							EnableChecked(characterIconCheckboxes2);
						}
						continue;
					}
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"ユニットに所属するキャラクターのチェックボックスが存在しません > unitType: {unitType}");
			}
		}

		private void EnableChecked(UIPartsCharacterIconAndCheckBox[] children)
		{
			if (children.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = children[(nint)num];
				if (uIPartsCharacterIconAndCheckBox.IsCheckBoxEnabled)
				{
					uIPartsCharacterIconAndCheckBox.Check = true;
				}
				if (num2 + 1 >= children.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void DisableCharacterCheckboxes(int[] exclusionCharacterIds)
		{
			global::System.Collections.Generic.HashSet<int> enableSet = new global::System.Collections.Generic.HashSet<int>(exclusionCharacterIds);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item in characterCheckBoxDict)
			{
				bool enableCheckBox = enableSet.Contains(item.Key);
				item.Value.SetEnableCheckBox(enableCheckBox);
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item2 in unitCheckBoxDict)
			{
				UnitType unitType = CharacterUtility.FilterTypeToUnitType(item2.Key);
				bool flag = characterCheckBoxDict.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => GetUnitType(v.Key) == unitType && enableSet.Contains(v.Key));
				item2.Value.SetEnableToggle(flag);
				if (!flag)
				{
					item2.Value.Check = false;
				}
			}
			allCheckBox.Check = IsAllCheck();
		}

		private void SetupCharacterCheckBox(int[] enableCharacterIds)
		{
			global::UnityEngine.RectTransform[] array = buttonsRoots;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				UIPartsCharacterIconAndCheckBox[] componentsInChildren = array[(nint)num2].GetComponentsInChildren<UIPartsCharacterIconAndCheckBox>();
				if (componentsInChildren.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = componentsInChildren[(nint)num3];
						uIPartsCharacterIconAndCheckBox.OnPointerClickAction = null;
						characterCheckBoxDict[uIPartsCharacterIconAndCheckBox.CharacterId] = uIPartsCharacterIconAndCheckBox;
						uIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting();
						uIPartsCharacterIconAndCheckBox.SetEnableCheckBox(!IsFixedCharacter(uIPartsCharacterIconAndCheckBox.CharacterId));
						if (enableCharacterIds.Length >= 1)
						{
							long num5 = 0L;
							int num6 = 0;
							while (true)
							{
								int num7 = enableCharacterIds[(nint)num5];
								if (uIPartsCharacterIconAndCheckBox.CharacterId != num7)
								{
									uIPartsCharacterIconAndCheckBox.Check = false;
									if (num6 + 1 >= enableCharacterIds.Length)
									{
										break;
									}
									num5 = (uint)(num6 + 1);
									num6++;
									continue;
								}
								uIPartsCharacterIconAndCheckBox.Check = true;
								break;
							}
						}
						CardList.FilterUnit filterUnit = (CardList.FilterUnit)(num + 1);
						uIPartsCharacterIconAndCheckBox.OnPointerClickAction = () =>
						{
							ChangeCheckSelectedCharacter(filterUnit);
						};
						if (num4 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				array = buttonsRoots;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private bool IsFixedCharacter(int characterId)
		{
			if (_fixedCharacterIds.IsNullOrEmpty())
			{
				return false;
			}
			return _fixedCharacterIds.Contains(characterId);
		}

		private void ChangeCheckSelectedAll(bool check)
		{
			allCheckBox.Check = check;
			SetOtherCheckBox(check);
			UIPartsCheckBox[] array = unitCheckBoxes;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>.Enumerator enumerator;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					UIPartsCheckBox uIPartsCheckBox = array[(nint)num];
					if (uIPartsCheckBox != null && uIPartsCheckBox.Toggle != null && uIPartsCheckBox.Toggle.enabled)
					{
						uIPartsCheckBox.Check = check;
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			else
			{
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					ChangeCheckSelectedCharacter(enumerator.Current, check);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void ChangeCheckSelectedUnit(bool check, UnitType unit)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item in characterCheckBoxDict)
			{
				if (GetUnitType(item.Key) == unit)
				{
					ChangeCheckSelectedCharacter(item, check);
				}
			}
			allCheckBox.Check = IsAllCheck();
		}

		private void ChangeCheckSelectedCharacter(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> characterIconPair, bool check)
		{
			if (!IsFixedCharacter(characterIconPair.Key))
			{
				if (characterIconPair.Value.IsCheckBoxEnabled)
				{
					characterIconPair.Value.Check = check;
				}
			}
			else
			{
				characterIconPair.Value.Check = true;
			}
		}

		private void ChangeCheckSelectedCharacter(CardList.FilterUnit filterUnit)
		{
			UnitType unitType = CharacterUtility.FilterTypeToUnitType(filterUnit);
			unitCheckBoxDict[filterUnit].Check = characterCheckBoxDict.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check && GetUnitType(v.Key) == unitType);
			allCheckBox.Check = IsAllCheck();
		}

		public void HideUnit()
		{
			UIPartsCheckBox[] array = unitCheckBoxes;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].gameObject.SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.GameObject[] array2 = logos;
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					array2[(nint)num3].SetActive(value: false);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			global::UnityEngine.RectTransform[] array3 = lines;
			if (array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::UnityEngine.RectTransform rectTransform = array3[(nint)num5];
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = 4f,
						y = anchoredPosition.y
					};
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::UnityEngine.RectTransform[] array4 = buttonsRoots;
			if (array4.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform2 = array4[(nint)num7];
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
				rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = 12f,
					y = anchoredPosition2.y
				};
				if (num8 + 1 >= array4.Length)
				{
					break;
				}
				num7 = (uint)(num8 + 1);
				num8++;
			}
		}

		public int[] GetCheckedIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (UIPartsCharacterIconAndCheckBox value in characterCheckBoxDict.Values)
			{
				if (value.gameObject.activeInHierarchy && value.Check)
				{
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(value.CharacterId);
				}
			}
			return list.ToArray();
		}

		public int[] GetUnCheckedIds()
		{
			return (from uiparts in characterCheckBoxDict.Values
				where !uiparts.Check
				select uiparts.CharacterId).ToArray();
		}

		public bool GetOtherChecked()
		{
			if (_isExistOther)
			{
				return _otherCheckBox.Check;
			}
			return true;
		}

		private void SetOtherCheckBox(bool check)
		{
			if (_isExistOther)
			{
				_otherCheckBox.Check = check;
			}
		}

		private bool IsAllCheck()
		{
			if (GetOtherChecked())
			{
				return characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			}
			return false;
		}

		private UnitType GetUnitType(int characterId)
		{
			bool isGameCharacterUnit = _isGameCharacterUnit;
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (isGameCharacterUnit)
			{
				return instance.GetMasterGameCharacterUnit(characterId).UnitType;
			}
			return instance.GetMasterGameCharacter(characterId).UnitType;
		}

		public void SetCheckValueByToggleEnabled()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item in characterCheckBoxDict)
			{
				item.Value.SetCheckValueByToggleEnabled();
			}
			allCheckBox.Check = GetOtherChecked() && characterCheckBoxDict.All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}
	}
}
