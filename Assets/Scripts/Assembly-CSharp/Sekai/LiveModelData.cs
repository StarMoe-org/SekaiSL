using System;
using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public class LiveModelData
	{
		public bool OriginalMember { get; set; }

		public LiveCharacterModelData[] Members { get; set; }

		public LiveCharacterModelData[] CutInMembers { get; set; }

		public global::System.Collections.Generic.HashSet<string> AssetBundleNameLists
		{
			get
			{
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
				hashSet.UnionWith(Members.Where((LiveCharacterModelData x) => x != null).SelectMany((LiveCharacterModelData x) => x.GetAssetBundleNames()));
				return hashSet;
			}
		}

		public LiveModelData(LiveDeckData deckData)
		{
			LiveDeckMember[] formationMembers = deckData.FormationMembers;
			int num = global::System.Math.Min(formationMembers.Length, deckData.Members.Length);
			try
			{
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					LiveDeckMember liveDeckMember = deckData.FormationMembers[(nint)num2];
					MasterGameCharacter masterCharacter = liveDeckMember.MasterCharacter;
					MasterCard masterCard = liveDeckMember.MasterCard;
					int id = masterCharacter.id;
					LiveCharacterModelData[] array = Members;
					LiveCharacterModelData liveCharacterModelData = new LiveCharacterModelData(id, masterCard.id);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (liveCharacterModelData != null)
					{
						object obj = liveCharacterModelData;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num2] = liveCharacterModelData;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num4 = 0L;
				while (true)
				{
					LiveCharacterModelData[] array2 = Members;
					LiveCharacterModelData liveCharacterModelData2 = new LiveCharacterModelData(1, 1);
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (liveCharacterModelData2 != null)
					{
						object obj2 = liveCharacterModelData2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[(nint)num4] = liveCharacterModelData2;
					if ((uint)num == num4 + 1L)
					{
						break;
					}
					num4++;
				}
			}
		}

		public LiveModelData(int[] charaIds, UnitType[] unitTypes)
		{
			int num = global::System.Math.Min(unitTypes.Length, charaIds.Length);
			try
			{
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)charaIds.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)unitTypes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int characterId = charaIds[(nint)num2];
					UnitType unitType = unitTypes[(nint)num2];
					LiveCharacterModelData[] array = Members;
					LiveCharacterModelData liveCharacterModelData = new LiveCharacterModelData(characterId, unitType);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (liveCharacterModelData != null)
					{
						object obj = liveCharacterModelData;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num2] = liveCharacterModelData;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num3 = 0L;
				while (true)
				{
					LiveCharacterModelData[] array2 = Members;
					LiveCharacterModelData liveCharacterModelData2 = new LiveCharacterModelData(1, 1);
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (liveCharacterModelData2 != null)
					{
						object obj2 = liveCharacterModelData2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[(nint)num3] = liveCharacterModelData2;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
		}

		

		public LiveModelData(LiveCharacterModelData[] modelDatas)
		{
			int num = modelDatas.Length;
			try
			{
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)modelDatas.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					LiveCharacterModelData[] array = Members;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					LiveCharacterModelData liveCharacterModelData = modelDatas[(nint)num2];
					if (liveCharacterModelData != null)
					{
						object obj = liveCharacterModelData;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num2] = liveCharacterModelData;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Members = new LiveCharacterModelData[num];
				if (num < 1)
				{
					return;
				}
				long num3 = 0L;
				while (true)
				{
					LiveCharacterModelData[] array2 = Members;
					LiveCharacterModelData liveCharacterModelData2 = new LiveCharacterModelData(1, 1);
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (liveCharacterModelData2 != null)
					{
						object obj2 = liveCharacterModelData2;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[(nint)num3] = liveCharacterModelData2;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
		}

		public LiveModelData(bool isOriginalMember)
		{
			OriginalMember = isOriginalMember;
		}
	}
}
