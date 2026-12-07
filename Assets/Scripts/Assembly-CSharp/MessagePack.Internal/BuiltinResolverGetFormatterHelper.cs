using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal static class BuiltinResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, object> formatterMap = new global::System.Collections.Generic.Dictionary<global::System.Type, object>
		{
			{
				typeof(short),
				global::MessagePack.Formatters.Int16Formatter.Instance
			},
			{
				typeof(int),
				global::MessagePack.Formatters.Int32Formatter.Instance
			},
			{
				typeof(long),
				global::MessagePack.Formatters.Int64Formatter.Instance
			},
			{
				typeof(ushort),
				global::MessagePack.Formatters.UInt16Formatter.Instance
			},
			{
				typeof(uint),
				global::MessagePack.Formatters.UInt32Formatter.Instance
			},
			{
				typeof(ulong),
				global::MessagePack.Formatters.UInt64Formatter.Instance
			},
			{
				typeof(float),
				global::MessagePack.Formatters.SingleFormatter.Instance
			},
			{
				typeof(double),
				global::MessagePack.Formatters.DoubleFormatter.Instance
			},
			{
				typeof(bool),
				global::MessagePack.Formatters.BooleanFormatter.Instance
			},
			{
				typeof(byte),
				global::MessagePack.Formatters.ByteFormatter.Instance
			},
			{
				typeof(sbyte),
				global::MessagePack.Formatters.SByteFormatter.Instance
			},
			{
				typeof(global::System.DateTime),
				global::MessagePack.Formatters.DateTimeFormatter.Instance
			},
			{
				typeof(char),
				global::MessagePack.Formatters.CharFormatter.Instance
			},
			{
				typeof(short?),
				global::MessagePack.Formatters.NullableInt16Formatter.Instance
			},
			{
				typeof(int?),
				global::MessagePack.Formatters.NullableInt32Formatter.Instance
			},
			{
				typeof(long?),
				global::MessagePack.Formatters.NullableInt64Formatter.Instance
			},
			{
				typeof(ushort?),
				global::MessagePack.Formatters.NullableUInt16Formatter.Instance
			},
			{
				typeof(uint?),
				global::MessagePack.Formatters.NullableUInt32Formatter.Instance
			},
			{
				typeof(ulong?),
				global::MessagePack.Formatters.NullableUInt64Formatter.Instance
			},
			{
				typeof(float?),
				global::MessagePack.Formatters.NullableSingleFormatter.Instance
			},
			{
				typeof(double?),
				global::MessagePack.Formatters.NullableDoubleFormatter.Instance
			},
			{
				typeof(bool?),
				global::MessagePack.Formatters.NullableBooleanFormatter.Instance
			},
			{
				typeof(byte?),
				global::MessagePack.Formatters.NullableByteFormatter.Instance
			},
			{
				typeof(sbyte?),
				global::MessagePack.Formatters.NullableSByteFormatter.Instance
			},
			{
				typeof(global::System.DateTime?),
				global::MessagePack.Formatters.NullableDateTimeFormatter.Instance
			},
			{
				typeof(char?),
				global::MessagePack.Formatters.NullableCharFormatter.Instance
			},
			{
				typeof(string),
				global::MessagePack.Formatters.NullableStringFormatter.Instance
			},
			{
				typeof(decimal),
				global::MessagePack.Formatters.DecimalFormatter.Instance
			},
			{
				typeof(decimal?),
				new global::MessagePack.Formatters.StaticNullableFormatter<decimal>(global::MessagePack.Formatters.DecimalFormatter.Instance)
			},
			{
				typeof(global::System.TimeSpan),
				global::MessagePack.Formatters.TimeSpanFormatter.Instance
			},
			{
				typeof(global::System.TimeSpan?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::System.TimeSpan>(global::MessagePack.Formatters.TimeSpanFormatter.Instance)
			},
			{
				typeof(global::System.DateTimeOffset),
				global::MessagePack.Formatters.DateTimeOffsetFormatter.Instance
			},
			{
				typeof(global::System.DateTimeOffset?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::System.DateTimeOffset>(global::MessagePack.Formatters.DateTimeOffsetFormatter.Instance)
			},
			{
				typeof(global::System.Guid),
				global::MessagePack.Formatters.GuidFormatter.Instance
			},
			{
				typeof(global::System.Guid?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::System.Guid>(global::MessagePack.Formatters.GuidFormatter.Instance)
			},
			{
				typeof(global::System.Uri),
				global::MessagePack.Formatters.UriFormatter.Instance
			},
			{
				typeof(global::System.Version),
				global::MessagePack.Formatters.VersionFormatter.Instance
			},
			{
				typeof(global::System.Text.StringBuilder),
				global::MessagePack.Formatters.StringBuilderFormatter.Instance
			},
			{
				typeof(global::System.Collections.BitArray),
				global::MessagePack.Formatters.BitArrayFormatter.Instance
			},
			{
				typeof(byte[]),
				global::MessagePack.Formatters.ByteArrayFormatter.Instance
			},
			{
				typeof(global::MessagePack.Nil),
				global::MessagePack.Formatters.NilFormatter.Instance
			},
			{
				typeof(global::MessagePack.Nil?),
				global::MessagePack.Formatters.NullableNilFormatter.Instance
			},
			{
				typeof(short[]),
				global::MessagePack.Formatters.Int16ArrayFormatter.Instance
			},
			{
				typeof(int[]),
				global::MessagePack.Formatters.Int32ArrayFormatter.Instance
			},
			{
				typeof(long[]),
				global::MessagePack.Formatters.Int64ArrayFormatter.Instance
			},
			{
				typeof(ushort[]),
				global::MessagePack.Formatters.UInt16ArrayFormatter.Instance
			},
			{
				typeof(uint[]),
				global::MessagePack.Formatters.UInt32ArrayFormatter.Instance
			},
			{
				typeof(ulong[]),
				global::MessagePack.Formatters.UInt64ArrayFormatter.Instance
			},
			{
				typeof(float[]),
				global::MessagePack.Formatters.SingleArrayFormatter.Instance
			},
			{
				typeof(double[]),
				global::MessagePack.Formatters.DoubleArrayFormatter.Instance
			},
			{
				typeof(bool[]),
				global::MessagePack.Formatters.BooleanArrayFormatter.Instance
			},
			{
				typeof(sbyte[]),
				global::MessagePack.Formatters.SByteArrayFormatter.Instance
			},
			{
				typeof(global::System.DateTime[]),
				global::MessagePack.Formatters.DateTimeArrayFormatter.Instance
			},
			{
				typeof(char[]),
				global::MessagePack.Formatters.CharArrayFormatter.Instance
			},
			{
				typeof(string[]),
				global::MessagePack.Formatters.NullableStringArrayFormatter.Instance
			},
			{
				typeof(global::System.Collections.Generic.List<short>),
				new global::MessagePack.Formatters.ListFormatter<short>()
			},
			{
				typeof(global::System.Collections.Generic.List<int>),
				new global::MessagePack.Formatters.ListFormatter<int>()
			},
			{
				typeof(global::System.Collections.Generic.List<long>),
				new global::MessagePack.Formatters.ListFormatter<long>()
			},
			{
				typeof(global::System.Collections.Generic.List<ushort>),
				new global::MessagePack.Formatters.ListFormatter<ushort>()
			},
			{
				typeof(global::System.Collections.Generic.List<uint>),
				new global::MessagePack.Formatters.ListFormatter<uint>()
			},
			{
				typeof(global::System.Collections.Generic.List<ulong>),
				new global::MessagePack.Formatters.ListFormatter<ulong>()
			},
			{
				typeof(global::System.Collections.Generic.List<float>),
				new global::MessagePack.Formatters.ListFormatter<float>()
			},
			{
				typeof(global::System.Collections.Generic.List<double>),
				new global::MessagePack.Formatters.ListFormatter<double>()
			},
			{
				typeof(global::System.Collections.Generic.List<bool>),
				new global::MessagePack.Formatters.ListFormatter<bool>()
			},
			{
				typeof(global::System.Collections.Generic.List<byte>),
				new global::MessagePack.Formatters.ListFormatter<byte>()
			},
			{
				typeof(global::System.Collections.Generic.List<sbyte>),
				new global::MessagePack.Formatters.ListFormatter<sbyte>()
			},
			{
				typeof(global::System.Collections.Generic.List<global::System.DateTime>),
				new global::MessagePack.Formatters.ListFormatter<global::System.DateTime>()
			},
			{
				typeof(global::System.Collections.Generic.List<char>),
				new global::MessagePack.Formatters.ListFormatter<char>()
			},
			{
				typeof(global::System.Collections.Generic.List<string>),
				new global::MessagePack.Formatters.ListFormatter<string>()
			},
			{
				typeof(global::System.ArraySegment<byte>),
				global::MessagePack.Formatters.ByteArraySegmentFormatter.Instance
			},
			{
				typeof(global::System.ArraySegment<byte>?),
				new global::MessagePack.Formatters.StaticNullableFormatter<global::System.ArraySegment<byte>>(global::MessagePack.Formatters.ByteArraySegmentFormatter.Instance)
			}
		};

		internal static object GetFormatter(global::System.Type t)
		{
			object value;
			return (!formatterMap.TryGetValue(t, out value)) ? null : value;
		}
	}
}
