using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class CollectionExtensions
	{
		[global::JetBrains.Annotations.ContractAnnotationAttribute("ie:null => true; ie:notnull => false")]
		public static bool IsNullOrEmpty<T>(this global::System.Collections.Generic.ICollection<T> ie)
		{
			if (ie != null)
			{
				return ie.Count == 0;
			}
			return true;
		}

		[global::JetBrains.Annotations.ContractAnnotationAttribute("ie:null => true; ie:notnull => false")]
		public static bool IsNullOrEmpty<T>(this global::System.Collections.Generic.IEnumerable<T> ie)
		{
			if (ie != null)
			{
				return !ie.Any();
			}
			return true;
		}

		public static void ForEach<T>(this global::System.Collections.Generic.IEnumerable<T> ie, global::System.Action<T, int> action)
		{
			//IL_00dc: Expected VT, but got Obj
			foreach (var item in ie.Select((T x, int i) => new
			{
				X = x,
				Index = i
			}))
			{
				action(arg2: item.Index, arg1: item.X);
			}
		}

		public static void ForEach<T>(this global::System.Collections.Generic.IEnumerable<T> ie, global::System.Action<T> action)
		{
			ie.ForEach((T x, int _) =>
			{
				//IL_001d: Expected VT, but got Obj
				action(x);
			});
		}

		public static T RandomPick<T>(this global::System.Collections.Generic.List<T> ie)
		{
			if (ie.IsNullOrEmpty())
			{
				return default;
			}
			return ie[UnityEngine.Random.Range(0, ie.Count)];
		}

		public static T RandomPick<T>(this T[] ie)
		{
			if (ie.IsNullOrEmpty())
			{
				return default;
			}
			return ie[UnityEngine.Random.Range(0, ie.Length)];
		}

		public static T RandomPick<T>(this global::System.Collections.Generic.IEnumerable<T> source)
		{
			System.Random random = new System.Random();
			int num = source.Count();
			if (num != 0)
			{
				return source.ElementAt(random.Next(num));
			}
			throw new global::System.InvalidOperationException("Sequence contains no elements");
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CChunk_003Ed__7<>))]
		public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<T>> Chunk<T>(this global::System.Collections.Generic.IReadOnlyCollection<T> source, int size)
		{
			_003CChunk_003Ed__7<T> obj = new _003CChunk_003Ed__7<T>(-2);
			obj._003C_003E3__source = source;
			obj._003C_003E3__size = size;
			return obj;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CChunk_003Ed__7<T> : global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<T>>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.IEnumerable<T>>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::System.Collections.Generic.IEnumerable<T> _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal global::System.Collections.Generic.IReadOnlyCollection<T> source;

			public global::System.Collections.Generic.IReadOnlyCollection<T> _003C_003E3__source;

			internal int size;

			public int _003C_003E3__size;

			internal int _003Cnum_003E5__2;

			internal int _003Ci_003E5__3;

			global::System.Collections.Generic.IEnumerable<T> global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.IEnumerable<T>>.Current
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
			public _003CChunk_003Ed__7(int _003C_003E1__state)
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
				int num3;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					global::System.Collections.Generic.IReadOnlyCollection<T> readOnlyCollection = source;
					_003C_003E1__state = -1;
					num2 = (_003Cnum_003E5__2 = readOnlyCollection.Count);
					_003Ci_003E5__3 = 0;
					num3 = 0;
				}
				else
				{
					int num4 = size;
					num2 = _003Cnum_003E5__2;
					int num5 = _003Ci_003E5__3;
					_003C_003E1__state = -1;
					_003Ci_003E5__3 = num4 + num5;
					num3 = num4 + num5;
				}
				if (num3 >= num2)
				{
					return false;
				}
				_003C_003E2__current = source.Skip(num3).Take(size);
				_003C_003E1__state = 1;
				return true;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.IEnumerable<T>> global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<T>>.GetEnumerator()
			{
				_003CChunk_003Ed__7<T> obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CChunk_003Ed__7<T>(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CChunk_003Ed__7<T>(0);
				}
				obj.source = _003C_003E3__source;
				obj.size = _003C_003E3__size;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<T>>)this).GetEnumerator();
			}
		}
	}
}
