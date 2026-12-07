using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CP;
using UnitGenerator;

namespace Sekai
{
	[global::System.ComponentModel.TypeConverterAttribute(typeof(GameCharacterUnitIdTypeConverter))]
	[global::UnitGenerator.UnitOfAttribute(typeof(int), global::UnitGenerator.UnitGenerateOptions.Validate)]
	public struct GameCharacterUnitId : global::System.IEquatable<global::Sekai.GameCharacterUnitId>, global::System.IFormattable
	{
		private class GameCharacterUnitIdTypeConverter : global::System.ComponentModel.TypeConverter
		{
			private static readonly global::System.Type WrapperType = typeof(GameCharacterUnitId);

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
					if (type == typeof(GameCharacterUnitId))
					{
						return (GameCharacterUnitId)value;
					}
					if (!(type == typeof(int)))
					{
						return base.ConvertFrom(context, culture, value);
					}
					int value2 = (int)value;
					new GameCharacterUnitId
					{
						value = value2
					}.Validate();
					return new GameCharacterUnitId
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
					if (!(value is GameCharacterUnitId))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					GameCharacterUnitId gameCharacterUnitId = (GameCharacterUnitId)value;
					if (destinationType == WrapperType)
					{
						return gameCharacterUnitId;
					}
					if (!(destinationType == ValueType))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					return gameCharacterUnitId.value;
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		private int value;

		public bool IsValid
		{
			get
			{
				GameCharacterUnitId gameCharacterUnitId = this;
				return gameCharacterUnitId.value > 0;
			}
		}

		public int AsPrimitive()
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			return gameCharacterUnitId.value;
		}

		public GameCharacterUnitId(int value)
		{
			this.value = value;
			Validate();
		}

		private void Validate()
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			if (gameCharacterUnitId.value <= 0)
			{
				global::CP.LogUtility.LogError("不正なGameCharacterUnitIdです : " + (int)gameCharacterUnitId.value);
			}
		}

		public static explicit operator int(GameCharacterUnitId value)
		{
			return value.value;
		}

		public static explicit operator GameCharacterUnitId(int value)
		{
			new GameCharacterUnitId
			{
				value = value
			}.Validate();
			return new GameCharacterUnitId
			{
				value = value
			};
		}

		public bool Equals(GameCharacterUnitId other)
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			return ((int)gameCharacterUnitId.value).Equals(other.value);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				if (type == typeof(GameCharacterUnitId))
				{
					GameCharacterUnitId reference = (GameCharacterUnitId)obj;
					GameCharacterUnitId gameCharacterUnitId = this;
					GameCharacterUnitId gameCharacterUnitId2 = reference;
					return ((int)gameCharacterUnitId.value).Equals(gameCharacterUnitId2.value);
				}
				bool flag = type == typeof(int);
				GameCharacterUnitId gameCharacterUnitId3 = this;
				if (flag)
				{
					int obj2 = (int)obj;
					return ((int)gameCharacterUnitId3.value).Equals(obj2);
				}
				return ((int)gameCharacterUnitId3.value).Equals(obj);
			}
			return false;
		}

		public static bool operator ==(GameCharacterUnitId x, GameCharacterUnitId y)
		{
			return global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public static bool operator !=(GameCharacterUnitId x, GameCharacterUnitId y)
		{
			return !global::System.Collections.Generic.EqualityComparer<int>.Default.Equals(x.value, y.value);
		}

		public override int GetHashCode()
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			return ((int)gameCharacterUnitId.value).GetHashCode();
		}

		public override string ToString()
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			return ((int)gameCharacterUnitId.value).ToString();
		}

		public string ToString(string? format, global::System.IFormatProvider? formatProvider)
		{
			GameCharacterUnitId gameCharacterUnitId = this;
			return ((int)gameCharacterUnitId.value).ToString(format, formatProvider);
		}
	}
}
