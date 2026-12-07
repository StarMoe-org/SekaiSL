using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class WorldMapArea : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform balloonRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage namePlateSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform areaNameRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText areaNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform hereRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform shopIconRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject balloonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject shopIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _limitedAreaButton;

		private MasterAreaModel masterArea;

		private global::UnityEngine.Camera uiCamera;

		private WorldMapCamera worldMapCamera;

		private global::UnityEngine.Vector3 contentScale = global::UnityEngine.Vector3.one;

		private WorldMapAreaContainer container;

		private UserArea userArea;

		private global::System.Collections.Generic.List<global::Sekai.MasterActionSet> masterActionSetList;

		private global::System.Collections.Generic.Dictionary<int, bool> actionSetStatusDict;

		private WorldMapBalloon balloon;

		private int balloonShowIndex;

		private global::System.Collections.Generic.List<global::Sekai.MasterShop> masterShopList;

		private MasterReleaseCondition masterReleaseCondition;

		public global::System.Action<global::Sekai.WorldMapArea> OnClickArea { get; set; }

		public MasterAreaModel MasterArea => masterArea;

		public global::UnityEngine.Transform HereRoot => hereRoot;

		public WorldMapAreaContainer Container => container;

		public bool IsStay { get; set; }

		public MasterReleaseCondition MasterReleaseCondition => masterReleaseCondition;

		public void Setup(WorldMapAreaContainer container, global::UnityEngine.Camera uiCamera, WorldMapCamera worldMapCamera, UserArea userArea, AreaTimeType areaTimeType)
		{
			this.container = container;
			this.worldMapCamera = worldMapCamera;
			this.uiCamera = uiCamera;
			masterArea = new MasterAreaModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(container.AreaId));
			masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterArea.ReleaseConditionId);
			container.IsLock = userArea.userAreaStatus.Type != UserAreaStatusType.released;
			MasterAreaModel masterAreaModel = masterArea;
			areaNameText.text = masterAreaModel.DisplayName;
			global::UnityEngine.RectTransform rectTransform = namePlateSprite.rectTransform;
			float preferredWidth = areaNameText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = namePlateSprite.rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 64f,
				y = sizeDelta.y
			};
			global::System.Delegate obj = global::System.Delegate.Combine(worldMapCamera.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			worldMapCamera.OnUpdateViewCamera = obj as global::System.Action;
			container.GestureHandler.OnClickEvent.RemoveAllListeners();
			container.GestureHandler.OnClickEvent.AddListener(OnClick);
			_limitedAreaButton.SetActive(isActive: false);
			balloonShowIndex = 0;
			SetupBalloon(userArea, areaTimeType);
			SetUpShopIcons();
			if (masterArea.IsCollaborationRealityWorld)
			{
				global::UnityEngine.Transform transform = hereRoot.transform;
				global::UnityEngine.Vector3 localPosition = hereRoot.transform.localPosition;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = 40f
				};
			}
		}

		public void SetupLimitedArea(global::UnityEngine.Camera uiCamera, WorldMapCamera worldMapCamera, MasterArea masterArea, UserArea userArea, AreaTimeType areaTimeType)
		{
			this.worldMapCamera = worldMapCamera;
			this.uiCamera = uiCamera;
			this.masterArea = new MasterAreaModel(masterArea);
			masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterArea.releaseConditionId);
			MasterAreaModel masterAreaModel = this.masterArea;
			areaNameText.text = masterAreaModel.DisplayName;
			global::UnityEngine.RectTransform rectTransform = namePlateSprite.rectTransform;
			float preferredWidth = areaNameText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = namePlateSprite.rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 64f,
				y = sizeDelta.y
			};
			global::System.Delegate obj = global::System.Delegate.Combine(worldMapCamera.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			worldMapCamera.OnUpdateViewCamera = obj as global::System.Action;
			_limitedAreaButton.SetActive(isActive: true);
			_limitedAreaButton.RemoveAllAndAddListener(OnClick);
			balloonShowIndex = 0;
			SetupBalloon(userArea, areaTimeType);
			if (this.masterArea.IsCollaborationRealityWorld)
			{
				global::UnityEngine.Transform transform = hereRoot.transform;
				global::UnityEngine.Vector3 localPosition = hereRoot.transform.localPosition;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = 40f
				};
			}
		}

		public void UpdateStatus(UserArea userArea, AreaTimeType areaTimeType)
		{
			WorldMapCamera worldMapCamera = this.worldMapCamera;
			global::System.Delegate obj = global::System.Delegate.Combine(worldMapCamera.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			worldMapCamera.OnUpdateViewCamera = obj as global::System.Action;
			SetupBalloon(userArea, areaTimeType);
		}

		private void SetupBalloon(UserArea userArea, AreaTimeType areaTimeType)
		{
			this.userArea = userArea;
			masterActionSetList = new global::System.Collections.Generic.List<global::Sekai.MasterActionSet>();
			actionSetStatusDict = new global::System.Collections.Generic.Dictionary<int, bool>();
			if (userArea != null)
			{
				UserActionSet[] actionSets = userArea.actionSets;
				if (actionSets != null)
				{
					int num = actionSets.Length;
					if (num != 0 && num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							UserActionSet userActionSet = actionSets[(nint)num2];
							MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
							if (masterActionSet != null)
							{
								int[] characterIds = masterActionSet.characterIds;
								if (characterIds != null && characterIds.Length != 0 && !string.IsNullOrEmpty(masterActionSet.scenarioId) && AreaUtility.IsMatchAreaTimeType(masterActionSet, areaTimeType))
								{
									masterActionSetList.Add(masterActionSet);
									actionSetStatusDict.Add(masterActionSet.id, "unread" == userActionSet.status);
								}
							}
							if (num3 + 1 >= actionSets.Length)
							{
								break;
							}
							num2++;
							num3++;
						}
					}
				}
			}
			int count = masterActionSetList.Count;
			if (count >= 1)
			{
				WorldMapBalloon worldMapBalloon = balloon;
				int num4 = balloonShowIndex;
				balloonShowIndex = ((num4 >= 0) ? ((num4 >= count) ? (count + -1) : num4) : 0);
				if (worldMapBalloon == null)
				{
					balloon = global::CP.GameObjectUtility.Instantiate<WorldMapBalloon>(balloonPrefab, balloonRoot);
				}
				balloon.gameObject.SetActive(value: true);
				global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list = masterActionSetList;
				int index = balloonShowIndex;
				WorldMapBalloon worldMapBalloon2 = balloon;
				MasterActionSet masterActionSet2 = list[index];
				global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list2 = masterActionSetList;
				int index2 = balloonShowIndex;
				worldMapBalloon2.Setup(masterActionSet2.characterIds, actionSetStatusDict[list2[index2].id]).Forget();
				if (masterArea.IsCollaborationRealityWorld)
				{
					balloon.SetupRealityCollaboWorldView();
				}
			}
			else if (balloon != null)
			{
				balloon.gameObject.SetActive(value: false);
			}
		}

		private void SetUpShopIcons()
		{
			masterShopList = new global::System.Collections.Generic.List<global::Sekai.MasterShop>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap == null)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterShop> enumerator = masterShopMap.Values.OrderBy((MasterShop x) => x.seq).GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				MasterShop current = enumerator.Current;
				WorldMapAreaContainer worldMapAreaContainer = container;
				if (current.areaId != worldMapAreaContainer.AreaId)
				{
					continue;
				}
				if (!hashSet.Contains(current.shopType))
				{
					if (!AreaUtility.IsShopReleased(current))
					{
						continue;
					}
					bool flag = hashSet.Add(current.shopType);
					
					
					
					
					num++;
				}
				masterShopList.Add(current);
			}
		}

		private void OnEnable()
		{
			if (this.worldMapCamera != null)
			{
				WorldMapCamera worldMapCamera = this.worldMapCamera;
				global::System.Delegate obj = global::System.Delegate.Remove(worldMapCamera.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
				if (obj is not null && !(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				worldMapCamera.OnUpdateViewCamera = obj as global::System.Action;
				WorldMapCamera worldMapCamera2 = this.worldMapCamera;
				global::System.Delegate obj2 = global::System.Delegate.Combine(worldMapCamera2.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
				if (obj2 is not null && !(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				worldMapCamera2.OnUpdateViewCamera = obj2 as global::System.Action;
			}
		}

		private void OnDisable()
		{
			WorldMapCamera worldMapCamera = this.worldMapCamera;
			global::System.Delegate obj = global::System.Delegate.Remove(worldMapCamera.OnUpdateViewCamera, new global::System.Action(OnUpdateViewWorldMapCamera));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			worldMapCamera.OnUpdateViewCamera = obj as global::System.Action;
		}

		public void Highlight()
		{
			container.Highlight();
			ColorFader component = GetComponent<ColorFader>();
			if (!(component == null))
			{
				component.IncludeChildren = true;
				bool flag = component.FindFadeTarget();
				component.Set(ColorUtility.WHITE_ALPHA_1);
				areaNameText.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}
		}

		public void Lowlight()
		{
			container.Lowlight();
			ColorFader colorFader = GetComponent<ColorFader>();
			if (colorFader == null)
			{
				colorFader = gameObject.AddComponent<ColorFader>();
			}
			colorFader.IncludeChildren = true;
			bool flag = colorFader.FindFadeTarget();
			colorFader.Set(new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			});
			areaNameText.color = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
		}

		private void OnUpdateViewWorldMapCamera()
		{
			if (!(container == null))
			{
				WorldMapCamera worldMapCamera = this.worldMapCamera;
				global::UnityEngine.Transform hUDIconRoot = container.HUDIconRoot;
				global::UnityEngine.Vector3 position = worldMapCamera.ViewCamera.WorldToScreenPoint(hUDIconRoot.position);
				global::UnityEngine.Vector3 position2 = uiCamera.ScreenToWorldPoint(position);
				button.transform.position = position2;
				transform.position = position2;
				ScreenManager instance = ScreenManager.Instance;
				WorldMapCamera worldMapCamera2 = this.worldMapCamera;
				float x = instance.ContentSize.x;
				float y = instance.ContentSize.y;
				float orthoSize = worldMapCamera2.OrthoSize;
				WorldMapAreaContainer worldMapAreaContainer = container;
				contentScale.x = y / x * 0.5f * (1f - orthoSize + (1f - orthoSize)) + 1f;
				contentScale.y = y / x * 0.5f * (1f - orthoSize + (1f - orthoSize)) + 1f;
				global::UnityEngine.Transform hUDNameRoot = worldMapAreaContainer.HUDNameRoot;
				global::UnityEngine.Vector3 position3 = worldMapCamera2.ViewCamera.WorldToScreenPoint(hUDNameRoot.position);
				global::UnityEngine.Vector3 position4 = uiCamera.ScreenToWorldPoint(position3);
				areaNameRoot.transform.position = position4;
				areaNameRoot.transform.localScale = contentScale;
				WorldMapCamera worldMapCamera3 = this.worldMapCamera;
				global::UnityEngine.Transform hUDBalloonRoot = container.HUDBalloonRoot;
				global::UnityEngine.Vector3 position5 = worldMapCamera3.ViewCamera.WorldToScreenPoint(hUDBalloonRoot.position);
				global::UnityEngine.Vector3 position6 = uiCamera.ScreenToWorldPoint(position5);
				balloonRoot.transform.position = position6;
				balloonRoot.transform.localScale = contentScale;
			}
		}

		public bool IsExistNewTalk()
		{
			global::System.Collections.Generic.Dictionary<int, bool> dictionary = actionSetStatusDict;
			if (dictionary != null)
			{
				if (dictionary.Count < 1)
				{
					return false;
				}
				return actionSetStatusDict.Values.Any((bool x) => x);
			}
			return false;
		}

		private void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(OnClickArea, this);
		}

		public void SwitchBalloon()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list = masterActionSetList;
			int count = list.Count;
			if (count >= 2)
			{
				int num = balloonShowIndex;
				WorldMapBalloon worldMapBalloon = balloon;
				int num2 = num + 1;
				int num3 = num + 1;
				int num4 = count;
				int num5 = num3;
				balloonShowIndex = num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * count;
				int num6 = num + 1;
				int num7 = num + 1;
				int num8 = count;
				int num9 = num7;
				MasterActionSet masterActionSet = list[num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * count];
				global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list2 = masterActionSetList;
				int index = balloonShowIndex;
				worldMapBalloon.ChangeTo(masterActionSet.characterIds, actionSetStatusDict[list2[index].id]);
			}
		}
	}
}
