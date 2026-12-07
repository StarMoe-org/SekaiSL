using System;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CostumeSelectMVSettings : global::UnityEngine.MonoBehaviour
	{
		private enum Status
		{
			None,
			Opening,
			Open,
			Closing,
			Close
		}

		private const float BACKGROUND_HEIGHT = 126f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject description;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton setMvButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage arrowSprite;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox checkBox;

		private Status status;

		private global::UnityEngine.Vector3 openScale = new global::UnityEngine.Vector3
		{
			x = -1f,
			y = 1f,
			z = 1f
		};

		private global::UnityEngine.Vector3 closeScale = global::UnityEngine.Vector3.one;

		private MasterGameCharacter masterGameCharacter;

		private UnitType unitType;

		private bool backupFixCostume;

		private bool _isEnableSubmit;

		private bool _isMVOnlyDeckEdit;

		private int _mvOnlyDeckMemberIndex;

		public bool IsFixCostume { get; private set; }

		public bool IgnoreFixCostumeUserData { get; private set; }

		private UnitType UnitType { get; set; }

		public void Setup(MasterGameCharacter masterChara, UnitType unit, bool isMVOnlyDeckEdit, int mvOnlyDeckMemberIndex)
		{
			masterGameCharacter = masterChara;
			UIPartsCheckBox uIPartsCheckBox = checkBox;
			UnitType = unit;
			uIPartsCheckBox.Check = false;
			global::UnityEngine.RectTransform rectTransform = contentRoot;
			status = Status.Close;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				y = anchoredPosition.y
			};
			arrowSprite.transform.localScale = closeScale;
			_isMVOnlyDeckEdit = isMVOnlyDeckEdit;
			_mvOnlyDeckMemberIndex = mvOnlyDeckMemberIndex;
			UIPartsCheckBox uIPartsCheckBox2;
			bool flag;
			if (isMVOnlyDeckEdit)
			{
				MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume = MVOnlyDeckCacheData.LoadFromStorage().MVOnlyDeckFixCostume;
				int characterId = mVOnlyDeckFixCostume.characterId;
				int id = masterChara.id;
				uIPartsCheckBox2 = checkBox;
				flag = characterId == id && mVOnlyDeckFixCostume.unit == unit.ToString();
			}
			else
			{
				uIPartsCheckBox2 = checkBox;
				flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsFixCostume(masterChara.id, unit.ToString());
			}
			uIPartsCheckBox2.Check = flag;
			IsFixCostume = flag;
			backupFixCostume = flag;
			SetBackgroundSize();
			description.SetActive(value: false);
			checkBox.gameObject.SetActive(value: false);
			IgnoreFixCostumeUserData = false;
			SetCallback();
			_isEnableSubmit = true;
		}

		public void SetEnableSubmit(bool enable)
		{
			_isEnableSubmit = enable;
		}

		private void SetCallback()
		{
			setMvButton.RemoveAllAndAddListener(OnClickOpenButton);
			checkBox.OnCheckValueChanged = OnFixMV;
		}

		private void OnFixMV(bool isFixed)
		{
			IsFixCostume = isFixed;
		}

		private void OnClickOpenButton()
		{
			switch (status)
			{
			case Status.Close:
				Open();
				break;
			case Status.Open:
				Close();
				break;
			}
		}

		private void Open()
		{
			status = Status.Opening;
			SetBackgroundSize();
			arrowSprite.transform.localScale = openScale;
			contentRoot.DOAnchorPosX(544f, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic).OnComplete(() =>
			{
				description.SetActive(value: true);
				checkBox.gameObject.SetActive(value: true);
				status = Status.Open;
			});
		}

		private void Close()
		{
			status = Status.Closing;
			SetBackgroundSize();
			description.SetActive(value: false);
			checkBox.gameObject.SetActive(value: false);
			arrowSprite.transform.localScale = closeScale;
			contentRoot.DOAnchorPosX(0f, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic).OnComplete(() =>
			{
				status = Status.Close;
			});
		}

		private void SetBackgroundSize()
		{
			global::UnityEngine.RectTransform rectTransform = background;
			Status status = this.status;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = (((uint)(status + -1) >= 2u) ? 170f : 712f),
				y = 126f
			};
		}

		public void Submit()
		{
			if (!_isEnableSubmit)
			{
				return;
			}
			bool flag = backupFixCostume;
			bool flag2 = IsFixCostume;
			if (flag == flag2)
			{
				IgnoreFixCostumeUserData = false;
			}
			else if (_isMVOnlyDeckEdit)
			{
				MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
				MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
				int mvOnlyDeckMemberIndex = _mvOnlyDeckMemberIndex;
				if ((uint)mvOnlyDeckMemberIndex >= (uint)mVOnlyDeckCostumeDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
				if (mVOnlyDeckCharacterDatas == null)
				{
					throw new global::System.NullReferenceException();
				}
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[mvOnlyDeckMemberIndex];
				int num = 0;
				long num2 = 0L;
				bool flag3;
				while (true)
				{
					int num3 = mVOnlyDeckCharacterDatas.Length;
					flag3 = IsFixCostume;
					if (num >= num3)
					{
						break;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = mVOnlyDeckCharacterDatas[(nint)num2];
					MasterGameCharacter masterGameCharacter = this.masterGameCharacter;
					int characterId = mVOnlyDeckCharacterLocalData.characterId;
					int id = masterGameCharacter.id;
					if (flag3)
					{
						if (characterId == id)
						{
							MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas2 = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
							MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData2 = new MVOnlyDeckCostumeLocalData(num, UnitType);
							int headCostume3dId = mVOnlyDeckCostumeLocalData.headCostume3dId;
							int hairCostume3dId = mVOnlyDeckCostumeLocalData.hairCostume3dId;
							mVOnlyDeckCostumeLocalData2.headCostume3dId = headCostume3dId;
							mVOnlyDeckCostumeLocalData2.hairCostume3dId = hairCostume3dId;
							mVOnlyDeckCostumeLocalData2.bodyCostume3dId = mVOnlyDeckCostumeLocalData.bodyCostume3dId;
							object obj = mVOnlyDeckCostumeLocalData2;
							if (((!mVOnlyDeckCostumeDatas2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							if ((uint)num >= (uint)mVOnlyDeckCostumeDatas2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							mVOnlyDeckCostumeDatas2[(nint)num2] = mVOnlyDeckCostumeLocalData2;
						}
					}
					else if (characterId == id)
					{
						UnitType unitType = UnitType;
						if (mVOnlyDeckCharacterLocalData.unit != unitType.ToString())
						{
							MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas3 = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
							MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData3 = new MVOnlyDeckCostumeLocalData(num, UnitType.none);
							if (mVOnlyDeckCostumeDatas3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (mVOnlyDeckCostumeLocalData3 != null)
							{
								object obj2 = mVOnlyDeckCostumeLocalData3;
								if (((!mVOnlyDeckCostumeDatas3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							if ((uint)num >= (uint)mVOnlyDeckCostumeDatas3.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							mVOnlyDeckCostumeDatas3[(nint)num2] = mVOnlyDeckCostumeLocalData3;
						}
					}
					mVOnlyDeckCharacterDatas = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
					num++;
					num2++;
				}
				MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume;
				if (flag3)
				{
					UnitType unitType2 = UnitType;
					mVOnlyDeckCacheData.MVOnlyDeckFixCostume.unit = unitType2.ToString();
					mVOnlyDeckFixCostume = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
					mVOnlyDeckFixCostume.UnitType = UnitType;
					mVOnlyDeckFixCostume.characterId = this.masterGameCharacter.id;
				}
				else
				{
					mVOnlyDeckCacheData.MVOnlyDeckFixCostume = new MVOnlyDeckFixCostumeLocalData(UnitType.none);
					mVOnlyDeckFixCostume = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
				}
				MVOnlyDeckCacheData mVOnlyDeckCacheData2 = MVOnlyDeckCacheData.SaveMVOnlyDeckCacheData(mVOnlyDeckFixCostume);
			}
			else
			{
				APIExecutor instance;
				object caller;
				if (flag2)
				{
					IgnoreFixCostumeUserData = false;
					UserFixCostumeRequest userFixCostumeRequest = new UserFixCostumeRequest();
					userFixCostumeRequest.unit = UnitType.ToString();
					
					instance = APIExecutor.Instance;
					
				}
				else
				{
					MasterGameCharacter masterGameCharacter2 = this.masterGameCharacter;
					IgnoreFixCostumeUserData = true;
					
					instance = APIExecutor.Instance;
					
				}
				
			}
		}
	}
}
