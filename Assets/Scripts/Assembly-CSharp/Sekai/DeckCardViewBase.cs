using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckCardViewBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage leaderImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite leaderSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite subLeaderSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject existObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _expandClickObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject plusObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObj;

		protected CardDeckCutOutViewDataBase viewData;

		private global::Sekai.UI.CustomButton button;

		private global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClickEvent;

		private global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPressEvent;

		private bool _isActiveExpandClick;

		public global::Sekai.UI.CustomButton Button => button;

		public bool EnableToutch
		{
			get
			{
				if (button != null)
				{
					return button.enabled;
				}
				return false;
			}
			set
			{
				if (button != null)
				{
					button.enabled = value;
				}
			}
		}

		public bool VisiblePlus
		{
			get
			{
				return plusObj.activeSelf;
			}
			set
			{
				plusObj.SetActive(value);
			}
		}

		public bool VisibleLock
		{
			get
			{
				return lockObj.activeSelf;
			}
			set
			{
				lockObj.SetActive(value);
				EnableToutch = !value;
			}
		}

		protected virtual void Awake()
		{
			button = GetComponent<global::Sekai.UI.CustomButton>();
			button.OnLongPressEvent = OnLongPress;
		}

		public virtual void Setup(CardDeckCutOutViewDataBase data, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClick = null, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPress = null)
		{
			viewData = data;
			onClickEvent = onClick;
			onLongPressEvent = onLongPress;
			SetView();
		}

		public void SetActiveExpandClick(bool active)
		{
			_isActiveExpandClick = active;
			if (_expandClickObj != null)
			{
				_expandClickObj.SetActive(active);
			}
		}

		public void SetView()
		{
			bool flag = viewData.ExistsCard();
			if (flag != existObj.activeSelf)
			{
				existObj.SetActive(flag);
			}
			if (flag == emptyObj.activeSelf)
			{
				emptyObj.SetActive(!flag);
			}
			if (button != null)
			{
				button.EnableLongPress = flag;
			}
			if (selectedObj != null)
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = viewData;
				selectedObj.SetActive(cardDeckCutOutViewDataBase.IsSelected);
			}
			if (_expandClickObj != null)
			{
				global::UnityEngine.GameObject expandClickObj = _expandClickObj;
				if (expandClickObj is null)
				{
					throw new global::System.NullReferenceException();
				}
				expandClickObj.SetActive(_isActiveExpandClick || !flag);
			}
		}

		public void UpdateLeaderDisplay(bool forceHide = false)
		{
			if (leaderImage == null)
			{
				return;
			}
			int memberIndex = viewData.MemberIndex;
			bool activeSelf = leaderImage.gameObject.activeSelf;
			if ((uint)memberIndex > 1u || forceHide)
			{
				if (activeSelf)
				{
					leaderImage.gameObject.SetActive(value: false);
				}
				return;
			}
			if (!activeSelf)
			{
				leaderImage.gameObject.SetActive(value: true);
			}
			leaderImage.sprite = ((memberIndex != 0) ? subLeaderSprite : leaderSprite);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(onClickEvent, viewData);
		}

		private void OnLongPress()
		{
			global::CP.SystemUtility.SafeCallback(onLongPressEvent, viewData);
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = viewData;
			if (cardDeckCutOutViewDataBase != null)
			{
				
				
			}
			else
			{
				global::CP.LogUtility.LogError("viewDataがない");
			}
		}
	}
}
