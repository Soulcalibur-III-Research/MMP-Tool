using System.Collections.Generic;
using System.IO;

namespace SC2GCTools.Common;

internal class VTB
{
	public class Header
	{
		public uint Magic;

		public int Size;

		public ushort Unk0;

		public ushort Unk1;

		public byte Unk2;

		public byte Unk3;

		public ushort Unk4;

		public int Unk5;

		public int Count;

		public int Unk7;

		public int Unk8;

		public Header()
		{
			Magic = 1987338752u;
		}

		public Header(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			Size = br.ReadInt32();
			Unk0 = br.ReadUInt16();
			Unk1 = br.ReadUInt16();
			Unk2 = br.ReadByte();
			Unk3 = br.ReadByte();
			Unk4 = br.ReadUInt16();
			Unk5 = br.ReadInt32();
			Count = br.ReadInt32();
			Unk7 = br.ReadInt32();
			Unk8 = br.ReadInt32();
		}
	}

	public class Entry
	{
		public int Unk0;

		public List<Effect> Sfx;

		public Entry()
		{
		}

		public Entry(BinaryReader br)
		{
			Unk0 = br.ReadInt32();
			Sfx = new List<Effect>();
			Effect effect = new Effect();
			while (true)
			{
				effect = new Effect(br);
				if (effect.Frame != -1)
				{
					Sfx.Add(effect);
					continue;
				}
				break;
			}
		}
	}

	public class Effect
	{
		public short Frame;

		public short Bank;

		public short Idx;

		public short Pad;

		public Effect()
		{
		}

		public Effect(BinaryReader br)
		{
			Frame = br.ReadInt16();
			Bank = br.ReadInt16();
			Idx = br.ReadInt16();
			Pad = br.ReadInt16();
		}
	}

	public static Header header;

	public static List<Entry> entries;

	public static bool Load(string FileName)
	{
		using (FileStream fileStream = new FileStream(FileName, FileMode.Open))
		{
			using BinaryReader br = new BinaryReader(fileStream);
			header = new Header(br);
			if (header.Magic != 1987338752)
			{
				return false;
			}
			int num = header.Unk8 * 8 + 32;
			fileStream.Seek(num, SeekOrigin.Begin);
			entries = new List<Entry>();
			for (int i = 0; i < header.Count; i++)
			{
				int num2 = num + i * 132;
				fileStream.Seek(num2, SeekOrigin.Begin);
				Entry item = new Entry(br);
				entries.Add(item);
			}
		}
		return true;
	}

	public static bool Save(string FileName)
	{
		using (FileStream fileStream = new FileStream(FileName, FileMode.Open))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			int count = entries.Count;
			int num = header.Unk8 * 8 + 32;
			fileStream.Seek(num, SeekOrigin.Begin);
			for (int i = 0; i < count; i++)
			{
				int count2 = entries[i].Sfx.Count;
				int num2 = num + i * 132 + 4;
				fileStream.Seek(num2, SeekOrigin.Begin);
				for (int j = 0; j < count2; j++)
				{
					short frame = entries[i].Sfx[j].Frame;
					short bank = entries[i].Sfx[j].Bank;
					short idx = entries[i].Sfx[j].Idx;
					binaryWriter.Write(frame);
					binaryWriter.Write(bank);
					binaryWriter.Write(idx);
					binaryWriter.Write((short)0);
				}
				binaryWriter.Write((short)(-1));
				binaryWriter.Write((short)0);
				binaryWriter.Write((short)0);
				binaryWriter.Write((short)0);
			}
		}
		return true;
	}
}
