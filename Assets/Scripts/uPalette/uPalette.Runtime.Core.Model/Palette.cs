using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using uPalette.Runtime.Foundation;
using uPalette.Runtime.Foundation.TinyRx;
using uPalette.Runtime.Foundation.TinyRx.ObservableCollection;
using uPalette.Runtime.Foundation.TinyRx.ObservableProperty;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public abstract class Palette<T> : global::UnityEngine.ISerializationCallbackReceiver
	{
		private sealed class RemovedEntryInfo
		{
			public Entry<T> Entry { get; }

			public string PreviousEntryId { get; }

			public RemovedEntryInfo(Entry<T> entry, string previousEntryId)
			{
				Entry = entry;
				PreviousEntryId = previousEntryId;
			}
		}

		private sealed class RemovedThemeInfo
		{
			public readonly global::System.Collections.Generic.IReadOnlyDictionary<string, T> EntryValues;

			public Theme Theme { get; }

			public string PreviousThemeId { get; }

			public bool WasActiveTheme { get; }

			public RemovedThemeInfo(Theme theme, string previousThemeId, bool wasActiveTheme, global::System.Collections.Generic.Dictionary<string, T> entryValues)
			{
				Theme = theme;
				PreviousThemeId = previousThemeId;
				EntryValues = entryValues;
				WasActiveTheme = wasActiveTheme;
			}
		}

		private const string DefaultThemeName = "Default";

		private static readonly global::System.Text.RegularExpressions.Regex _nonDuplicatedNameSuffixRegex = new global::System.Text.RegularExpressions.Regex("_([0-9]+)");

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Core.Model.Entry<T>> _entries = new global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Core.Model.Entry<T>>();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Core.Model.Theme> _themes = new global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Core.Model.Theme>();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.OrderCollection<string> _entryOrders = new global::uPalette.Runtime.Foundation.OrderCollection<string>();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.OrderCollection<string> _themeOrders = new global::uPalette.Runtime.Foundation.OrderCollection<string>();

		[global::UnityEngine.SerializeField]
		private string _activeThemeId;

		private global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<global::uPalette.Runtime.Core.Model.Theme> _activeTheme = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<global::uPalette.Runtime.Core.Model.Theme>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable _activeThemeDisposables = new global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable();

		private readonly global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>> _activeValues = new global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<(string entryId, int index)> _entryOrderChangedSubject = new global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<(string themeId, int index)> _themeOrderChangedSubject = new global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)>();

		private global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Core.Model.Palette<T>.RemovedEntryInfo> _removedEntryInfos = new global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Core.Model.Palette<T>.RemovedEntryInfo>();

		private global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Core.Model.Palette<T>.RemovedThemeInfo> _removedThemeInfos = new global::System.Collections.Generic.Dictionary<string, global::uPalette.Runtime.Core.Model.Palette<T>.RemovedThemeInfo>();

		public global::System.IObservable<(string entryId, int index)> EntryOrderChangedAsObservable => _entryOrderChangedSubject;

		public global::System.IObservable<(string themeId, int index)> ThemeOrderChangedAsObservable => _themeOrderChangedSubject;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.IReadOnlyObservableProperty<global::uPalette.Runtime.Core.Model.Theme> ActiveTheme => _activeTheme;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.IReadOnlyObservableDictionary<string, global::uPalette.Runtime.Core.Model.Theme> Themes => _themes;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.IReadOnlyObservableDictionary<string, global::uPalette.Runtime.Core.Model.Entry<T>> Entries => _entries;

		protected Palette()
		{
			Theme theme = AddTheme();
			theme.Name.SetValue("Default");
			SetActiveTheme(theme.Id);
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			_activeThemeId = _activeTheme.Value.Id;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			_activeTheme = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<global::uPalette.Runtime.Core.Model.Theme>(_themes[_activeThemeId]);
			Theme value = _activeTheme.Value;
			global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Core.Model.Entry<T>> entries = _entries;
			string id = value.Id;
			foreach (Entry<T> value2 in entries.Values)
			{
				global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> self = ((global::System.Collections.Generic.IReadOnlyDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)(global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)value2.Values)[id];
				global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> colorProperty = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>();
				_activeValues[value2.Id] = colorProperty;
				self.Subscribe((T x) =>
				{
					colorProperty.Value = x;
				}).DisposeWith(_activeThemeDisposables);
			}
			SetActiveTheme(_activeTheme.Value.Id);
		}

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.IReadOnlyObservableProperty<T> GetActiveValue(string entryId)
		{
			return _activeValues[entryId];
		}

		public bool TryGetActiveValue(string entryId, out global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.IReadOnlyObservableProperty<T> value)
		{
			bool flag = _activeValues.TryGetValue(entryId, out var value2);
			if (flag)
			{
				value = value2;
			}
			else
			{
				value = null;
			}
			return flag;
		}

		public void SetActiveTheme(string themeId)
		{
			global::System.SystemException ex;
			if (!string.IsNullOrEmpty(themeId))
			{
				if (_themes.ContainsKey(themeId))
				{
					Theme value = _activeTheme.Value;
					if (value != null && themeId == value.Id)
					{
						return;
					}
					_activeThemeDisposables.Clear();
					foreach (Entry<T> value3 in _entries.Values)
					{
						global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> valueProperty = _activeValues[value3.Id];
						((global::System.Collections.Generic.IReadOnlyDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)(global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)value3.Values)[themeId].Subscribe((T x) =>
						{
							valueProperty.Value = x;
						}).DisposeWith(_activeThemeDisposables);
					}
					Theme value2 = _themes[themeId];
					_activeTheme.SetValue(value2);
					return;
				}
				ex = new global::System.InvalidOperationException("The theme with ID " + themeId + " does not exist.");
			}
			else
			{
				ex = new global::System.ArgumentNullException("themeId");
			}
			throw ex;
		}

		public bool HasTheme(string themeId)
		{
			return _themes.ContainsKey(themeId);
		}

		public int GetThemeOrder(string themeId)
		{
			return _themeOrders.GetIndex(themeId);
		}

		public void SetThemeOrder(string themeId, int index)
		{
			_themeOrders.SetIndex(themeId, index);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)> themeOrderChangedSubject = _themeOrderChangedSubject;
			(string, int) tuple = default;
			themeOrderChangedSubject.OnNext((themeId, index));
		}

		public Theme AddTheme()
		{
			Theme theme = new Theme();
			_themeOrders.Add(theme.Id);
			_themes.Add(theme.Id, theme);
			foreach (Entry<T> value in _entries.Values)
			{
				global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> observableProperty = value.AddValue(theme.Id, GetDefaultValue());
			}
			return theme;
		}

		public void RemoveTheme(string themeId)
		{
			if (_themes.Count != 1)
			{
				Theme theme = _themes[themeId];
				theme.Dispose();
				int index = _themeOrders.GetIndex(themeId);
				string previousThemeId = ((index == 0) ? null : _themeOrders.GetElementAt(index + -1));
				Theme value = _activeTheme.Value;
				bool flag;
				int num;
				if (value != null)
				{
					flag = themeId == value.Id;
					num = (flag ? 1 : 0);
				}
				else
				{
					num = 0;
					flag = false;
				}
				global::System.Collections.Generic.Dictionary<string, T> dictionary = new global::System.Collections.Generic.Dictionary<string, T>();
				foreach (Entry<T> value3 in _entries.Values)
				{
					dictionary.Add(key: value3.Id, value: ((global::System.Collections.Generic.IReadOnlyDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)(global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)value3.Values)[themeId].Value);
					bool flag2 = value3.RemoveValue(themeId);
				}
				if (num != 0)
				{
					foreach (Theme value4 in _themes.Values)
					{
						if (value4.Id == themeId)
						{
							continue;
						}
						SetActiveTheme(value4.Id);
						break;
					}
				}
				RemovedThemeInfo value2 = new RemovedThemeInfo(theme, previousThemeId, flag, dictionary);
				_removedThemeInfos.Add(theme.Id, value2);
				_themeOrders.Remove(themeId);
				_themes.Remove(themeId);
				return;
			}
			throw new global::System.InvalidOperationException("You cannot delete all themes.");
		}

		public Theme RestoreTheme(string removedThemeId)
		{
			RemovedThemeInfo removedThemeInfo = _removedThemeInfos[removedThemeId];
			Theme theme = removedThemeInfo.Theme;
			int num = ((!string.IsNullOrEmpty(removedThemeInfo.PreviousThemeId)) ? ((!_themeOrders.TryGetIndex(removedThemeInfo.PreviousThemeId, out var index)) ? _themes.Count : ((index != -1) ? (index + 1) : _themes.Count)) : 0);
			Theme theme2 = new Theme(removedThemeId);
			global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> name = theme.Name;
			theme2.Name.SetValue(name.Value);
			foreach (Entry<T> value2 in _entries.Values)
			{
				if (removedThemeInfo.EntryValues.TryGetValue(value2.Id, out var value))
				{
					value2.AddValue(removedThemeId, GetDefaultValue()).SetValue(value);
				}
				else
				{
					global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> observableProperty = value2.AddValue(theme2.Id, GetDefaultValue());
				}
			}
			bool flag = _removedThemeInfos.Remove(removedThemeId);
			_themeOrders.Add(removedThemeId);
			_themeOrders.SetIndex(removedThemeId, num);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)> themeOrderChangedSubject = _themeOrderChangedSubject;
			(string, int) tuple = default;
			themeOrderChangedSubject.OnNext((removedThemeId, num));
			_themes.Add(removedThemeId, theme2);
			if (removedThemeInfo.WasActiveTheme)
			{
				SetActiveTheme(removedThemeId);
			}
			return theme2;
		}

		public bool HasEntry(string entryId)
		{
			return _activeValues.ContainsKey(entryId);
		}

		public int GetEntryOrder(string entryId)
		{
			return _entryOrders.GetIndex(entryId);
		}

		public void SetEntryOrder(string entryId, int index)
		{
			_entryOrders.SetIndex(entryId, index);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)> entryOrderChangedSubject = _entryOrderChangedSubject;
			(string, int) tuple = default;
			entryOrderChangedSubject.OnNext((entryId, index));
		}

		public Entry<T> AddEntry()
		{
			return AddEntry(null);
		}

		internal Entry<T> AddEntry(string id)
		{
			Entry<T> entry = ((!string.IsNullOrEmpty(id)) ? new Entry<T>(id) : new Entry<T>());
			foreach (string key in _themes.Keys)
			{
				global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> self = entry.AddValue(key, GetDefaultValue());
				Theme value = _activeTheme.Value;
				if (value != null && key == value.Id)
				{
					global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> colorProperty = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>();
					_activeValues[entry.Id] = colorProperty;
					self.Subscribe((T x) =>
					{
						colorProperty.Value = x;
					}).DisposeWith(_activeThemeDisposables);
				}
			}
			_entryOrders.Add(entry.Id);
			_entries.Add(entry.Id, entry);
			return entry;
		}

		public void RemoveEntry(string entryId)
		{
			Entry<T> entry = _entries[entryId];
			entry.Dispose();
			int index = _entryOrders.GetIndex(entryId);
			RemovedEntryInfo value = new RemovedEntryInfo(entry, (index == 0) ? null : _entryOrders.GetElementAt(index + -1));
			_removedEntryInfos.Add(entryId, value);
			_activeValues[entryId].Dispose();
			bool flag = _activeValues.Remove(entryId);
			_entryOrders.Remove(entryId);
			_entries.Remove(entryId);
		}

		public Entry<T> RestoreEntry(string removedEntryId)
		{
			RemovedEntryInfo removedEntryInfo = _removedEntryInfos[removedEntryId];
			Entry<T> entry = removedEntryInfo.Entry;
			int num = ((!string.IsNullOrEmpty(removedEntryInfo.PreviousEntryId)) ? ((!_entryOrders.TryGetIndex(removedEntryInfo.PreviousEntryId, out var index)) ? _entries.Count : ((index != -1) ? (index + 1) : _entries.Count)) : 0);
			Entry<T> entry2 = new Entry<T>(entry.Id);
			global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> name = entry.Name;
			entry2.Name.SetValue(name.Value);
			foreach (Theme value3 in _themes.Values)
			{
				string id = value3.Id;
				global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> observableProperty = entry2.AddValue(id, GetDefaultValue());
				if (((global::System.Collections.Generic.IReadOnlyDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)(global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>)entry.Values).TryGetValue(id, out global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> value))
				{
					observableProperty.SetValue(value.Value);
				}
				Theme value2 = _activeTheme.Value;
				if (value2 != null && id == value2.Id)
				{
					global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> colorProperty = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>();
					_activeValues[entry.Id] = colorProperty;
					observableProperty.Subscribe((T x) =>
					{
						colorProperty.Value = x;
					}).DisposeWith(_activeThemeDisposables);
				}
			}
			bool flag = _removedEntryInfos.Remove(entry2.Id);
			_entryOrders.Add(entry2.Id);
			_entryOrders.SetIndex(entry2.Id, num);
			string id2 = entry2.Id;
			global::uPalette.Runtime.Foundation.TinyRx.Subject<(string, int)> entryOrderChangedSubject = _entryOrderChangedSubject;
			(string, int) tuple = default;
			entryOrderChangedSubject.OnNext((id2, num));
			_entries.Add(entry2.Id, entry2);
			return entry2;
		}

		public void ClearRemovedThemes()
		{
			_removedThemeInfos.Clear();
		}

		public void ClearRemovedEntries()
		{
			_removedEntryInfos.Clear();
		}

		protected abstract T GetDefaultValue();

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(Palette<>._003CGetThemeIdAndNames_003Ed__46))]
		internal global::System.Collections.Generic.IEnumerable<(string id, string name)> GetThemeIdAndNames(bool nicifyNames = false)
		{
			_003CGetThemeIdAndNames_003Ed__46 obj = new _003CGetThemeIdAndNames_003Ed__46(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__nicifyNames = nicifyNames;
			return obj;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(Palette<>._003CGetEntryIdAndNames_003Ed__47))]
		internal global::System.Collections.Generic.IEnumerable<(string id, string name)> GetEntryIdAndNames(bool nicifyNames = false)
		{
			_003CGetEntryIdAndNames_003Ed__47 obj = new _003CGetEntryIdAndNames_003Ed__47(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__nicifyNames = nicifyNames;
			return obj;
		}

		private static string GetDisplayName(string name)
		{
			return name.Replace(" ", "");
		}

		private static string GetIncrementedName(string name)
		{
			string value = _nonDuplicatedNameSuffixRegex.Match(name).Groups[1].Value;
			return string.Concat(str0: _nonDuplicatedNameSuffixRegex.Replace(name, ""), str1: $"_{((!string.IsNullOrEmpty(value)) ? (int.Parse(value) + 1) : 2)}");
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetThemeIdAndNames_003Ed__46 : global::System.Collections.Generic.IEnumerable<(string id, string name)>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<(string id, string name)>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal (string id, string name) _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public Palette<T> _003C_003E4__this;

			internal bool nicifyNames;

			public bool _003C_003E3__nicifyNames;

			internal global::System.Collections.Generic.List<string> _003CprocessedNames_003E5__2;

			internal global::System.Collections.Generic.IEnumerator<global::uPalette.Runtime.Core.Model.Theme> _003C_003E7__wrap2;

			(string id, string name) global::System.Collections.Generic.IEnumerator<(string id, string name)>.Current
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
			public _003CGetThemeIdAndNames_003Ed__46(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						Palette<T> CS_0024_003C_003E8__locals2 = _003C_003E4__this;
						_003CprocessedNames_003E5__2 = new global::System.Collections.Generic.List<string>();
						_003C_003E7__wrap2 = CS_0024_003C_003E8__locals2._themes.Values.OrderBy((Theme x) => CS_0024_003C_003E8__locals2.GetThemeOrder(x.Id)).GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					if (_003C_003E7__wrap2.MoveNext())
					{
						Theme current = _003C_003E7__wrap2.Current;
						string text = current.Name.Value;
						if (!nicifyNames)
						{
							text = Palette<T>.GetDisplayName(text);
							while (_003CprocessedNames_003E5__2.Contains(text))
							{
								text = Palette<T>.GetIncrementedName(text);
							}
						}
						_003CprocessedNames_003E5__2.Add(text);
						string id = current.Id;
						(string, string) tuple = default;
						_003C_003E2__current = (id: id, name: text);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<(string id, string name)> global::System.Collections.Generic.IEnumerable<(string id, string name)>.GetEnumerator()
			{
				_003CGetThemeIdAndNames_003Ed__46 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetThemeIdAndNames_003Ed__46(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetThemeIdAndNames_003Ed__46(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.nicifyNames = _003C_003E3__nicifyNames;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<(string, string)>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetEntryIdAndNames_003Ed__47 : global::System.Collections.Generic.IEnumerable<(string id, string name)>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<(string id, string name)>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal (string id, string name) _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public Palette<T> _003C_003E4__this;

			internal bool nicifyNames;

			public bool _003C_003E3__nicifyNames;

			internal global::System.Collections.Generic.List<string> _003CprocessedNames_003E5__2;

			internal global::System.Collections.Generic.IEnumerator<global::uPalette.Runtime.Core.Model.Entry<T>> _003C_003E7__wrap2;

			(string id, string name) global::System.Collections.Generic.IEnumerator<(string id, string name)>.Current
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
			public _003CGetEntryIdAndNames_003Ed__47(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						Palette<T> CS_0024_003C_003E8__locals2 = _003C_003E4__this;
						_003CprocessedNames_003E5__2 = new global::System.Collections.Generic.List<string>();
						_003C_003E7__wrap2 = CS_0024_003C_003E8__locals2._entries.Values.OrderBy((Entry<T> x) => CS_0024_003C_003E8__locals2.GetEntryOrder(x.Id)).GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					if (_003C_003E7__wrap2.MoveNext())
					{
						Entry<T> current = _003C_003E7__wrap2.Current;
						string text = current.Name.Value;
						if (!nicifyNames)
						{
							text = Palette<T>.GetDisplayName(text);
							while (_003CprocessedNames_003E5__2.Contains(text))
							{
								text = Palette<T>.GetIncrementedName(text);
							}
						}
						_003CprocessedNames_003E5__2.Add(text);
						string id = current.Id;
						(string, string) tuple = default;
						_003C_003E2__current = (id: id, name: text);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<(string id, string name)> global::System.Collections.Generic.IEnumerable<(string id, string name)>.GetEnumerator()
			{
				_003CGetEntryIdAndNames_003Ed__47 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetEntryIdAndNames_003Ed__47(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetEntryIdAndNames_003Ed__47(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.nicifyNames = _003C_003E3__nicifyNames;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<(string, string)>)this).GetEnumerator();
			}
		}
	}
}
