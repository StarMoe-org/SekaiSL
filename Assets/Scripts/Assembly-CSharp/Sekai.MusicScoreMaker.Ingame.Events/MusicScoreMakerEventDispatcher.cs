using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using CP;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class MusicScoreMakerEventDispatcher : global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>
	{
		private struct UndoableEvent
		{
			public global::System.Action UndoAction { get; set; }

			public global::System.Action RedoAction { get; set; }

			public long FocusTicksAfterUndo { get; set; }

			public long FocusTicksAfterRedo { get; set; }
		}

		private const long FocusTicksNone = -1L;

		private readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>> _actionList = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>>();

		private readonly global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> _undoStack = new global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent>();

		private readonly global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> _redoStack = new global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent>();

		private static global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> _savedUndoStack;

		private static global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> _savedRedoStack;

		private bool _isInTestPlay;

		private float _lastOperationTime;

		public global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>> ActionList => _actionList;

		public global::System.Func<global::System.Action, bool> EditGuard { get; set; }

		public bool CanUndo => _undoStack.Count > 0;

		public bool CanRedo => _redoStack.Count > 0;

		public override void OnInitialize()
		{
			InitActionList();
		}

		public void Register<T, TResult>(global::System.Func<T, TResult> func) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!_actionList.TryGetValue(typeFromHandle, out var _))
			{
				global::System.Collections.Generic.List<global::System.Delegate> value2 = new global::System.Collections.Generic.List<global::System.Delegate>();
				_actionList[typeFromHandle] = value2;
			}
			_actionList[typeFromHandle].Add(func);
		}

		public void Register<T>(global::System.Action<T> action) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!_actionList.TryGetValue(typeFromHandle, out var _))
			{
				global::System.Collections.Generic.List<global::System.Delegate> value2 = new global::System.Collections.Generic.List<global::System.Delegate>();
				_actionList[typeFromHandle] = value2;
			}
			_actionList[typeFromHandle].Add(action);
		}

		public void RegisterWithEventData(string eventClassName, global::System.Action action)
		{
			global::System.Type type = global::System.Type.GetType(GetEventName(eventClassName));
			if (type == null)
			{
				return;
			}
			global::System.Reflection.MethodInfo[] methods = GetType().GetMethods(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			global::System.Reflection.MethodInfo methodInfo;
			if (methods.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					methodInfo = methods[(nint)num];
					if (methodInfo.Name == "Register" && methodInfo.IsGenericMethod && methodInfo.GetParameters().Length == 1 && methodInfo.GetGenericArguments().Length == 1)
					{
						break;
					}
					if (num2 + 1 < methods.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					methodInfo = null;
					break;
				}
			}
			else
			{
				methodInfo = null;
			}
			if (!(methodInfo == null))
			{
				global::System.Reflection.MethodInfo methodInfo2 = methodInfo.MakeGenericMethod(type);
				global::System.Type delegateType = typeof(global::System.Action<>).MakeGenericType(type);
				global::System.Linq.Expressions.ParameterExpression parameterExpression = global::System.Linq.Expressions.Expression.Parameter(type, "eventData");
				global::System.Delegate obj = global::System.Linq.Expressions.Expression.Lambda(delegateType, global::System.Linq.Expressions.Expression.Call(global::System.Linq.Expressions.Expression.Constant(action.Target), action.Method), parameterExpression).Compile();
				object[] array = new object[1];
				if (obj is not null)
				{
					array[0] = obj;
					methodInfo2.Invoke(this, array);
				}
				else
				{
					array[0] = obj;
					methodInfo2.Invoke(this, array);
				}
			}
		}

		public void Register(string eventClassName, global::System.Action action)
		{
			global::System.Type type = global::System.Type.GetType(GetEventName(eventClassName));
			if (!(type == null))
			{
				if (!_actionList.TryGetValue(type, out var _))
				{
					global::System.Collections.Generic.List<global::System.Delegate> value2 = new global::System.Collections.Generic.List<global::System.Delegate>();
					_actionList[type] = value2;
				}
				_actionList[type].Add(action);
			}
		}

		public void Remove<T, TResult>(global::System.Func<T, TResult> func) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!_actionList.TryGetValue(typeFromHandle, out var value) || 0 >= value.Count)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (value[num] is global::System.Func<T, TResult> { Target: var target } func2 && target == func.Target && func2.Method == func.Method)
				{
					value.RemoveAt(num);
					break;
				}
				if (num + 1 < value.Count)
				{
					num++;
					continue;
				}
				break;
			}
		}

		public void Remove<T>(global::System.Action<T> action) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!_actionList.TryGetValue(typeFromHandle, out var value) || 0 >= value.Count)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (value[num] is global::System.Action<T> { Target: var target } action2 && target == action.Target && action2.Method == action.Method)
				{
					value.RemoveAt(num);
					break;
				}
				if (num + 1 < value.Count)
				{
					num++;
					continue;
				}
				break;
			}
		}

		public void RemoveWithEventData(string eventClassName, global::System.Action action)
		{
			global::System.Type type = global::System.Type.GetType(GetEventName(eventClassName));
			if (type == null || !_actionList.TryGetValue(type, out var value))
			{
				return;
			}
			int count = value.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				global::System.Delegate obj = value[num];
				object target = obj.Target;
				if (target != null)
				{
					global::System.Reflection.FieldInfo[] fields = target.GetType().GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
					if (fields.Length >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							object value2 = fields[(nint)num2].GetValue(obj.Target);
							if (value2 != null && value2 is global::System.Action)
							{
								global::System.Action action2 = value2 as global::System.Action;
								if (action2.Target == action.Target && action2.Method == action.Method)
								{
									value.RemoveAt(num);
									break;
								}
							}
							if (num3 + 1 >= fields.Length)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
					}
				}
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void Remove(string eventClassName, global::System.Action openAnimation)
		{
			global::System.Type type = global::System.Type.GetType(GetEventName(eventClassName));
			if (type == null || !_actionList.TryGetValue(type, out var value) || 0 >= value.Count)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::System.Delegate obj = value[num];
				if (obj is not null && obj is global::System.Action)
				{
					global::System.Action action = obj as global::System.Action;
					if (action.Target == openAnimation.Target && action.Method == openAnimation.Method)
					{
						value.RemoveAt(num);
						break;
					}
				}
				if (num + 1 < value.Count)
				{
					num++;
					continue;
				}
				break;
			}
		}

		public global::System.Collections.Generic.List<TResult> Publish<T, TResult>(T eventData) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			global::System.Collections.Generic.List<TResult> list;
			if (_actionList.TryGetValue(typeFromHandle, out var value))
			{
				list = new global::System.Collections.Generic.List<TResult>(value.Count);
				foreach (global::System.Delegate item in value)
				{
					if (item is global::System.Func<T, TResult> func)
					{
						list.Add(func(eventData));
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<TResult>(0);
			}
			return list;
		}

		public TResult PublishFirst<T, TResult>(T eventData) where T : MusicScoreMakerDispatcherEventBase
		{
			global::System.Type typeFromHandle = typeof(T);
			if (_actionList.TryGetValue(typeFromHandle, out var value))
			{
				foreach (global::System.Delegate item in value)
				{
					if (item is global::System.Func<T, TResult> func)
					{
						return func(eventData);
					}
				}
				return default;
			}
			return default;
		}

		public void Publish<T>(T eventData) where T : MusicScoreMakerDispatcherEventBase
		{
			using (global::Sekai.Mysekai.CheckGCAllocScope.Create("MusicScoreMakerEventDispatcher.Publish<" + typeof(T).Name + ">"))
			{
				global::System.Type typeFromHandle = typeof(T);
				if (!_actionList.TryGetValue(typeFromHandle, out var value))
				{
					return;
				}
				foreach (global::System.Delegate item in value)
				{
					if (item is global::System.Action<T> action)
					{
						action(eventData);
					}
				}
			}
		}

		public void PublishToAssemblyQualifiedName(string assemblyQualifiedName)
		{
			global::System.Type type = global::System.Type.GetType(assemblyQualifiedName);
			if (type == null || !_actionList.TryGetValue(type, out var value))
			{
				return;
			}
			object obj = global::System.Activator.CreateInstance(type);
			foreach (global::System.Delegate item in value)
			{
				global::System.Type type2 = typeof(global::System.Action<>).MakeGenericType(type);
				if (type2.IsInstanceOfType(item))
				{
					global::System.Reflection.MethodInfo method = type2.GetMethod("Invoke");
					if (method is not null)
					{
						object obj2 = method.Invoke(item, new object[1] { obj });
					}
				}
			}
		}

		private string GetEventName(string className)
		{
			return "Sekai.MusicScoreMaker.Ingame.Events." + className + ", Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null";
		}

		public void Publish(string className)
		{
			using (global::Sekai.Mysekai.CheckGCAllocScope.Create("MusicScoreMakerEventDispatcher.Publish<" + className + ">"))
			{
				global::System.Type type = global::System.Type.GetType(GetEventName(className));
				if (type == null || !_actionList.TryGetValue(type, out var value))
				{
					return;
				}
				object obj = global::System.Activator.CreateInstance(type);
				foreach (global::System.Delegate item in value)
				{
					global::System.Type type2 = typeof(global::System.Action<>).MakeGenericType(type);
					if (type2.IsInstanceOfType(item))
					{
						global::System.Reflection.MethodInfo method = type2.GetMethod("Invoke");
						if (method is not null)
						{
							object obj2 = method.Invoke(item, new object[1] { obj });
						}
					}
				}
			}
		}

		private void DestroyAll()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>> action in _actionList)
			{
				int count = action.Value.Count;
				action.Value.Clear();
			}
			_actionList.Clear();
		}

		public void Dispose()
		{
			EditGuard = null;
			DestroyAll();
			ClearUndoRedoStack();
			UnityEngine.Object.Destroy(this);
		}

		private void InitActionList()
		{
			_actionList.Clear();
		}

		public void Undo()
		{
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> undoStack = _undoStack;
			if (undoStack.Count == 0)
			{
				return;
			}
			UndoableEvent item = undoStack.Pop();
			_redoStack.Push(item);
			if (item.UndoAction != null)
			{
				try
				{
					item.UndoAction();
				}
				catch (global::System.Exception arg)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"Error during Undo action: {arg}");
				}
			}
			if (item.FocusTicksAfterUndo + 1L != 0L)
			{
				if (IsFocusTicksWithinVisibleRange(item.FocusTicksAfterUndo))
				{
					NotifyUndoRedoStackChanged();
					return;
				}
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(item.FocusTicksAfterUndo);
				NotifyUndoRedoStackChanged();
			}
			else
			{
				NotifyUndoRedoStackChanged();
			}
		}

		public void Redo()
		{
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> redoStack = _redoStack;
			if (redoStack.Count == 0)
			{
				return;
			}
			UndoableEvent item = redoStack.Pop();
			_undoStack.Push(item);
			if (item.RedoAction != null)
			{
				try
				{
					item.RedoAction();
				}
				catch (global::System.Exception arg)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"Error during Redo action: {arg}");
				}
			}
			if (item.FocusTicksAfterRedo + 1L != 0L)
			{
				if (IsFocusTicksWithinVisibleRange(item.FocusTicksAfterRedo))
				{
					NotifyUndoRedoStackChanged();
					return;
				}
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(item.FocusTicksAfterRedo);
				NotifyUndoRedoStackChanged();
			}
			else
			{
				NotifyUndoRedoStackChanged();
			}
		}

		private static bool IsFocusTicksWithinVisibleRange(long focusTicks)
		{
			long previewStartTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks();
			long previewEndTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks();
			return previewStartTicks <= focusTicks && previewEndTicks >= focusTicks;
		}

		public void ClearUndoRedoStack()
		{
			_undoStack.Clear();
			_redoStack.Clear();
			NotifyUndoRedoStackChanged();
		}

		public void PushUndoableActionAndDoAction(global::System.Action undoAction, global::System.Action redoAction, long focusTicksAfterUndo = -1L, long focusTicksAfterRedo = -1L, bool skipEditGuard = false)
		{
			long focusTicksAfterUndo2 = focusTicksAfterUndo;
			long focusTicksAfterRedo2 = focusTicksAfterRedo;
			long focusTicksAfterUndo3;
			long focusTicksAfterRedo3;
			if (skipEditGuard)
			{
				focusTicksAfterUndo3 = focusTicksAfterUndo;
				focusTicksAfterRedo3 = focusTicksAfterRedo;
			}
			else
			{
				global::System.Func<global::System.Action, bool> func = EditGuard;
				if (func == null)
				{
					PushUndoableActionAndDoActionCore(undoAction, redoAction, focusTicksAfterUndo, focusTicksAfterRedo);
					return;
				}
				if (func(() =>
				{
					PushUndoableActionAndDoActionCore(undoAction, redoAction, focusTicksAfterUndo2, focusTicksAfterRedo2);
				}))
				{
					return;
				}
				focusTicksAfterUndo3 = focusTicksAfterUndo2;
				focusTicksAfterRedo3 = focusTicksAfterRedo2;
			}
			PushUndoableActionAndDoActionCore(undoAction, redoAction, focusTicksAfterUndo3, focusTicksAfterRedo3);
		}

		private void PushUndoableActionAndDoActionCore(global::System.Action undoAction, global::System.Action redoAction, long focusTicksAfterUndo, long focusTicksAfterRedo)
		{
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> undoStack = _undoStack;
			if (undoStack == null)
			{
				throw new global::System.NullReferenceException();
			}
			undoStack.Push(new UndoableEvent
			{
				UndoAction = undoAction,
				RedoAction = redoAction,
				FocusTicksAfterUndo = focusTicksAfterUndo,
				FocusTicksAfterRedo = focusTicksAfterRedo
			});
			_redoStack.Clear();
			int undoStackLimit = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.UndoStackLimit;
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> undoStack2 = _undoStack;
			if (undoStack2.Count > undoStackLimit)
			{
				UndoableEvent[] array = undoStack2.ToArray();
				_undoStack.Clear();
				if (undoStackLimit + -1 >= 0)
				{
					int num = undoStackLimit + -1;
					long num2 = (uint)(undoStackLimit + -1);
					while (true)
					{
						if ((uint)num >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						UndoableEvent item = array[(nint)num2];
						_undoStack.Push(item);
						if (num + -1 < 0)
						{
							break;
						}
						num2 = (uint)(num + -1);
						num += -1;
					}
				}
			}
			try
			{
				redoAction();
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"Error during Redo action: {arg}");
			}
			NotifyUndoRedoStackChanged();
			CheckAutoSave();
		}

		private void NotifyUndoRedoStackChanged()
		{
			UndoRedoStackChangedEvent undoRedoStackChangedEvent = new UndoRedoStackChangedEvent();
			undoRedoStackChangedEvent.CanUndo = CanUndo;
			undoRedoStackChangedEvent.CanRedo = CanRedo;
			Publish(undoRedoStackChangedEvent);
		}

		public void ResetAutoSaveTimer()
		{
			_lastOperationTime = global::UnityEngine.Time.time;
		}

		private void CheckAutoSave()
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled && global::UnityEngine.Time.time - _lastOperationTime >= (float)global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval)
			{
				_lastOperationTime = global::UnityEngine.Time.time;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new AutoSaveMusicScoreEvent());
			}
		}

		public void SaveUndoRedoStack()
		{
			UndoableEvent[] array = _undoStack.ToArray();
			_savedUndoStack = new global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent>(array.Length);
			int num = array.Length;
			if (num + -1 >= 0)
			{
				if ((uint)(num + -1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> savedUndoStack = _savedUndoStack;
				long num2 = (uint)(num + -1);
				uint num3 = (uint)(num + -1);
				while (true)
				{
					savedUndoStack.Push(array[(nint)num2]);
					if ((int)num3 + -1 < 0)
					{
						break;
					}
					int num4 = array.Length;
					savedUndoStack = _savedUndoStack;
					if ((uint)((int)num3 + -1) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2 = (uint)((int)num3 + -1);
					num3 += uint.MaxValue;
				}
			}
			UndoableEvent[] array2 = _redoStack.ToArray();
			_savedRedoStack = new global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent>(array2.Length);
			int num5 = array2.Length;
			if (num5 + -1 >= 0)
			{
				if ((uint)(num5 + -1) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> savedRedoStack = _savedRedoStack;
				long num6 = (uint)(num5 + -1);
				uint num7 = (uint)(num5 + -1);
				while (true)
				{
					savedRedoStack.Push(array2[(nint)num6]);
					if ((int)num7 + -1 < 0)
					{
						_isInTestPlay = true;
						return;
					}
					int num8 = array2.Length;
					savedRedoStack = _savedRedoStack;
					if ((uint)((int)num7 + -1) >= (uint)num8)
					{
						break;
					}
					num6 = (uint)((int)num7 + -1);
					num7 += uint.MaxValue;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			_isInTestPlay = true;
		}

		public void RestoreUndoRedoStack()
		{
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> savedUndoStack = _savedUndoStack;
			if (savedUndoStack != null)
			{
				UndoableEvent[] array = savedUndoStack.ToArray();
				_undoStack.Clear();
				int num = array.Length;
				if (num + -1 >= 0)
				{
					if ((uint)(num + -1) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> undoStack = _undoStack;
					long num2 = (uint)(num + -1);
					uint num3 = (uint)(num + -1);
					while (true)
					{
						undoStack.Push(array[(nint)num2]);
						if ((int)num3 + -1 < 0)
						{
							break;
						}
						int num4 = array.Length;
						undoStack = _undoStack;
						if ((uint)((int)num3 + -1) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2 = (uint)((int)num3 + -1);
						num3 += uint.MaxValue;
					}
					_savedUndoStack = null;
				}
				else
				{
					_savedUndoStack = null;
				}
			}
			global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> savedRedoStack = _savedRedoStack;
			if (savedRedoStack != null)
			{
				UndoableEvent[] array2 = savedRedoStack.ToArray();
				_redoStack.Clear();
				int num5 = array2.Length;
				if (num5 + -1 >= 0)
				{
					if ((uint)(num5 + -1) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Stack<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.UndoableEvent> redoStack = _redoStack;
					long num6 = (uint)(num5 + -1);
					uint num7 = (uint)(num5 + -1);
					while (true)
					{
						redoStack.Push(array2[(nint)num6]);
						if ((int)num7 + -1 < 0)
						{
							break;
						}
						int num8 = array2.Length;
						redoStack = _redoStack;
						if ((uint)((int)num7 + -1) >= (uint)num8)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = (uint)((int)num7 + -1);
						num7 += uint.MaxValue;
					}
					_savedRedoStack = null;
				}
				else
				{
					_savedRedoStack = null;
				}
			}
			_isInTestPlay = false;
		}

		public void ClearSavedUndoRedoStack()
		{
			_savedUndoStack = null;
			_savedRedoStack = null;
			_isInTestPlay = false;
		}

		public bool HasSavedUndoRedoStack()
		{
			if (_savedUndoStack != null)
			{
				return true;
			}
			return _savedRedoStack != null;
		}

		public void ClearSavedUndoRedoStackIfNotTestPlay()
		{
			if (!_isInTestPlay)
			{
				ClearSavedUndoRedoStack();
			}
		}
	}
}
