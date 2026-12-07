using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai.FSM
{
	public class StateMachine<TKey>
	{
		public const int DEFAULT_STATE_TABLE_CAPACITY = 4;

		private global::System.Collections.Generic.Dictionary<TKey, global::Sekai.FSM.IState> stateTable;

		private IState currentState;

		private TKey _CurrentKey;

		public TKey CurrentKey
		{
			get
			{
				return _CurrentKey;
			}
			private set
			{
				_CurrentKey = value;
			}
		}

		public IState CurrentState => currentState;

		public global::System.Collections.Generic.List<global::Sekai.FSM.IState> StateList => stateTable.Values.ToList();

		public StateMachine(int capacity = 4)
		{
			stateTable = new global::System.Collections.Generic.Dictionary<TKey, global::Sekai.FSM.IState>(capacity);
		}

		public void ChangeTo(TKey to)
		{
			if (currentState != null)
			{
				currentState.OnExit();
			}
			currentState = null;
			if (stateTable.ContainsKey(to))
			{
				IState state = stateTable[to];
				currentState = state;
			}
			else
			{
				global::CP.LogUtility.LogError($"Not find state = {to}");
			}
			CurrentKey = to;
			if (currentState != null)
			{
				currentState.OnEnter();
			}
		}

		public void Update()
		{
			if (currentState != null)
			{
				currentState.OnUpdate();
			}
		}

		public void Enter()
		{
			if (currentState != null)
			{
				currentState.OnEnter();
			}
		}

		public void Exit()
		{
			if (currentState != null)
			{
				currentState.OnExit();
			}
			currentState = null;
		}

		public void Add(TKey key, IState state)
		{
			if (!stateTable.ContainsKey(key))
			{
				stateTable.Add(key, state);
			}
		}

		public void Remove(TKey key)
		{
			if (stateTable.ContainsKey(key))
			{
				bool flag = stateTable.Remove(key);
			}
		}

		public bool ContainsKey(TKey key)
		{
			global::System.Collections.Generic.Dictionary<TKey, global::Sekai.FSM.IState> dictionary = stateTable;
			if (dictionary != null)
			{
				return dictionary.ContainsKey(key);
			}
			return false;
		}

		public void Clear()
		{
			stateTable.Clear();
		}
	}
}
