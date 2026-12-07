using System;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.CustomPlugins;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class ShortcutExtensions
	{
		public static Tweener DOFade(this global::UnityEngine.AudioSource target, float endValue, float duration)
		{
			return DOTween.To(() => target.volume, (float x) =>
			{
				target.volume = x;
			}, (!(endValue < 0f)) ? ((endValue > 1f) ? 1f : endValue) : 0f, duration).SetTarget(target);
		}

		public static Tweener DOPitch(this global::UnityEngine.AudioSource target, float endValue, float duration)
		{
			return DOTween.To(() => target.pitch, (float x) =>
			{
				target.pitch = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOAspect(this global::UnityEngine.Camera target, float endValue, float duration)
		{
			return DOTween.To(() => target.aspect, (float x) =>
			{
				target.aspect = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.Camera target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.backgroundColor, (global::UnityEngine.Color x) =>
			{
				target.backgroundColor = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFarClipPlane(this global::UnityEngine.Camera target, float endValue, float duration)
		{
			return DOTween.To(() => target.farClipPlane, (float x) =>
			{
				target.farClipPlane = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFieldOfView(this global::UnityEngine.Camera target, float endValue, float duration)
		{
			return DOTween.To(() => target.fieldOfView, (float x) =>
			{
				target.fieldOfView = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DONearClipPlane(this global::UnityEngine.Camera target, float endValue, float duration)
		{
			return DOTween.To(() => target.nearClipPlane, (float x) =>
			{
				target.nearClipPlane = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOOrthoSize(this global::UnityEngine.Camera target, float endValue, float duration)
		{
			return DOTween.To(() => target.orthographicSize, (float x) =>
			{
				target.orthographicSize = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOPixelRect(this global::UnityEngine.Camera target, global::UnityEngine.Rect endValue, float duration)
		{
			return DOTween.To(() => target.pixelRect, (global::UnityEngine.Rect x) =>
			{
				target.pixelRect = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DORect(this global::UnityEngine.Camera target, global::UnityEngine.Rect endValue, float duration)
		{
			return DOTween.To(() => target.rect, (global::UnityEngine.Rect x) =>
			{
				target.rect = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOShakePosition(this global::UnityEngine.Camera target, float duration, float strength = 3f, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.transform.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.transform.localPosition = x;
			}, duration, strength, vibrato, randomness, ignoreZAxis: true, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetCameraShakePosition);
		}

		public static Tweener DOShakePosition(this global::UnityEngine.Camera target, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.transform.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.transform.localPosition = x;
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetCameraShakePosition);
		}

		public static Tweener DOShakeRotation(this global::UnityEngine.Camera target, float duration, float strength = 90f, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.transform.localEulerAngles, (global::UnityEngine.Vector3 x) =>
			{
				target.transform.localRotation = global::UnityEngine.Quaternion.Euler(x.x, x.y, x.z);
			}, duration, strength, vibrato, randomness, ignoreZAxis: false, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Tweener DOShakeRotation(this global::UnityEngine.Camera target, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.transform.localEulerAngles, (global::UnityEngine.Vector3 x) =>
			{
				target.transform.localRotation = global::UnityEngine.Quaternion.Euler(x.x, x.y, x.z);
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Tweener DOColor(this global::UnityEngine.Light target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOIntensity(this global::UnityEngine.Light target, float endValue, float duration)
		{
			return DOTween.To(() => target.intensity, (float x) =>
			{
				target.intensity = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOShadowStrength(this global::UnityEngine.Light target, float endValue, float duration)
		{
			return DOTween.To(() => target.shadowStrength, (float x) =>
			{
				target.shadowStrength = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.LineRenderer target, Color2 startValue, Color2 endValue, float duration)
		{
			global::DG.Tweening.Core.DOGetter<global::DG.Tweening.Color2> getter = () => startValue;
			global::DG.Tweening.Core.DOSetter<global::DG.Tweening.Color2> setter = (Color2 x) =>
			{
				target.SetColors(x.ca, x.cb);
			};
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
			return DOTween.To(getter, setter, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.Material target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.Material target, global::UnityEngine.Color endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.To(() => target.GetColor(property), (global::UnityEngine.Color x) =>
				{
					target.SetColor(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOFade(this global::UnityEngine.Material target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFade(this global::UnityEngine.Material target, float endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.ToAlpha(() => target.GetColor(property), (global::UnityEngine.Color x) =>
				{
					target.SetColor(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOFloat(this global::UnityEngine.Material target, float endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.To(() => target.GetFloat(property), (float x) =>
				{
					target.SetFloat(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOOffset(this global::UnityEngine.Material target, global::UnityEngine.Vector2 endValue, float duration)
		{
			return DOTween.To(() => target.mainTextureOffset, (global::UnityEngine.Vector2 x) =>
			{
				target.mainTextureOffset = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOOffset(this global::UnityEngine.Material target, global::UnityEngine.Vector2 endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.To(() => target.GetTextureOffset(property), (global::UnityEngine.Vector2 x) =>
				{
					target.SetTextureOffset(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOTiling(this global::UnityEngine.Material target, global::UnityEngine.Vector2 endValue, float duration)
		{
			return DOTween.To(() => target.mainTextureScale, (global::UnityEngine.Vector2 x) =>
			{
				target.mainTextureScale = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOTiling(this global::UnityEngine.Material target, global::UnityEngine.Vector2 endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.To(() => target.GetTextureScale(property), (global::UnityEngine.Vector2 x) =>
				{
					target.SetTextureScale(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOVector(this global::UnityEngine.Material target, global::UnityEngine.Vector4 endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				return DOTween.To(() => target.GetVector(property), (global::UnityEngine.Vector4 x) =>
				{
					target.SetVector(property, x);
				}, endValue, duration).SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOMove(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3 endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, target.MovePosition, endValue, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveX(this global::UnityEngine.Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, target.MovePosition, new global::UnityEngine.Vector3
			{
				x = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveY(this global::UnityEngine.Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, target.MovePosition, new global::UnityEngine.Vector3
			{
				y = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveZ(this global::UnityEngine.Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, target.MovePosition, new global::UnityEngine.Vector3
			{
				z = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DORotate(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => target.rotation, target.MoveRotation, endValue, duration);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static Tweener DOLookAt(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3 towards, float duration, AxisConstraint axisConstraint = AxisConstraint.None, global::UnityEngine.Vector3? up = null)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => target.rotation, target.MoveRotation, towards, duration).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetLookAt);
			tweenerCore.plugOptions.axisConstraint = axisConstraint;
			float z;
			float y2;
			float x2;
			if (up.HasValue)
			{
				global::UnityEngine.Vector3 value = ((global::UnityEngine.Vector3?)up).Value;
				float x = value.x;
				float y = value.y;
				z = value.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.up.x;
				y2 = global::UnityEngine.Vector3.up.y;
				z = global::UnityEngine.Vector3.up.z;
			}
			tweenerCore.plugOptions.up = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			return tweenerCore;
		}

		public static Sequence DOJump(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			global::UnityEngine.Rigidbody rigidbody = target;
			global::UnityEngine.Vector3 endValue2 = endValue;
			float startPosY = rigidbody.position.y;
			float offsetY = -1f;
			bool offsetYSet = false;
			Sequence s = DOTween.Sequence();
			Sequence s2 = s;
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter = () => target.position;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter = target.MovePosition;
			float x = endValue2.x;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(getter, setter, new global::UnityEngine.Vector3
			{
				x = x
			}, duration);
			if (tweenerCore != null && tweenerCore.active)
			{
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			Sequence sequence = s2.Append(((Tweener)tweenerCore).SetEase(Ease.Linear).OnUpdate(() =>
			{
				if (!offsetYSet)
				{
					Sequence sequence4 = s;
					offsetYSet = true;
					bool isRelative = sequence4.isRelative;
					float num = endValue2.y;
					if (!isRelative)
					{
						num -= startPosY;
					}
					offsetY = num;
				}
				global::UnityEngine.Vector3 position = target.position;
				float num2 = DOVirtual.EasedValue(0f, offsetY, s.ElapsedDirectionalPercentage(), Ease.OutQuad);
				target.MovePosition(new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position.y + num2,
					z = position.z
				});
			}));
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter2 = () => target.position;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter2 = target.MovePosition;
			float z = endValue2.z;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore2 = DOTween.To(getter2, setter2, new global::UnityEngine.Vector3
			{
				z = z
			}, duration);
			if (tweenerCore2 != null && tweenerCore2.active)
			{
				tweenerCore2.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore2.plugOptions.snapping = snapping;
			}
			Sequence sequence2 = s2.Join(((Tweener)tweenerCore2).SetEase(Ease.Linear));
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore3 = DOTween.To(() => target.position, target.MovePosition, new global::UnityEngine.Vector3
			{
				y = jumpPower
			}, duration / (float)((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1));
			if (tweenerCore3 != null && tweenerCore3.active)
			{
				tweenerCore3.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore3.plugOptions.snapping = snapping;
			}
			Sequence sequence3 = s2.Join(((Tweener)tweenerCore3).SetEase(Ease.OutQuad).SetLoops((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1, LoopType.Yoyo).SetRelative()).SetTarget(target).SetEase(DOTween.defaultEaseType);
			return s;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOPath(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, global::UnityEngine.Color? gizmoColor = null)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.position, target.MovePosition, new global::DG.Tweening.Plugins.Core.PathCore.Path(pathType, path, (resolution <= 1) ? 1 : resolution, gizmoColor), duration).SetTarget(target).SetUpdate(UpdateType.Fixed);
			tweenerCore.plugOptions.isRigidbody = true;
			tweenerCore.plugOptions.mode = pathMode;
			return tweenerCore;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(this global::UnityEngine.Rigidbody target, global::UnityEngine.Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, global::UnityEngine.Color? gizmoColor = null)
		{
			global::UnityEngine.Transform trans = target.transform;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => trans.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				global::UnityEngine.Transform transform = trans;
				target.MovePosition((!(transform.parent == null)) ? trans.parent.TransformPoint(x) : x);
			}, new global::DG.Tweening.Plugins.Core.PathCore.Path(pathType, path, (resolution <= 1) ? 1 : resolution, gizmoColor), duration).SetTarget(target).SetUpdate(UpdateType.Fixed);
			tweenerCore.plugOptions.mode = pathMode;
			tweenerCore.plugOptions.isRigidbody = true;
			tweenerCore.plugOptions.useLocalPosition = true;
			return tweenerCore;
		}

		internal static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOPath(this global::UnityEngine.Rigidbody target, global::DG.Tweening.Plugins.Core.PathCore.Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.position, target.MovePosition, path, duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			tweenerCore.plugOptions.isRigidbody = true;
			return tweenerCore;
		}

		internal static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(this global::UnityEngine.Rigidbody target, global::DG.Tweening.Plugins.Core.PathCore.Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			global::UnityEngine.Transform trans = target.transform;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => trans.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				global::UnityEngine.Transform transform = trans;
				target.MovePosition((!(transform.parent == null)) ? trans.parent.TransformPoint(x) : x);
			}, path, duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			tweenerCore.plugOptions.isRigidbody = true;
			tweenerCore.plugOptions.useLocalPosition = true;
			return tweenerCore;
		}

		public static Tweener DOResize(this global::UnityEngine.TrailRenderer target, float toStartWidth, float toEndWidth, float duration)
		{
			return DOTween.To(() =>
			{
				float startWidth = target.startWidth;
				float endWidth = target.endWidth;
				return new global::UnityEngine.Vector2
				{
					x = startWidth,
					y = endWidth
				};
			}, (global::UnityEngine.Vector2 x) =>
			{
				target.startWidth = x.x;
				target.endWidth = x.y;
			}, new global::UnityEngine.Vector2
			{
				x = toStartWidth,
				y = toEndWidth
			}, duration).SetTarget(target);
		}

		public static Tweener DOTime(this global::UnityEngine.TrailRenderer target, float endValue, float duration)
		{
			return DOTween.To(() => target.time, (float x) =>
			{
				target.time = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOMove(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, endValue, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveX(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, new global::UnityEngine.Vector3
			{
				x = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveY(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, new global::UnityEngine.Vector3
			{
				y = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOMoveZ(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, new global::UnityEngine.Vector3
			{
				z = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOLocalMove(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, endValue, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOLocalMoveX(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, new global::UnityEngine.Vector3
			{
				x = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOLocalMoveY(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, new global::UnityEngine.Vector3
			{
				y = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOLocalMoveZ(this global::UnityEngine.Transform target, float endValue, float duration, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, new global::UnityEngine.Vector3
			{
				z = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DORotate(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => target.rotation, (global::UnityEngine.Quaternion x) =>
			{
				target.rotation = x;
			}, endValue, duration);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static Tweener DORotateQuaternion(this global::UnityEngine.Transform target, global::UnityEngine.Quaternion endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> tweenerCore = DOTween.To(global::DG.Tweening.CustomPlugins.PureQuaternionPlugin.Plug(), () => target.rotation, (global::UnityEngine.Quaternion x) =>
			{
				target.rotation = x;
			}, endValue, duration);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static Tweener DOLocalRotate(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => target.localRotation, (global::UnityEngine.Quaternion x) =>
			{
				target.localRotation = x;
			}, endValue, duration);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static Tweener DOLocalRotateQuaternion(this global::UnityEngine.Transform target, global::UnityEngine.Quaternion endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> tweenerCore = DOTween.To(global::DG.Tweening.CustomPlugins.PureQuaternionPlugin.Plug(), () => target.localRotation, (global::UnityEngine.Quaternion x) =>
			{
				target.localRotation = x;
			}, endValue, duration);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static Tweener DOScale(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float duration)
		{
			return DOTween.To(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOScale(this global::UnityEngine.Transform target, float endValue, float duration)
		{
			return DOTween.To(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, new global::UnityEngine.Vector3
			{
				x = endValue,
				y = endValue,
				z = endValue
			}, duration).SetTarget(target);
		}

		public static Tweener DOScaleX(this global::UnityEngine.Transform target, float endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, new global::UnityEngine.Vector3
			{
				x = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = false;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOScaleY(this global::UnityEngine.Transform target, float endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, new global::UnityEngine.Vector3
			{
				y = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore.plugOptions.snapping = false;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOScaleZ(this global::UnityEngine.Transform target, float endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, new global::UnityEngine.Vector3
			{
				z = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore.plugOptions.snapping = false;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOLookAt(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 towards, float duration, AxisConstraint axisConstraint = AxisConstraint.None, global::UnityEngine.Vector3? up = null)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => target.rotation, (global::UnityEngine.Quaternion rotation) =>
			{
				target.rotation = rotation;
			}, towards, duration).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetLookAt);
			tweenerCore.plugOptions.axisConstraint = axisConstraint;
			float z;
			float y2;
			float x2;
			if (up.HasValue)
			{
				global::UnityEngine.Vector3 value = ((global::UnityEngine.Vector3?)up).Value;
				float x = value.x;
				float y = value.y;
				z = value.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.up.x;
				y2 = global::UnityEngine.Vector3.up.y;
				z = global::UnityEngine.Vector3.up.z;
			}
			tweenerCore.plugOptions.up = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			return tweenerCore;
		}

		public static Tweener DOPunchPosition(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> tweenerCore = DOTween.Punch(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, punch, duration, vibrato, elasticity).SetTarget(target);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return tweenerCore;
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return tweenerCore;
		}

		public static Tweener DOPunchScale(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
		{
			return DOTween.Punch(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, punch, duration, vibrato, elasticity).SetTarget(target);
		}

		public static Tweener DOPunchRotation(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
		{
			return DOTween.Punch(() => target.localEulerAngles, (global::UnityEngine.Vector3 x) =>
			{
				target.localRotation = global::UnityEngine.Quaternion.Euler(x.x, x.y, x.z);
			}, punch, duration, vibrato, elasticity).SetTarget(target);
		}

		public static Tweener DOShakePosition(this global::UnityEngine.Transform target, float duration, float strength = 1f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> tweenerCore = DOTween.Shake(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, duration, strength, vibrato, randomness, ignoreZAxis: false, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return tweenerCore;
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return tweenerCore;
		}

		public static Tweener DOShakePosition(this global::UnityEngine.Transform target, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> tweenerCore = DOTween.Shake(() => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return tweenerCore;
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return tweenerCore;
		}

		public static Tweener DOShakeRotation(this global::UnityEngine.Transform target, float duration, float strength = 90f, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.localEulerAngles, (global::UnityEngine.Vector3 x) =>
			{
				target.localRotation = global::UnityEngine.Quaternion.Euler(x.x, x.y, x.z);
			}, duration, strength, vibrato, randomness, ignoreZAxis: false, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Tweener DOShakeRotation(this global::UnityEngine.Transform target, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.localEulerAngles, (global::UnityEngine.Vector3 x) =>
			{
				target.localRotation = global::UnityEngine.Quaternion.Euler(x.x, x.y, x.z);
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Tweener DOShakeScale(this global::UnityEngine.Transform target, float duration, float strength = 1f, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, duration, strength, vibrato, randomness, ignoreZAxis: false, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Tweener DOShakeScale(this global::UnityEngine.Transform target, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.localScale, (global::UnityEngine.Vector3 x) =>
			{
				target.localScale = x;
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static Sequence DOJump(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			global::UnityEngine.Transform transform = target;
			global::UnityEngine.Vector3 endValue2 = endValue;
			float startPosY = transform.position.y;
			float offsetY = -1f;
			bool offsetYSet = false;
			Sequence s = DOTween.Sequence();
			Sequence s2 = s;
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter = () => target.position;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter = (global::UnityEngine.Vector3 position) =>
			{
				target.position = position;
			};
			float x = endValue2.x;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(getter, setter, new global::UnityEngine.Vector3
			{
				x = x
			}, duration);
			if (tweenerCore != null && tweenerCore.active)
			{
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			Sequence sequence = s2.Append(((Tweener)tweenerCore).SetEase(Ease.Linear).OnUpdate(() =>
			{
				global::UnityEngine.Vector3 position = default;
				if (!offsetYSet)
				{
					Sequence sequence4 = s;
					offsetYSet = true;
					bool isRelative = sequence4.isRelative;
					float num = endValue2.y;
					if (!isRelative)
					{
						num -= startPosY;
					}
					offsetY = num;
				}
				position = target.position;
				float num2 = DOVirtual.EasedValue(0f, offsetY, s.ElapsedDirectionalPercentage(), Ease.OutQuad);
				target.position = new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position.y + num2,
					z = position.z
				};
			}));
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter2 = () => target.position;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter2 = (global::UnityEngine.Vector3 position) =>
			{
				target.position = position;
			};
			float z = endValue2.z;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore2 = DOTween.To(getter2, setter2, new global::UnityEngine.Vector3
			{
				z = z
			}, duration);
			if (tweenerCore2 != null && tweenerCore2.active)
			{
				tweenerCore2.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore2.plugOptions.snapping = snapping;
			}
			Sequence sequence2 = s2.Join(((Tweener)tweenerCore2).SetEase(Ease.Linear));
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore3 = DOTween.To(() => target.position, (global::UnityEngine.Vector3 position) =>
			{
				target.position = position;
			}, new global::UnityEngine.Vector3
			{
				y = jumpPower
			}, duration / (float)((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1));
			if (tweenerCore3 != null && tweenerCore3.active)
			{
				tweenerCore3.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore3.plugOptions.snapping = snapping;
			}
			Sequence sequence3 = s2.Join(((Tweener)tweenerCore3).SetEase(Ease.OutQuad).SetRelative().SetLoops((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1, LoopType.Yoyo)).SetTarget(target).SetEase(DOTween.defaultEaseType);
			return s;
		}

		public static Sequence DOLocalJump(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			global::UnityEngine.Transform transform = target;
			global::UnityEngine.Vector3 endValue2 = endValue;
			float startPosY = transform.localPosition.y;
			float offsetY = -1f;
			bool offsetYSet = false;
			Sequence s = DOTween.Sequence();
			Sequence s2 = s;
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter = () => target.localPosition;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter = (global::UnityEngine.Vector3 localPosition) =>
			{
				target.localPosition = localPosition;
			};
			float x = endValue2.x;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(getter, setter, new global::UnityEngine.Vector3
			{
				x = x
			}, duration);
			if (tweenerCore != null && tweenerCore.active)
			{
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			Sequence sequence = s2.Append(((Tweener)tweenerCore).SetEase(Ease.Linear).OnUpdate(() =>
			{
				global::UnityEngine.Vector3 localPosition = default;
				if (!offsetYSet)
				{
					Sequence sequence4 = s;
					offsetYSet = false;
					bool isRelative = sequence4.isRelative;
					float num = endValue2.y;
					if (!isRelative)
					{
						num -= startPosY;
					}
					offsetY = num;
				}
				localPosition = target.localPosition;
				float num2 = DOVirtual.EasedValue(0f, offsetY, s.ElapsedDirectionalPercentage(), Ease.OutQuad);
				target.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = localPosition.y + num2,
					z = localPosition.z
				};
			}));
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter2 = () => target.localPosition;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter2 = (global::UnityEngine.Vector3 localPosition) =>
			{
				target.localPosition = localPosition;
			};
			float z = endValue2.z;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore2 = DOTween.To(getter2, setter2, new global::UnityEngine.Vector3
			{
				z = z
			}, duration);
			if (tweenerCore2 != null && tweenerCore2.active)
			{
				tweenerCore2.plugOptions.axisConstraint = AxisConstraint.Z;
				tweenerCore2.plugOptions.snapping = snapping;
			}
			Sequence sequence2 = s2.Join(((Tweener)tweenerCore2).SetEase(Ease.Linear));
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore3 = DOTween.To(() => target.localPosition, (global::UnityEngine.Vector3 localPosition) =>
			{
				target.localPosition = localPosition;
			}, new global::UnityEngine.Vector3
			{
				y = jumpPower
			}, duration / (float)((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1));
			if (tweenerCore3 != null && tweenerCore3.active)
			{
				tweenerCore3.plugOptions.axisConstraint = AxisConstraint.Y;
				tweenerCore3.plugOptions.snapping = snapping;
			}
			Sequence sequence3 = s2.Join(((Tweener)tweenerCore3).SetEase(Ease.OutQuad).SetRelative().SetLoops((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1, LoopType.Yoyo)).SetTarget(target).SetEase(DOTween.defaultEaseType);
			return s;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOPath(this global::UnityEngine.Transform target, global::UnityEngine.Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, global::UnityEngine.Color? gizmoColor = null)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, new global::DG.Tweening.Plugins.Core.PathCore.Path(pathType, path, (resolution <= 1) ? 1 : resolution, gizmoColor), duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			return tweenerCore;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(this global::UnityEngine.Transform target, global::UnityEngine.Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, global::UnityEngine.Color? gizmoColor = null)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, new global::DG.Tweening.Plugins.Core.PathCore.Path(pathType, path, (resolution <= 1) ? 1 : resolution, gizmoColor), duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			tweenerCore.plugOptions.useLocalPosition = true;
			return tweenerCore;
		}

		internal static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOPath(this global::UnityEngine.Transform target, global::DG.Tweening.Plugins.Core.PathCore.Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.position, (global::UnityEngine.Vector3 x) =>
			{
				target.position = x;
			}, path, duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			return tweenerCore;
		}

		internal static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(this global::UnityEngine.Transform target, global::DG.Tweening.Plugins.Core.PathCore.Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = DOTween.To(global::DG.Tweening.Plugins.PathPlugin.Get(), () => target.localPosition, (global::UnityEngine.Vector3 x) =>
			{
				target.localPosition = x;
			}, path, duration).SetTarget(target);
			tweenerCore.plugOptions.mode = pathMode;
			tweenerCore.plugOptions.useLocalPosition = true;
			return tweenerCore;
		}

		public static Tweener DOBlendableColor(this global::UnityEngine.Light target, global::UnityEngine.Color endValue, float duration)
		{
			global::UnityEngine.Color color = target.color;
			global::UnityEngine.Color to = default;
			return DOTween.To(() => to, (global::UnityEngine.Color x) =>
			{
				float r = to.r;
				float g = to.g;
				float b = to.b;
				float a = to.a;
				global::UnityEngine.Light light = target;
				to = x;
				global::UnityEngine.Color color2 = light.color;
				light.color = new global::UnityEngine.Color
				{
					r = x.r - r + color2.r,
					g = x.g - g + color2.g,
					b = x.b - b + color2.b,
					a = x.a - a + color2.a
				};
			}, new global::UnityEngine.Color
			{
				r = endValue.r - color.r,
				g = endValue.g - color.g,
				b = endValue.b - color.b,
				a = endValue.a - color.a
			}, duration).Blendable().SetTarget(target);
		}

		public static Tweener DOBlendableColor(this global::UnityEngine.Material target, global::UnityEngine.Color endValue, float duration)
		{
			global::UnityEngine.Color color = target.color;
			global::UnityEngine.Color to = default;
			return DOTween.To(() => to, (global::UnityEngine.Color x) =>
			{
				float r = to.r;
				float g = to.g;
				float b = to.b;
				float a = to.a;
				global::UnityEngine.Material material = target;
				to = x;
				global::UnityEngine.Color color2 = material.color;
				material.color = new global::UnityEngine.Color
				{
					r = x.r - r + color2.r,
					g = x.g - g + color2.g,
					b = x.b - b + color2.b,
					a = x.a - a + color2.a
				};
			}, new global::UnityEngine.Color
			{
				r = endValue.r - color.r,
				g = endValue.g - color.g,
				b = endValue.b - color.b,
				a = endValue.a - color.a
			}, duration).Blendable().SetTarget(target);
		}

		public static Tweener DOBlendableColor(this global::UnityEngine.Material target, global::UnityEngine.Color endValue, string property, float duration)
		{
			if (target.HasProperty(property))
			{
				global::UnityEngine.Color color = target.GetColor(property);
				global::UnityEngine.Color to = default;
				return DOTween.To(() => to, (global::UnityEngine.Color x) =>
				{
					float r = to.r;
					float g = to.g;
					float b = to.b;
					float a = to.a;
					global::UnityEngine.Material material = target;
					to = x;
					string name = property;
					global::UnityEngine.Color color2 = material.GetColor(name);
					material.SetColor(name, new global::UnityEngine.Color
					{
						r = x.r - r + color2.r,
						g = x.g - g + color2.g,
						b = x.b - b + color2.b,
						a = x.a - a + color2.a
					});
				}, new global::UnityEngine.Color
				{
					r = endValue.r - color.r,
					g = endValue.g - color.g,
					b = endValue.b - color.b,
					a = endValue.a - color.a
				}, duration).Blendable().SetTarget(target);
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogMissingMaterialProperty(property);
			}
			return null;
		}

		public static Tweener DOBlendableMoveBy(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 byValue, float duration, bool snapping = false)
		{
			global::UnityEngine.Vector3 to = global::UnityEngine.Vector3.zero;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => to, (global::UnityEngine.Vector3 x) =>
			{
				float x2 = to.x;
				float y = to.y;
				global::UnityEngine.Transform transform = target;
				float z = to.z;
				to = x;
				global::UnityEngine.Vector3 position = transform.position;
				transform.position = new global::UnityEngine.Vector3
				{
					x = x.x - x2 + position.x,
					y = x.y - y + position.y,
					z = x.z - z + position.z
				};
			}, byValue, duration).Blendable();
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOBlendableLocalMoveBy(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 byValue, float duration, bool snapping = false)
		{
			global::UnityEngine.Vector3 to = global::UnityEngine.Vector3.zero;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = DOTween.To(() => to, (global::UnityEngine.Vector3 x) =>
			{
				float x2 = to.x;
				float y = to.y;
				global::UnityEngine.Transform transform = target;
				float z = to.z;
				to = x;
				global::UnityEngine.Vector3 localPosition = transform.localPosition;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x.x - x2 + localPosition.x,
					y = x.y - y + localPosition.y,
					z = x.z - z + localPosition.z
				};
			}, byValue, duration).Blendable();
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return ((Tweener)tweenerCore).SetTarget((object)target);
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			return ((Tweener)tweenerCore).SetTarget((object)target);
		}

		public static Tweener DOBlendableRotateBy(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 byValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			global::UnityEngine.Quaternion to = global::UnityEngine.Quaternion.identity;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => to, (global::UnityEngine.Quaternion x) =>
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(to);
				global::UnityEngine.Transform transform = target;
				to = x;
				global::UnityEngine.Quaternion rotation = transform.rotation;
				global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(target.rotation);
				global::UnityEngine.Quaternion rotation2 = target.rotation;
				transform.rotation = new global::UnityEngine.Quaternion
				{
					x = ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) * rotation2.z + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.x + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.w) - ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) * rotation2.y,
					y = ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) * rotation2.x + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.y + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) * rotation2.w) - ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.z,
					z = ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.y + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.z + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) * rotation2.w) - ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) * rotation2.x,
					w = ((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.w - ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) * rotation2.x - ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y)) * rotation2.y - ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z)) * rotation2.z
				};
			}, byValue, duration).Blendable().SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static Tweener DOBlendableLocalRotateBy(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 byValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			global::UnityEngine.Quaternion to = global::UnityEngine.Quaternion.identity;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> tweenerCore = DOTween.To(() => to, (global::UnityEngine.Quaternion x) =>
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(to);
				global::UnityEngine.Transform transform = target;
				to = x;
				global::UnityEngine.Quaternion localRotation = transform.localRotation;
				global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(target.localRotation);
				global::UnityEngine.Quaternion localRotation2 = target.localRotation;
				transform.localRotation = new global::UnityEngine.Quaternion
				{
					x = ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) * localRotation2.z + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.x + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.w) - ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) * localRotation2.y,
					y = ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) * localRotation2.x + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.y + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) * localRotation2.w) - ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.z,
					z = ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.y + (((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.z + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) * localRotation2.w) - ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) * localRotation2.x,
					w = ((x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.w - ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z) + ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) - (x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) * localRotation2.x - ((x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x) + ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) - (x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y)) * localRotation2.y - ((x.z * quaternion.x + (x.w * quaternion.y + x.y * quaternion.w) - x.x * quaternion.z) * (localRotation.y * quaternion2.z + (localRotation.w * quaternion2.x + localRotation.x * quaternion2.w) - localRotation.z * quaternion2.y) + ((x.x * quaternion.y + (x.w * quaternion.z + x.z * quaternion.w) - x.y * quaternion.x) * (localRotation.w * quaternion2.w - localRotation.x * quaternion2.x - localRotation.y * quaternion2.y - localRotation.z * quaternion2.z) + (x.w * quaternion.w - x.x * quaternion.x - x.y * quaternion.y - x.z * quaternion.z) * (localRotation.x * quaternion2.y + (localRotation.w * quaternion2.z + localRotation.z * quaternion2.w) - localRotation.y * quaternion2.x)) - (x.y * quaternion.z + (x.w * quaternion.x + x.x * quaternion.w) - x.z * quaternion.y) * (localRotation.z * quaternion2.x + (localRotation.w * quaternion2.y + localRotation.y * quaternion2.w) - localRotation.x * quaternion2.z)) * localRotation2.z
				};
			}, byValue, duration).Blendable().SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static Tweener DOBlendableScaleBy(this global::UnityEngine.Transform target, global::UnityEngine.Vector3 byValue, float duration)
		{
			global::UnityEngine.Vector3 to = global::UnityEngine.Vector3.zero;
			return DOTween.To(() => to, (global::UnityEngine.Vector3 x) =>
			{
				float x2 = to.x;
				float y = to.y;
				global::UnityEngine.Transform transform = target;
				float z = to.z;
				to = x;
				global::UnityEngine.Vector3 localScale = transform.localScale;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = x.x - x2 + localScale.x,
					y = x.y - y + localScale.y,
					z = x.z - z + localScale.z
				};
			}, byValue, duration).Blendable().SetTarget(target);
		}

		public static int DOComplete(this global::UnityEngine.Component target, bool withCallbacks = false)
		{
			return DOTween.Complete(target, withCallbacks);
		}

		public static int DOComplete(this global::UnityEngine.Material target, bool withCallbacks = false)
		{
			return DOTween.Complete(target, withCallbacks);
		}

		public static int DOKill(this global::UnityEngine.Component target, bool complete = false)
		{
			return DOTween.Kill(target, complete);
		}

		public static int DOKill(this global::UnityEngine.Material target, bool complete = false)
		{
			return DOTween.Kill(target, complete);
		}

		public static int DOFlip(this global::UnityEngine.Component target)
		{
			return DOTween.Flip(target);
		}

		public static int DOFlip(this global::UnityEngine.Material target)
		{
			return DOTween.Flip(target);
		}

		public static int DOGoto(this global::UnityEngine.Component target, float to, bool andPlay = false)
		{
			return DOTween.Goto(target, to, andPlay);
		}

		public static int DOGoto(this global::UnityEngine.Material target, float to, bool andPlay = false)
		{
			return DOTween.Goto(target, to, andPlay);
		}

		public static int DOPause(this global::UnityEngine.Component target)
		{
			return DOTween.Pause(target);
		}

		public static int DOPause(this global::UnityEngine.Material target)
		{
			return DOTween.Pause(target);
		}

		public static int DOPlay(this global::UnityEngine.Component target)
		{
			return DOTween.Play(target);
		}

		public static int DOPlay(this global::UnityEngine.Material target)
		{
			return DOTween.Play(target);
		}

		public static int DOPlayBackwards(this global::UnityEngine.Component target)
		{
			return DOTween.PlayBackwards(target);
		}

		public static int DOPlayBackwards(this global::UnityEngine.Material target)
		{
			return DOTween.PlayBackwards(target);
		}

		public static int DOPlayForward(this global::UnityEngine.Component target)
		{
			return DOTween.PlayForward(target);
		}

		public static int DOPlayForward(this global::UnityEngine.Material target)
		{
			return DOTween.PlayForward(target);
		}

		public static int DORestart(this global::UnityEngine.Component target, bool includeDelay = true)
		{
			return DOTween.Restart(target, includeDelay);
		}

		public static int DORestart(this global::UnityEngine.Material target, bool includeDelay = true)
		{
			return DOTween.Restart(target, includeDelay);
		}

		public static int DORewind(this global::UnityEngine.Component target, bool includeDelay = true)
		{
			return DOTween.Rewind(target, includeDelay);
		}

		public static int DORewind(this global::UnityEngine.Material target, bool includeDelay = true)
		{
			return DOTween.Rewind(target, includeDelay);
		}

		public static int DOSmoothRewind(this global::UnityEngine.Component target)
		{
			return DOTween.SmoothRewind(target);
		}

		public static int DOSmoothRewind(this global::UnityEngine.Material target)
		{
			return DOTween.SmoothRewind(target);
		}

		public static int DOTogglePause(this global::UnityEngine.Component target)
		{
			return DOTween.TogglePause(target);
		}

		public static int DOTogglePause(this global::UnityEngine.Material target)
		{
			return DOTween.TogglePause(target);
		}
	}
}
