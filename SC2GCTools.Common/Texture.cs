using System;

namespace SC2GCTools.Common;

internal class Texture
{
	public static void R5G6B5ToRGBA8(ushort SrcPixel, ref byte[] Dest, int Offset)
	{
		byte b = (byte)((SrcPixel & 0xF100) >> 11);
		byte b2 = (byte)((SrcPixel & 0x7E0) >> 5);
		byte b3 = (byte)(SrcPixel & 0x1F);
		b = (byte)((b << 3) | (b >> 2));
		b2 = (byte)((b2 << 2) | (b2 >> 4));
		b3 = (byte)((b3 << 3) | (b3 >> 2));
		Dest[Offset] = b;
		Dest[Offset + 1] = b2;
		Dest[Offset + 2] = b3;
		Dest[Offset + 3] = byte.MaxValue;
	}

	public static void GRBA8ToRGBA8(ushort SrcPixel, ushort SrcPixel2, ref byte[] Dest, int Offset)
	{
		byte b = (byte)(SrcPixel & 0xFF);
		byte b2 = (byte)((SrcPixel & 0xFF00) >> 8);
		byte b3 = (byte)(SrcPixel2 & 0xFF);
		byte b4 = (byte)((SrcPixel2 & 0xFF00) >> 8);
		Dest[Offset] = b;
		Dest[Offset + 1] = b2;
		Dest[Offset + 2] = b3;
		Dest[Offset + 3] = b4;
	}

	public static void RGB5A3ToRGBA8(ushort SrcPixel, ref byte[] Dest, int Offset)
	{
		byte b;
		byte b2;
		byte b3;
		byte b4;
		if ((SrcPixel & 0x8000) == 32768)
		{
			b = byte.MaxValue;
			b2 = (byte)((SrcPixel & 0x7C00) >> 10);
			b2 = (byte)((b2 << 3) | (b2 >> 2));
			b3 = (byte)((SrcPixel & 0x3E0) >> 5);
			b3 = (byte)((b3 << 3) | (b3 >> 2));
			b4 = (byte)(SrcPixel & 0x1F);
			b4 = (byte)((b4 << 3) | (b4 >> 2));
		}
		else
		{
			b = (byte)((SrcPixel & 0x7000) >> 12);
			b = (byte)((b << 5) | (b << 2) | (b >> 1));
			b2 = (byte)((SrcPixel & 0xF00) >> 8);
			b2 = (byte)((b2 << 4) | b2);
			b3 = (byte)((SrcPixel & 0xF0) >> 4);
			b3 = (byte)((b3 << 4) | b3);
			b4 = (byte)(SrcPixel & 0xF);
			b4 = (byte)((b4 << 4) | b4);
		}
		Dest[Offset] = b2;
		Dest[Offset + 1] = b3;
		Dest[Offset + 2] = b4;
		Dest[Offset + 3] = b;
	}

