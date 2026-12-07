using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Sekai
{
	public class UIUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.UserResource, int> _003C_003E9__18_0;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_6;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_7;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_8;

			public static global::System.Func<global::Sekai.ApiData.MasterWorldBloom, int> _003C_003E9__18_13;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_9;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_10;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_1;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_2;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_3;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_4;

			public static global::System.Action _003C_003E9__35_0;

			public static global::System.Action _003C_003E9__35_1;

			internal int _003CShowRewardDialog_003Eb__18_0(UserResource x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.resourceId).characterId;
			}

			internal bool _003CShowRewardDialog_003Eb__18_6(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockShopItem;
			}

			internal bool _003CShowRewardDialog_003Eb__18_7(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockUnitStory;
			}

			internal bool _003CShowRewardDialog_003Eb__18_8(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockMusicDifficulty;
			}

			internal int _003CShowRewardDialog_003Eb__18_13(global::Sekai.ApiData.MasterWorldBloom x)
			{
				return x.chapterNo;
			}

			internal bool _003CShowRewardDialog_003Eb__18_9(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockEventStory;
			}

			internal bool _003CShowRewardDialog_003Eb__18_10(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockCutInVoice;
			}

			internal bool _003CShowRewardDialog_003Eb__18_1(UserResource x)
			{
				return x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
			}

			internal bool _003CShowRewardDialog_003Eb__18_2(UserResource resource)
			{
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
				if (mysekaiItem == null)
				{
					return false;
				}
				
			 return default; }

			internal bool _003CShowRewardDialog_003Eb__18_3(UserResource x)
			{
				return x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
			}

			internal bool _003CShowRewardDialog_003Eb__18_4(UserResource resource)
			{
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
				if (mysekaiItem == null)
				{
					return false;
				}
				
			 return default; }

			internal void _003CShowDownloadErrorDialog_003Eb__35_0()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003CShowDownloadErrorDialog_003Eb__35_1()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass18_1
		{
			public MasterEvent eventMaster;

			internal bool _003CShowRewardDialog_003Eb__12(global::Sekai.ApiData.MasterWorldBloom x)
			{
				MasterEvent masterEvent = eventMaster;
				if (x.eventId == masterEvent.id)
				{
					return !x.isSupplemental;
				}
				return false;
			}
		}

		private static global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>> cachedSprites = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>>();

		private static readonly global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> disableUnLockTypes = new global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType>();

		public static bool IsShowCostumeInfo { get; set; } = false;

		public static global::UnityEngine.Sprite GetSharedSprite(global::UnityEngine.U2D.SpriteAtlas atlas, string spriteName)
		{
			if (cachedSprites.ContainsKey(atlas.name) && cachedSprites[atlas.name].ContainsKey(spriteName) && cachedSprites[atlas.name][spriteName] != null)
			{
				return cachedSprites[atlas.name][spriteName];
			}
			if (!cachedSprites.ContainsKey(atlas.name))
			{
				cachedSprites.Add(atlas.name, new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>());
			}
			global::UnityEngine.Sprite sprite = atlas.GetSprite(spriteName);
			if (sprite != null)
			{
				if (cachedSprites[atlas.name].ContainsKey(spriteName))
				{
					return sprite;
				}
				cachedSprites[atlas.name].Add(spriteName, sprite);
			}
			return sprite;
		}

		public static void UnloadSharedSprites()
		{
			foreach (global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite> value in cachedSprites.Values)
			{
				foreach (global::UnityEngine.Sprite value2 in value.Values)
				{
					global::UnityEngine.Resources.UnloadAsset(value2);
				}
				value.Clear();
			}
			cachedSprites.Clear();
		}

		public static void UnloadSharedSprites(string atlasName)
		{
			if (!cachedSprites.ContainsKey(atlasName))
			{
				return;
			}
			foreach (global::UnityEngine.Sprite value in cachedSprites[atlasName].Values)
			{
				global::UnityEngine.Resources.UnloadAsset(value);
			}
			cachedSprites[atlasName].Clear();
		}

		public static void SetDisableUnLockTypeList(global::System.Collections.Generic.List<global::Sekai.DisableUnLockType> types)
		{
			types.ForEach(SetDisableUnLockType);
		}

		public static void SetDisableUnLockType(DisableUnLockType type)
		{
			disableUnLockTypes.Add(type);
		}

		public static void ClearDisableUnLockType()
		{
			disableUnLockTypes.Clear();
		}

		public static global::UnityEngine.Vector2 GetHoldedAspectScaleSize(global::UnityEngine.Vector2 scaleTargetSize, global::UnityEngine.Vector2 fittingSize, bool toSmaller = true)
		{
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y) > 1E-05f)
			{
				float num = scaleTargetSize.x / (float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y);
				num2 = scaleTargetSize.y / (float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y);
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector2.zero.x;
				num2 = global::UnityEngine.Vector2.zero.y;
			}
			float num5;
			float num6;
			if ((float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y) > 1E-05f)
			{
				float num4 = fittingSize.x / (float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y);
				num5 = fittingSize.y / (float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y);
				num6 = num4;
			}
			else
			{
				num6 = global::UnityEngine.Vector2.zero.x;
				num5 = global::UnityEngine.Vector2.zero.y;
			}
			float x;
			float y;
			if (scaleTargetSize.x / scaleTargetSize.y > fittingSize.x / fittingSize.y)
			{
				if (toSmaller)
				{
					x = num6 / (num3 * (num5 / num2));
					y = 1f;
				}
				else
				{
					x = 1f;
					y = 1f / (num6 / (num3 * (num5 / num2)));
				}
			}
			else if (toSmaller)
			{
				x = 1f;
				y = num5 / (num2 * (num6 / num3));
			}
			else
			{
				x = 1f / (num5 / (num2 * (num6 / num3)));
				y = 1f;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, global::System.Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(resourceBoxId, purpose, exchangeCount).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(MasterResourceBox box, string rewardBodyKey, global::System.Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(box, exchangeCount).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, global::System.Action onFinish, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(resourceBoxId, purpose).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(UserResource[] userResources, string rewardBodyKey, MasterTopic[] unlockTopics, global::System.Action onFinished, int[] pairCharacterIds = null, DialogBase.OpenSE se = DialogBase.OpenSE.Reward, bool isForceShowInnerText = false)
		{
			
		}

		public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, MasterTopic[] unlockTopics, global::System.Action onFinished, int[] pairCharacterIds = null, DialogBase.OpenSE se = DialogBase.OpenSE.Reward, bool isForceShowInnerText = false)
		{
			
		 return default; }

		

		private static void ShowCommonRewardVerticalDialog(string rewardTitleKey, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> commonResources)
		{
			CommonRewardVerticalListDialog commonRewardVerticalListDialog = chainDialogPlayer.Chain1ButtonDialog<CommonRewardVerticalListDialog>(DialogType.CommonRewardVerticalListDialog, rewardTitleKey, rewardTitleKey, string.Empty, null);
			if (commonRewardVerticalListDialog != null)
			{
				commonRewardVerticalListDialog.Setup(commonResources, se);
			}
		}

		private static void ShowCommonRewardHorizonDialog(string rewardBodyText, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> commonResources, bool isForceShowInnerText)
		{
			CommonRewardSubWindowDialog commonRewardSubWindowDialog = chainDialogPlayer.ChainSubWindowDialog<CommonRewardSubWindowDialog>(rewardBodyText, null, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog);
			if (commonRewardSubWindowDialog != null)
			{
				commonRewardSubWindowDialog.Setup(commonResources.ToArray(), 0, se, rewardBodyText, isForceShowInnerText);
			}
		}

		public static void ShowMysekaiGetResourceSubWindowDialog(ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> resources, string messageBodyKey)
		{
			foreach (UserResource resource in resources)
			{
				
				
				
			}
		}

		public static void ExecuteTopicAPI(MasterTopic topic)
		{
			
			
		}

		public static void ShowNewReleaseConditionDialog(global::System.Action onFinished)
		{
			UserReleaseCondition[] newReleaseConditions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions;
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter> list = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter>();
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>();
			if (newReleaseConditions != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserReleaseCondition> list3 = newReleaseConditions.ToList();
				if (newReleaseConditions.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						UserReleaseCondition userReleaseCondition = newReleaseConditions[(nint)num];
						foreach (MasterChallengeLiveCharacter value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveCharacterMap().Values)
						{
							if (value.releaseConditionId == userReleaseCondition.releaseConditionId)
							{
								if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(value.orReleaseConditionId) == null)
								{
									list.Add(value);
								}
								if (list3.Contains(userReleaseCondition))
								{
									bool flag = list3.Remove(userReleaseCondition);
								}
							}
							foreach (MasterChallengeLiveDeck masterChallengeLiveDeck in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(value.characterId))
							{
								if (masterChallengeLiveDeck.releaseConditionId == userReleaseCondition.releaseConditionId)
								{
									list2.Add(masterChallengeLiveDeck);
									if (list3.Contains(userReleaseCondition))
									{
										bool flag2 = list3.Remove(userReleaseCondition);
									}
								}
							}
						}
						if (num + 1L >= newReleaseConditions.Length)
						{
							break;
						}
						num++;
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions = list3.ToArray();
			}
			ChainDialogPlayer chainDialogPlayer = ScreenManager.Instance.CreateChainDialogPlayer();
			if (list.Count >= 1)
			{
				foreach (MasterChallengeLiveCharacter item in list)
				{
					chainDialogPlayer.ChainSubWindowDialog<ChallengeLiveUnlockSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.ChallengeLiveUnlockSubWindowDialog).Setup(item.characterId, unlockSupportMember: false);
				}
			}
			if (list2.Count >= 1)
			{
				global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
				foreach (MasterChallengeLiveDeck item2 in list2)
				{
					MasterChallengeLiveDeck deck = item2;
					if (!list4.Exists((int characterId) => deck.characterId == characterId))
					{
						chainDialogPlayer.ChainSubWindowDialog<ChallengeLiveUnlockSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.ChallengeLiveUnlockSubWindowDialog).Setup(deck.characterId, unlockSupportMember: true);
						list4.Add(deck.characterId);
					}
				}
			}
			chainDialogPlayer.Play(null, onFinished);
		}

		public static void UpdateEnalbeScroll(global::UnityEngine.UI.ScrollRect scrollRect)
		{
			if (scrollRect.movementType == global::UnityEngine.UI.ScrollRect.MovementType.Unrestricted)
			{
				return;
			}
			bool horizontal = scrollRect.horizontal;
			bool vertical = scrollRect.vertical;
			global::UnityEngine.UI.Scrollbar scrollbar;
			if (horizontal)
			{
				if (vertical)
				{
					return;
				}
				global::UnityEngine.Rect rect = scrollRect.viewport.rect;
				global::UnityEngine.Rect rect2 = scrollRect.content.rect;
				scrollRect.enabled = rect.width < rect2.width;
				if (!(scrollRect.horizontalScrollbar != null))
				{
					return;
				}
				scrollbar = scrollRect.horizontalScrollbar;
			}
			else
			{
				if (horizontal || !vertical)
				{
					return;
				}
				global::UnityEngine.Rect rect3 = scrollRect.viewport.rect;
				global::UnityEngine.Rect rect4 = scrollRect.content.rect;
				scrollRect.enabled = rect3.height < rect4.height;
				if (!(scrollRect.verticalScrollbar != null))
				{
					return;
				}
				scrollbar = scrollRect.verticalScrollbar;
			}
			scrollbar.gameObject.SetActive(scrollRect.enabled);
		}

		public static global::DG.Tweening.Tweener BlinkImage(global::UnityEngine.UI.Graphic image, float interval, int count, float delay, global::System.Action onFinished = null)
		{
			global::UnityEngine.Color color = image.color;
			global::UnityEngine.Color color2 = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b
			};
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> tweenerCore = global::DG.Tweening.DOTween.To(() => color2.a, (float x) =>
			{
				global::UnityEngine.UI.Graphic graphic = image;
				color2.a = x;
				float g = color2.g;
				float b = color2.b;
				float r = color2.r;
				graphic.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = x
				};
			}, 1f, interval).SetLoops(1 | ((count & 0x7FFFFFFF) << 1), global::DG.Tweening.LoopType.Yoyo).SetDelay(0f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)tweenerCore).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				onFinished?.Invoke();
			}));
			return tweenerCore;
		}

		public static global::DG.Tweening.Tweener FadeAlpha(global::UnityEngine.UI.Graphic image, float target, float duration, float delay, global::System.Action onFinished = null)
		{
			global::UnityEngine.Color color = image.color;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> tweenerCore = global::DG.Tweening.DOTween.To(() => color.a, (float x) =>
			{
				global::UnityEngine.UI.Graphic graphic = image;
				color.a = x;
				float g = color.g;
				float b = color.b;
				float r = color.r;
				graphic.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = x
				};
			}, target, duration).SetDelay(delay);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)tweenerCore).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				onFinished?.Invoke();
			}));
			return tweenerCore;
		}

		public static LiveTransitioner PlayLiveTransition(LiveTransitioner.TransitionType type, global::System.Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0f, float delay = 1f, float duration = 1f)
		{
			DestroyLiveTransition();
			LiveTransitioner liveTransitioner = global::CP.GameObjectUtility.Instantiate<LiveTransitioner>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Common/Transition/LiveTransitioner"), null);
			liveTransitioner.Play(type, onFinished, seName, showsLoading, timeout, delay, duration);
			return liveTransitioner;
		}

		public static void DestroyLiveTransition()
		{
			if (LiveTransitioner.Exists)
			{
				LiveTransitioner.Instance.Destroy();
			}
		}

		public static ColorFader PlayMysekaiTransition(global::System.Action onFinished, float fadeOutDelayTime = 15f, string seName = "SE_AREA_TRANSITION_SEKAI")
		{
			DestroyMysekaiTransition();
			
		 return default; }

		public static void PlayMysekaiBlackTransition(global::System.Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI")
		{
			DestroyMysekaiBlackTransition();
			
		}

		private static void DestroyMysekaiTransition()
		{
			
		}

		private static void DestroyMysekaiBlackTransition()
		{
			
		}

		public static AdditionalDownloadConfirmDialog ShowDownloadConfirmDialog(long dlSize, string messageKey, global::System.Action onOK, global::System.Action onCancel, DisplayLayerType layer = DisplayLayerType.Layer_Dialog)
		{
			AdditionalDownloadConfirmDialog additionalDownloadConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AdditionalDownloadConfirmDialog, onOK, onCancel, layer);
			additionalDownloadConfirmDialog.Setup(global::System.Math.Round(global::System.Math.Ceiling((double)dlSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), messageKey);
			return additionalDownloadConfirmDialog;
		}

		public static AdditionalDownloadConfirmDialog ShowAllMVDownloadConfirmDialog(long dlSize, string messageKey, global::System.Action onOK, global::System.Action onCancel, DisplayLayerType layer = DisplayLayerType.Layer_Dialog)
		{
			AdditionalDownloadConfirmDialog additionalDownloadConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AllMVDownloadConfirmDialog, onOK, onCancel, layer);
			additionalDownloadConfirmDialog.Setup(global::System.Math.Round(global::System.Math.Ceiling((double)dlSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), messageKey);
			return additionalDownloadConfirmDialog;
		}

		public static void ShowDownloadErrorDialog(AssetBundleManager.DownloadInfo downloadInfo, global::System.Action onCancel)
		{
			switch (downloadInfo.ResultCode)
			{
			case AssetBundleManager.DownloadResultCode.StorageError:
			{
				ScreenManager instance = ScreenManager.Instance;
				global::System.Action action = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				};
				Common1ButtonDialog common1ButtonDialog;
				common1ButtonDialog = instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_STRAGE_ERROR", "WORD_OK", action, DisplayLayerType.Layer_Overlay);
				break;
			}
			default:
			{
				Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ERROR", "MSG_DOWNLOAD_ERROR", "WORD_RETRY", "WORD_CANCEL", () =>
				{
					downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Retry;
				}, onCancel, DisplayLayerType.Layer_Overlay);
				break;
			}
			case AssetBundleManager.DownloadResultCode.ExceptionError:
			{
				ScreenManager instance = ScreenManager.Instance;
				global::System.Action action = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				};
				Common1ButtonDialog common1ButtonDialog;
				common1ButtonDialog = instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR_TO_TITLE", "WORD_OK", action, DisplayLayerType.Layer_Overlay);
				break;
			}
			}
		}

		public static global::UnityEngine.Canvas GetBelongedCanvas(global::UnityEngine.EventSystems.UIBehaviour ui)
		{
			global::UnityEngine.Canvas component = ui.GetComponent<global::UnityEngine.Canvas>();
			if (component != null)
			{
				return component;
			}
			return GetBelongedCanvas(ui.transform.parent);
		}

		[global::System.ObsoleteAttribute("引数にTransformを指定するのは非推奨です。可能ならUIBehaviourを継承した型で渡してください")]
		public static global::UnityEngine.Canvas GetBelongedCanvas(global::UnityEngine.Transform transform)
		{
			global::UnityEngine.Transform transform2 = transform;
			global::UnityEngine.Canvas canvas;
			while (true)
			{
				if (!(transform2 == null))
				{
					canvas = transform2.GetComponent<global::UnityEngine.Canvas>();
					if (canvas != null)
					{
						break;
					}
					transform2 = transform2.parent;
					continue;
				}
				canvas = null;
				break;
			}
			return canvas;
		}

		public static void GizmosDrawCircle(global::UnityEngine.Vector3 worldCenterPosition, float radius, global::UnityEngine.Canvas canvas)
		{
			global::UnityEngine.Transform transform = canvas.transform;
			global::UnityEngine.Gizmos.matrix = transform.localToWorldMatrix;
			DrawWireCircle(transform.InverseTransformPoint(worldCenterPosition), radius);
		}

		private static void DrawWireCircle(global::UnityEngine.Vector3 center, float radius, int vertexCount = 60)
		{
			if ((uint)vertexCount >> 31 << 31 != 0)
			{
				return;
			}
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			float x = global::UnityEngine.Vector3.zero.x;
			int num = 0;
			float sine = default;
			float cosine = default;
			while (true)
			{
				global::ReSekai.Decompiler.NativeImports.sincosf((((vertexCount & 1) != 0) ? ((float)3.141592653589793 / 2f) : ((float)3.141592653589793 * 2f / (float)vertexCount * 0.5f + (float)3.141592653589793 / 2f)) + (float)3.141592653589793 * 2f / (float)vertexCount * (float)num, ref sine, ref cosine);
				global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.identity * new global::UnityEngine.Vector3
				{
					x = cosine * radius,
					y = sine * radius
				};
				if (num != 0)
				{
					global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					}, new global::UnityEngine.Vector3
					{
						x = center.x + vector.x,
						y = center.y + vector.y,
						z = center.z + vector.z
					});
				}
				if (num + 1 > vertexCount)
				{
					break;
				}
				int num2 = num + 1;
				float num3 = center.x + vector.x;
				float num4 = center.y + vector.y;
				z = center.z + vector.z;
				y = num4;
				x = num3;
				num = num2;
			}
		}
	}
}
