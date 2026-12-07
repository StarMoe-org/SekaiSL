using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CP;
using UnitGenerator;

namespace Sekai
{
	[global::UnitGenerator.UnitOfAttribute(typeof(int), global::UnitGenerator.UnitGenerateOptions.Validate)]
	[global::System.ComponentModel.TypeConverterAttribute(typeof(GameCharacterIdTypeConverter))]
	public struct GameCharacterId : global::System.IEquatable<global::Sekai.GameCharacterId>, global::System.IFormattable
	{
		private class GameCharacterIdTypeConverter : global::System.ComponentModel.TypeConverter
		{
			private static readonly global::System.Type WrapperType = typeof(GameCharacterId);

			private static readonly global::System.Type ValueType = typeof(int);

			public override bool CanConvertFrom(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Type sourceType)
			{
				if (!(sourceType == WrapperType))
				{
					if (sourceType == ValueType)
					{
						return true;
					}
					return base.CanConvertFrom(context, sourceType);
				}
				return true;
			}

			public override bool CanConvertTo(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Type destinationType)
			{
				if (!(destinationType == WrapperType))
				{
					if (destinationType == ValueType)
					{
						return true;
					}
					return base.CanConvertTo(context, destinationType);
				}
				return true;
			}

			public override object ConvertFrom(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Globalization.CultureInfo culture, object value)
			{
				if (value != null)
				{
					global::System.Type type = value.GetType();
					if (type == typeof(GameCharacterId))
					{
						return (GameCharacterId)value;
					}
					if (!(type == typeof(int)))
					{
						return base.ConvertFrom(context, culture, value);
					}
					int value2 = (int)value;
					new GameCharacterId
					{
						value = value2
					}.Validate();
					return new GameCharacterId
					{
						value = value2
					};
				}
				return base.ConvertFrom(context, culture, value);
			}

			public override object ConvertTo(global::System.ComponentModel.ITypeDescriptorContext context, global::System.Globalization.CultureInfo culture, object value, global::System.Type destinationType)
			{
				if (value != null)
				{
					if (!(value is GameCharacterId))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					GameCharacterId gameCharacterId = (GameCharacterId)value;
					if (destinationType == WrapperType)
					{
						return gameCharacterId;
					}
					if (!(destinationType == ValueType))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					return gameCharacterId.value;
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		private int value;

		public bool IsValid
		{
			get
			{
				GameCharacterId gameCharacterId = this;
				return gameCharacterId.value > 0;
			}
		}

		public int AsPrimitive()
		{
			GameCharacterId gameCharacterId = this;
			return gameCharacterId.value;
		}

		public GameCharacterId(int value)
		{
			this.value = value;
			Validate();
		}

		private void Validate()
		{
			GameCharacterId gameCharacterId = this;
			if (gameCharacterId.value <= 0)
			{
				global::CP.LogUtility.LogError("不正なGameCharacterIdです : " + (int)gameCharacterId.value);
			}
		}

		public static explicit operator int(GameCharacterId value)
		{
			return value.value;
		}

		public static explicit operator GameCharacterId(int value)
		{
			new GameCharacterId
			{
				value = value
			}.Validate();
			return new GameCharacterId
			{
				value = value
			};
		}

		public bool Equals(GameCharacterId other)
		{
			GameCharacterId gameCharacterId = this;
			return ((int)gameCharacterId.value).Equals(other.value);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				if (type == typeof(GameCharacterId))
				{
					GameCharacterId reference = (GameCharacterId)obj;
					GameCharacterId gameCharacterId = this;
					GameCharacterId gameCharacterId2 = reference;
					return ((int)gameCharacterId.value).Equals(gameCharacterId2.value);
				}
				bool flag = type == typeof(int);
				GameCharacterId gameCharacterId3 = this;
				if (flag)
				{
					int obj2 = (int)obj;
					return ((int)gameCharacterId3.value).Equals(obj2);
				}
				return ((int)gameCharacterId3.value).Equals(obj);
			}
			return false;
		}

		public static bool operator ==(GameCharacterId x, GameCharacterId y)
		{
			return global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public static bool operator !=(GameCharacterId x, GameCharacterId y)
		{
			return !global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public override int GetHashCode()
		{
			GameCharacterId gameCharacterId = this;
			return ((int)gameCharacterId.value).GetHashCode();
		}

		public override string ToString()
		{
			GameCharacterId gameCharacterId = this;
			return ((int)gameCharacterId.value).ToString();
		}

		public string ToString(string? format, global::System.IFormatProvider? formatProvider)
		{
			GameCharacterId gameCharacterId = this;
			return ((int)gameCharacterId.value).ToString(format, formatProvider);
		}
	}
}
