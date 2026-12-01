using System.Linq;

namespace CSUtilities.Converters;

#if PUBLIC

public
#else
	internal
#endif
	class InverseConverter : IEndianConverter
{
	public byte[] GetBytes(char value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(short value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(ushort value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(int value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(uint value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(long value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(ulong value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(double value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes(float value)
	{
		byte[] bytes = System.BitConverter.GetBytes(value);
		return fullInverse(bytes);
	}

	public byte[] GetBytes<T>(T value)
		where T : struct
	{
		switch (value)
		{
			case char c:
				return this.GetBytes(c);
			case short s:
				return this.GetBytes(s);
			case ushort us:
				return this.GetBytes(us);
			case int i:
				return this.GetBytes(i);
			case uint ui:
				return this.GetBytes(ui);
			case long l:
				return this.GetBytes(l);
			case ulong ul:
				return this.GetBytes(ul);
			case double d:
				return this.GetBytes(d);
			case float f:
				return this.GetBytes(f);
			default:
				throw new System.NotSupportedException($"type {typeof(T).FullName} not supported");
		}
	}

	public char ToChar(byte[] arr) => System.BitConverter.ToChar(fullInverse(arr), 0);

	public char ToChar(byte[] arr, int offset) => System.BitConverter.ToChar(fullInverse(arr), offset);

	public double ToDouble(byte[] arr) => System.BitConverter.ToDouble(fullInverse(arr), 0);

	public double ToDouble(byte[] arr, int offset) => System.BitConverter.ToDouble(fullInverse(arr), offset);

	public short ToInt16(byte[] arr) => System.BitConverter.ToInt16(fullInverse(arr), 0);

	public short ToInt16(byte[] arr, int offset) => System.BitConverter.ToInt16(fullInverse(arr), offset);

	public int ToInt32(byte[] arr) => System.BitConverter.ToInt32(fullInverse(arr), 0);

	public int ToInt32(byte[] arr, int offset) => System.BitConverter.ToInt32(fullInverse(arr), offset);

	public long ToInt64(byte[] arr) => System.BitConverter.ToInt64(fullInverse(arr), 0);

	public long ToInt64(byte[] arr, int offset) => System.BitConverter.ToInt64(fullInverse(arr), offset);

	public float ToSingle(byte[] arr) => System.BitConverter.ToSingle(fullInverse(arr), 0);

	public float ToSingle(byte[] arr, int offset) => System.BitConverter.ToSingle(fullInverse(arr), offset);

	public ushort ToUInt16(byte[] arr) => System.BitConverter.ToUInt16(fullInverse(arr), 0);

	public ushort ToUInt16(byte[] arr, int offset) => System.BitConverter.ToUInt16(fullInverse(arr), offset);

	public uint ToUInt32(byte[] arr) => System.BitConverter.ToUInt32(fullInverse(arr), 0);

	public uint ToUInt32(byte[] arr, int offset) => System.BitConverter.ToUInt32(fullInverse(arr), offset);

	public ulong ToUInt64(byte[] arr) => System.BitConverter.ToUInt64(fullInverse(arr), 0);

	public ulong ToUInt64(byte[] arr, int offset) => System.BitConverter.ToUInt64(fullInverse(arr), offset);

	private static byte[] fullInverse(byte[] arr)
	{
		return arr.Reverse().ToArray();
	}
}