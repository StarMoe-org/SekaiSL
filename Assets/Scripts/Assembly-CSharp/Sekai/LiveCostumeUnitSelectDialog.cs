using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class LiveCostumeUnitSelectDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform characterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterPrefab;

		[global::UnityEngine.SerializeField]
		private float padding;

		public global::System.Action<global::Sekai.MasterGameCharacter, global::Sekai.UnitType> OnSelectCharacter { get; set; }

		public void Setup(MasterGameCharacter masterChara)
		{
			try
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> masterUnitProfileMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfileMap();
				float num = global::UnityEngine.Vector2.zero.x;
				float y = global::UnityEngine.Vector2.zero.y;
				using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterUnitProfile> enumerator = masterUnitProfileMap.Values.OrderBy((MasterUnitProfile x) => x.seq).GetEnumerator();
				int num2 = 0;
				while (enumerator.MoveNext())
				{
					MasterUnitProfile current = enumerator.Current;
					LiveCostumeCharacterSelectCell liveCostumeCharacterSelectCell = global::CP.GameObjectUtility.Instantiate<LiveCostumeCharacterSelectCell>(characterPrefab, characterRoot, current.unitName);
					global::UnityEngine.Transform transform = liveCostumeCharacterSelectCell.transform;
					(transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = num,
						y = y
					};
					global::UnityEngine.Vector2 sizeDelta = ((global::UnityEngine.RectTransform)transform).sizeDelta;
					float num3 = padding;
					liveCostumeCharacterSelectCell.SetupSubUnit(masterChara, current.UnitType, num2);
					liveCostumeCharacterSelectCell.OnClick = OnClickCharacter;
					float num4 = num + (sizeDelta.x + num3);
					num2++;
					num = num4;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClickCharacter(CharacterSelectCellBase baseCell)
		{
			LiveCostumeCharacterSelectCell liveCostumeCharacterSelectCell = ((baseCell is not null) ? (baseCell as LiveCostumeCharacterSelectCell) : null);
			if (!(liveCostumeCharacterSelectCell == null))
			{
				OnSelectCharacter(arg2: liveCostumeCharacterSelectCell.SubUnit, arg1: liveCostumeCharacterSelectCell.MasterCharacter);
				Close();
			}
		}
	}
}
