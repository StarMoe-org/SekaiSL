using CP;
using DG.Tweening;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai.Live
{
	public class LiveResultView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer background;

		private bool _shouldPlayVoiceSE;

		public void Setup(bool shouldPlayVoiceSE)
		{
			_shouldPlayVoiceSE = shouldPlayVoiceSE;
		}

		public void Execute(global::Sekai.Core.Live.LiveResultAnimationType liveResultAnimationType)
		{
			if ((uint)liveResultAnimationType <= 5u)
			{
				string prefabName;
				switch (liveResultAnimationType)
				{
				default:
					return;
				case global::Sekai.Core.Live.LiveResultAnimationType.None:
					return;
				case global::Sekai.Core.Live.LiveResultAnimationType.AllPerfect:
				{
					uint num2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE(LiveSoundDefine.SE_LIVE_ALL_PERFECT);
					if (_shouldPlayVoiceSE)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_END_ALL_PERFECT);
					}
					prefabName = LivePrefabDefine.FX_RESULT_ALL_PERFECT;
					break;
				}
				case global::Sekai.Core.Live.LiveResultAnimationType.FullCombo:
				{
					uint num3 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE(LiveSoundDefine.SE_LIVE_FULL_COMBO);
					if (_shouldPlayVoiceSE)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_END_PERFECT);
					}
					prefabName = LivePrefabDefine.FX_RESULT_FULL_COMBO;
					break;
				}
				case global::Sekai.Core.Live.LiveResultAnimationType.Clear:
				{
					uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE(LiveSoundDefine.SE_LIVE_CLEAR);
					if (_shouldPlayVoiceSE)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_END_CLEAR);
					}
					prefabName = LivePrefabDefine.FX_RESULT_CLEAR;
					break;
				}
				case global::Sekai.Core.Live.LiveResultAnimationType.LifeZero:
					if (_shouldPlayVoiceSE)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_END_FINISH);
					}
					prefabName = LivePrefabDefine.FX_RESULT_FINISH;
					break;
				case global::Sekai.Core.Live.LiveResultAnimationType.Failure:
					if (_shouldPlayVoiceSE)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_END_FINISH);
					}
					prefabName = LivePrefabDefine.FX_RESULT_FAILED;
					break;
				}
				Fade(prefabName);
			}
			else
			{
				global::CP.LogUtility.LogError($"演出の種別が不正です > liveResultAnimationType : {liveResultAnimationType}");
			}
		}

		public void Unload()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(LiveConfig.ResultBundleName);
		}

		private void Fade(string prefabName)
		{
			background.gameObject.SetActive(value: true);
			global::DG.Tweening.Tweener tweener = background.DOColor(new global::UnityEngine.Color
			{
				a = 0.5f
			}, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc);
			global::DG.Tweening.DOVirtual.DelayedCall(0.2f, () =>
			{
				global::UnityEngine.Renderer[] componentsInChildren = global::CP.GameObjectUtility.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(LiveConfig.ResultBundleName, prefabName), transform).GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
						renderer.sortingOrder += 220;
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			});
		}
	}
}
