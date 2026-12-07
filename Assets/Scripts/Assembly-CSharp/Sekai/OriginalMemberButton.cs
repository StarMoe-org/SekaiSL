using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class OriginalMemberButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage checkMark;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterSmallIcon charaIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform iconRoot;

		public global::System.Action<bool> OnChangeCheck;

		public bool IsCheckOn
		{
			get
			{
				return checkMark.gameObject.activeSelf;
			}
			set
			{
				checkMark.gameObject.SetActive(value);
			}
		}

		private void Start()
		{
			button.onClick.AddListener(() =>
			{
				IsCheckOn = !IsCheckOn;
				OnChangeCheck?.Invoke(IsCheckOn);
			});
		}

		public void SetIcon(global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter> members)
		{
			if (members.Count != 0)
			{
				members.Sort((MasterMusicVideoCharacter a, MasterMusicVideoCharacter b) => a.seq - b.seq);
				foreach (MasterMusicVideoCharacter member in members)
				{
					global::CP.GameObjectUtility.Instantiate<UIPartsCharacterSmallIcon>(charaIconPrefab.gameObject, iconRoot).Setup(new GameCharacterSmallIconConfiguration(CharacterUtility.ParseGameCharacterUnitIdOf(member.gameCharacterUnitId).gameCharacterId));
				}
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(iconRoot);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		public void RemoveIcon()
		{
			foreach (global::UnityEngine.Transform item in iconRoot.transform)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}
}
