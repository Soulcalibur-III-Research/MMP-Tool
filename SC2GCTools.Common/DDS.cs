using System.IO;

namespace SC2GCTools.Common;

internal class DDS
{
	public class ColorCaps
	{
		public uint Size;

		public uint Flags;

		public char[] FourCC = new char[4];

		public uint BitCountRGB;

		public uint BitMaskR;

		public uint BitMaskG;

		public uint BitMaskB;

		public uint BitMaskA;
	}

	public class Header
	{
		public char[] Type = new char[4];

		public uint Size;

		public uint Flags;

		public uint Height;

		public uint Width;

		public uint LinearSize;

		public uint Depth;

		public uint NumMips;

		public uint[] Unused = new uint[11];

		public ColorCaps ColorCaps = new ColorCaps();

		public uint Caps;

		public uint[] Unused2 = new uint[4];

		public Header(int w, int h, int numMips)
		{
			Type = "DDS ".ToCharArray();
			Size = 124u;
			Flags = 135175u;
			Width = (uint)w;
			Height = (uint)h;
			NumMips = (uint)numMips;
			ColorCaps.Size = 32u;
			Caps = 4198400u;
		}
	}

	public static void GetPaletteFormat(ref ColorCaps cc, GX.TexPalette paletteFormat)
	{
		switch (paletteFormat)
		{
		case GX.TexPalette.IA8:
			GetBufferSize(GX.TexFormat.IA8, 0, 0, GX.TexPalette.IA8, ref cc);
			break;
		case GX.TexPalette.RGB565:
			GetBufferSize(GX.TexFormat.RGB565, 0, 0, GX.TexPalette.IA8, ref cc);
			break;
		case GX.TexPalette.RGB5A3:
			GetBufferSize(GX.TexFormat.RGB5A3, 0, 0, GX.TexPalette.IA8, ref cc);
			break;
		}
	}

	public static int GetBufferSize(GX.TexFormat format, int w, int h, GX.TexPalette paletteFormat, ref ColorCaps cc)
	{
		int num = w + (8 - w % 8) % 8;
		int num2 = w + (4 - w % 4) % 4;
		int num3 = h + (8 - h % 8) % 8;
		int num4 = h + (4 - h % 4) % 4;
		switch (format)
		{
		case GX.TexFormat.I4:
			cc.Flags = 131072u;
			cc.BitCountRGB = 8u;
			cc.BitMaskR = 255u;
			return num * num3 >> 1;
		case GX.TexFormat.I8:
			cc.Flags = 131072u;
			cc.BitCountRGB = 8u;
			cc.BitMaskR = 255u;
			return num * num4;
		case GX.TexFormat.IA4:
			cc.Flags = 131073u;
			cc.BitCountRGB = 8u;
			cc.BitMaskR = 15u;
			cc.BitMaskA = 240u;
			return num * num4;
		case GX.TexFormat.IA8:
			cc.Flags = 131073u;
			cc.BitCountRGB = 16u;
			cc.BitMaskR = 255u;
			cc.BitMaskA = 65280u;
			return num2 * num4 << 1;
		case GX.TexFormat.RGB565:
			cc.Flags = 64u;
			cc.BitCountRGB = 16u;
			cc.BitMaskR = 63488u;
			cc.BitMaskG = 2016u;
			cc.BitMaskB = 31u;
			return num2 * num4 << 1;
		case GX.TexFormat.RGB5A3:
			cc.Flags = 65u;
			cc.BitCountRGB = 32u;
			cc.BitMaskR = 16711680u;
			cc.BitMaskG = 65280u;
			cc.BitMaskB = 255u;
			cc.BitMaskA = 4278190080u;
			return num2 * num4 << 1;
		case GX.TexFormat.RGBA8:
			cc.Flags = 65u;
			cc.BitCountRGB = 32u;
			cc.BitMaskR = 16711680u;
			cc.BitMaskG = 65280u;
			cc.BitMaskB = 255u;
			cc.BitMaskA = 4278190080u;
			return num2 * num4 << 2;
		case GX.TexFormat.C4:
			GetPaletteFormat(ref cc, paletteFormat);
			return num * num3 >> 1;
		case GX.TexFormat.C8:
			GetPaletteFormat(ref cc, paletteFormat);
			return num * num4;
		case GX.TexFormat.C14X2:
			GetPaletteFormat(ref cc, paletteFormat);
			return num2 * num4 << 1;
		case GX.TexFormat.CMPR:
			cc.Flags = 4u;
			cc.FourCC = "DXT1".ToCharArray();
			return num2 * num4 >> 1;
		default:
			return -1;
		}
	}

