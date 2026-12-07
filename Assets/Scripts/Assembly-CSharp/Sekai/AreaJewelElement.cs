using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CP;
using CP.Easing;
using DG.Tweening;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai
{
	public class AreaJewelElement : AreaExpElementBase
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CPlayCore_003Ed__12 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public AreaJewelElement _003C_003E4__this;

			public global::System.Action onFinished;

			internal float _003Ctime_003E5__2;

			internal float _003CallTime_003E5__3;

			internal float _003CtargetTime_003E5__4;

			internal global::UnityEngine.Vector2 _003CstartPos_003E5__5;

			internal global::UnityEngine.Vector2 _003CtargetPos_003E5__6;

			internal global::UnityEngine.Vector2 _003CcurrentPos_003E5__7;

			internal float _003CwaitTime_003E5__8;

			internal int _003Ccount_003E5__9;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CPlayCore_003Ed__12(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				AreaJewelElement CS_0024_003C_003E8__locals10 = _003C_003E4__this;
				if (num != 2)
				{
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						CS_0024_003C_003E8__locals10.gameObject.SetActive(value: true);
						global::DG.Tweening.Tweener tweener = CS_0024_003C_003E8__locals10.rectTransform.DOScale(1f, 0.2f).OnComplete(() =>
						{
							CS_0024_003C_003E8__locals10.OpenExp(null);
						});
						_003Ctime_003E5__2 = 0f;
						_003CallTime_003E5__3 = 0f;
						_003CtargetTime_003E5__4 = 0.3f;
						_003CstartPos_003E5__5 = CS_0024_003C_003E8__locals10.rectTransform.anchoredPosition;
						_003CtargetPos_003E5__6 = _003CstartPos_003E5__5;
						global::UnityEngine.Vector2 anchoredPosition = CS_0024_003C_003E8__locals10.rectTransform.anchoredPosition;
						global::UnityEngine.Vector2 vector = _003CtargetPos_003E5__6;
						_003CcurrentPos_003E5__7 = anchoredPosition;
						_003CtargetPos_003E5__6 = new global::UnityEngine.Vector2
						{
							x = vector.x + 0f,
							y = vector.y + 280f
						};
					}
					else
					{
						_003C_003E1__state = -1;
					}
					float num2 = _003Ctime_003E5__2;
					float num3 = _003CtargetTime_003E5__4;
					if (num2 < num3)
					{
						float num4 = CS_0024_003C_003E8__locals10.startTweenCurve.Evaluate(num2 / num3);
						global::UnityEngine.Vector2 vector2 = _003CstartPos_003E5__5;
						global::UnityEngine.Vector2 vector3 = _003CtargetPos_003E5__6;
						global::UnityEngine.Vector2 vector4 = default;
						float x = vector2.x;
						float num5 = vector3.x - vector2.x;
						float num10;
						if (!(num4 < 0f))
						{
							float num6 = 1f;
							float num7 = num4;
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
						}
						else
						{
							num10 = 0f;
						}
						vector4.x = x + num5 * num10;
						float y = vector2.y;
						float num11 = vector3.y - vector2.y;
						float num16;
						if (!(num4 < 0f))
						{
							float num12 = 1f;
							float num13 = num4;
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
						}
						else
						{
							num16 = 0f;
						}
						vector4.y = y + num11 * num16;
						_003CcurrentPos_003E5__7 = vector4;
						global::UnityEngine.RectTransform rectTransform = CS_0024_003C_003E8__locals10.rectTransform;
						global::UnityEngine.Vector2 anchoredPosition2 = default;
						float x2 = vector2.x;
						float num17 = vector3.x - vector2.x;
						float num22;
						if (!(num4 < 0f))
						{
							float num18 = 1f;
							float num19 = num4;
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
							num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
						}
						else
						{
							num22 = 0f;
						}
						anchoredPosition2.x = x2 + num17 * num22;
						float y2 = vector2.y;
						float num23 = vector3.y - vector2.y;
						float num28;
						if (!(num4 < 0f))
						{
							float num24 = 1f;
							float num25 = num4;
							uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
							uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
							num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
						}
						else
						{
							num28 = 0f;
						}
						anchoredPosition2.y = y2 + num23 * num28;
						rectTransform.anchoredPosition = anchoredPosition2;
						float num29 = _003CallTime_003E5__3;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						float num30 = _003Ctime_003E5__2;
						_003CallTime_003E5__3 = num29 + deltaTime;
						_003Ctime_003E5__2 = num30 + global::UnityEngine.Time.deltaTime;
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					global::UnityEngine.Vector2 vector5 = _003CcurrentPos_003E5__7;
					_003Ctime_003E5__2 = 0f;
					_003CwaitTime_003E5__8 = 0.5f;
					_003Ccount_003E5__9 = 0;
					_003CstartPos_003E5__5 = vector5;
					CS_0024_003C_003E8__locals10.lightParticle.gameObject.SetActive(value: true);
				}
				else
				{
					_003C_003E1__state = -1;
				}
				float num31 = _003Ctime_003E5__2;
				if (num31 < _003CwaitTime_003E5__8)
				{
					float num32 = CS_0024_003C_003E8__locals10.startTweenCurve.Evaluate(num31 / _003CtargetTime_003E5__4);
					int num33 = _003Ccount_003E5__9;
					float y3 = _003CstartPos_003E5__5.y;
					float num34 = global::ReSekai.Decompiler.NativeImports.sinf((float)(num33 * 3) * ((float)3.141592653589793 / 180f));
					_003CcurrentPos_003E5__7.y = y3 + num34 * 20f;
					global::UnityEngine.RectTransform rectTransform2 = CS_0024_003C_003E8__locals10.rectTransform;
					float x3 = _003CcurrentPos_003E5__7.x;
					rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x3,
						y = y3 + num34 * 20f
					};
					float num35 = _003CallTime_003E5__3;
					float deltaTime2 = global::UnityEngine.Time.deltaTime;
					float num36 = _003Ctime_003E5__2;
					_003CallTime_003E5__3 = num35 + deltaTime2;
					_003Ctime_003E5__2 = num36 + global::UnityEngine.Time.deltaTime;
					_003C_003E2__current = null;
					_003Ccount_003E5__9++;
					_003C_003E1__state = 2;
					return true;
				}
				global::CP.SystemUtility.SafeCallback(onFinished);
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve startTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve baseTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve absoluteCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem starParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem lightParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem ringtarParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform iconTransform;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.RectTransform targetRectTransform;

		private global::UnityEngine.MonoBehaviour executor;

		public void Setup(int num, global::UnityEngine.Vector3 startPosition, global::UnityEngine.RectTransform targetRectTransform, global::UnityEngine.MonoBehaviour executor)
		{
			this.executor = executor;
			if (num >= 1)
			{
				SetupExp(num);
			}
			else
			{
				CloseExpForce(null);
			}
			gameObject.SetActive(value: false);
			this.targetRectTransform = targetRectTransform;
			rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			rectTransform.localScale = global::UnityEngine.Vector3.zero;
			iconTransform.gameObject.SetActive(value: true);
			lightParticle.gameObject.SetActive(value: false);
			ringtarParticle.gameObject.SetActive(value: false);
			iconTransform.localScale = new global::UnityEngine.Vector3
			{
				x = 1.8f,
				y = 1.8f
			};
			transform.position = startPosition;
		}

		public void Show(global::System.Action onFinished)
		{
			executor.StartCoroutine(PlayCore(onFinished));
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CPlayCore_003Ed__12))]
		private global::System.Collections.IEnumerator PlayCore(global::System.Action onFinished)
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003CPlayCore_003Ed__12 obj = new _003CPlayCore_003Ed__12(0);
			obj._003C_003E4__this = this;
			obj.onFinished = onFinished;
			return obj;
		}

		private float GetContentWidth()
		{
			return expBarSizeTarget.x + -36f;
		}

		public void PlayAddJewelAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished)
		{
			CloseExp(() =>
			{
				AreaJewelElement areaJewelElement = this;
				areaJewelElement.StartCoroutine(areaJewelElement.AddJewelAnimation(targetPosition, onFinished));
			});
		}

		private global::System.Collections.IEnumerator AddJewelAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished)
		{
			iconTransform.DOScale(1f, 0.15f).SetEase(global::DG.Tweening.Ease.InSine);
			starParticle.Stop();
			float time = 0f;
			float targetTime = 0.15f;
			global::UnityEngine.Vector2 basePos = this.rectTransform.anchoredPosition;
			_ = this.rectTransform.anchoredPosition;
			while (true)
			{
				float num = time;
				float num2 = targetTime;
				if (!(num < num2))
				{
					break;
				}
				float num3 = global::CP.Easing.Quad.EaseOut(num / num2);
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				global::UnityEngine.Vector2 vector = basePos;
				global::UnityEngine.Vector2 vector2 = targetPosition;
				global::UnityEngine.Vector2 anchoredPosition = default;
				float x = vector.x;
				float num4 = vector2.x - vector.x;
				float num9;
				if (!(num3 < 0f))
				{
					float num5 = 1f;
					float num6 = num3;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				anchoredPosition.x = x + num4 * num9;
				float y = vector.y;
				float num10 = vector2.y - vector.y;
				float num15;
				if (!(num3 < 0f))
				{
					float num11 = 1f;
					float num12 = num3;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				anchoredPosition.y = y + num10 * num15;
				rectTransform.anchoredPosition = anchoredPosition;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			this.rectTransform.anchoredPosition = targetPosition;
			ringtarParticle.gameObject.SetActive(value: true);
			iconTransform.gameObject.SetActive(value: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_EXP_C");
			global::CP.SystemUtility.SafeCallback(onFinished);
		}
	}
}
