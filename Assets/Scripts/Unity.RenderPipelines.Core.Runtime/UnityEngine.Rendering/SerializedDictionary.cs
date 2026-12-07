using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class SerializedDictionary<K, V> : SerializedDictionary<K, V, K, V>
	{
		public override K SerializeKey(K key)
		{
			return key;
		}

		public override V SerializeValue(V val)
		{
			return val;
		}

		public override K DeserializeKey(K key)
		{
			return key;
		}

		public override V DeserializeValue(V val)
		{
			return val;
		}
	}
	[global::System.SerializableAttribute]
	public abstract class SerializedDictionary<K, V, SK, SV> : global::System.Collections.Generic.Dictionary<K, V>, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<SK> m_Keys = new global::System.Collections.Generic.List<SK>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<SV> m_Values = new global::System.Collections.Generic.List<SV>();

		public abstract SK SerializeKey(K key);

		public abstract SV SerializeValue(V value);

		public abstract K DeserializeKey(SK serializedKey);

		public abstract V DeserializeValue(SV serializedValue);

		public void OnBeforeSerialize()
		{
			global::System.Collections.Generic.Dictionary<K, V>.Enumerator enumerator = default;
			global::System.Collections.Generic.KeyValuePair<K, V> keyValuePair = default;
			m_Keys.Clear();
			m_Values.Clear();
			using global::System.Collections.Generic.Dictionary<K, V>.Enumerator enumerator2 = GetEnumerator();
			while (enumerator2.MoveNext())
			{
				keyValuePair = enumerator2.Current;
				m_Keys.Add(SerializeKey(keyValuePair.Key));
				m_Values.Add(SerializeValue(keyValuePair.Value));
			}
		}

		public void OnAfterDeserialize()
		{
			if (m_Keys.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					Add(DeserializeKey(m_Keys[num]), DeserializeValue(m_Values[num]));
					if (num + 1 >= m_Keys.Count)
					{
						break;
					}
					num++;
				}
			}
			m_Keys.Clear();
			m_Values.Clear();
		}
	}
}
