using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using UnityEngine;

public class SpineSkeletonBinary
{
	public class Vertices
	{
		public int[] bones;

		public float[] vertices;
	}

	public const int BONE_ROTATE = 0;

	public const int BONE_TRANSLATE = 1;

	public const int BONE_TRANSLATEX = 2;

	public const int BONE_TRANSLATEY = 3;

	public const int BONE_SCALE = 4;

	public const int BONE_SCALEX = 5;

	public const int BONE_SCALEY = 6;

	public const int BONE_SHEAR = 7;

	public const int BONE_SHEARX = 8;

	public const int BONE_SHEARY = 9;

	public const int SLOT_ATTACHMENT = 0;

	public const int SLOT_RGBA = 1;

	public const int SLOT_RGB = 2;

	public const int SLOT_RGBA2 = 3;

	public const int SLOT_RGB2 = 4;

	public const int SLOT_ALPHA = 5;

	public const int PATH_POSITION = 0;

	public const int PATH_SPACING = 1;

	public const int PATH_MIX = 2;

	public const int ATTACHMENT_DEFORM = 0;

	public const int ATTACHMENT_SEQUENCE = 1;

	public const int CURVE_LINEAR = 0;

	public const int CURVE_STEPPED = 1;

	public const int CURVE_BEZIER = 2;

	private string[] strings;

	

	

	public float Scale { get; set; } = 1f;

	private byte[] buffer = new byte[32];

	

	

	

	public global::System.IO.Stream SeekAnimationHead(global::System.IO.Stream input)
	{
		if (input != null)
		{
			
			long num = ReadLong(input);
			
			
			
			
			
			return null;
		}
		throw new global::System.ArgumentNullException("input");
	}

	public global::System.IO.Stream OverwriteSkeletonSize(global::System.IO.Stream input, global::System.IO.FileStream output, float width, float height)
	{
		if (input != null)
		{
			
			
			
			
			long num = output.Seek(input.Position, global::System.IO.SeekOrigin.Begin);
			WriteFloat(output, width);
			WriteFloat(output, height);
			global::UnityEngine.Debug.Log("input.Position" + input.Position);
			return input;
		}
		throw new global::System.ArgumentNullException("output");
	}

	public global::System.IO.Stream ReadAll(global::System.IO.Stream input)
	{
		if (input != null)
		{
			
			long num = ReadLong(input);
			
			
			
			
			
			return null;
		}
		throw new global::System.ArgumentNullException("input");
	}

	public void DumpAnimation(global::System.IO.Stream input)
	{
		readAnimations(input);
	}

	public void WriteSelectedAnimation(global::System.IO.Stream output, global::System.Collections.Generic.List<string> selectedList)
	{
		global::UnityEngine.Debug.Log("WriteSelectedAnimation Start");
		
		
		foreach (string selected in selectedList)
		{
			
		}
		
		
	}

	private void readBones(global::System.IO.Stream input, bool nonessential, float scale)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			string text = ReadString(input);
			global::UnityEngine.Debug.LogFormat("bone:{0}/{1} name:{2}", num2, num, text);
			if (num2 != 0)
			{
				int num3 = ReadVarint(input, optimizePositive: true);
			}
			
			
			
			
			
			
			
			
			
			
			
