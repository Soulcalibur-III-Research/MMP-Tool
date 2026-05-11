using System.Collections.Generic;
using System.IO;

namespace SC2GCTools.Common;

public class MMX
{
	public class Header
	{
		public uint Magic;

		public int Size;

		public byte Unk1;

		public byte Unk2;

		public ushort Unk3;

		public byte[] Pad0;

		public uint Unk5;

		public int EntryCount;

		public Header(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			Size = br.ReadInt32();
			Unk1 = br.ReadByte();
			Unk2 = br.ReadByte();
			Unk3 = br.ReadUInt16();
			Pad0 = br.ReadBytes(4);
			Unk5 = br.ReadUInt32();
			EntryCount = br.ReadInt32();
		}
	}

	public class Entry
	{
		public int HeaderOffset;

		public int HeaderSize;

		public int DataOffset;

		public int DataSize;

		public XHDpHeader xhdpHeader;

		public List<XHDpEntry> xhdpEntries;

		public int Idx;

		public Entry(BinaryReader br)
		{
			HeaderOffset = br.ReadInt32();
			HeaderSize = br.ReadInt32();
			DataOffset = br.ReadInt32();
			DataSize = br.ReadInt32();
			xhdpEntries = new List<XHDpEntry>();
		}
	}

	public class XHDpHeader
	{
		public uint Magic;

		public byte[] U0;

		public ushort EntryCount;

		public ushort Unk1;

		public int DataSize;

		public int EntryHeadersOffset;

		public int EntryHeadersSize;

		public int WavHeaderOffset;

		public int WavHeadersSize;

		public XHDpHeader(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			U0 = br.ReadBytes(4);
			EntryCount = br.ReadUInt16();
			Unk1 = br.ReadUInt16();
			DataSize = br.ReadInt32();
			EntryHeadersOffset = br.ReadInt32();
			EntryHeadersSize = br.ReadInt32();
			WavHeaderOffset = br.ReadInt32();
			WavHeadersSize = br.ReadInt32();
		}
	}

	public class XHDpEntry
	{
		public byte[] U0;

		public int eHOffset;

		public int dHOffset;

		public int dOffset;

		public int dSize;

		public string Name;

		public int mmxIdx;

		public int xhdpIdx;

		public XHDpEntry(BinaryReader br)
		{
			U0 = br.ReadBytes(88);
		}
	}
}
