using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class OutGameEventDispatcher : global::CP.SingletonMonoBehaviour<global::Sekai.OutGameEventDispatcher>
	{
		private readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>> _actionList = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>>();

		public override void OnInitialize()
		{
			InitActionList();
		}

		private void InitActionList()
		{
			_actionList.Clear();
		}

		public void Register<T>(global::System.Action<T> action)
		{
			if (action != null)
			{
				global::System.Type typeFromHandle = typeof(T);
				if (!_actionList.TryGetValue(typeFromHandle, out var _))
				{
					global::System.Collections.Generic.List<global::System.Delegate> value2 = new global::System.Collections.Generic.List<global::System.Delegate>();
					_actionList[typeFromHandle] = value2;
				}
				_actionList[typeFromHandle].Add(action);
				return;
			}
			throw new global::System.ArgumentNullException("action");
		}

		public void Publish<T>(T eventData)
		{
			if (eventData != null)
			{
				global::System.Type typeFromHandle = typeof(T);
				if (_actionList.TryGetValue(typeFromHandle, out var value))
				{
					Notify(new global::System.Collections.Generic.List<global::System.Delegate>(value), eventData);
				}
			}
		}

		public void Remove<T>(global::System.Action<T> action)
		{
			if (action == null)
			{
				return;
			}
			global::System.Type typeFromHandle = typeof(T);
			if (!_actionList.TryGetValue(typeFromHandle, out var value))
			{
				return;
			}
			if (0 < value.Count)
			{
				int num = 0;
				while (true)
				{
					if (value[num] is global::System.Action<T> { Target: var target } action2 && target == action.Target && action2.Method == action.Method)
					{
						value.RemoveAt(num);
						if (value.Count == 0)
						{
							break;
						}
						return;
					}
					if (num + 1 < value.Count)
					{
						num++;
						continue;
					}
					if (value.Count == 0)
					{
						break;
					}
					return;
				}
			}
			else if (value.Count != 0)
			{
				return;
			}
			bool flag = _actionList.Remove(typeFromHandle);
		}

		public void Clear()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Type, global::System.Collections.Generic.List<global::System.Delegate>> action in _actionList)
			{
				int count = action.Value.Count;
				action.Value.Clear();
			}
			_actionList.Clear();
		}

		public void Clear<T>()
		{
			global::System.Type typeFromHandle = typeof(T);
			if (_actionList.ContainsKey(typeFromHandle))
			{
				global::System.Collections.Generic.List<global::System.Delegate> list = _actionList[typeFromHandle];
				int count = list.Count;
				list.Clear();
				_actionList.Remove(typeFromHandle);
			}
		}

		private void Notify<T>(global::System.Collections.Generic.List<global::System.Delegate> targets, T eventData)
		{
			foreach (global::System.Delegate target2 in targets)
			{
				if (!(target2 is global::System.Action<T> { Target: var target } action))
				{
					continue;
				}
				try
				{
					if (!global::CP.GameObjectUtility.IsNull(target))
					{
						action(eventData);
					}
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"OutGameEventDispatcher: イベント通知中にエラーが発生しました: {arg}");
				}
			}
		}
	}
}
