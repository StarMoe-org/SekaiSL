using System;
using System.Collections.Generic;

namespace Sekai.FSM
{
	public sealed class SpecificTypeStateMachine<TKey, TState> where TState : class, IState
	{
		private readonly StateMachine<TKey> _stateMachine;

		private readonly global::System.Collections.Generic.Dictionary<TKey, TState> _states;

		public TKey CurrentKey
		{
			get
			{
				StateMachine<TKey> stateMachine = _stateMachine;
				if (stateMachine == null)
				{
					throw new global::System.NullReferenceException();
				}
				return stateMachine.CurrentKey;
			}
		}

		public TState CurrentState
		{
			get
			{
				StateMachine<TKey> stateMachine = _stateMachine;
				global::System.Collections.Generic.Dictionary<TKey, TState> states = _states;
				TKey currentKey = stateMachine.CurrentKey;
				if (states == null)
				{
					throw new global::System.NullReferenceException();
				}
				return states[currentKey];
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.FSM.IState> StateList
		{
			get
			{
				StateMachine<TKey> stateMachine = _stateMachine;
				if (stateMachine == null)
				{
					throw new global::System.NullReferenceException();
				}
				return stateMachine.StateList;
			}
		}

		public SpecificTypeStateMachine(int capacity = 4)
		{
			_stateMachine = new StateMachine<TKey>();
			_states = new global::System.Collections.Generic.Dictionary<TKey, TState>();
		}

		public void ChangeTo(TKey to)
		{
			_stateMachine.ChangeTo(to);
		}

		public void Update()
		{
			_stateMachine.Update();
		}

		public void Enter()
		{
			_stateMachine.Enter();
		}

		public void Exit()
		{
			_stateMachine.Exit();
		}

		public void Add(TKey key, TState state)
		{
			if (!_stateMachine.ContainsKey(key))
			{
				_states.Add(key, state);
				_stateMachine.Add(key, state);
			}
		}

		public void Remove(TKey key)
		{
			bool flag = _states.Remove(key);
			_stateMachine.Remove(key);
		}

		public bool ContainsKey(TKey key)
		{
			return _stateMachine.ContainsKey(key);
		}

		public void Clear()
		{
			_states.Clear();
			_stateMachine.Clear();
		}
	}
}
