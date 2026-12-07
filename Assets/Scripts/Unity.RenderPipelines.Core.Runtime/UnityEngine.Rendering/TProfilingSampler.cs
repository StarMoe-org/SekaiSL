using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	internal class TProfilingSampler<TEnum> : ProfilingSampler where TEnum : global::System.Enum
	{
		internal static global::System.Collections.Generic.Dictionary<TEnum, global::UnityEngine.Rendering.TProfilingSampler<TEnum>> samples;

		static TProfilingSampler()
		{
			samples = new global::System.Collections.Generic.Dictionary<TEnum, global::UnityEngine.Rendering.TProfilingSampler<TEnum>>();
			string[] names = global::System.Enum.GetNames(typeof(TEnum));
			global::System.Array values = global::System.Enum.GetValues(typeof(TEnum));
			if (names.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				TProfilingSampler<TEnum> value = new TProfilingSampler<TEnum>(names[(nint)num]);
				if (values == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.Dictionary<TEnum, global::UnityEngine.Rendering.TProfilingSampler<TEnum>> dictionary = samples;
				object value2 = values.GetValue(num2);
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (value2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				dictionary.Add((TEnum)value2, value);
				if (num + 1L >= names.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public TProfilingSampler(string name)
			: base(name)
		{
		}
	}
}
