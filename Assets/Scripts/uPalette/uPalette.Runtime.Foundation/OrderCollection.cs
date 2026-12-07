using System;
using System.Collections.Generic;
using UnityEngine;

namespace uPalette.Runtime.Foundation
{
	[global::System.SerializableAttribute]
	public sealed class OrderCollection<TId> : global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<TId> _ids = new global::System.Collections.Generic.List<TId>();

		private global::System.Collections.Generic.Dictionary<TId, int> _idToIndexMap = new global::System.Collections.Generic.Dictionary<TId, int>();

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			RebuildIdToIndexMap();
		}

		public int GetCount()
		{
			return _ids.Count;
		}

		public void Add(TId id)
		{
			_ids.Add(id);
			RebuildIdToIndexMap();
		}

		public void Remove(TId id)
		{
			bool flag = _ids.Remove(id);
			RebuildIdToIndexMap();
		}

		public bool HasIndex(TId id)
		{
			return _idToIndexMap.ContainsKey(id);
		}

		public int GetIndex(TId id)
		{
			return _idToIndexMap[id];
		}

		public bool TryGetIndex(TId id, out int index)
		{
			return _idToIndexMap.TryGetValue(id, out index);
		}

		public void SetIndex(TId id, int index)
		{
			int index2 = _idToIndexMap[id];
			_ids.RemoveAt(index2);
			_ids.Insert(index, id);
			RebuildIdToIndexMap();
		}

		public TId GetElementAt(int index)
		{
			return _ids[index];
		}

		private void RebuildIdToIndexMap()
		{
			_idToIndexMap.Clear();
			global::System.Collections.Generic.List<TId> ids = _ids;
			for (int num = 0; num < ids.Count; num++)
			{
				_idToIndexMap[ids[num]] = num;
				ids = _ids;
			}
		}
	}
}
