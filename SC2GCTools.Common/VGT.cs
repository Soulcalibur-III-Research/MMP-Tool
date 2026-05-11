using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SC2GCTools.Common;

internal class VGT
{
	public enum Type : byte
	{
		I4 = 0,
		I8 = 1,
		IA4 = 2,
		IA8 = 3,
		RGB565 = 4,
		RGB5A3 = 5,
		RGBA8 = 6,
		C4 = 8,
		C8 = 9,
		C14X2 = 10,
		CMPR = 14,
		XFB = 15,
		UNK = 16
	}

	public enum PaletteType : byte
	{
		IA8,
		RGB565,
		RGBA5A3
	}

	public class Header
	{
		public uint Magic { get; }

		public uint Unk0 { get; }

		public uint Count { get; }

		public uint Unk1 { get; }

		public uint Offset { get; }

		public uint Size { get; }

		public long dOffset { get; set; }

		public Header()
		{
			Magic = 0u;
			Unk0 = 0u;
			Count = 0u;
			Unk1 = 0u;
			Offset = 0u;
			Size = 0u;
			dOffset = 0L;
		}

		public Header(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			Unk0 = Helper.readUInt32L(br);
			Count = Helper.readUInt32B(br);
			Unk1 = Helper.readUInt32L(br);
			Offset = Helper.readUInt32B(br);
			Size = Helper.readUInt32B(br);
			dOffset = 0L;
		}
	}

	public class PaletteHeader
	{
		public int Unk0;

		public int OffsetGR;

		public short PalCountGR;

		public short Unk1;

		public int Unk2;

		public int OffsetAB;

		public short PalCountAB;

		public short Unk3;

		public PaletteHeader()
		{
		}

		public PaletteHeader(BinaryReader br)
		{
			Unk0 = Helper.readInt32B(br);
			OffsetGR = Helper.readInt32B(br);
			PalCountGR = Helper.readInt16B(br);
			Unk1 = Helper.readInt16B(br);
			Unk2 = Helper.readInt32B(br);
			OffsetAB = Helper.readInt32B(br);
			PalCountAB = Helper.readInt16B(br);
			Unk3 = Helper.readInt16B(br);
		}
	}

	public class Entry
	{
		public uint palHeaderOffset { get; }

		public uint Unk1 { get; }

		public ushort Unk2 { get; }

		public ushort Unk3 { get; }

		public uint Unk4 { get; }

		public ushort Unk5 { get; }

		public uint Offset1 { get; }

		public ushort Unk6 { get; }

		public ushort Unk7 { get; }

		public uint Type { get; }

		public uint Unk9 { get; }

		public ushort UnkA { get; }

		public ushort UnkB { get; }

		public uint Unk11 { get; }

		public ushort Unk12 { get; }

		public ushort Unk13 { get; }

		public ushort Unk14 { get; }

		public ushort Unk15 { get; }

		public uint Offset2 { get; }

		public ushort Unk16 { get; }

		public ushort Unk17 { get; }

		public uint Unk18 { get; }

		public uint Unk19 { get; }

		public ushort Unk1A { get; }

		public ushort Unk1B { get; }

		public int dX { get; set; }

		public int dY { get; set; }

		public GX.TexFormat dType { get; set; }

		public long dOffset { get; set; }

		public int dSize { get; set; }

		public long dOffset2 { get; set; }

		public int dSize2 { get; set; }

		public int dPalIdx { get; set; }

		public Entry()
		{
			palHeaderOffset = 0u;
			Unk1 = 0u;
			Unk2 = 0;
			Unk3 = 0;
			Unk4 = 0u;
			Unk5 = 0;
			Offset1 = 0u;
			Unk6 = 0;
			Unk7 = 0;
			Type = 0u;
			Unk9 = 0u;
			UnkA = 0;
			UnkB = 0;
			Unk11 = 0u;
			Unk12 = 0;
			Unk13 = 0;
			Unk14 = 0;
			Unk15 = 0;
			Offset2 = 0u;
			Unk16 = 0;
			Unk17 = 0;
			Unk18 = 0u;
			Unk19 = 0u;
			Unk1A = 0;
			Unk1B = 0;
			dX = 0;
			dY = 0;
			dType = GX.TexFormat.I4;
			dOffset = 0L;
			dSize = 0;
			dOffset2 = 0L;
			dSize2 = 0;
			dPalIdx = 0;
		}

		public Entry(BinaryReader br)
		{
			palHeaderOffset = Helper.readUInt32B(br);
			Unk1 = Helper.readUInt32B(br);
			Unk2 = Helper.readUInt16B(br);
			Unk3 = Helper.readUInt16B(br);
			Unk4 = Helper.readUInt32B(br);
			Offset1 = Helper.readUInt32B(br);
			Unk6 = Helper.readUInt16B(br);
			Unk7 = Helper.readUInt16B(br);
			Type = Helper.readUInt32B(br);
			Unk9 = Helper.readUInt32B(br);
			UnkA = Helper.readUInt16B(br);
			UnkB = Helper.readUInt16B(br);
			Unk11 = Helper.readUInt32B(br);
			Unk12 = Helper.readUInt16B(br);
			Unk13 = Helper.readUInt16B(br);
			Unk14 = Helper.readUInt16B(br);
			Unk15 = Helper.readUInt16B(br);
			Offset2 = Helper.readUInt32B(br);
			Unk16 = Helper.readUInt16B(br);
			Unk17 = Helper.readUInt16B(br);
			Unk18 = Helper.readUInt32B(br);
			Unk19 = Helper.readUInt32B(br);
			Unk1A = Helper.readUInt16B(br);
			Unk1B = Helper.readUInt16B(br);
		}
	}

