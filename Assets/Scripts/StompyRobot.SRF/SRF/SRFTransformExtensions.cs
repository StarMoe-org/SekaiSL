using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SRF
{
	public static class SRFTransformExtensions
	{
		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetChildren_003Ed__0))]
		public static global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> GetChildren(this global::UnityEngine.Transform t)
		{
			_003CGetChildren_003Ed__0 obj = new _003CGetChildren_003Ed__0(-2);
			obj._003C_003E3__t = t;
			return obj;
		}

		public static void ResetLocal(this global::UnityEngine.Transform t)
		{
			t.localPosition = global::UnityEngine.Vector3.zero;
			t.localRotation = global::UnityEngine.Quaternion.identity;
			t.localScale = global::UnityEngine.Vector3.one;
		}

		public static global::UnityEngine.GameObject CreateChild(this global::UnityEngine.Transform t, string name)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(name);
			gameObject.transform.parent = t;
			gameObject.transform.ResetLocal();
			gameObject.gameObject.layer = t.gameObject.layer;
			return gameObject;
		}

		public static void SetParentMaintainLocals(this global::UnityEngine.Transform t, global::UnityEngine.Transform parent)
		{
			t.SetParent(parent, worldPositionStays: false);
		}

		public static void SetLocals(this global::UnityEngine.Transform t, global::UnityEngine.Transform from)
		{
			t.localPosition = from.localPosition;
			t.localRotation = from.localRotation;
			t.localScale = from.localScale;
		}

		public static void Match(this global::UnityEngine.Transform t, global::UnityEngine.Transform from)
		{
			t.position = from.position;
			t.rotation = from.rotation;
		}

		public static void DestroyChildren(this global::UnityEngine.Transform t)
		{
			foreach (global::UnityEngine.Transform item in t)
			{
				global::UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetChildren_003Ed__0 : global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::UnityEngine.Transform _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal global::UnityEngine.Transform t;

			public global::UnityEngine.Transform _003C_003E3__t;

			internal int _003Ci_003E5__2;

			global::UnityEngine.Transform global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform>.Current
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
			public _003CGetChildren_003Ed__0(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				int num2;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					_003C_003E1__state = -1;
					_003Ci_003E5__2 = 0;
					num2 = 0;
				}
				else
				{
					int num3 = _003Ci_003E5__2;
					_003C_003E1__state = -1;
					_003Ci_003E5__2 = num3 + 1;
					num2 = num3 + 1;
				}
				if (num2 >= t.childCount)
				{
					return false;
				}
				_003C_003E2__current = t.GetChild(_003Ci_003E5__2);
				_003C_003E1__state = 1;
				return true;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform> global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform>.GetEnumerator()
			{
				_003CGetChildren_003Ed__0 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetChildren_003Ed__0(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetChildren_003Ed__0(0);
				}
				obj.t = _003C_003E3__t;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform>)this).GetEnumerator();
			}
		}
	}
}
