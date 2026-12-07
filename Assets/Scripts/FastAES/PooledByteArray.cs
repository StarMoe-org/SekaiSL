using System;
using System.Buffers;
using System.Reflection;

[global::System.Reflection.DefaultMemberAttribute("Item")]
internal struct PooledByteArray : global::System.IDisposable
{
	internal byte[] _Array;

	private global::System.Buffers.ArrayPool<byte> m_Pool;

	private readonly byte[] Array => _Array;

	public PooledByteArray(int minimumLength)
		: this(minimumLength, global::System.Buffers.ArrayPool<byte>.Shared)
	{
	}

	public PooledByteArray(int minimumLength, global::System.Buffers.ArrayPool<byte> pool)
	{
		byte[] array = pool?.Rent(minimumLength);
		this._Array = array;
		this.m_Pool = pool;
	}

	public void Dispose()
	{
		m_Pool?.Return(_Array);
	}

	public static implicit operator byte[](PooledByteArray value)
	{
		return value._Array;
	}
}