	public class Data
	{
		public ushort Color0 { get; }

		public ushort Color1 { get; }

		public byte Unk0 { get; }

		public byte Unk1 { get; }

		public byte Unk2 { get; }

		public byte Unk3 { get; }

		public Data(BinaryReader br)
		{
			Color0 = Helper.readUInt16B(br);
			Color1 = Helper.readUInt16B(br);
			Unk0 = Helper.swapByte(br);
			Unk1 = Helper.swapByte(br);
			Unk2 = Helper.swapByte(br);
			Unk3 = Helper.swapByte(br);
		}
	}

	public class Data2
	{
		public uint Data00 { get; }

		public uint Data01 { get; }

		public uint Data02 { get; }

		public uint Data03 { get; }

		public Data2(BinaryReader br)
		{
			Data00 = br.ReadUInt32();
			Data01 = br.ReadUInt32();
			Data02 = br.ReadUInt32();
			Data03 = br.ReadUInt32();
		}
	}

	public static List<Entry> vgtEntries = new List<Entry>();

	public static List<PaletteHeader> palHeaders = new List<PaletteHeader>();

	public static Header vgtHeader = new Header();

	public static int entryCount = 0;

	public static int palCount = 0;

	public static long fileOffset = 0L;

	public static long fileSize = 0L;

	public static void GetTextureType(Entry vgtEntry)
	{
		switch ((int)((vgtEntry.Unk4 >> 20) & 0xF))
		{
		case 0:
			vgtEntry.dType = GX.TexFormat.I4;
			break;
		case 1:
			vgtEntry.dType = GX.TexFormat.I8;
			break;
		case 2:
			vgtEntry.dType = GX.TexFormat.IA4;
			break;
		case 3:
			vgtEntry.dType = GX.TexFormat.IA8;
			break;
		case 4:
			vgtEntry.dType = GX.TexFormat.RGB565;
			break;
		case 5:
			vgtEntry.dType = GX.TexFormat.RGB5A3;
			break;
		case 6:
			vgtEntry.dType = GX.TexFormat.RGBA8;
			break;
		case 8:
			vgtEntry.dType = GX.TexFormat.C4;
			break;
		case 9:
			vgtEntry.dType = GX.TexFormat.C8;
			break;
		case 14:
			vgtEntry.dType = GX.TexFormat.CMPR;
			break;
		default:
			vgtEntry.dType = GX.TexFormat.UNK;
			break;
		}
	}

	public static int GetTextureSize(GX.TexFormat imgType, int x, int y)
	{
		switch (imgType)
		{
		case GX.TexFormat.I4:
		case GX.TexFormat.C4:
		case GX.TexFormat.CMPR:
			return x * y >> 1;
		case GX.TexFormat.I8:
		case GX.TexFormat.IA4:
		case GX.TexFormat.C8:
			return x * y;
		case GX.TexFormat.IA8:
		case GX.TexFormat.RGB565:
		case GX.TexFormat.RGB5A3:
		case GX.TexFormat.C14X2:
			return x * y << 1;
		case GX.TexFormat.RGBA8:
			return x * y << 2;
		default:
			return 0;
		}
	}

	public static uint GetTextures(FileStream fs, BinaryReader br, ListBox lb, long Offset)
	{
		fs.Seek(Offset, SeekOrigin.Begin);
		vgtHeader = new Header(br);
		fileOffset = Offset;
		if (vgtHeader.Unk0 != 4)
		{
			return vgtHeader.Unk0;
		}
		vgtEntries.Clear();
		palHeaders.Clear();
		lb.Items.Clear();
		entryCount = 0;
		palCount = 0;
		lb.BeginUpdate();
		int num = (int)Offset;
		for (int i = 0; i < vgtHeader.Count; i++)
		{
			Entry entry = new Entry(br);
			num = (int)fs.Position;
			if (entry.palHeaderOffset != 0)
			{
				fs.Seek(entry.palHeaderOffset + Offset, SeekOrigin.Begin);
				PaletteHeader item = new PaletteHeader(br);
				palHeaders.Add(item);
				entry.dPalIdx = palCount;
				palCount++;
			}
			_ = entry.Unk4;
			int num2 = (int)((entry.Unk4 & 0x3FF) + 1);
			int num3 = (int)(((entry.Unk4 >> 10) & 0x3FF) + 1);
			GetTextureType(entry);
			string text = $"{entry.dType}";
			entry.dX = num2;
			entry.dY = num3;
			entry.dOffset = entry.Offset1 + Offset;
			entry.dOffset2 = entry.Offset2 + Offset;
			entry.dSize = GetTextureSize(entry.dType, num2, num3);
			string text2 = $"[{num2}x{num3}]";
			vgtEntries.Add(entry);
			entryCount++;
			lb.Items.Add("T" + i + "-" + text + "-" + text2);
			fs.Seek(num, SeekOrigin.Begin);
		}
		lb.EndUpdate();
		return vgtHeader.Unk0;
	}

	public static void Load(string fileName, ListBox lb, bool isVMG)
	{
		using FileStream fileStream = new FileStream(fileName, FileMode.Open);
		using BinaryReader br = new BinaryReader(fileStream);
		long offset = 0L;
		if (isVMG)
		{
			fileStream.Seek(0L, SeekOrigin.Begin);
			VMG.vmgHeader = new VMG.Header(br);
			offset = (VMG.vgtOffset = VMG.vmgHeader.VGTOffset);
		}
		uint textures = GetTextures(fileStream, br, lb, offset);
		if (textures != 4)
		{
			MessageBox.Show($"VGT type {textures} not supported!");
		}
	}
}
