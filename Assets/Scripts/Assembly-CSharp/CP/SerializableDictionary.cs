using System;
using System.Collections.Generic;
using UnityEngine;

namespace CP
{
	[global::System.SerializableAttribute]
	public class SerializableDictionary<TKey, TValue, Type> where Type : KeyAndValue<TKey, TValue>
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<Type> list;

		private global::System.Collections.Generic.Dictionary<TKey, TValue> table;

		public global::System.Collections.Generic.Dictionary<TKey, TValue> GetTable()
		{
			global::System.Collections.Generic.Dictionary<TKey, TValue> dictionary = table;
			if (dictionary == null)
			{
				table = ConvertListToDictionary(list);
				dictionary = table;
			}
			return dictionary;
		}

		public bool TryGet(TKey key, out TValue outValue)
		{
			global::System.Collections.Generic.Dictionary<TKey, TValue> dictionary = table;
			if (dictionary == null)
			{
				table = ConvertListToDictionary(list);
				dictionary = table;
			}
			bool flag = dictionary.TryGetValue(key, out var value);
			if (flag)
			{
				outValue = value;
			}
			else
			{
				outValue = default;
			}
			return flag;
		}

		private static global::System.Collections.Generic.Dictionary<TKey, TValue> ConvertListToDictionary(global::System.Collections.Generic.List<Type> list)
		{
			global::System.Collections.Generic.Dictionary<TKey, TValue> dictionary = new global::System.Collections.Generic.Dictionary<TKey, TValue>();
			foreach (Type item in list)
			{
				dictionary.Add(item.Key, item.Value);
			}
			return dictionary;
		}
	}
}
