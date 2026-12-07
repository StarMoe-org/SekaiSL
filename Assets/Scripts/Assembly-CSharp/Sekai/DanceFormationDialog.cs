using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class DanceFormationDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform formationPositionRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform formationRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform iconRoot;

		[global::UnityEngine.SerializeField]
		private DanceFormationSelectBalloon selectBalloon;

		private MasterMusicAll masterData;

		private global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon> icons;

		private int[] deckCardIds;

		private int[] editFormation;

		private UserDeck deck;

		private DanceFormationCharacterIcon selectedIcon;

		public int[] EditFormations => editFormation;

		public void Setup(int musicId, DeckView.DeckData deckData, int[] formation)
		{
			editFormation = formation;
			masterData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			int dancerCount = masterData.music.dancerCount;
			if (deckData != null)
			{
				deckCardIds = new int[formation.Length];
				int num = formation.Length;
				if (num >= 1)
				{
					CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
					int[] array = deckCardIds;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = memberDatas[(nint)num2].CardId;
						if (num3 + 1 >= num)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				global::UnityEngine.Transform transform = formationPositionRoot.Find($"formation{dancerCount}");
				if (!(transform == null))
				{
					icons = new global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon>();
					global::System.Collections.Generic.List<int> list;
					int[] array3;
					long num6;
					if (dancerCount >= 1)
					{
						int num4 = 0;
						int num5 = 0;
						while (true)
						{
							global::UnityEngine.Transform transform2 = transform.Find($"position{num4}");
							if (!(transform2 == null))
							{
								global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(characterIconPrefab, formationRoot, "icon" + num5);
								gameObject.transform.localPosition = transform2.localPosition;
								DanceFormationCharacterIcon component = gameObject.GetComponent<DanceFormationCharacterIcon>();
								int deckIndex = GetDeckIndex(num5);
								component.Setup(GetCharacter(deckCardIds[deckIndex])?.id ?? 0, onClick: OnClickIcon, formationNumber: num5 + 1);
								component.CardId = deckCardIds[deckIndex];
								icons.Add(component);
								if (num5 + 1 >= dancerCount)
								{
									break;
								}
								num4 = num5 + 1;
								num5++;
								continue;
							}
							object[] array2 = new object[2] { transform.name, null };
							object obj = num5;
							string formatMessage;
							if (obj != null)
							{
								array2[1] = obj;
								formatMessage = "postionRef not found: {0} {1}";
							}
							else
							{
								array2[1] = obj;
								formatMessage = "postionRef not found: {0} {1}";
							}
							global::CP.LogUtility.LogError(formatMessage, array2);
							Close();
							return;
						}
						list = new global::System.Collections.Generic.List<int>();
						array3 = deckCardIds;
						num6 = 0L;
					}
					else
					{
						list = new global::System.Collections.Generic.List<int>();
						array3 = deckCardIds;
						num6 = 0L;
					}
					while (num6 < array3.Length)
					{
						list.Add(GetCharacter(array3[(nint)num6])?.id ?? 0);
						array3 = deckCardIds;
						num6++;
					}
					selectBalloon.Initialize(editFormation: editFormation, onChangeFormation: OnChangeFormation, charactersIds: list, formationNumberMax: dancerCount);
				}
				else
				{
					global::CP.LogUtility.LogError("positionRefRoot not found:" + dancerCount);
					Close();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("deck is null");
				Close();
			}
		}

		private int GetDeckIndex(int formationNumber)
		{
			int[] array = editFormation;
			int num = array.Length;
			int num3;
			if (num >= 1)
			{
				long num2 = 0L;
				num3 = 0;
				while (array[(nint)num2] != formationNumber)
				{
					if (num3 + 1 < num)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					num3 = 0;
					break;
				}
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		private MasterGameCharacter GetCharacter(int cardId)
		{
			try
			{
				MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
				if (masterCard != null)
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return null;
		}

		private void OnClickIcon(DanceFormationCharacterIcon icon)
		{
			selectedIcon = icon;
			selectBalloon.UpdateFormation(editFormation);
			int deckIndex = GetDeckIndex(selectedIcon.FormationNumber + -1);
			selectBalloon.Open(icon, deckIndex);
		}

		private void OnChangeFormation(int formationNumber)
		{
			if (!(selectedIcon == null))
			{
				int deckIndex = GetDeckIndex(selectedIcon.FormationNumber + -1);
				int deckIndex2 = GetDeckIndex(formationNumber + -1);
				int[] array = editFormation;
				if ((uint)deckIndex >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num = array[deckIndex2];
				int num2 = array[deckIndex];
				array[deckIndex] = num;
				array[deckIndex2] = num2;
				selectedIcon = null;
				UpdateFormationView();
			}
		}

		private void UpdateFormationView()
		{
			global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon> list = icons;
			for (int num = 0; num < list.Count; num++)
			{
				int deckIndex = GetDeckIndex(num);
				icons[num].FormationNumber = num + 1;
				DanceFormationCharacterIcon danceFormationCharacterIcon = icons[num];
				int[] array = deckCardIds;
				int num2 = array.Length;
				danceFormationCharacterIcon.CardId = array[deckIndex];
				list = icons;
			}
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
		}
	}
}