	public static void Fix4x4(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 4)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 4)
					{
						if (j + num < Width && i + k < Height)
						{
							int num2 = 2 * (Width * (i + k) + j + num);
							Dest[num2] = Src[S + 1];
							Dest[num2 + 1] = Src[S];
						}
						num++;
						S += 2;
					}
				}
			}
		}
	}

	public static void Fix8x4(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 8)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 8)
					{
						if (j + num < Width && i + k < Height)
						{
							Dest[Width * (i + k) + j + num] = Src[S];
						}
						num++;
						S++;
					}
				}
			}
		}
	}

	public static void Fix8x4Expand(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 8)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 8)
					{
						if (j + num < Width && i + k < Height)
						{
							byte b = (byte)(Src[S] & 0xF);
							b |= (byte)(b << 4);
							byte b2 = (byte)(Src[S] & 0xF0);
							b2 |= (byte)(b2 >> 4);
							Dest[2 * (Width * (i + k) + j + num)] = b;
							Dest[2 * (Width * (i + k) + j + num) + 1] = b2;
						}
						num++;
						S++;
					}
				}
			}
		}
	}

	public static void Fix8x8Expand(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 8)
		{
			for (int j = 0; j < Width; j += 8)
			{
				for (int k = 0; k < 8; k++)
				{
					int num = 0;
					while (num < 8)
					{
						if (j + num < Width && i + k < Height)
						{
							byte b = (byte)(Src[S] & 0xF0);
							Dest[Width * (i + k) + j + num] = (byte)(b | (b >> 4));
							b = (byte)(Src[S] & 0xF);
							Dest[Width * (i + k) + j + num + 1] = (byte)((b << 4) | b);
						}
						num += 2;
						S++;
					}
				}
			}
		}
	}

	public static void Fix8x8NoExpand(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 8)
		{
			for (int j = 0; j < Width; j += 8)
			{
				for (int k = 0; k < 8; k++)
				{
					int num = 0;
					while (num < 8)
					{
						if (j + num < Width && i + k < Height)
						{
							byte b = (byte)(Src[S] & 0xF0);
							Dest[Width * (i + k) + j + num] = (byte)(b >> 4);
							b = (byte)(Src[S] & 0xF);
							Dest[Width * (i + k) + j + num + 1] = b;
						}
						num += 2;
						S++;
					}
				}
			}
		}
	}

	public static void FixRGB5A3(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 4)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 4)
					{
						if (j + num < Width && i + k < Height)
						{
							RGB5A3ToRGBA8(Helpers.Read16(Src, S), ref Dest, 4 * (Width * (i + k) + j + num));
						}
						num++;
						S += 2;
					}
				}
			}
		}
	}

	public static void FixR5G6B5(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 4)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 4)
					{
						if (j + num < Width && i + k < Height)
						{
							R5G6B5ToRGBA8(Helpers.Read16(Src, S), ref Dest, 4 * (Width * (i + k) + j + num));
						}
						num++;
						S += 2;
					}
				}
			}
		}
	}

	public static void FixRGBA8(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height; i += 4)
		{
			for (int j = 0; j < Width; j += 4)
			{
				for (int k = 0; k < 4; k++)
				{
					int num = 0;
					while (num < 4)
					{
						if (j + num < Width && i + k < Height)
						{
							uint num2 = (uint)(4 * (Width * (i + k) + j + num));
							Dest[num2] = Src[S + 1];
							Dest[num2 + 3] = Src[S];
						}
						num++;
						S += 2;
					}
				}
				for (int k = 0; k < 4; k++)
				{
					int num3 = 0;
					while (num3 < 4)
					{
						if (j + num3 < Width && i + k < Height)
						{
							uint num4 = (uint)(4 * (Width * (i + k) + j + num3));
							Dest[num4 + 1] = Src[S];
							Dest[num4 + 2] = Src[S + 1];
						}
						num3++;
						S += 2;
					}
				}
			}
		}
	}

	public static byte S3TC1ReverseByte(byte B)
	{
		byte num = (byte)(B & 3);
		byte b = (byte)(B & 0xC);
		byte b2 = (byte)(B & 0x30);
		byte b3 = (byte)(B & 0xC0);
		return (byte)((num << 6) | (b << 2) | (b2 >> 2) | (b3 >> 6));
	}

	public static void FixS3TC1(ref byte[] Dest, byte[] Src, int S, int Width, int Height)
	{
		for (int i = 0; i < Height / 4; i += 2)
		{
			for (int j = 0; j < Width / 4; j += 2)
			{
				for (int k = 0; k < 2; k++)
				{
					int num = 0;
					while (num < 2)
					{
						if (4 * (j + num) < Width && 4 * (i + k) < Height)
						{
							Buffer.BlockCopy(Src, S, Dest, 8 * ((i + k) * Width / 4 + j + num), 8);
						}
						num++;
						S += 8;
					}
				}
			}
		}
		for (int l = 0; l < Width * Height / 2; l += 8)
		{
			Helpers.Swap(ref Dest[l], ref Dest[l + 1]);
			Helpers.Swap(ref Dest[l + 2], ref Dest[l + 3]);
			Dest[l + 4] = S3TC1ReverseByte(Dest[l + 4]);
			Dest[l + 5] = S3TC1ReverseByte(Dest[l + 5]);
			Dest[l + 6] = S3TC1ReverseByte(Dest[l + 6]);
			Dest[l + 7] = S3TC1ReverseByte(Dest[l + 7]);
		}
	}

	public static void DecompressDXT1(ref byte[] Dest, byte[] Src, int Width, int Height)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (num2 = 0; num2 < Height; num2 += 4)
		{
			for (num3 = 0; num3 < Width; num3 += 4)
			{
				ushort num6 = Helpers.Read16Swap(Src, num);
				ushort num7 = Helpers.Read16Swap(Src, num + 2);
				uint num8 = Helpers.Read32Swap(Src, num + 4);
				num += 8;
				byte[][] array = new byte[4][];
				for (int i = 0; i < 4; i++)
				{
					array[i] = new byte[4];
				}
				R5G6B5ToRGBA8(num6, ref array[0], 0);
				R5G6B5ToRGBA8(num7, ref array[1], 0);
				if (num6 > num7)
				{
					array[2][0] = (byte)((2 * array[0][0] + array[1][0] + 1) / 3);
					array[2][1] = (byte)((2 * array[0][1] + array[1][1] + 1) / 3);
					array[2][2] = (byte)((2 * array[0][2] + array[1][2] + 1) / 3);
					array[2][3] = byte.MaxValue;
					array[3][0] = (byte)((array[0][0] + 2 * array[1][0] + 1) / 3);
					array[3][1] = (byte)((array[0][1] + 2 * array[1][1] + 1) / 3);
					array[3][2] = (byte)((array[0][2] + 2 * array[1][2] + 1) / 3);
					array[3][3] = byte.MaxValue;
				}
				else
				{
					array[2][0] = (byte)((array[0][0] + array[1][0] + 1) / 2);
					array[2][1] = (byte)((array[0][1] + array[1][1] + 1) / 2);
					array[2][2] = (byte)((array[0][2] + array[1][2] + 1) / 2);
					array[2][3] = byte.MaxValue;
					array[3][0] = (byte)((array[0][0] + 2 * array[1][0] + 1) / 3);
					array[3][1] = (byte)((array[0][1] + 2 * array[1][1] + 1) / 3);
					array[3][2] = (byte)((array[0][2] + 2 * array[1][2] + 1) / 3);
					array[3][3] = 0;
				}
				for (num4 = 0; num4 < 4; num4++)
				{
					for (num5 = 0; num5 < 4; num5++)
					{
						if (num3 + num5 < Width && num2 + num4 < Height)
						{
							int num9 = 4 * ((num2 + num4) * Width + num3 + num5);
							int num10 = (int)(num8 & 3);
							Dest[num9] = array[num10][0];
							Dest[num9 + 1] = array[num10][1];
							Dest[num9 + 2] = array[num10][2];
							Dest[num9 + 3] = array[num10][3];
						}
						num8 >>= 2;
					}
				}
			}
		}
	}

	public static void unpackPixel(int Index, ref byte[] Dest, int Address, byte[] Palette, byte PaletteFormat)
	{
		switch (PaletteFormat)
		{
		case 0:
			Dest[0] = Palette[2 * Index + 1];
			Dest[1] = Palette[2 * Index];
			break;
		case 1:
			R5G6B5ToRGBA8(Helpers.Read16(Palette, 2 * Index), ref Dest, Address);
			break;
		case 2:
			RGB5A3ToRGBA8(Helpers.Read16(Palette, 2 * Index), ref Dest, Address);
			break;
		}
	}

	public static void unpackPixel2(int Index, ref byte[] Dest, int Address, byte[] Palette, byte[] Palette2, byte PaletteFormat)
	{
		if (PaletteFormat == 1)
		{
			GRBA8ToRGBA8(Helpers.Read16(Palette, 2 * Index), Helpers.Read16(Palette2, 2 * Index), ref Dest, Address);
		}
	}

	public static void unpack8(ref byte[] dst, byte[] src, int w, int h, byte[] palette, byte paletteFormat)
	{
		int num = 0;
		int num2 = ((paletteFormat == 0) ? 2 : 4);
		for (int i = 0; i < h; i++)
		{
			int num3 = 0;
			while (num3 < w)
			{
				unpackPixel(src[i * w + num3], ref dst, num, palette, paletteFormat);
				num3++;
				num += num2;
			}
		}
	}

	public static void unpack(ref byte[] dst, byte[] src, int w, int h, byte[] palette, byte[] palette2, byte paletteFormat)
	{
		int num = 0;
		int num2 = 2;
		for (int i = 0; i < h; i++)
		{
			int num3 = 0;
			while (num3 < w)
			{
				unpackPixel2(src[i * w + num3], ref dst, num, palette, palette2, paletteFormat);
				num3++;
				num += num2;
			}
		}
	}
}
