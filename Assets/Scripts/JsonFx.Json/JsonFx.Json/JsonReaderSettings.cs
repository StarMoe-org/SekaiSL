using System;

namespace JsonFx.Json
{
	public class JsonReaderSettings
	{
		internal readonly TypeCoercionUtility Coercion = new TypeCoercionUtility();

		private bool allowUnquotedObjectKeys;

		private string typeHintName;

		public bool AllowUnquotedObjectKeys => allowUnquotedObjectKeys;

		internal bool IsTypeHintName(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				if (string.IsNullOrEmpty(typeHintName))
				{
					return false;
				}
				return global::System.StringComparer.Ordinal.Equals(typeHintName, name);
			}
			return false;
		}
	}
}
