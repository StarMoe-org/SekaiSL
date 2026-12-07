using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ColorFader : global::UnityEngine.MonoBehaviour
	{
		public enum State
		{
			None,
			Fading
		}

		public enum Style
		{
			Once,
			Loop,
			PingPong
		}

		public enum BlendType
		{
			Direct,
			Mul
		}

		public interface ITargetColorObj
		{
			global::UnityEngine.Color TargetColor { get; set; }

			void Init(global::UnityEngine.GameObject targetObj, bool containChildren);
		}

		public class GraphicColor : ITargetColorObj
		{
			private global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> sprites;

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					return sprites[0].color;
				}
				set
				{
					global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = sprites;
					for (int num = 0; num < list.Count; num++)
					{
						global::UnityEngine.UI.Graphic graphic = list[num];
						if (!(graphic == null))
						{
							graphic.color = value;
						}
						list = sprites;
					}
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				sprites = new global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic>();
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				global::UnityEngine.UI.Graphic component = targetTrans.GetComponent<global::UnityEngine.UI.Graphic>();
				if (component is not null)
				{
					bool flag = component is global::UnityEngine.UI.Text;
					if (flag && flag)
					{
						goto IL_00ba;
					}
				}
				if (component != null)
				{
					sprites.Add(component);
				}
				IL_00ba:
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		public class SpriteRendererColor : ITargetColorObj
		{
			private global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer> sprites;

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					return sprites[0].color;
				}
				set
				{
					global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer> list = sprites;
					for (int num = 0; num < list.Count; num++)
					{
						list[num].color = value;
						list = sprites;
					}
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				sprites = new global::System.Collections.Generic.List<global::UnityEngine.SpriteRenderer>();
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				global::UnityEngine.SpriteRenderer component = targetTrans.GetComponent<global::UnityEngine.SpriteRenderer>();
				if (component != null)
				{
					sprites.Add(component);
				}
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		public class AreaSpriteRendererMultiplicationColor : ITargetColorObj
		{
			private global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> sprites;

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					return sprites[0].MultiplicationColor;
				}
				set
				{
					global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> list = sprites;
					for (int num = 0; num < list.Count; num++)
					{
						list[num].MultiplicationColor = value;
						list = sprites;
					}
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				sprites = new global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer>();
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				AreaSpriteRenderer component = targetTrans.GetComponent<AreaSpriteRenderer>();
				if (component != null)
				{
					sprites.Add(component);
				}
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		public class AreaSpriteRendererColor : ITargetColorObj
		{
			private global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> sprites;

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					return sprites[0].BaseColor;
				}
				set
				{
					global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> list = sprites;
					for (int num = 0; num < list.Count; num++)
					{
						list[num].BaseColor = value;
						list = sprites;
					}
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				sprites = new global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer>();
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				AreaSpriteRenderer component = targetTrans.GetComponent<AreaSpriteRenderer>();
				if (component != null)
				{
					sprites.Add(component);
				}
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		public class SpineModelColor : ITargetColorObj
		{
			

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					
				 return default; }
				set
				{
					
					
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				
				
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		public class SpineModelMultiplicationColor : ITargetColorObj
		{
			

			private bool includeChildren;

			public global::UnityEngine.Color TargetColor
			{
				get
				{
					
				 return default; }
				set
				{
					
					
				}
			}

			public void Init(global::UnityEngine.GameObject targetObj, bool containChildren)
			{
				
				includeChildren = containChildren;
				CollectTargets(targetObj.transform);
			}

			private void CollectTargets(global::UnityEngine.Transform targetTrans)
			{
				
				
				if (!includeChildren || targetTrans.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					CollectTargets(targetTrans.GetChild(num));
					if (num + 1 >= targetTrans.childCount)
					{
						break;
					}
					num++;
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CPlaySimpleFade_003Ed__62 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ColorFader _003C_003E4__this;

			public global::System.Action onFinish;

			public float delay;

			public global::UnityEngine.Color targetColor;

			public float duration;

			internal global::UnityEngine.Color _003CbaseColor_003E5__2;

			internal float _003Ctime_003E5__3;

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
			public _003CPlaySimpleFade_003Ed__62(int _003C_003E1__state)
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
				ColorFader colorFader = _003C_003E4__this;
				if (num >= 1 && num < 3)
				{
					float num2 = _003Ctime_003E5__3;
					float num3 = duration;
					_003C_003E1__state = -1;
					if (num2 < num3)
					{
						if (!(colorFader == null))
						{
							float num4 = _003Ctime_003E5__3;
							float num5 = duration;
							ITargetColorObj targetSprite = colorFader.targetSprite;
							global::UnityEngine.Color color = _003CbaseColor_003E5__2;
							global::UnityEngine.Color color2 = targetColor;
							global::UnityEngine.Color color3 = default;
							float r = color.r;
							float num6 = color2.r - color.r;
							float num12;
							if (!(num4 / num5 < 0f))
							{
								float num7 = num4 / num5;
								float num8 = 1f;
								float num9 = num7;
								uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
								uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
								num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
							}
							else
							{
								num12 = 0f;
							}
							color3.r = r + num6 * num12;
							float g = color.g;
							float num13 = color2.g - color.g;
							float num19;
							if (!(num4 / num5 < 0f))
							{
								float num14 = num4 / num5;
								float num15 = 1f;
								float num16 = num14;
								uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
								uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
								num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
							}
							else
							{
								num19 = 0f;
							}
							color3.g = g + num13 * num19;
							float b = color.b;
							float num20 = color2.b - color.b;
							float num26;
							if (!(num4 / num5 < 0f))
							{
								float num21 = num4 / num5;
								float num22 = 1f;
								float num23 = num21;
								uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
								uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
								num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
							}
							else
							{
								num26 = 0f;
							}
							color3.b = b + num20 * num26;
							float a = color.a;
							float num27 = color2.a - color.a;
							float num33;
							if (!(num4 / num5 < 0f))
							{
								float num28 = num4 / num5;
								float num29 = 1f;
								float num30 = num28;
								uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
								uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
								num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
							}
							else
							{
								num33 = 0f;
							}
							color3.a = a + num27 * num33;
							targetSprite.TargetColor = color3;
							_003Ctime_003E5__3 += global::UnityEngine.Time.deltaTime;
							_003C_003E2__current = null;
							_003C_003E1__state = 2;
							return true;
						}
					}
					else
					{
						colorFader.targetSprite.TargetColor = targetColor;
						colorFader.state = State.None;
						colorFader.fadeCoroutine = null;
						colorFader.DeactiveSprite();
						global::CP.SystemUtility.SafeCallback(colorFader.onFinishedNotExecuted);
						global::System.Delegate obj = global::System.Delegate.Remove(colorFader.onFinishedNotExecuted, onFinish);
						if (obj is not null)
						{
							if (!(obj is global::System.Action))
							{
								throw new global::System.InvalidCastException();
							}
							colorFader.onFinishedNotExecuted = obj as global::System.Action;
							if (!(obj is global::System.Action))
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							colorFader.onFinishedNotExecuted = null;
						}
					}
				}
				else if (num == 0)
				{
					_003C_003E1__state = -1;
					global::System.Delegate obj2 = global::System.Delegate.Combine(colorFader.onFinishedNotExecuted, onFinish);
					if (obj2 is not null)
					{
						if (!(obj2 is global::System.Action))
						{
							throw new global::System.InvalidCastException();
						}
						colorFader.onFinishedNotExecuted = obj2 as global::System.Action;
						if (!(obj2 is global::System.Action))
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						colorFader.onFinishedNotExecuted = null;
					}
					_003CbaseColor_003E5__2 = colorFader.targetSprite.TargetColor;
					_003Ctime_003E5__3 = 0f;
					float num34 = delay;
					_003C_003E2__current = colorFader.coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(num34));
					_003C_003E1__state = 1;
					return true;
				}
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject targetGameObject;

		[global::UnityEngine.SerializeField]
		private BlendType blendType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color defaultColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color[] defaultColorTable;

		[global::UnityEngine.SerializeField]
		private Style defaultStyle;

		[global::UnityEngine.SerializeField]
		private float defaultDelay;

		[global::UnityEngine.SerializeField]
		private float defaultDuration;

		[global::UnityEngine.SerializeField]
		private bool playOnAwake;

		[global::UnityEngine.SerializeField]
		private bool playOnEnable;

		[global::UnityEngine.SerializeField]
		private bool includeChildren;

		private ITargetColorObj targetSprite;

		private global::UnityEngine.Color fadeTargetColor;

		private global::System.Collections.IEnumerator fadeCoroutine;

		private bool isAlphaZeroDeactive = true;

		private int currentColorTableIndex;

		private Style style;

		private State state;

		private global::UnityEngine.MonoBehaviour coroutineExecutor;

		private global::System.Action onFinishedNotExecuted;

		public bool IsAlphaZeroDeactive { get; set; }

		public global::UnityEngine.Color[] DefaultColorTable
		{
			get
			{
				return (global::UnityEngine.Color[])(object)this;
			}
			set
			{
				defaultColorTable = value;
			}
		}

		public float DefaultDuration
		{
			get
			{
				return defaultDuration;
			}
			set
			{
				defaultDuration = value;
			}
		}

		public global::UnityEngine.Color FadeTargetColor => fadeTargetColor;

		public bool IsPlayFading => fadeCoroutine != null;

		public State CurrentState => state;

		public global::UnityEngine.Color CurrentColor
		{
			get
			{
				return targetSprite.TargetColor;
			}
			set
			{
				targetSprite.TargetColor = value;
			}
		}

		public global::UnityEngine.Color DefaultColor
		{
			get
			{
				return defaultColor;
			}
			set
			{
				defaultColor = value;
			}
		}

		public bool IncludeChildren
		{
			get
			{
				return includeChildren;
			}
			set
			{
				includeChildren = value;
			}
		}

		public bool IsFoundFadeTarget => targetSprite != null;

		private void Awake()
		{
			IsAlphaZeroDeactive = true;
			if (!Initialize())
			{
				return;
			}
			if (playOnAwake)
			{
				global::UnityEngine.Color[] array = defaultColorTable;
				if (array == null)
				{
					DeactiveSprite();
				}
				else if (array.Length < 2)
				{
					DeactiveSprite();
				}
				else
				{
					PlayColorTable(array, defaultDelay, defaultDuration, defaultStyle);
				}
			}
			else
			{
				DeactiveSprite();
			}
		}

		public bool Initialize(bool isForce = false)
		{
			if (global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.ExistsInstance)
			{
				coroutineExecutor = global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance;
			}
			else if (coroutineExecutor == null)
			{
				coroutineExecutor = this;
			}
			if (targetSprite == null)
			{
				if (targetGameObject == null)
				{
					targetGameObject = gameObject;
				}
				ActiveSprite();
				state = State.None;
				if (!FindFadeTarget(isForce))
				{
					return false;
				}
				return true;
			}
			return true;
		}

		public void Rebuild(bool isForce = false)
		{
			targetSprite = null;
			Initialize(isForce);
		}

		private void OnEnable()
		{
			if (playOnEnable)
			{
				global::UnityEngine.Color[] array = defaultColorTable;
				if (array != null && array.Length >= 2)
				{
					PlayColorTable(array, defaultDelay, defaultDuration, defaultStyle);
				}
			}
		}

		public bool FindFadeTarget(bool isForce = false)
		{
			if (isForce || targetSprite == null)
			{
				targetSprite = FindSpriteType();
				ITargetColorObj targetColorObj = targetSprite;
				if (targetColorObj != null)
				{
					targetColorObj.Init(targetGameObject, includeChildren);
					return true;
				}
				return false;
			}
			return true;
		}

		private ITargetColorObj FindSpriteType()
		{
			if (!(targetGameObject.GetComponent<global::UnityEngine.UI.Graphic>() != null))
			{
				if (targetGameObject.GetComponent<AreaSpriteRenderer>() != null)
				{
					goto IL_02c0;
				}
				if (!(targetGameObject.GetComponent<global::UnityEngine.SpriteRenderer>() != null))
				{
					{
						if (!includeChildren)
						{
							return null;
						}
						if (targetGameObject.GetComponentInChildren<global::UnityEngine.UI.Graphic>() != null)
						{
							return new GraphicColor();
						}
						if (targetGameObject.GetComponentInChildren<AreaSpriteRenderer>() != null)
						{
							goto IL_02c0;
						}
						if (targetGameObject.GetComponentInChildren<global::UnityEngine.SpriteRenderer>() != null)
						{
							return new SpriteRendererColor();
						}
						{
							return null;
						}
					}
					if (blendType != BlendType.Direct)
					{
						return new SpineModelMultiplicationColor();
					}
					return new SpineModelColor();
				}
				return new SpriteRendererColor();
			}
			return new GraphicColor();
			IL_02c0:
			if (blendType != BlendType.Direct)
			{
				return new AreaSpriteRendererMultiplicationColor();
			}
			return new AreaSpriteRendererColor();
		}

		public void Set(global::UnityEngine.Color targetColor)
		{
			global::CP.SystemUtility.StopCoroutine(coroutineExecutor, fadeCoroutine);
			ActiveSprite();
			targetSprite.TargetColor = targetColor;
		}

		public void Play(global::UnityEngine.Color targetColor, float delay, float duration, global::System.Action onFinish = null)
		{
			if (state == State.Fading)
			{
				global::CP.SystemUtility.StopCoroutine(coroutineExecutor, fadeCoroutine);
				global::CP.SystemUtility.SafeCallback(onFinishedNotExecuted);
				onFinishedNotExecuted = null;
				state = State.None;
			}
			ActiveSprite();
			style = Style.Once;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - delay);
			float num2 = global::System.Math.Abs(delay);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(delay);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (num < num12)
			{
				float num13 = global::System.Math.Abs(0f - duration);
				float num14 = global::System.Math.Abs(duration);
				float num15 = 0f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				float num24;
				if (((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * 1E-06f > epsilon * 8f)
				{
					float num19 = global::System.Math.Abs(duration);
					float num20 = 0f;
					float num21 = num19;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : ((!(num21 > num20)) ? num20 : num21)))))) * 1E-06f;
				}
				else
				{
					num24 = epsilon * 8f;
				}
				if (num13 < num24)
				{
					ITargetColorObj targetColorObj = targetSprite;
					state = State.None;
					targetColorObj.TargetColor = targetColor;
					global::CP.SystemUtility.SafeCallback(onFinish);
					return;
				}
			}
			fadeTargetColor.r = targetColor.r;
			fadeTargetColor.g = targetColor.g;
			state = State.Fading;
			fadeTargetColor.b = targetColor.b;
			fadeTargetColor.a = targetColor.a;
			fadeCoroutine = PlaySimpleFade(targetColor, delay, duration, onFinish);
			coroutineExecutor.StartCoroutine(fadeCoroutine);
		}

		public void PlayAlpha(float targetAlpha, float delay, float duration, global::System.Action onFinish = null)
		{
			if (coroutineExecutor == null)
			{
				return;
			}
			if (state == State.Fading)
			{
				global::CP.SystemUtility.StopCoroutine(coroutineExecutor, fadeCoroutine);
				global::CP.SystemUtility.SafeCallback(onFinishedNotExecuted);
				onFinishedNotExecuted = null;
				state = State.None;
			}
			ActiveSprite();
			style = Style.Once;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - delay);
			float num2 = global::System.Math.Abs(delay);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(delay);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (num < num12)
			{
				float num13 = global::System.Math.Abs(0f - duration);
				float num14 = global::System.Math.Abs(duration);
				float num15 = 0f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				float num24;
				if (((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * 1E-06f > epsilon * 8f)
				{
					float num19 = global::System.Math.Abs(duration);
					float num20 = 0f;
					float num21 = num19;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : ((!(num21 > num20)) ? num20 : num21)))))) * 1E-06f;
				}
				else
				{
					num24 = epsilon * 8f;
				}
				if (num13 < num24)
				{
					state = State.None;
					global::UnityEngine.Color currentColor = CurrentColor;
					targetSprite.TargetColor = new global::UnityEngine.Color
					{
						r = currentColor.r,
						g = currentColor.g,
						b = currentColor.b,
						a = targetAlpha
					};
					global::CP.SystemUtility.SafeCallback(onFinish);
					return;
				}
			}
			state = State.Fading;
			fadeCoroutine = PlaySimpleAlphaFade(targetAlpha, delay, duration, onFinish);
			coroutineExecutor.StartCoroutine(fadeCoroutine);
		}

		public void PlayColorTable(global::UnityEngine.Color[] targetColors, float delay, float oneFadeDuration, Style style, global::System.Action onFinish = null)
		{
			if (state == State.Fading)
			{
				global::CP.SystemUtility.StopCoroutine(coroutineExecutor, fadeCoroutine);
				global::CP.SystemUtility.SafeCallback(onFinishedNotExecuted);
				onFinishedNotExecuted = null;
				state = State.None;
			}
			ActiveSprite();
			currentColorTableIndex = 0;
			this.style = style;
			state = State.Fading;
			int num = targetColors.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			fadeTargetColor = targetColors[num + -1];
			fadeCoroutine = PlayChainFade(targetColors, delay, oneFadeDuration, onFinish);
			StartCoroutine(fadeCoroutine);
		}

		public void PlayColorTable(global::System.Action onFinish = null)
		{
			PlayColorTable(defaultColorTable, defaultDelay, defaultDuration, defaultStyle, onFinish);
		}

		public void Stop()
		{
			global::CP.SystemUtility.StopCoroutine(coroutineExecutor, fadeCoroutine);
			state = State.None;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CPlaySimpleFade_003Ed__62))]
		private global::System.Collections.IEnumerator PlaySimpleFade(global::UnityEngine.Color targetColor, float delay, float duration, global::System.Action onFinish = null)
		{
			_003CPlaySimpleFade_003Ed__62 obj = new _003CPlaySimpleFade_003Ed__62(0);
			obj._003C_003E4__this = this;
			obj.targetColor.g = targetColor.g;
			obj.targetColor.b = targetColor.b;
			obj.delay = delay;
			obj.targetColor.r = targetColor.r;
			obj.targetColor.a = targetColor.a;
			obj.duration = duration;
			obj.onFinish = onFinish;
			return obj;
		}

		private global::System.Collections.IEnumerator PlaySimpleAlphaFade(float targetAlpha, float delay, float duration, global::System.Action onFinish = null)
		{
			global::System.Delegate obj = global::System.Delegate.Combine(onFinishedNotExecuted, onFinish);
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onFinishedNotExecuted = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onFinishedNotExecuted = null;
			}
			global::UnityEngine.Color baseColor = targetSprite.TargetColor;
			float time = 0f;
			yield return coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(delay));
			while (time < duration)
			{
				if (this == null)
				{
					yield break;
				}
				global::UnityEngine.Color currentColor = CurrentColor;
				ITargetColorObj targetColorObj = targetSprite;
				float a = baseColor.a;
				float num = time;
				global::UnityEngine.Color targetColor = new global::UnityEngine.Color
				{
					r = currentColor.r,
					g = currentColor.g,
					b = currentColor.b
				};
				float num7;
				if (!(num / duration < 0f))
				{
					float num2 = num / duration;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				targetColor.a = a + num7 * (targetAlpha - a);
				targetColorObj.TargetColor = targetColor;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			global::UnityEngine.Color currentColor2 = CurrentColor;
			ITargetColorObj targetColorObj2 = targetSprite;
			targetColorObj2.TargetColor = new global::UnityEngine.Color
			{
				r = currentColor2.r,
				g = currentColor2.g,
				b = currentColor2.b,
				a = targetAlpha
			};
			state = State.None;
			fadeCoroutine = null;
			DeactiveSprite();
			global::CP.SystemUtility.SafeCallback(onFinishedNotExecuted);
			global::System.Delegate obj2 = global::System.Delegate.Remove(onFinishedNotExecuted, onFinish);
			if (obj2 is not null)
			{
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onFinishedNotExecuted = obj2 as global::System.Action;
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onFinishedNotExecuted = null;
			}
		}

		private global::System.Collections.IEnumerator PlayChainFade(global::UnityEngine.Color[] targetColors, float delay, float oneFadeDuration, global::System.Action onFinish = null)
		{
			global::System.Delegate obj = global::System.Delegate.Combine(onFinishedNotExecuted, onFinish);
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onFinishedNotExecuted = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onFinishedNotExecuted = null;
			}
			_ = targetSprite.TargetColor;
			_ = targetColors[0];
			int num = targetColors.Length;
			bool isPlayable = true;
			int tableLength = num;
			int indexVec = 1;
			currentColorTableIndex = 0;
			yield return coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(delay));
			while (isPlayable)
			{
				int i = 0;
				int num2 = 0;
				while (num2 < tableLength)
				{
					global::UnityEngine.Color targetColor = targetSprite.TargetColor;
					global::UnityEngine.Color baseColor = targetColor;
					global::UnityEngine.Color color = targetColors[currentColorTableIndex];
					float time = 0f;
					global::UnityEngine.Color targetColor2 = color;
					for (float num3 = 0f; num3 < oneFadeDuration; num3 = time)
					{
						ITargetColorObj targetColorObj = targetSprite;
						global::UnityEngine.Color color2 = baseColor;
						global::UnityEngine.Color color3 = targetColor2;
						global::UnityEngine.Color targetColor3 = default;
						float r = color2.r;
						float num4 = color3.r - color2.r;
						float num10;
						if (!(num3 / oneFadeDuration < 0f))
						{
							float num5 = num3 / oneFadeDuration;
							float num6 = 1f;
							float num7 = num5;
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
						}
						else
						{
							num10 = 0f;
						}
						targetColor3.r = r + num4 * num10;
						float g = color2.g;
						float num11 = color3.g - color2.g;
						float num17;
						if (!(num3 / oneFadeDuration < 0f))
						{
							float num12 = num3 / oneFadeDuration;
							float num13 = 1f;
							float num14 = num12;
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
							num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
						}
						else
						{
							num17 = 0f;
						}
						targetColor3.g = g + num11 * num17;
						float b = color2.b;
						float num18 = color3.b - color2.b;
						float num24;
						if (!(num3 / oneFadeDuration < 0f))
						{
							float num19 = num3 / oneFadeDuration;
							float num20 = 1f;
							float num21 = num19;
							uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
							uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
							num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
						}
						else
						{
							num24 = 0f;
						}
						targetColor3.b = b + num18 * num24;
						float a = color2.a;
						float num25 = color3.a - color2.a;
						float num31;
						if (!(num3 / oneFadeDuration < 0f))
						{
							float num26 = num3 / oneFadeDuration;
							float num27 = 1f;
							float num28 = num26;
							uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
							uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
							num31 = ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
						}
						else
						{
							num31 = 0f;
						}
						targetColor3.a = a + num25 * num31;
						targetColorObj.TargetColor = targetColor3;
						time += global::UnityEngine.Time.deltaTime;
						yield return null;
					}
					targetSprite.TargetColor = targetColor2;
					currentColorTableIndex = indexVec + currentColorTableIndex;
					int num32 = i;
					i = num32 + 1;
					num2 = num32 + 1;
				}
				switch (style)
				{
				case Style.Loop:
					currentColorTableIndex = 0;
					break;
				default:
					isPlayable = false;
					break;
				case Style.PingPong:
				{
					int num33 = indexVec;
					indexVec = 0 - num33;
					if (0 - num33 >= 0)
					{
						currentColorTableIndex = 0 - num33;
					}
					else
					{
						currentColorTableIndex = ~num33 + targetColors.Length;
					}
					tableLength = targetColors.Length + -1;
					break;
				}
				}
			}
			state = State.None;
			fadeCoroutine = null;
			DeactiveSprite();
			global::CP.SystemUtility.SafeCallback(onFinishedNotExecuted);
			global::System.Delegate obj2 = global::System.Delegate.Remove(onFinishedNotExecuted, onFinish);
			if (obj2 is not null)
			{
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onFinishedNotExecuted = obj2 as global::System.Action;
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onFinishedNotExecuted = null;
			}
		}

		private void DeactiveSprite()
		{
			if (CurrentColor.a <= 0f && IsAlphaZeroDeactive && targetGameObject != null)
			{
				targetGameObject.SetActive(value: false);
			}
		}

		private void ActiveSprite()
		{
			targetGameObject.SetActive(value: true);
		}
	}
}
