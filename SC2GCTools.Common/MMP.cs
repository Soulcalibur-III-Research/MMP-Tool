using System.Collections.Generic;
using System.IO;

namespace SC2GCTools.Common;

public class MMP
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

		public Header()
		{
		}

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

		public PHDpHeader phdpHeader;

		public List<PHDpEntry> phdpEntries;

		public int Idx;

		public Entry(BinaryReader br)
		{
			HeaderOffset = br.ReadInt32();
			HeaderSize = br.ReadInt32();
			DataOffset = br.ReadInt32();
			DataSize = br.ReadInt32();
			phdpEntries = new List<PHDpEntry>();
		}
	}

	public class PHDpHeader
	{
		public uint Magic;

		public byte[] U0;

		public ushort EntryCount;

		public ushort Unk1;

		public int DataSize;

		public List<PHDpEntry> Entries = new List<PHDpEntry>();

		public PHDpHeader(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			U0 = br.ReadBytes(4);
			EntryCount = br.ReadUInt16();
			Unk1 = br.ReadUInt16();
			DataSize = br.ReadInt32();
		}
	}

	public class PHDpEntry
	{
		public byte[] U0;

		public int Rate;

		public byte[] U1;

		public int Size;

		public int Offset;

		public byte[] U2;

		public int eHOffset;

		public int dHOffset;

		public int dOffset;

		public int dSize;

		public string Name;

		public int mmpIdx;

		public int phdpIdx;

		public PHDpEntry(BinaryReader br)
		{
			U0 = br.ReadBytes(24);
			Rate = br.ReadInt32();
			U1 = br.ReadBytes(28);
			Size = br.ReadInt32();
			Offset = br.ReadInt32();
			U2 = br.ReadBytes(16);
		}
	}
}
