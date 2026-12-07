using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace CP.Extensions
{
	public static class StringExtensions
	{
		[global::JetBrains.Annotations.ContractAnnotationAttribute("value:null => true; value:notnull => false")]
		public static bool IsNullOrEmpty(this string value)
		{
			return string.IsNullOrEmpty(value);
		}

		public static T TryGetEnum<T>(this string value) where T : struct
		{
			T result;
			return (!global::System.Enum.TryParse<T>(value, out result)) ? default(T) : result;
		}

		public static TSource TryGetEnum<TSource>(this string value, TSource defaultEnum) where TSource : struct
		{
			return value.TryGetEnum(ignoreCase: false, defaultEnum);
		}

		public static TSource TryGetEnum<TSource>(this string value, bool ignoreCase, TSource defaultEnum) where TSource : struct
		{
			TSource result = default;
			if (!global::System.Enum.TryParse<TSource>(value, ignoreCase, out result))
			{
				result = defaultEnum;
			}
			return result;
		}

		public static string ChangeNonBreakingSpace(this string value)
		{
			return value?.Replace(" ", "\u00a0");
		}

		public static bool HasPlaceholder(this string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			return global::System.Text.RegularExpressions.Regex.IsMatch(value, "{\\d+}");
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CSplitBy_003Ed__6))]
		public static global::System.Collections.Generic.IEnumerable<string> SplitBy(this string Source, global::System.Func<char, char, bool> BorderSelector)
		{
			_003CSplitBy_003Ed__6 obj = new _003CSplitBy_003Ed__6(-2);
			obj._003C_003E3__Source = Source;
			obj._003C_003E3__BorderSelector = BorderSelector;
			return obj;
		}

		public static string RemoveNewlineCharacter(this string self)
		{
			return self.Replace("\r", "").Replace("\n", "");
		}

		public static string RemoveSpace(this string self)
		{
			return self?.Replace(" ", "").Replace("\u3000", "");
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CSplitBy_003Ed__6 : global::System.Collections.Generic.IEnumerable<string>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<string>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal string _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal global::System.Func<char, char, bool> BorderSelector;

			public global::System.Func<char, char, bool> _003C_003E3__BorderSelector;

			internal string Source;

			public string _003C_003E3__Source;

			internal int _003Ci_003E5__2;

			string global::System.Collections.Generic.IEnumerator<string>.Current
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
			public _003CSplitBy_003Ed__6(int _003C_003E1__state)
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
				if (num == 2)
				{
					_003C_003E1__state = -1;
					return false;
				}
				int num2;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					_003C_003E1__state = -1;
					num2 = 0;
				}
				else
				{
					int num3 = _003Ci_003E5__2;
					_003C_003E1__state = -1;
					num2 = num3 + 1;
				}
				int num4 = num2;
				string text;
				int length;
				while (true)
				{
					text = Source;
					_003Ci_003E5__2 = num4;
					length = text.Length;
					if (num4 >= length + -1)
					{
						break;
					}
					if (!BorderSelector(text[num4], Source[_003Ci_003E5__2 + 1]))
					{
						num4 = _003Ci_003E5__2 + 1;
						continue;
					}
					_003C_003E2__current = Source.Substring(num2, _003Ci_003E5__2 - num2 + 1);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = text.Substring(num2, length - num2);
				_003C_003E1__state = 2;
				return true;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<string> global::System.Collections.Generic.IEnumerable<string>.GetEnumerator()
			{
				_003CSplitBy_003Ed__6 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CSplitBy_003Ed__6(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CSplitBy_003Ed__6(0);
				}
				obj.Source = _003C_003E3__Source;
				obj.BorderSelector = _003C_003E3__BorderSelector;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<string>)this).GetEnumerator();
			}
		}
	}
}