	public static void WriteColorCaps(BinaryWriter bw, ColorCaps cc)
	{
		bw.Write(cc.Size);
		bw.Write(cc.Flags);
		bw.Write(cc.FourCC);
		bw.Write(cc.BitCountRGB);
		bw.Write(cc.BitMaskR);
		bw.Write(cc.BitMaskG);
		bw.Write(cc.BitMaskB);
		bw.Write(cc.BitMaskA);
	}

	public static void WriteHeader(BinaryWriter bw, Header ddsHead)
	{
		bw.Write(ddsHead.Type);
		bw.Write(ddsHead.Size);
		bw.Write(ddsHead.Flags);
		bw.Write(ddsHead.Height);
		bw.Write(ddsHead.Width);
		bw.Write(ddsHead.LinearSize);
		bw.Write(ddsHead.Depth);
		bw.Write(ddsHead.NumMips);
		for (int i = 0; i < 11; i++)
		{
			bw.Write(ddsHead.Unused[i]);
		}
		WriteColorCaps(bw, ddsHead.ColorCaps);
		bw.Write(ddsHead.Caps);
		for (int j = 0; j < 4; j++)
		{
			bw.Write(ddsHead.Unused2[j]);
		}
	}

	public static void MergePalette(ref byte[] plt, byte[] paletteGR, byte[] paletteAB)
	{
	}

	public static void WriteData(BinaryWriter bw, GX.TexFormat format, int w, int h, byte[] src, int size, byte[] palette, byte[] palette2, GX.TexPalette paletteFormat)
	{
		int num = size;
		switch (format)
		{
		case GX.TexFormat.I4:
			num *= 2;
			break;
		case GX.TexFormat.RGB5A3:
			num *= 2;
			break;
		case GX.TexFormat.C4:
			num *= 2;
			break;
		}
		byte[] Dest = new byte[num];
		_ = new byte[num];
		_ = new byte[palette.Length << 1];
		switch (format)
		{
		case GX.TexFormat.I4:
			Texture.Fix8x8Expand(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.I8:
		case GX.TexFormat.IA4:
			Texture.Fix8x4(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.IA8:
		case GX.TexFormat.RGB565:
			Texture.Fix4x4(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.RGB5A3:
			Texture.FixRGB5A3(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.RGBA8:
			Texture.FixRGBA8(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.C4:
			Dest = new byte[num << 1];
			Texture.Fix8x8NoExpand(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.C8:
			Dest = new byte[num << 1];
			Texture.Fix8x4Expand(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.C14X2:
			Dest = new byte[num << 1];
			Texture.Fix4x4(ref Dest, src, 0, w, h);
			break;
		case GX.TexFormat.CMPR:
			Texture.FixS3TC1(ref Dest, src, 0, w, h);
			break;
		}
		bw.Write(Dest);
	}

	public static void SaveTexture(string dstFilename, string srcFilename, Header ddsHead, int size, int texOffset, int palCount, int grOffset, int abOffset, VGT.Entry vgtEntry, GX.TexPalette paletteFormat)
	{
		using FileStream output = new FileStream(dstFilename, FileMode.Create);
		using BinaryWriter bw = new BinaryWriter(output);
		WriteHeader(bw, ddsHead);
		using FileStream fileStream = new FileStream(srcFilename, FileMode.Open);
		using BinaryReader binaryReader = new BinaryReader(fileStream);
		byte[] palette = new byte[16];
		byte[] palette2 = new byte[16];
		if (palCount != 0)
		{
			fileStream.Seek(grOffset, SeekOrigin.Begin);
			palette = binaryReader.ReadBytes(palCount << 1);
			fileStream.Seek(abOffset, SeekOrigin.Begin);
			palette2 = binaryReader.ReadBytes(palCount << 1);
		}
		fileStream.Seek(texOffset, SeekOrigin.Begin);
		int num = 0;
		for (int i = 0; i < ddsHead.NumMips; i++)
		{
			byte[] src = binaryReader.ReadBytes(size >> num);
			WriteData(bw, vgtEntry.dType, vgtEntry.dX >> num, vgtEntry.dY >> num, src, size >> num, palette, palette2, paletteFormat);
		}
	}
}
