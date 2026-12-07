using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Live;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class CutinView : global::UnityEngine.MonoBehaviour
	{
		private class CutinEffect
		{
			private static readonly global::UnityEngine.Vector3 ClearPositoin = new global::UnityEngine.Vector3
			{
				x = 100000f
			};

			private global::UnityEngine.GameObject effectObject;

			private global::UnityEngine.SpriteRenderer[] charaSpriteRenderers;

			private global::UnityEngine.SpriteRenderer[] charaAddSpriteRenderers;

			private global::UnityEngine.SpriteRenderer[] charaAddOverSpriteRenderers;

			private global::UnityEngine.Animator animator;

			private global::Sekai.ParticleSystemController particleController;

			private global::CP.DelayCall animationEndCallback;

			private bool isAnimationPlaying;

			private bool isActive;

			public bool IsAnimationPlaying => isAnimationPlaying;

			public CutinEffect(global::UnityEngine.GameObject effect)
			{
				effectObject = effect;
				global::UnityEngine.SpriteRenderer[] componentsInChildren = effect.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>();
				global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer> list = new global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer>();
				global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer> list2 = new global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer>();
				global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer> list3 = new global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer>();
				int i = 1;
				int num;
				do
				{
					global::UnityEngine.SpriteRenderer spriteRenderer = componentsInChildren.FirstOrDefault((global::UnityEngine.SpriteRenderer x) => x.name == string.Format("chara_{0}", i.ToString("00")));
					if (spriteRenderer != null)
					{
						list.Add(spriteRenderer);
					}
					global::UnityEngine.SpriteRenderer spriteRenderer2 = componentsInChildren.FirstOrDefault((global::UnityEngine.SpriteRenderer x) => x.name == string.Format("chara_{0}_Add", i.ToString("00")));
					if (spriteRenderer2 != null)
					{
						list2.Add(spriteRenderer2);
					}
					global::UnityEngine.SpriteRenderer spriteRenderer3 = componentsInChildren.FirstOrDefault((global::UnityEngine.SpriteRenderer x) => x.name == string.Format("chara_{0}_Add_Over", i.ToString("00")));
					if (spriteRenderer3 != null)
					{
						list3.Add(spriteRenderer3);
					}
					num = i;
					i = num + 1;
				}
				while (num + 1 < 5);
				charaSpriteRenderers = list.ToArray();
				charaAddSpriteRenderers = list2.ToArray();
				charaAddOverSpriteRenderers = list3.ToArray();
				animator = effect.GetComponentInChildren<global::UnityEngine.Animator>();
				particleController = effect.AddComponent<global::Sekai.ParticleSystemController>();
				animationEndCallback = new global::CP.DelayCall(0f, () =>
				{
					isAnimationPlaying = false;
				});
				Warmup();
			}

			public void SetSprite(global::UnityEngine.Sprite sprite, int index = 0)
			{
				global::UnityEngine.SpriteRenderer[] array = charaSpriteRenderers;
				if (array.Length > index)
				{
					array[index].sprite = sprite;
				}
				global::UnityEngine.SpriteRenderer[] array2 = charaAddSpriteRenderers;
				if (array2.Length > index)
				{
					array2[index].sprite = sprite;
				}
				global::UnityEngine.SpriteRenderer[] array3 = charaAddOverSpriteRenderers;
				if (array3.Length > index)
				{
					array3[index].sprite = sprite;
				}
			}

			public void Check()
			{
				if (isActive && !isAnimationPlaying && !particleController.IsPlaying)
				{
					Clear();
				}
			}

			public void Execute()
			{
				effectObject.transform.localPosition = global::UnityEngine.Vector3.zero;
				global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
				animator.enabled = true;
				animator.Play(currentAnimatorStateInfo.fullPathHash, 0, 0f);
				global::CP.DelayCall delayCall = animationEndCallback;
				isAnimationPlaying = true;
				isActive = true;
				delayCall.Kill();
				animationEndCallback.duration = currentAnimatorStateInfo.length;
				animationEndCallback.Start();
			}

			private void Warmup()
			{
				global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
				animator.Play(currentAnimatorStateInfo.fullPathHash, 0, 0f);
				animator.Update(float.Epsilon);
				particleController.Play();
				Clear();
			}

			[global::Beebyte.Obfuscator.SkipAttribute]
			public void Clear()
			{
				effectObject.transform.localPosition = ClearPositoin;
				animator.enabled = false;
				particleController.Stop();
				animationEndCallback.Kill();
				isAnimationPlaying = false;
				isActive = false;
			}
		}

		private global::Sekai.LiveBootDataBase bootData;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite> cardSpriteDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>();

		private CutinEffect defaultCutinRight;

		private CutinEffect defaultCutinLeft;

		private CutinEffect yellowCutinRight;

		private CutinEffect yellowCutinLeft;

		public bool IsAlreadyPlaying
		{
			get
			{
				CutinEffect cutinEffect = defaultCutinRight;
				if (cutinEffect == null || !cutinEffect.IsAnimationPlaying)
				{
					CutinEffect cutinEffect2 = yellowCutinRight;
					if (cutinEffect2 != null && cutinEffect2.IsAnimationPlaying)
					{
						return true;
					}
					CutinEffect cutinEffect3 = defaultCutinLeft;
					if (cutinEffect3 != null && cutinEffect3.IsAnimationPlaying)
					{
						return true;
					}
					CutinEffect cutinEffect4 = yellowCutinLeft;
					if (cutinEffect4 != null)
					{
						return cutinEffect4.IsAnimationPlaying;
					}
					return false;
				}
				return true;
			}
		}

		public void Setup(global::Sekai.LiveBootDataBase data)
		{
			bootData = data;
		}

		public void Load()
		{
			defaultCutinRight = LoadCutinObject("fx_cutIn_r");
			defaultCutinLeft = LoadCutinObject("fx_cutIn_l");
			yellowCutinRight = LoadCutinObject("fx_cutIn_yellow_r");
			yellowCutinLeft = LoadCutinObject("fx_cutIn_yellow_l");
			LoadCutinData(bootData.LiveEventData.Cutins);
		}

		public void Unload()
		{
			global::Sekai.CutinData[] cutins = bootData.LiveEventData.Cutins;
			int num = cutins.Length;
			global::Sekai.AssetManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					instance.Dispose(cutins[(nint)num2].MainCard.AssetBundle);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(cutins[(nint)num2].SubCard.AssetBundle);
					int num4 = cutins.Length;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
					if (num3 + 1 >= num4)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				instance.Dispose(global::Sekai.Live.LiveConfig.CutinBundleName);
			}
			else
			{
				instance.Dispose(global::Sekai.Live.LiveConfig.CutinBundleName);
			}
		}

		private CutinEffect LoadCutinObject(string name)
		{
			return new CutinEffect(global::CP.GameObjectUtility.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.CutinBundleName, name), transform));
		}

		private void LoadCutinData(global::Sekai.CutinData[] cutins)
		{
			if (cutins.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				LoadCardData(cutins[(nint)num].MainCard);
				LoadCardData(cutins[(nint)num].SubCard);
				if (num2 + 1 >= cutins.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void LoadCardData(global::Sekai.CutinCardData cardData)
		{
			global::Sekai.CutinCardData cutinCardData = cardData;
			string key = cutinCardData.AssetBundle + cutinCardData.FileName;
			if (!cardSpriteDict.ContainsKey(key))
			{
				global::Sekai.AssetBundleResource assetBundleResource = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.LoadAssetBundle(cardData.AssetBundle);
				global::UnityEngine.Sprite value = (from x in assetBundleResource.Bundle.LoadAllAssets<global::UnityEngine.Sprite>()
					where x.name == "full"
					select x).FirstOrDefault((global::UnityEngine.Sprite x) => x.texture.name == cardData.FileName);
				cardSpriteDict[key] = value;
				assetBundleResource.Unload(unloadLoadedAsset: false);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			defaultCutinRight?.Clear();
			defaultCutinLeft?.Clear();
			yellowCutinRight?.Clear();
			yellowCutinLeft?.Clear();
		}

		public async void Execute(global::Sekai.CutinData cutin)
		{
			switch (cutin.Type)
			{
			case global::Sekai.CutinData.CutinType.Outstanding:
			{
				global::Sekai.CutinCardData mainCard2 = cutin.MainCard;
				yellowCutinLeft.SetSprite(cardSpriteDict[mainCard2.AssetBundle + mainCard2.FileName]);
				yellowCutinLeft.Execute();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_PRAISE_CUTIN);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(cutin.MainCard.VoiceAsset);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(bootData.BundleBuildData.CutinDelayTime);
				global::Sekai.CutinCardData subCard2 = cutin.SubCard;
				yellowCutinRight.SetSprite(cardSpriteDict[subCard2.AssetBundle + subCard2.FileName]);
				yellowCutinRight.Execute();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_PRAISE_CUTIN);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(cutin.SubCard.VoiceAsset);
				break;
			}
			case global::Sekai.CutinData.CutinType.Combo:
			{
				global::Sekai.CutinCardData mainCard = cutin.MainCard;
				defaultCutinLeft.SetSprite(cardSpriteDict[mainCard.AssetBundle + mainCard.FileName]);
				defaultCutinLeft.Execute();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_CUTIN_COMBO);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(cutin.MainCard.VoiceAsset);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(bootData.BundleBuildData.CutinDelayTime);
				global::Sekai.CutinCardData subCard = cutin.SubCard;
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite> dictionary = cardSpriteDict;
				defaultCutinRight.SetSprite(dictionary[subCard.AssetBundle + subCard.FileName]);
				defaultCutinRight.Execute();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_CUTIN_COMBO);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(cutin.SubCard.VoiceAsset);
				break;
			}
			}
		}

		private void Update()
		{
			defaultCutinRight?.Check();
			defaultCutinLeft?.Check();
			yellowCutinRight?.Check();
			yellowCutinLeft?.Check();
		}
	}
}
