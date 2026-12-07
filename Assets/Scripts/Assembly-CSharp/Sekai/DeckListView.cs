using System;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckListView : global::UnityEngine.MonoBehaviour
	{
		public class DeckListData
		{
			public int MainDeckIndex { get; set; }

			public DeckView.DeckData MainDeck => DeckDatas[MainDeckIndex];

			public DeckView.DeckData[] DeckDatas { get; set; }

			public DeckListData(bool isOnlyMV = false)
			{
				if (isOnlyMV)
				{
					SetupForMVOnly();
				}
				else
				{
					Setup();
				}
			}

			private void Setup()
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList != null && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks != null)
				{
					UserDeck mainDeck = DeckUtility.GetMainDeck();
					if (mainDeck != null)
					{
						MainDeckIndex = mainDeck.deckId + -1;
						DeckDatas = new DeckView.DeckData[10];
						int i = 0;
						DeckView.DeckData[] array = DeckDatas;
						int num = 0;
						while (true)
						{
							if (num >= array.Length)
							{
								return;
							}
							UserDeck userDeck = global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks, (UserDeck t) =>
							{
								int num4 = i;
								return t.deckId == num4 + 1;
							});
							DeckView.DeckData[] array2 = DeckDatas;
							int num2 = i;
							DeckView.DeckData deckData;
							if (userDeck != null)
							{
								deckData = new DeckView.DeckData(userDeck, num2);
								if (array2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (deckData == null)
								{
									deckData = null;
									goto IL_027b;
								}
							}
							else
							{
								deckData = DeckView.DeckData.CreateEmptyDeckData(num2);
								if (array2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (deckData == null)
								{
									deckData = null;
									goto IL_027b;
								}
							}
							object obj = deckData;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								break;
							}
							IL_027b:
							array2[num2] = deckData;
							int num3 = i;
							i = num3 + 1;
							array = DeckDatas;
							num = num3 + 1;
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					object[] array3 = new object[2]
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId,
						null
					};
					object obj2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck;
					string formatMessage;
					if (obj2 != null)
					{
						array3[1] = obj2;
						formatMessage = "プレイヤーのデッキIDと一致するデッキがない.userId{0},deck{1}";
					}
					else
					{
						array3[1] = obj2;
						formatMessage = "プレイヤーのデッキIDと一致するデッキがない.userId{0},deck{1}";
					}
					global::CP.LogUtility.LogError(formatMessage, array3);
				}
				else
				{
					object[] array3 = new object[1];
					object obj3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId;
					if (obj3 != null)
					{
						array3[0] = obj3;
						global::CP.LogUtility.LogError("プレイヤーのデッキリストが見つからない.userId{0}", array3);
					}
					else
					{
						array3[0] = obj3;
						global::CP.LogUtility.LogError("プレイヤーのデッキリストが見つからない.userId{0}", array3);
					}
				}
			}

			private void SetupForMVOnly()
			{
				DeckDatas = new DeckView.DeckData[1];
				MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas = MVOnlyDeckCacheData.LoadFromStorage().MVOnlyDeckCharacterDatas;
				DeckView.DeckData[] array = DeckDatas;
				DeckView.DeckData deckData = new DeckView.DeckData(mVOnlyDeckCharacterDatas);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (deckData != null)
				{
					object obj = deckData;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = deckData;
				}
				else
				{
					array[0] = deckData;
				}
			}

			public CardDeckCutOutViewDataBase GetMemberData(int deckIndex, int memberIndex)
			{
				return DeckDatas[deckIndex].GetMemberData(memberIndex);
			}

			public void UpdateData()
			{
				DeckView.DeckData[] array = DeckDatas;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].UpdateData();
					array = DeckDatas;
					num++;
					num2++;
				}
			}

			public bool DisabledSaveDeck()
			{
				if (DeckDatas[MainDeckIndex].IsEmptyDeck())
				{
					return true;
				}
				return DeckDatas.Any((DeckView.DeckData x) => !x.EnabledSaveDeck());
			}

			public void SwapMember(int deckIndex, int sourceIndex, int targetIndex)
			{
				DeckDatas[deckIndex].SwapMember(sourceIndex, targetIndex);
			}
		}

		[global::UnityEngine.SerializeField]
		private DeckSelector deckSelector;

		[global::UnityEngine.SerializeField]
		private DeckView deckView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform deckViewFrame;

		[global::UnityEngine.SerializeField]
		private float offsetStartTabPositionX;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrow;

		private int currentDeckIndex;

		public global::System.Action OnEventSetDeck;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickCard;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnLongPressCard;

		private DeckListData deckData;

		private bool isAvailableCostumeSelection;

		private LivePlayMode? _livePlayMode;

		private bool _isMVOnlyDeck;

		private global::System.Action<int> _onSelectDeck;

		public int CurrentDeckIndex => currentDeckIndex;

		public DeckCardView MvDeckCardView
		{
			get
			{
				DeckCardView[] deckCardViews = deckView.GetDeckCardViews();
				if (deckCardViews.Length < 6)
				{
					return null;
				}
				return deckCardViews[5];
			}
		}

		private bool IsAvailableCostumeSelection
		{
			get
			{
				return isAvailableCostumeSelection;
			}
			set
			{
				isAvailableCostumeSelection = value;
			}
		}

		public void Initialize(DeckListData data, LivePlayMode? livePlayMode, TotalPowerDataModel totalPowerData, global::System.Action<int> onSelectDeck, bool isAvailableCostumeSelection = false, bool isMVOnlyDeck = false)
		{
			deckData = data;
			_onSelectDeck = onSelectDeck;
			_livePlayMode = livePlayMode;
			_isMVOnlyDeck = isMVOnlyDeck;
			if (!isMVOnlyDeck && deckData.DeckDatas.Length <= 9)
			{
				object[] array = new object[2]
				{
					deckData.DeckDatas.Length,
					null
				};
				object obj = 10;
				if (obj != null)
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("Less data length. data.Length.{0} DECK_NUM.{1}", array);
				}
				else
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("Less data length. data.Length.{0} DECK_NUM.{1}", array);
				}
			}
			else
			{
				this.isAvailableCostumeSelection = isAvailableCostumeSelection;
				int startTabIndexByLivePlayMode = GetStartTabIndexByLivePlayMode(livePlayMode);
				InitializeDeckTabList(startTabIndexByLivePlayMode + 1);
				deckView.SetupTotalPowerData(totalPowerData);
				SetDeck(startTabIndexByLivePlayMode);
				SetCallback();
			}
		}

		public void SetDeckSelectorCellButtonEnable(bool enable)
		{
			deckSelector.SetButtonEnable(enable);
		}

		private int GetStartTabIndexByLivePlayMode(LivePlayMode? livePlayMode)
		{
			int num;
			if (livePlayMode.HasValue)
			{
				if ((ulong)(uint)livePlayMode.GetValueOrDefault() << 32 != 17179869184L)
				{
					num = deckData.MainDeckIndex;
				}
				else if (_isMVOnlyDeck)
				{
					num = 0;
				}
				else
				{
					num = ApplicationLocalSettings.LoadFromStorage().LastSelectedMVDeckIndex;
					if ((uint)num >> 31 << 31 != 0)
					{
						num = deckData.MainDeckIndex;
					}
				}
			}
			else
			{
				num = deckData.MainDeckIndex;
			}
			return num;
		}

		private void SetCallback()
		{
			leftArrow.onClick.RemoveAllListeners();
			rightArrow.onClick.RemoveAllListeners();
			leftArrow.onClick.AddListener(ChangeDeckBack);
			rightArrow.onClick.AddListener(ChangeDeckNext);
		}

		private void InitializeDeckTabList(int startTabIndex)
		{
			if (!_isMVOnlyDeck)
			{
				deckSelector.OnSelectCell = OnSelectDeckTabList;
				deckSelector.Initialize(startTabIndex).Forget();
			}
		}

		private void OnSelectDeckTabList(int deckNum)
		{
			if (currentDeckIndex != deckNum + -1)
			{
				SetDeck(deckNum + -1);
			}
			_onSelectDeck?.Invoke(deckNum + -1);
		}

		public void UpdateView()
		{
			SetDeck(currentDeckIndex);
		}

		public void UpdateName()
		{
			DeckView.DeckData[] deckDatas = deckData.DeckDatas;
			int num = currentDeckIndex;
			int num2 = deckDatas.Length;
			deckView.SetName(deckDatas[num]);
		}

		public void SetDeckView()
		{
			deckView.SetCardViews();
		}

		public void SetInteractive(bool interactive, int mainDeckId)
		{
			if (!_isMVOnlyDeck)
			{
				deckSelector.SetInteractive(interactive, mainDeckId);
				leftArrow.SetActive(interactive);
				rightArrow.SetActive(interactive);
			}
		}

		internal void SetDeck(int deckIndex)
		{
			DeckListData deckListData = deckData;
			currentDeckIndex = deckIndex;
			DeckView.DeckData[] deckDatas = deckListData.DeckDatas;
			if ((uint)deckIndex >= (uint)deckDatas.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			DeckView deckView = this.deckView;
			if (deckView is null)
			{
				throw new global::System.NullReferenceException();
			}
			LivePlayMode? livePlayMode = _livePlayMode;
			deckView.Setup(isMVOnlyDeck: _isMVOnlyDeck, isAvailableCostumeSelection: isAvailableCostumeSelection, onClick: OnClickCard, onLongPress: OnLongPressCard, data: deckDatas[deckIndex], isSelfData: true, isMusicVideo: (long)(uint)livePlayMode.GetValueOrDefault() == 4L && livePlayMode.HasValue);
			global::CP.SystemUtility.SafeCallback(OnEventSetDeck);
		}

		public void SetMainDeck(int deckIndex)
		{
			deckSelector.UpdateMain(deckIndex + 1);
		}

		public void SetTotalPower([global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData)
		{
			deckView.SetTotalPowerData(totalPowerData);
		}

		public void ChangeDeckNext()
		{
			ChangeDeck(1);
		}

		public void ChangeDeckBack()
		{
			ChangeDeck(-1);
		}

		internal void ChangeDeck(int offsetIndex)
		{
			int num = global::CP.MathUtility.Wrap(currentDeckIndex + offsetIndex, 0, 10);
			SetDeck(num);
			deckSelector.UpdateSelector(num + 1);
			deckSelector.UpdateMain(DeckUtility.GetMainDeckId());
		}

		public void Show(bool has6thMember = false)
		{
			gameObject.SetActive(value: true);
			DeckCardView[] deckCardViews = deckView.GetDeckCardViews();
			if (deckCardViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if (!(deckCardViews[(nint)num] == null))
				{
					DeckCardView deckCardView = deckCardViews[(nint)num];
					if (deckCardView is null)
					{
						throw new global::System.NullReferenceException();
					}
					deckCardView.SetActive(num != 5L || has6thMember);
				}
				if (num + 1L >= deckCardViews.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
			DeckCardView[] deckCardViews = deckView.GetDeckCardViews();
			if (deckCardViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				deckCardViews[(nint)num].SetActive(isActive: false);
				if (num2 + 1 >= deckCardViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
