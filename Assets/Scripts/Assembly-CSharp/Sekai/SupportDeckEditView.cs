using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class SupportDeckEditView : global::UnityEngine.MonoBehaviour
	{
		public sealed class ViewData
		{
			public MasterEvent MasterEvent { get; }

			public SupportDeckData[] SupportDeckDataArray { get; private set; }

			public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickCard { get; }

			public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnLongPressCard { get; }

			public int DeckIndex { get; private set; }

			private global::System.Action<int> _onChangedDeck { get; }

			public SupportDeckData CurrentSupportDeckData
			{
				get
				{
					SupportDeckData[] array = SupportDeckDataArray;
					if (array != null)
					{
						int num = DeckIndex;
						if (num >= array.Length)
						{
							return null;
						}
						return array[num];
					}
					return null;
				}
			}

			public ViewData(MasterEvent masterEvent, SupportDeckData[] supportDeckDataArray, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClickCard, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPressCard, int deckIndex, global::System.Action<int> onChangedDeck)
			{
				MasterEvent = masterEvent;
				SupportDeckDataArray = supportDeckDataArray;
				OnClickCard = onClickCard;
				OnLongPressCard = onLongPressCard;
				_onChangedDeck = onChangedDeck;
				DeckIndex = deckIndex;
			}

			public void SetSupportDeckData(SupportDeckData[] supportDeckDataArray)
			{
				SupportDeckDataArray = supportDeckDataArray;
			}

			public void OnChangedDeck(int deckIndex)
			{
				global::System.Action<int> action = _onChangedDeck;
				DeckIndex = deckIndex;
				action?.Invoke(deckIndex);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCharacterTabGroup _characterTabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _memberCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _leftArrowButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rightArrowButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _listViewBGRectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _listViewRectTransform;

		[global::UnityEngine.SerializeField]
		private float _defaultListViewHeight;

		[global::UnityEngine.SerializeField]
		private float _defaultListBGHeight;

		[global::UnityEngine.SerializeField]
		private float _finaleChapterListViewHeight;

		[global::UnityEngine.SerializeField]
		private float _finaleChapterListBGHeight;

		[global::UnityEngine.SerializeField]
		private float _defaultListViewPosY;

		[global::UnityEngine.SerializeField]
		private float _finaleChapterListViewPosY;

		private ViewData _viewData;

		private global::UnityEngine.Vector2[] _listAnchoredPositions;

		public void Initialize(ViewData viewData)
		{
			_viewData = viewData;
			SetupView(viewData.SupportDeckDataArray);
			SetupListSize();
			SetActiveArrowButtons();
			SetCallback();
		}

		public void SetupView(SupportDeckData[] supportDeckDataArray)
		{
			SetupTab(_viewData.DeckIndex);
			_listAnchoredPositions = new global::UnityEngine.Vector2[25];
			_listView.OnCreateCell = OnCreateCell;
			_listView.CreateViewItem(25);
			UpdateView(supportDeckDataArray);
			ViewData viewData = _viewData;
			global::UnityEngine.Vector2[] listAnchoredPositions = _listAnchoredPositions;
			int deckIndex = viewData.DeckIndex;
			int num = listAnchoredPositions.Length;
			_listView.SetContentPosition(listAnchoredPositions[deckIndex]);
		}

		private void SetActiveArrowButtons()
		{
			
			
		}

		private void SetupListSize()
		{
			
			global::UnityEngine.RectTransform listViewRectTransform = _listViewRectTransform;
			global::UnityEngine.Vector2 sizeDelta = listViewRectTransform.sizeDelta;
			{
				float defaultListViewHeight = _defaultListViewHeight;
				listViewRectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = defaultListViewHeight
				};
				global::UnityEngine.RectTransform listViewBGRectTransform3 = _listViewBGRectTransform;
				global::UnityEngine.Vector2 sizeDelta3 = listViewBGRectTransform3.sizeDelta;
				float defaultListBGHeight = _defaultListBGHeight;
				listViewBGRectTransform3.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta3.x,
					y = defaultListBGHeight
				};
				global::UnityEngine.RectTransform listViewRectTransform3 = _listViewRectTransform;
				global::UnityEngine.Vector2 anchoredPosition3 = listViewRectTransform3.anchoredPosition;
				float defaultListViewPosY = _defaultListViewPosY;
				listViewRectTransform3.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition3.x,
					y = defaultListViewPosY
				};
				global::UnityEngine.RectTransform listViewBGRectTransform4 = _listViewBGRectTransform;
				global::UnityEngine.Vector2 anchoredPosition4 = listViewBGRectTransform4.anchoredPosition;
				float defaultListViewPosY2 = _defaultListViewPosY;
				listViewBGRectTransform4.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition4.x,
					y = defaultListViewPosY2
				};
			}
		}

		public void UpdateView(SupportDeckData[] supportDeckDataArray)
		{
			_viewData.SetSupportDeckData(supportDeckDataArray);
			SetupSupportDeckView();
		}

		public void ResetListAnchorAll()
		{
			global::UnityEngine.Vector2[] listAnchoredPositions = _listAnchoredPositions;
			for (long num = 0L; num < listAnchoredPositions.Length; num++)
			{
				listAnchoredPositions[(nint)num] = global::UnityEngine.Vector2.zero;
				listAnchoredPositions = _listAnchoredPositions;
			}
			_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			_listView.ScrollRect.LayoutComplete();
		}

		private void SetupTab(int defaultIndex)
		{
			
			
			global::Sekai.UI.UIPartsCharacterTabGroup characterTabGroup = _characterTabGroup;
			{
				
				_characterTabGroup.OnSelectCell = OnClickCharacterTab;
				_characterTabGroup.gameObject.SetActive(value: true);
			}
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (item is not null)
			{
				bool flag = item is SupportDeckEditCardCell;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				SupportDeckEditCardCell supportDeckEditCardCell = item as SupportDeckEditCardCell;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			SupportDeckEditCardCell supportDeckEditCardCell2 = item as SupportDeckEditCardCell;
			ViewData viewData = _viewData;
			SupportDeckData[] supportDeckDataArray = viewData.SupportDeckDataArray;
			if (supportDeckDataArray != null)
			{
				int deckIndex = viewData.DeckIndex;
				if (deckIndex >= supportDeckDataArray.Length)
				{
					global::CP.LogUtility.LogError("deckData is null.");
					return;
				}
				SupportDeckData supportDeckData = supportDeckDataArray[deckIndex];
				if (supportDeckData == null)
				{
					global::CP.LogUtility.LogError("deckData is null.");
					return;
				}
				CardDeckCutOutViewDataBase[] memberDatas = supportDeckData.MemberDatas;
				if ((uint)listIndex >= (uint)memberDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (supportDeckEditCardCell2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				supportDeckEditCardCell2.Setup(viewData.MasterEvent, onClick: viewData.OnClickCard, onLongPress: viewData.OnLongPressCard, gameCharacterId: supportDeckData.CharacterID, data: memberDatas[listIndex]);
			}
			else
			{
				global::CP.LogUtility.LogError("deckData is null.");
			}
		}

		private void SetupSupportDeckView()
		{
			
			_listView.OnExcuteAllCell(OnCreateCell);
			global::Sekai.UI.CustomTextMesh memberCountText = _memberCountText;
			object[] array = new object[2];
			ViewData viewData = _viewData;
			SupportDeckData[] supportDeckDataArray = viewData.SupportDeckDataArray;
			int deckIndex = viewData.DeckIndex;
			if (deckIndex >= supportDeckDataArray.Length)
			{
				throw new global::System.NullReferenceException();
			}
			array[0] = supportDeckDataArray[deckIndex].GetExistCardCount();
			array[1] = (byte)25;
			memberCountText.text = WordingManager.GetFormat("WORD_SUPPORT_DECK_EDIT_COUNT_FORMAT", array);
			_listView.Show();
		}

		private void OnClickCharacterTab(int tabIndex)
		{
			ViewData viewData = _viewData;
			global::Sekai.UI.ListView listView = _listView;
			_listAnchoredPositions[viewData.DeckIndex] = listView.GetContentPosition();
			_viewData.OnChangedDeck(tabIndex);
			SetupSupportDeckView();
			global::UnityEngine.Vector2[] listAnchoredPositions = _listAnchoredPositions;
			int num = listAnchoredPositions.Length;
			_listView.SetContentPosition(listAnchoredPositions[tabIndex]);
			_listView.ScrollRect.LayoutComplete();
		}

		private void SetCallback()
		{
			_leftArrowButton.RemoveAllAndAddListener(MovePrevDeck);
			_rightArrowButton.RemoveAllAndAddListener(MoveNextDeck);
		}

		public void MovePrevDeck()
		{
			_characterTabGroup.MovePrevTab();
		}

		public void MoveNextDeck()
		{
			_characterTabGroup.MoveNextTab();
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
