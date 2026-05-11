using System;

namespace SC2GCTools.Common;

internal class Helpers
{
	public static void Swap(ref byte V1, ref byte V2)
	{
		byte b = V1;
		V1 = V2;
		V2 = b;
	}

	public static void Swap(ref int V1, ref int V2)
	{
		int num = V1;
		V1 = V2;
		V2 = num;
	}

	public static byte Read8(byte[] Data, int Offset)
	{
		return Buffer.GetByte(Data, Offset);
	}

	public static ushort Read16(byte[] Data, int Offset)
	{
		return (ushort)((Buffer.GetByte(Data, Offset) << 8) | Buffer.GetByte(Data, Offset + 1));
	}

	public static uint Read32(byte[] Data, int Offset)
	{
		return (uint)((Buffer.GetByte(Data, Offset) << 24) | (Buffer.GetByte(Data, Offset + 1) << 16) | (Buffer.GetByte(Data, Offset + 2) << 8) | Buffer.GetByte(Data, Offset + 3));
	}

	public static ushort Read16Swap(byte[] Data, int Offset)
	{
		return (ushort)((Buffer.GetByte(Data, Offset + 1) << 8) | Buffer.GetByte(Data, Offset));
	}

	public static uint Read32Swap(byte[] Data, int Offset)
	{
		return (uint)((Buffer.GetByte(Data, Offset + 3) << 24) | (Buffer.GetByte(Data, Offset + 2) << 16) | (Buffer.GetByte(Data, Offset + 1) << 8) | Buffer.GetByte(Data, Offset));
	}
}
