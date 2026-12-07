using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class SerializableEnum
	{
		[global::UnityEngine.SerializeField]
		private string m_EnumValueAsString;

		[global::UnityEngine.SerializeField]
		private string m_EnumTypeAsString;

		public global::System.Enum value
		{
			get
			{
				global::System.Enum result;
				if (string.IsNullOrEmpty(m_EnumTypeAsString))
				{
					result = null;
				}
				else
				{
					if (!global::System.Enum.TryParse(global::System.Type.GetType(m_EnumTypeAsString), m_EnumValueAsString, out var result2))
					{
						return null;
					}
					if (result2 == null)
					{
						return null;
					}
					bool flag = result2 is global::System.Enum;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					result = result2 as global::System.Enum;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return result;
			}
			set
			{
				m_EnumValueAsString = value.ToString();
			}
		}

		public SerializableEnum(global::System.Type enumType)
		{
			m_EnumTypeAsString = enumType.AssemblyQualifiedName;
			m_EnumValueAsString = global::System.Enum.GetNames(enumType)[0];
		}
	}
}
