using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CP;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ScreenMaskInOut : ScreenInOutAnimBase
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003Cplay_003Ed__9 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ScreenMaskInOut _003C_003E4__this;

			internal float _003Ctime_003E5__2;

			internal float _003Cduration_003E5__3;

			internal float _003Cstart_003E5__4;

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
			public _003Cplay_003Ed__9(int _003C_003E1__state)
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
				bool result;
				int num4;
				if (num != 2)
				{
					ScreenMaskInOut screenMaskInOut = _003C_003E4__this;
					float num2;
					if (num != 1)
					{
						if (num != 0)
						{
							result = false;
							return result;
						}
						_003C_003E1__state = -1;
						screenMaskInOut.maskImage.enabled = true;
						screenMaskInOut.mask.enabled = true;
						_003Ctime_003E5__2 = 0f;
						_003Cduration_003E5__3 = 0.2f;
						_003Cstart_003E5__4 = screenMaskInOut.screenLayerMask.Weight;
						num2 = 0f;
					}
					else
					{
						num2 = _003Ctime_003E5__2;
						float num3 = _003Cduration_003E5__3;
						_003C_003E1__state = -1;
						if (!(num2 < num3))
						{
							screenMaskInOut.screenLayerMask.Weight = screenMaskInOut.targetValue;
							screenMaskInOut.OnFinishedMask();
							num4 = 2;
							goto IL_03b6;
						}
					}
					float deltaTime = global::UnityEngine.Time.deltaTime;
					_003Ctime_003E5__2 = num2 + deltaTime;
					float num5 = _003Cduration_003E5__3;
					ScreenLayerMask screenLayerMask = screenMaskInOut.screenLayerMask;
					global::UnityEngine.Material mat = screenMaskInOut.mat;
					float num6 = _003Cstart_003E5__4;
					float targetValue = screenMaskInOut.targetValue;
					screenLayerMask.UpdateMaterial(mat);
					ScreenLayerMask screenLayerMask2 = screenMaskInOut.screenLayerMask;
					float num7 = targetValue - num6;
					float num13;
					if (!((num2 + deltaTime) / num5 < 0f))
					{
						float num8 = (num2 + deltaTime) / num5;
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						num13 = 0f;
					}
					screenLayerMask2.Weight = num6 + num7 * num13;
					num4 = 1;
				}
				else
				{
					num4 = -1;
					result = false;
					_003C_003E1__state = num4;
					return result;
				}
				IL_03b6:
				_003C_003E2__current = null;
				result = true;
				_003C_003E1__state = num4;
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		private global::UnityEngine.UI.Mask mask;

		private global::UnityEngine.UI.RawImage maskImage;

		private ScreenLayerMask screenLayerMask;

		private float targetValue;

		private global::DG.Tweening.Tweener maskTweener;

		private global::UnityEngine.Material mat;

		public void Setup(global::UnityEngine.GameObject obj, global::UnityEngine.Texture2D maskTexture, global::UnityEngine.Rect uv)
		{
			attachObject = obj;
			mask = attachObject.GetComponent<global::UnityEngine.UI.Mask>();
			if (mask == null)
			{
				mask = attachObject.AddComponent<global::UnityEngine.UI.Mask>();
			}
			mask.showMaskGraphic = false;
			maskImage = attachObject.GetComponent<global::UnityEngine.UI.RawImage>();
			if (maskImage == null)
			{
				maskImage = attachObject.AddComponent<global::UnityEngine.UI.RawImage>();
			}
			maskImage.raycastTarget = false;
			maskImage.texture = maskTexture;
			maskImage.uvRect = uv;
			if (mat == null)
			{
				mat = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Screen/Materials/ScreenLayerMask"));
				mat.name = "ScreenLayerMask_" + gameObject.name;
				maskImage.material = mat;
			}
			screenLayerMask = attachObject.GetComponent<ScreenLayerMask>();
			if (screenLayerMask == null)
			{
				screenLayerMask = attachObject.AddComponent<ScreenLayerMask>();
			}
			screenLayerMask.UpdateMaterial(mat);
			screenLayerMask.Weight = 0f;
		}

		public override void SetValue(float start, float target)
		{
			screenLayerMask.Weight = start;
			targetValue = target;
		}

		public override void Play(global::System.Action callback)
		{
			base.callback = callback;
			maskImage.enabled = true;
			mask.enabled = true;
			maskTweener = global::DG.Tweening.DOTween.To(() => screenLayerMask.Weight, (float weight) =>
			{
				screenLayerMask.Weight = weight;
			}, targetValue, 0.2f);
			global::DG.Tweening.Tweener tweener = maskTweener.SetEase(global::DG.Tweening.Ease.Linear);
			maskTweener.OnComplete(OnFinishedMask);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003Cplay_003Ed__9))]
		private global::System.Collections.IEnumerator play()
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003Cplay_003Ed__9 obj = new _003Cplay_003Ed__9(0);
			obj._003C_003E4__this = this;
			return obj;
		}

		private void OnFinishedMask()
		{
			maskImage.enabled = false;
			mask.enabled = false;
			global::CP.SystemUtility.SafeCallback(callback);
		}

		public override void Destory()
		{
			global::DG.Tweening.Tweener tweener = maskTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
				maskTweener = null;
			}
		}
	}
}