			if (nonessential)
			{
				int num4 = ReadInt(input);
			}
			if (num == num2 + 1)
			{
				break;
			}
			num2++;
		}
	}

	private void readSlots(global::System.IO.Stream input)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			string text = ReadString(input);
			global::UnityEngine.Debug.LogFormat("slot:{0}/{1} name:{2}", num2, num, text);
			int num3 = ReadVarint(input, optimizePositive: true);
			int num4 = ReadInt(input);
			int num5 = ReadInt(input);
			string text2 = ReadStringRef(input);
			int num6 = ReadVarint(input, optimizePositive: true);
			if (num == num2 + 1)
			{
				break;
			}
			num2++;
		}
	}

	private void readIKs(global::System.IO.Stream input)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			
			
			
			
			int num3 = ReadVarint(input, optimizePositive: true);
			int num4 = (num3 & ~((int)((uint)num3 >> 31 << 31) >> 31)) + 1;
			while (true)
			{
				int num5 = ReadVarint(input, optimizePositive: true);
				if (num4 == 1)
				{
					break;
				}
				num4 += -1;
			}
			
			
			
			
			
			
			if (num2 + 1 == num)
			{
				break;
			}
			num2++;
		}
	}

	private void readTransformConstraints(global::System.IO.Stream input, float scale)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			
			
			
			
			int num3 = ReadVarint(input, optimizePositive: true);
			int num4 = (num3 & ~((int)((uint)num3 >> 31 << 31) >> 31)) + 1;
			while (true)
			{
				int num5 = ReadVarint(input, optimizePositive: true);
				if (num4 == 1)
				{
					break;
				}
				num4 += -1;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			if (num2 + 1 == num)
			{
				break;
			}
			num2++;
		}
	}

	private void readPathConstraints(global::System.IO.Stream input, float scale)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			
			
			
			
			int num3 = ReadVarint(input, optimizePositive: true);
			int num4 = (num3 & ~((int)((uint)num3 >> 31 << 31) >> 31)) + 1;
			while (true)
			{
				int num5 = ReadVarint(input, optimizePositive: true);
				if (num4 == 1)
				{
					break;
				}
				num4 += -1;
			}
			
			
			if (false)
			{
				throw new global::System.InvalidCastException();
			}
			
			
			
			if (false)
			{
				throw new global::System.InvalidCastException();
			}
			
			
			
			if (false)
			{
				throw new global::System.InvalidCastException();
			}
			
			
			float num6 = ReadFloat(input);
			
			
			
			float num7 = ReadFloat(input);
			
			
			
			
			
			
			if (num2 + 1 == num)
			{
				break;
			}
			num2++;
		}
	}

	private void readSkins(global::System.IO.Stream input, bool nonessential)
	{
		
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			
			
			if (num == num2 + 1)
			{
				break;
			}
			num2++;
		}
	}

	

	private void readEvents(global::System.IO.Stream input)
	{
		
		int num = ReadVarint(input, optimizePositive: true);
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			
			
			
			
			
			
			
			
			if (num == num2 + 1)
			{
				break;
			}
			num2++;
		}
	}

	private void readAnimations(global::System.IO.Stream input)
	{
		
		
		
		
		
		
		int num = 0;
		while (true)
		{
			
			
			{
				
			}
			
			num++;
		}
	}

	

	

	

	public void WriteStrings(global::System.IO.Stream output)
	{
		WriteVarint(output, strings.Length, optimizePositive: true);
		string[] array = strings;
		for (long num = 0L; num < array.Length; num++)
		{
			WriteString(output, array[(nint)num]);
			array = strings;
		}
	}

	

	

	public Vertices ReadVertices(global::System.IO.Stream input, int vertexCount)
	{
		float num = Scale;
		Vertices vertices = new Vertices();
		if (input.ReadByte() != 0)
		{
			
			
			if (vertexCount >= 1)
			{
				int num2 = 0;
				while (true)
				{
					int num3 = ReadVarint(input, optimizePositive: true);
					
					if (num3 >= 1)
					{
						while (true)
						{
							
							
							
							
							if (num3 == 1)
							{
								break;
							}
							num3 += -1;
						}
					}
					if (num2 + 1 == vertexCount)
					{
						break;
					}
					num2++;
				}
			}
			
			
		}
		else
		{
			vertices.vertices = ReadFloatArray(input, (vertexCount & 0x7FFFFFFF) << 1, num);
		}
		return vertices;
	}

	public float[] ReadFloatArray(global::System.IO.Stream input, int n, float scale)
	{
		float[] array = new float[n];
		if (scale == 1f)
		{
			if (n >= 1)
			{
				long num = 0L;
				while (true)
				{
					array[(nint)num] = ReadFloat(input);
					if ((uint)n == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			return array;
		}
		if (n < 1)
		{
			return array;
		}
		long num2 = 0L;
		while (true)
		{
			array[(nint)num2] = ReadFloat(input) * scale;
			if ((uint)n == num2 + 1L)
			{
				break;
			}
			num2++;
		}
		return array;
	}

	public int[] ReadShortArray(global::System.IO.Stream input)
	{
		int num = ReadVarint(input, optimizePositive: true);
		int[] array = new int[num];
		if (num >= 1)
		{
			long num2 = 0L;
			while (true)
			{
				int num3 = input.ReadByte();
				array[(nint)num2] = input.ReadByte() | ((num3 & 0xFFFFFF) << 8);
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
			return array;
		}
		return array;
	}

	

	public byte ReadByte(global::System.IO.Stream input)
	{
		return (byte)(input.ReadByte() & 0xFF);
	}

	public void WriteByte(global::System.IO.Stream output, byte value)
	{
		output.WriteByte(value);
	}

	public sbyte ReadSByte(global::System.IO.Stream input)
	{
		int num = input.ReadByte();
		if (num != -1)
		{
			return (sbyte)(byte)(num & 0xFF);
		}
		throw new global::System.IO.EndOfStreamException();
	}

	public void WriteSByte(global::System.IO.Stream output, sbyte value)
	{
		output.WriteByte((byte)value);
	}

	public bool ReadBoolean(global::System.IO.Stream input)
	{
		return input.ReadByte() != 0;
	}

	public void WriteBoolean(global::System.IO.Stream output, bool value)
	{
		output.WriteByte(value ? ((byte)1) : ((byte)0));
	}

	public float ReadFloat(global::System.IO.Stream input)
	{
		buffer[3] = (byte)(input.ReadByte() & 0xFF);
		buffer[2] = (byte)(input.ReadByte() & 0xFF);
		buffer[1] = (byte)(input.ReadByte() & 0xFF);
		buffer[0] = (byte)(input.ReadByte() & 0xFF);
		return global::System.BitConverter.ToSingle(buffer, 0);
	}

	public void WriteFloat(global::System.IO.Stream output, float value)
	{
		buffer = global::System.BitConverter.GetBytes(value);
		byte[] array = buffer;
		int num = array.Length;
		output.WriteByte(array[3]);
		output.WriteByte(buffer[2]);
		output.WriteByte(buffer[1]);
		output.WriteByte(buffer[0]);
	}

	public int ReadInt(global::System.IO.Stream input)
	{
		int num = input.ReadByte();
		return ((ushort)((ushort)(input.ReadByte() & 0xFFFF) + (ushort)((ushort)(num & 0xFF) << (8 & 0xF))) << 16) + ((input.ReadByte() & 0xFFFFFF) << 8) + input.ReadByte();
	}

	public void WriteInt(global::System.IO.Stream output, int value)
	{
		output.WriteByte((byte)((uint)value >> 24));
		output.WriteByte((byte)(((uint)value >> 16) & 0xFF));
		output.WriteByte((byte)(((uint)value >> 8) & 0xFF));
		output.WriteByte((byte)(value & 0xFF));
	}

	public long ReadLong(global::System.IO.Stream input)
	{
		byte[] array = new byte[8];
		int num = input.Read(array, 0, 8);
		int num2 = array.Length;
		switch (num2)
		{
		case 0:
			throw new global::System.IndexOutOfRangeException();
		case 1:
			throw new global::System.IndexOutOfRangeException();
		default:
		{
			if (2u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (4u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (6u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = array[0];
			byte b2 = array[1];
			byte b3 = array[2];
			byte b4 = array[3];
			byte b5 = array[4];
			byte b6 = array[5];
			return (long)((((ulong)array[6] << 8) | ((ulong)b6 << 16) | ((ulong)b5 << 24) | ((ulong)b4 << 32) | ((ulong)b3 << 40) | ((ulong)b2 << 48) | ((ulong)b << 56)) + array[7]);
		}
		}
	}

	public void WriteLong(global::System.IO.Stream output, long value)
	{
		output.WriteByte((byte)((ulong)value >> 56));
		output.WriteByte((byte)(((ulong)value >> 48) & 0xFFL));
		output.WriteByte((byte)(((ulong)value >> 40) & 0xFFL));
		output.WriteByte((byte)(((ulong)value >> 32) & 0xFFL));
		output.WriteByte((byte)(((ulong)value >> 24) & 0xFFL));
		output.WriteByte((byte)(((ulong)value >> 16) & 0xFFL));
		output.WriteByte((byte)(((ulong)value >> 8) & 0xFFL));
		output.WriteByte((byte)(value & 0xFFL));
	}

	public int ReadVarint(global::System.IO.Stream input, bool optimizePositive)
	{
		int num = input.ReadByte();
		int num2 = num & 0x7F;
		long num4;
		int num3;
		if ((((uint)num >> 7) & 1) << 7 == 0)
		{
			num3 = num2;
			num4 = (uint)num2;
		}
		else
		{
			int num5 = num & 0x7F;
			int num6 = input.ReadByte();
			long num7 = (long)((uint)num5 | ((ulong)(uint)(num6 & 0x7F) << 7));
			num2 |= (num6 & 0x7F) << 7;
			if ((((uint)num6 >> 7) & 1) << 7 == 0)
			{
				num3 = num2;
				int num8 = (0 - (num & 1)) ^ ((int)(((ulong)num7 >> 1) & 0x7FFFFFFFL) << 1 >> 1);
				return (!optimizePositive) ? num8 : num3;
			}
			int num9 = input.ReadByte();
			num7 |= (long)((ulong)(uint)(num9 & 0x7F) << 14);
			num2 |= (num9 & 0x7F) << 14;
			if ((((uint)num9 >> 7) & 1) << 7 == 0)
			{
				num3 = num2;
				int num10 = (0 - (num & 1)) ^ ((int)(((ulong)num7 >> 1) & 0x7FFFFFFFL) << 1 >> 1);
				return (!optimizePositive) ? num10 : num3;
			}
			int num11 = input.ReadByte();
			num7 |= (long)((ulong)(uint)(num11 & 0x7F) << 21);
			num2 |= (num11 & 0x7F) << 21;
			if ((((uint)num11 >> 7) & 1) << 7 == 0)
			{
				num3 = num2;
				int num12 = (0 - (num & 1)) ^ ((int)(((ulong)num7 >> 1) & 0x7FFFFFFFL) << 1 >> 1);
				return (!optimizePositive) ? num12 : num3;
			}
			int num13 = input.ReadByte();
			num3 = num2 | ((num13 & 0xF) << 28);
			num4 = num7 | (long)((ulong)(uint)(num13 & 0xF) << 28);
		}
		int num14 = (0 - (num & 1)) ^ ((int)(((ulong)num4 >> 1) & 0x7FFFFFFFL) << 1 >> 1);
		return (!optimizePositive) ? num14 : num3;
	}

	public void WriteVarint(global::System.IO.Stream output, int value, bool optimizePositive)
	{
		int num = ((((0 - (value & 1)) & 0x7FFFFFFF) ^ (value & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1;
		output.WriteByte((byte)((byte)(((!optimizePositive) ? num : value) & 0x7F) | (byte)((byte)((((uint)((!optimizePositive) ? num : value) >> 7 != 0) ? 1 : 0) & 1) << (7 & 7))));
		if ((uint)((!optimizePositive) ? num : value) >> 7 == 0)
		{
			return;
		}
		output.WriteByte((byte)((byte)(((uint)((!optimizePositive) ? num : value) >> 7) & 0x7F) | (byte)((byte)((((uint)((!optimizePositive) ? num : value) >> 14 != 0) ? 1 : 0) & 1) << (7 & 7))));
		if ((uint)((!optimizePositive) ? num : value) >> 14 == 0)
		{
			return;
		}
		output.WriteByte((byte)((byte)(((uint)((!optimizePositive) ? num : value) >> 14) & 0x7F) | (byte)((byte)((((uint)((!optimizePositive) ? num : value) >> 21 != 0) ? 1 : 0) & 1) << (7 & 7))));
		if ((uint)((!optimizePositive) ? num : value) >> 21 != 0)
		{
			output.WriteByte((byte)((byte)(((uint)((!optimizePositive) ? num : value) >> 21) & 0x7F) | (byte)((byte)((((uint)((!optimizePositive) ? num : value) >> 28 != 0) ? 1 : 0) & 1) << (7 & 7))));
			if ((uint)((!optimizePositive) ? num : value) >> 28 != 0)
			{
				output.WriteByte((byte)((uint)((!optimizePositive) ? num : value) >> 28));
			}
		}
	}

	public string ReadString(global::System.IO.Stream input)
	{
		int num = ReadVarint(input, optimizePositive: true);
		switch (num)
		{
		case 1:
			return "";
		default:
		{
			byte[] array = buffer;
			if (num + -1 > array.Length)
			{
				array = new byte[num + -1];
			}
			ReadFully(input, array, 0, num + -1);
			return global::System.Text.Encoding.UTF8.GetString(array, 0, num + -1);
		}
		case 0:
			return null;
		}
	}

	public string ReadStringRef(global::System.IO.Stream input)
	{
		int num = ReadVarint(input, optimizePositive: true);
		if (num != 0)
		{
			return strings[num + -1];
		}
		return null;
	}

	public void ReadFully(global::System.IO.Stream input, byte[] buffer, int offset, int length)
	{
		if (length < 1)
		{
			return;
		}
		int num = offset;
		int num2 = length;
		while (true)
		{
			int num3 = input.Read(buffer, num, num2);
			if (num3 <= 0)
			{
				break;
			}
			if (num2 - num3 <= 0)
			{
				return;
			}
			num = num3 + num;
			num2 -= num3;
		}
		throw new global::System.IO.EndOfStreamException();
	}

	public void WriteString(global::System.IO.Stream output, string value)
	{
		int value2;
		if (value != null)
		{
			if (value == "")
			{
				value2 = 1;
			}
			else
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(value);
				if (bytes == null)
				{
					value2 = 0;
				}
				else
				{
					int num = bytes.Length;
					if (num != 0)
					{
						WriteVarint(output, num + 1, optimizePositive: true);
						output.Write(bytes, 0, num);
						return;
					}
					value2 = 0;
				}
			}
		}
		else
		{
			value2 = 0;
		}
		WriteVarint(output, value2, optimizePositive: true);
	}
}
