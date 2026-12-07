using System;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CrossFader : global::UnityEngine.MonoBehaviour
	{
		private enum State
		{
			None,
			Show,
			ShowAnim,
			Hide,
			HideAnim
		}

		public enum FinishedStatus
		{
			Completed,
			Interrupted
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage image;

		private global::UnityEngine.Texture prevTexture;

		private global::UnityEngine.Texture currentTexture;

		[global::UnityEngine.SerializeField]
		private float duration = 1f;

		private State state;

		private global::System.Action<global::Sekai.CrossFader.FinishedStatus> onShowFinished;

		private global::System.Action<global::Sekai.CrossFader.FinishedStatus> onHideFinished;

		private bool isShowCrossFade;

		private bool isCrossFade;

		public void Initialize()
		{
			global::UnityEngine.Color color = image.color;
			image.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b
			};
			Hide();
		}

		public void Show(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (state != State.Show)
			{
				if (currentTexture == null)
				{
					global::CP.SystemUtility.SafeCallback(onFinished, FinishedStatus.Interrupted);
					return;
				}
				if (image.texture == null)
				{
					global::CP.SystemUtility.SafeCallback(onFinished, FinishedStatus.Interrupted);
					return;
				}
				if (state == State.ShowAnim)
				{
					global::CP.SystemUtility.SafeCallback(onShowFinished, FinishedStatus.Interrupted);
					onShowFinished = onFinished;
					return;
				}
				onShowFinished = onFinished;
				state = State.ShowAnim;
				AlphaTween(1f, () =>
				{
					state = State.Show;
				}, () =>
				{
					State state = this.state;
					if (state == State.Show)
					{
						if (!isShowCrossFade)
						{
							global::CP.SystemUtility.SafeCallback(onShowFinished, (FinishedStatus)(((state != State.Show) ? 1 : 0) & 1));
							onShowFinished = null;
						}
					}
					else
					{
						global::CP.SystemUtility.SafeCallback(onShowFinished, (FinishedStatus)(((state != State.Show) ? 1 : 0) & 1));
						onShowFinished = null;
					}
				});
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(onFinished, FinishedStatus.Interrupted);
			}
		}

		public void Show(global::UnityEngine.Texture texture, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished2;
			switch (state)
			{
			case State.Show:
				CrossFade(texture, null, () =>
				{
					global::CP.SystemUtility.SafeCallback(onFinished, isCrossFade ? FinishedStatus.Interrupted : FinishedStatus.Completed);
				});
				return;
			default:
				SetTexture(texture);
				onFinished2 = onFinished;
				break;
			case State.ShowAnim:
				global::CP.SystemUtility.SafeCallback(onShowFinished, FinishedStatus.Interrupted);
				onShowFinished = onFinished;
				isShowCrossFade = true;
				CrossFade(texture, null, () =>
				{
					CrossFader crossFader = this;
					if (crossFader.state == State.Show)
					{
						global::CP.SystemUtility.SafeCallback(crossFader.onShowFinished, FinishedStatus.Completed);
						onShowFinished = null;
						crossFader = this;
					}
					crossFader.isShowCrossFade = false;
				});
				return;
			case State.HideAnim:
				isShowCrossFade = true;
				CrossFade(texture, null, () =>
				{
					CrossFader crossFader = this;
					if (crossFader.state == State.Show)
					{
						global::CP.SystemUtility.SafeCallback(crossFader.onShowFinished, FinishedStatus.Completed);
						onShowFinished = null;
						crossFader = this;
					}
					crossFader.isShowCrossFade = false;
				});
				onFinished2 = onFinished;
				break;
			}
			Show(onFinished2);
		}

		private void SetTexture(global::UnityEngine.Texture texture)
		{
			currentTexture = texture;
			image.texture = texture;
		}

		public void Hide(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			switch (state)
			{
			case State.Hide:
				global::CP.SystemUtility.SafeCallback(onFinished, FinishedStatus.Interrupted);
				return;
			case State.HideAnim:
				global::CP.SystemUtility.SafeCallback(onHideFinished, FinishedStatus.Interrupted);
				onHideFinished = onFinished;
				return;
			}
			onHideFinished = onFinished;
			state = State.HideAnim;
			AlphaTween(0f, () =>
			{
				global::Sekai.UI.CustomRawImage customRawImage = image;
				state = State.Hide;
				customRawImage.gameObject.SetActive(value: false);
			}, () =>
			{
				global::CP.SystemUtility.SafeCallback(onHideFinished, (FinishedStatus)(((state != State.Hide) ? 1 : 0) & 1));
				onHideFinished = null;
			});
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Change(global::UnityEngine.Texture texture, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			State state = this.state;
			if ((uint)state <= 4u && (((((uint)(1 << (int)state) >> 1) & 3) << 1) | ((((uint)(1 << (int)state) >> 4) & 1) << 4)) != 0)
			{
				CrossFade(texture, null, () =>
				{
					global::CP.SystemUtility.SafeCallback(onFinished, isCrossFade ? FinishedStatus.Interrupted : FinishedStatus.Completed);
				});
				return;
			}
			SetTexture(texture);
			global::CP.SystemUtility.SafeCallback(onFinished, FinishedStatus.Interrupted);
		}

		private void AlphaTween(float endValue, global::DG.Tweening.TweenCallback onComplete = null, global::DG.Tweening.TweenCallback onKill = null)
		{
			if (!image.gameObject.activeSelf)
			{
				image.gameObject.SetActive(value: true);
			}
			string text = name + "_crossfader_alpha";
			int num = global::DG.Tweening.DOTween.Kill(text);
			global::UnityEngine.Color color = image.color;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => color.a, (float a) =>
			{
				CrossFader crossFader = this;
				color.a = a;
				global::Sekai.UI.CustomRawImage customRawImage = crossFader.image;
				float g = color.g;
				float b = color.b;
				float r = color.r;
				customRawImage.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}, endValue, duration);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
			((global::DG.Tweening.Tweener)t).OnKill(onKill);
		}

		private void CrossFade(global::UnityEngine.Texture texture, global::DG.Tweening.TweenCallback onComplete = null, global::DG.Tweening.TweenCallback onKill = null)
		{
			global::UnityEngine.Texture texture2 = currentTexture;
			isCrossFade = true;
			prevTexture = texture2;
			SetTexture(texture);
			global::UnityEngine.Material material = image.material;
			material.SetTexture(ShaderPropertyID.SUB_TEX_ID, prevTexture);
			string crossFadeTweenId = GetCrossFadeTweenId();
			int num = global::DG.Tweening.DOTween.Kill(crossFadeTweenId);
			float num2 = material.GetFloat(ShaderPropertyID.BLEND_ID);
			float blend = ((num2 >= 1f) ? 0f : (1f - num2));
			material.SetFloat(ShaderPropertyID.BLEND_ID, blend);
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => blend, (float b) =>
			{
				blend = b;
				material.SetFloat(ShaderPropertyID.BLEND_ID, blend);
			}, 1f, duration * (1f - blend));
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)crossFadeTweenId);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				isCrossFade = false;
				onComplete?.Invoke();
			}));
			((global::DG.Tweening.Tweener)t).OnKill(onKill);
		}

		private string GetCrossFadeTweenId()
		{
			return name + "_crossfader_crossfade";
		}
	}
}
