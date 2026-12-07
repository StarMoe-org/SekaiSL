using System;
using UnityEngine;

namespace CP
{
	public class EffectSetting : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		private EffectTable effectTable;

		public global::UnityEngine.Animator EffectAnimator => animator;

		public EffectTable Table
		{
			get
			{
				return effectTable;
			}
			set
			{
				effectTable = value;
			}
		}

		public T GetValue<T>(string key) where T : UnityEngine.Object
		{
			UnityEngine.Object obj = effectTable.GetTable()[key];
			T val;
			if (obj is not null)
			{
				val = obj as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public void SetValue<T>(string key, T value) where T : UnityEngine.Object
		{
			effectTable.GetTable()[key] = value;
		}
	}
}
