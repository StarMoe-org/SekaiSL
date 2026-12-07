using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PlayListWorldCell : global::UnityEngine.MonoBehaviour
	{
		public class Data
		{
			private const string WORLD_IMAGE_NAME = "img_worldMap_areaS{0}";

			private const string WORLD_IMAGE_NAME_DESABLE = "img_worldMap_areaS{0}_dsb";

			private const string WORLD_IMAGE_NAME_EVOLVED = "img_worldMap_areaS{0}_evolved";

			private const string WORLD_IMAGE_NAME_DESABLE_EVOLVED = "img_worldMap_areaS{0}_dsb_evolved";

			private const string WORLD_IMAGE_NAME_EFFECT = "img_worldMap_areaS{0}_eff";

			private const string WORLD_IMAGE_NAME_EFFECT_EVOLVED = "img_worldMap_areaS{0}_eff_evolved";

			public readonly int Index;

			public readonly MasterAreaPlaylist MasterPlayList;

			public readonly MasterAreaModel MasterAreaModel;

			public readonly UserArea UserArea;

			public readonly MasterReleaseCondition MasterReleaseConditionData;

			public readonly AreaTimeType AreaTimeType;

			public readonly string TimeLimitText;

			public readonly bool ExistsTimeLimitText;

			public readonly string AssetBundleName;

			public readonly string WorldImageFileName;

			public readonly string EffectImageFileName;

			public readonly bool IsLimitedArea;

			private readonly global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell.BalloonData> balloonDataList = new global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell.BalloonData>();

			private int balloonShowIndex;

			public global::System.Collections.Generic.List<global::Sekai.MasterShop> MasterShopList { get; }

			public bool ExistsEffectImageFile => !EffectImageFileName.IsNullOrEmpty();

			public bool IsAreaReleased => UserArea?.userAreaStatus?.status == "released";

			public bool IsOutOfRing => MasterAreaModel.IsOutOfRing;

			public bool IsCenterOfRing => MasterAreaModel.IsCenterOfRing;

			public bool IsOnRing => MasterAreaModel.IsOnRing;

			public bool HasBalloon => balloonDataList.Any();

			public bool EnableSwitchBalloon => balloonDataList.Count > 1;

			public bool IsCollaborationRealityWorld => MasterAreaModel.IsCollaborationRealityWorld;

			public BalloonData CurrentBalloonData
			{
				get
				{
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell.BalloonData> list = balloonDataList;
					int num = balloonShowIndex;
					bool isNew;
					MasterActionSet masterActionSet2;
					if (num < list.Count)
					{
						BalloonData balloonData = list[num];
						MasterActionSet masterActionSet = balloonData.MasterActionSet;
						isNew = balloonData.IsNew;
						masterActionSet2 = masterActionSet;
					}
					else
					{
						masterActionSet2 = null;
						isNew = false;
					}
					return new BalloonData
					{
						MasterActionSet = masterActionSet2,
						IsNew = isNew
					};
				}
			}

			public Data(int index, MasterAreaPlaylist masterPlayList, MasterAreaModel masterAreaModel, UserArea userArea, MasterReleaseCondition masterReleaseConditionData, AreaTimeType areaTimeType)
			{
				Index = index;
				MasterPlayList = masterPlayList;
				MasterAreaModel = masterAreaModel;
				UserArea = userArea;
				MasterReleaseConditionData = masterReleaseConditionData;
				AreaTimeType = areaTimeType;
				string timeLimitText;
				if (ExistsTimeLimitText = masterAreaModel.ShouldShowLimitedView)
				{
					string format;
					object[] array;
					if (masterAreaModel.IsCollaborationRealityWorld)
					{
						global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(masterAreaModel.EndAt);
						format = WordingManager.Get("WORD_END_AT_WITHOUT_YEAR_FORMAT");
						array = new object[4];
						object obj = dateTime.Month;
						if (obj == null || obj is object)
						{
							array[0] = obj;
							object obj2 = dateTime.Day;
							if (obj2 == null || obj2 is object)
							{
								array[1] = obj2;
								object obj3 = dateTime.Hour;
								if (obj3 == null || obj3 is object)
								{
									array[2] = obj3;
									object obj4 = dateTime.Minute;
									if (obj4 != null)
									{
										if (!(obj4 is object))
										{
											throw new global::System.ArrayTypeMismatchException();
										}
										array[3] = obj4;
									}
									else
									{
										array[3] = obj4;
									}
									timeLimitText = string.Format(format, array);
									goto IL_0551;
								}
							}
						}
					}
					else
					{
						global::System.DateTime dateTime2 = TimeUtility.TimestampToDateTime(masterAreaModel.StartAt);
						global::System.DateTime dateTime3 = TimeUtility.TimestampToDateTime(masterAreaModel.EndAt);
						format = WordingManager.Get("WORD_END_AT_FORMAT");
						array = new object[5];
						object obj6 = dateTime3.Year;
						if (obj6 == null || obj6 is object)
						{
							array[0] = obj6;
							object obj7 = dateTime3.Month;
							if (obj7 == null || obj7 is object)
							{
								array[1] = obj7;
								object obj8 = dateTime3.Day;
								if (obj8 == null || obj8 is object)
								{
									array[2] = obj8;
									object obj9 = dateTime3.Hour;
									if (obj9 == null || obj9 is object)
									{
										array[3] = obj9;
										object obj10 = dateTime3.Minute;
										if (obj10 != null)
										{
											if (!(obj10 is object))
											{
												throw new global::System.ArrayTypeMismatchException();
											}
											array[4] = obj10;
										}
										else
										{
											array[4] = obj10;
										}
										timeLimitText = string.Format(format, array);
										goto IL_0551;
									}
								}
							}
						}
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				timeLimitText = string.Empty;
				IL_0551:
				TimeLimitText = timeLimitText;
				AssetBundleName = AreaUtility.GetAssetBundleName(masterAreaModel.Master);
				string arg = masterAreaModel.Id.ToString("00");
				bool isAreaEvolved = masterAreaModel.IsAreaEvolved;
				if (IsAreaReleased)
				{
					string format2;
					if (isAreaEvolved)
					{
						WorldImageFileName = $"img_worldMap_areaS{arg}_evolved";
						format2 = "img_worldMap_areaS{0}_eff_evolved";
					}
					else
					{
						WorldImageFileName = $"img_worldMap_areaS{arg}";
						format2 = "img_worldMap_areaS{0}_eff";
					}
					EffectImageFileName = string.Format(format2, arg);
				}
				else
				{
					WorldImageFileName = string.Format((!isAreaEvolved) ? "img_worldMap_areaS{0}_dsb" : "img_worldMap_areaS{0}_dsb_evolved", arg);
				}
				IsLimitedArea = masterAreaModel.IsLimitedArea;
				SetupBalloonData();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
				global::System.Collections.Generic.List<global::Sekai.MasterShop> list;
				if (masterShopMap != null)
				{
					list = (from m in masterShopMap.Values.Where((MasterShop m) =>
						{
							MasterAreaModel masterAreaModel2 = MasterAreaModel;
							return m.areaId == masterAreaModel2.Id;
						})
						where AreaUtility.IsShopReleased(m)
						select m).Distinct((MasterShop m) => m.shopType).ToList();
					if (masterShopMap == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else
				{
					list = null;
				}
				MasterShopList = list;
				return;
			}

			private void SetupBalloonData()
			{
				if (UserArea == null || MasterAreaModel.IsOutOfRing)
				{
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.UserActionSet> list = ((!UserArea.actionSets.IsNullOrEmpty()) ? UserArea.actionSets.ToList() : new global::System.Collections.Generic.List<global::Sekai.UserActionSet>());
				if (MasterAreaModel.HasSubArea)
				{
					
					MasterAreaModel subAreaModel = MasterAreaModel.SubAreaModel;
					
					
				}
				UserActionSet[] array = list.ToArray();
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserActionSet userActionSet = array[(nint)num];
						MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
						if (masterActionSet != null)
						{
							int[] characterIds = masterActionSet.characterIds;
							if (characterIds != null && characterIds.Length != 0 && (masterActionSet.actionSetType == "normal" || masterActionSet.actionSetType == "limited" || masterActionSet.actionSetType == "must_be_unique_in_area" || masterActionSet.actionSetType == "piapro_unit_not_mixed_in_area") && !string.IsNullOrEmpty(masterActionSet.scenarioId) && AreaUtility.IsMatchAreaTimeType(masterActionSet, AreaTimeType))
							{
								global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell.BalloonData> list2 = balloonDataList;
								bool isNew = "unread" == userActionSet.status;
								list2.Add(new BalloonData
								{
									MasterActionSet = masterActionSet,
									IsNew = isNew
								});
							}
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (HasBalloon)
				{
					int count = balloonDataList.Count;
					int num3 = balloonShowIndex;
					balloonShowIndex = ((num3 >= 0) ? ((num3 <= count + -1) ? num3 : (count + -1)) : 0);
				}
			}

			public void SwitchBalloon()
			{
				if (EnableSwitchBalloon)
				{
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell.BalloonData> list = balloonDataList;
					int num = balloonShowIndex;
					int count = list.Count;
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
				}
			}

			public bool IsExistNewTalk()
			{
				return balloonDataList.Any((BalloonData d) => d.IsNew);
			}
		}

		public struct BalloonData
		{
			public MasterActionSet MasterActionSet;

			public bool IsNew;

			public BalloonData(MasterActionSet masterActionSet, bool isNew)
			{
				MasterActionSet = masterActionSet;
				IsNew = isNew;
			}
		}

		private const float MAX_LIMITED_NAME_TEXT_WIDTH = 680f;

		private const float MIN_LIMITED_NAME_TEXT_WIDTH = 552f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform balloonRoot;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.GameObject hereIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] worldNames;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage defaultWorldNameBase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage limitedWorldNameBase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage limitedWorldNameBaseTitle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage effectImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject balloonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockIconObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage image;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject shopIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform shopIconRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh alivableAtText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh realityCollaboLimitText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform realityCollaboAreaViewRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform frontEffectRoot;

		[global::UnityEngine.SerializeField]
		private PlayListGroupAreaView groupAreaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		public global::System.Action<global::Sekai.PlayListWorldCell> OnClickCell;

		public global::System.Action<global::Sekai.PlayListWorldCell, int> OnClickGroupArea;

		private bool isSelected;

		private WorldMapBalloon balloon;

		private global::UnityEngine.CanvasGroup canvasGroup;

		private float defaultAnimateValue;

		private float animateValue;

		private global::System.Threading.CancellationTokenSource groupAreaCts = new global::System.Threading.CancellationTokenSource();

		private global::Sekai.UI.CustomUIParticle backEffectParticle;

		public PlayListGroupAreaView GroupAreaView => groupAreaView;

		public Data CellData { get; private set; }

		public bool IsPlayingReleaseAnimation => groupAreaView.IsPlayingReleaseAnimation;

		private global::UnityEngine.CanvasGroup CachedCanvasGroup
		{
			get
			{
				if (canvasGroup == null)
				{
					canvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
				}
				return canvasGroup;
			}
		}

		public void Setup(Data cellData)
		{
			CellData = cellData;
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(cellData.AssetBundleName);
			alivableAtText.SetActive(value: false);
			limitedWorldNameBase.gameObject.SetActive(value: false);
			realityCollaboAreaViewRoot.gameObject.SetActive(value: false);
			effectImage.gameObject.SetActive(cellData.IsAreaReleased);
			if (!cellData.EffectImageFileName.IsNullOrEmpty())
			{
				effectImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(cellData.EffectImageFileName);
				effectImage.SetNativeSize();
			}
			lockIconObj.SetActive(!cellData.IsAreaReleased && !cellData.MasterAreaModel.IsOutOfRing);
			image.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(cellData.WorldImageFileName);
			image.SetNativeSize();
			SetActiveLimitedAreaView();
			if (!cellData.IsLimitedArea)
			{
				if (!cellData.MasterAreaModel.IsOutOfRing)
				{
					goto IL_03d8;
				}
				if (!cellData.IsLimitedArea)
				{
					goto IL_02cf;
				}
			}
			UpdateWorldNameBase(cellData.MasterAreaModel);
			UpdateWorldNameLabel(cellData.MasterAreaModel);
			IL_02cf:
			if (frontEffectRoot.childCount <= 0)
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("Effect_front"), frontEffectRoot);
			}
			if (backEffectRoot.childCount <= 0)
			{
				global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("effect_back"), backEffectRoot);
				if (gameObject2 != null)
				{
					backEffectParticle = gameObject2.GetComponentInChildren<global::Sekai.UI.CustomUIParticle>();
				}
			}
			IL_03d8:
			SetupBalloon();
			SetUpShopIcons();
			float num = UnityEngine.Random.Range(0f, 360f);
			PlayListGroupAreaView playListGroupAreaView = groupAreaView;
			defaultAnimateValue = num;
			playListGroupAreaView.SetActiveAreaGroup(isActive: false);
			if (cellData.MasterAreaModel.HasSubArea)
			{
				
				MasterAreaModel masterAreaModel = cellData.MasterAreaModel;
				
			}
		}

		private void SetActiveLimitedAreaView()
		{
			if (CellData.MasterAreaModel.IsOutOfRing)
			{
				defaultWorldNameBase.gameObject.SetActive(value: false);
				limitedWorldNameBase.gameObject.SetActive(value: false);
				frontEffectRoot.gameObject.SetActive(value: true);
				backEffectRoot.gameObject.SetActive(value: true);
			}
			else if (CellData.MasterAreaModel.IsCollaborationRealityWorld)
			{
				defaultWorldNameBase.gameObject.SetActive(value: false);
				realityCollaboAreaViewRoot.gameObject.SetActive(value: true);
				alivableAtText.gameObject.SetActive(value: false);
				Data data = CellData;
				alivableAtText.text = data.TimeLimitText;
				Data data2 = CellData;
				realityCollaboLimitText.text = data2.TimeLimitText;
			}
			else
			{
				Data data3 = CellData;
				global::Sekai.UI.CustomImage customImage = defaultWorldNameBase;
				bool isLimitedArea = data3.IsLimitedArea;
				customImage.gameObject.SetActive(!isLimitedArea);
				limitedWorldNameBase.gameObject.SetActive(isLimitedArea);
				frontEffectRoot.gameObject.SetActive(isLimitedArea);
				backEffectRoot.gameObject.SetActive(isLimitedArea);
				alivableAtText.SetActive(isLimitedArea);
				Data data4 = CellData;
				alivableAtText.text = data4.TimeLimitText;
			}
		}

		private void UpdateWorldNameBase(MasterAreaModel areaModel)
		{
			switch (areaModel.AdditionalAreaType)
			{
			case AdditionalAreaType.april_fool:
				limitedWorldNameBaseTitle.SpriteName = "txt_aprilfool";
				break;
			case AdditionalAreaType.collaboration:
				limitedWorldNameBaseTitle.SpriteName = ((areaModel.Type != MasterAreaModel.AreaType.reality_world) ? "txt_collabo" : "txt_collabo_02");
				break;
			case AdditionalAreaType.none:
				limitedWorldNameBaseTitle.SetActive(active: false);
				global::CP.LogUtility.LogError($"想定外のAreaType: {areaModel.AdditionalAreaType}");
				break;
			}
			limitedWorldNameBaseTitle.SetNativeSize();
		}

		private void UpdateWorldNameLabel(MasterAreaModel areaModel)
		{
			limitedWorldNameBase.SpriteName = ((areaModel.AdditionalAreaType == AdditionalAreaType.collaboration) ? ((areaModel.Type != MasterAreaModel.AreaType.reality_world) ? "label_collabo" : "label_collabo_02") : "label_collabo");
			limitedWorldNameBase.SetNativeSize();
		}

		public void SetScale(float scale)
		{
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = scale,
				y = scale,
				z = scale
			};
			if (backEffectParticle != null)
			{
				backEffectParticle.SetScale(scale);
			}
		}

		public void SetupAreaName()
		{
			if (CellData != null)
			{
				global::Sekai.UI.CustomTextMesh[] array = worldNames;
				int num = 0;
				long num2 = 0L;
				int num3;
				while (true)
				{
					num3 = array.Length;
					if (num >= num3)
					{
						break;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterAreaModel masterAreaModel = CellData.MasterAreaModel;
					if (masterAreaModel == null)
					{
						throw new global::System.NullReferenceException();
					}
					array[(nint)num2].text = masterAreaModel.DisplayName;
					array = worldNames;
					num++;
					num2++;
				}
				if (num3 >= 1)
				{
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						if ((uint)num4 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.RectTransform rectTransform = array[(nint)num5].rectTransform;
						global::UnityEngine.Rect rect = worldNames[(nint)num5].rectTransform.rect;
						float preferredWidth = worldNames[(nint)num5].preferredWidth;
						global::UnityEngine.Rect rect2 = worldNames[(nint)num5].rectTransform.rect;
						global::UnityEngine.Rect rect3 = worldNames[(nint)num5].rectTransform.rect;
						rectTransform.sizeDelta = new global::UnityEngine.Vector2
						{
							x = rect.width + (preferredWidth - rect2.width),
							y = rect3.height
						};
						array = worldNames;
						num3 = array.Length;
						if (num4 + 1 >= num3)
						{
							break;
						}
						num5 = (uint)(num4 + 1);
						num4++;
					}
				}
				global::UnityEngine.RectTransform rectTransform2 = defaultWorldNameBase.rectTransform;
				global::UnityEngine.Rect rect4 = worldNames[0].rectTransform.rect;
				global::UnityEngine.Rect rect5 = worldNames[0].rectTransform.rect;
				rectTransform2.sizeDelta = new global::UnityEngine.Vector2
				{
					x = rect4.width + 50f,
					y = rect5.height
				};
				float preferredWidth2 = worldNames[0].preferredWidth;
				global::UnityEngine.RectTransform rectTransform3 = limitedWorldNameBase.rectTransform;
				global::UnityEngine.Vector2 sizeDelta = limitedWorldNameBase.rectTransform.sizeDelta;
				global::UnityEngine.Vector2 sizeDelta2 = default;
				float x;
				if (!(preferredWidth2 + 96f + 96f < 552f))
				{
					float num6 = preferredWidth2 + 96f + 96f;
					float num7 = 680f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					x = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					x = 552f;
				}
				sizeDelta2.x = x;
				sizeDelta2.y = sizeDelta.y;
				rectTransform3.sizeDelta = sizeDelta2;
			}
			else
			{
				global::CP.LogUtility.LogError("CellData is null");
			}
		}

		public void OnClickGroupAreaButton(int toMoveGroupAreaId)
		{
			OnClickGroupArea?.Invoke(this, toMoveGroupAreaId);
		}

		public void SetActiveAreaGroup(bool isActive)
		{
			groupAreaCts.Cancel();
			groupAreaCts = new global::System.Threading.CancellationTokenSource();
			SetActiveAreaGroupAsync(isActive, groupAreaCts.Token).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetActiveAreaGroupAsync(bool isActive, global::System.Threading.CancellationToken ct)
		{
			if (isActive)
			{
				groupAreaView.SetActiveAreaGroup(isActive: true);
				groupAreaView.PlayReleaseAnimationIfNeeded().Forget();
				await this.animator.PlayAsync("ShowGroupArea", ct);
				return;
			}
			bool activeInHierarchy = groupAreaView.gameObject.activeInHierarchy;
			global::UnityEngine.Animator animator = this.animator;
			if (activeInHierarchy)
			{
				if (!animator.GetNextAnimatorStateInfo(0).IsName("StayHideGroupArea"))
				{
					await this.animator.PlayAsync("HideGroupArea", ct);
				}
			}
			else
			{
				animator.Play("HideGroupArea", 0, 0.99f);
			}
			groupAreaView.SetActiveAreaGroup(isActive: false);
		}

		private void Update()
		{
			Data data = CellData;
			if (data != null && !data.MasterAreaModel.IsOutOfRing && !CellData.MasterAreaModel.IsCollaborationRealityWorld)
			{
				global::UnityEngine.Vector3 localPosition = image.transform.localPosition;
				float num = global::ReSekai.Decompiler.NativeImports.cosf((defaultAnimateValue + animateValue) / 180f * (float)3.141592653589793);
				image.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = num * 15f,
					z = localPosition.z
				};
				animateValue++;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			OnClickCell?.Invoke(this);
		}

		public void Show(float duration, float delay)
		{
			global::DG.Tweening.TweenCallback<float> tweenCallback2 = default;
			global::DG.Tweening.DOVirtual.DelayedCall(delay, () =>
			{
				global::DG.Tweening.TweenCallback<float> tweenCallback = tweenCallback2;
				float duration2 = duration;
				if (tweenCallback == null)
				{
					tweenCallback = (tweenCallback2 = (float value) =>
					{
						CachedCanvasGroup.alpha = value;
					});
				}
				global::DG.Tweening.DOVirtual.Float(0f, 1f, duration2, tweenCallback);
			});
		}

		public void Hide()
		{
			CachedCanvasGroup.alpha = 0f;
		}

		public void Hide(float duration, float delay)
		{
			global::DG.Tweening.TweenCallback<float> tweenCallback2 = default;
			global::DG.Tweening.DOVirtual.DelayedCall(delay, () =>
			{
				global::DG.Tweening.TweenCallback<float> tweenCallback = tweenCallback2;
				float duration2 = duration;
				if (tweenCallback == null)
				{
					tweenCallback = (tweenCallback2 = (float value) =>
					{
						CachedCanvasGroup.alpha = value;
					});
				}
				global::DG.Tweening.DOVirtual.Float(1f, 0f, duration2, tweenCallback);
			});
		}

		public void SetupBalloon()
		{
			if (CellData.HasBalloon && !CellData.MasterAreaModel.IsOutOfRing)
			{
				if (balloon == null)
				{
					balloon = global::CP.GameObjectUtility.Instantiate<WorldMapBalloon>(balloonPrefab, balloonRoot);
				}
				balloon.gameObject.SetActive(value: true);
				BalloonData currentBalloonData = CellData.CurrentBalloonData;
				balloon.Setup(currentBalloonData.MasterActionSet.characterIds, currentBalloonData.IsNew).Forget();
				if (CellData.MasterAreaModel.IsCollaborationRealityWorld)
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
			if (CellData.MasterShopList == null)
			{
				return;
			}
			global::CP.GameObjectUtility.DestroyInTransform(shopIconRoot);
			global::System.Collections.Generic.List<global::Sekai.MasterShop>.Enumerator enumerator = CellData.MasterShopList.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterShop current = enumerator.Current;
					
					
					
					
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void SwitchBalloon()
		{
			if (CellData.EnableSwitchBalloon)
			{
				CellData.SwitchBalloon();
				BalloonData currentBalloonData = CellData.CurrentBalloonData;
				balloon.ChangeTo(currentBalloonData.MasterActionSet.characterIds, currentBalloonData.IsNew);
			}
		}

		public void ChangeActiveHereIcon(bool active)
		{
			hereIcon.SetActive(active);
		}

		public void ShowHereIconAnimation()
		{
			hereIcon.SetActive(value: true);
			hereIcon.transform.localScale = global::UnityEngine.Vector3.zero;
			hereIcon.transform.DOScale(1f, 0.2f).SetEase(global::DG.Tweening.Ease.OutBounce);
		}

		public void SetHereIconRealityCollaboWorld()
		{
			global::UnityEngine.Transform transform = hereIcon.transform;
			global::UnityEngine.Vector3 localPosition = hereIcon.transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = 40f
			};
		}

		public void SetShowAlivableTimeText(bool show)
		{
			if (!(alivableAtText == null))
			{
				int num = alivableAtText.DOKill();
				alivableAtText.DOFade((!show) ? 0f : 1f, 0.15f);
			}
		}

		public void AdjustBalloonHeight(float y)
		{
			global::UnityEngine.Transform transform = balloonRoot;
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = y
			};
		}

		public void AdjustHereIconHeight(float yOffset)
		{
			global::UnityEngine.Vector3 localPosition = hereIcon.transform.localPosition;
			hereIcon.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = yOffset,
				z = localPosition.z
			};
		}
	}
}
