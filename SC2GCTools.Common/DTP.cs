using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SC2GCTools.Common;

internal class DTP
{
	public enum Type : ushort
	{
		Null,
		Olk,
		Pkg,
		Dtp,
		Vgt,
		Vpt,
		Vxt,
		Vmg,
		Vmx,
		Vmp,
		Mmg,
		Mmp,
		Mmx,
		Lpb,
		Vtb,
		Mot,
		Par,
		Unk
	}

	public class Entry
	{
		public string Name { get; set; }

		public uint Offset { get; set; }

		public uint Size { get; set; }

		public Type Type { get; set; }

		public Entry()
		{
			Name = "*";
			Offset = 0u;
			Size = 0u;
			Type = Type.Unk;
		}

		public Entry(string name, uint offset, uint size, Type type)
		{
			Name = name;
			Offset = offset;
			Size = size;
			Type = type;
		}
	}

	public static Helper.Endian endian = Helper.Endian.Little;

	public static bool bFileOpened = false;

	public static int count;

	public static List<Entry> fileEntries = new List<Entry>();

	public static void Load(FileStream fs, BinaryReader br, TreeView tv)
	{
		bFileOpened = false;
		tv.Nodes.Clear();
		fileEntries.Clear();
		tv.BeginUpdate();
		Read(fs, br, tv);
		tv.EndUpdate();
		bFileOpened = true;
	}

	private static void Read(FileStream fs, BinaryReader br, TreeView tv)
	{
		new TreeNode("*");
		uint num = 0u;
		uint fHeader = 0u;
		uint fHeader2 = 0u;
		uint num2 = 0u;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		fs.Seek(0L, SeekOrigin.End);
		num2 = (uint)fs.Position;
		fs.Seek(0L, SeekOrigin.Begin);
		count = br.ReadByte();
		if (count == 0)
		{
			fs.Seek(3L, SeekOrigin.Begin);
			count = br.ReadByte();
			if (count == 0)
			{
				MessageBox.Show("DTP has no files!");
				return;
			}
			endian = Helper.Endian.Big;
		}
		else
		{
			endian = Helper.Endian.Little;
		}
		int num6 = 4 + count * 4;
		fs.Seek(num6, SeekOrigin.Begin);
		if (Helper.readInt32(br, endian) != fs.Length)
		{
			MessageBox.Show("Not a DTP File!");
			return;
		}
		fs.Seek(4L, SeekOrigin.Begin);
		for (int i = 0; i < count; i++)
		{
			string text = "*";
			Entry entry = new Entry();
			long offset = fs.Position - 4;
			long offset2 = fs.Position + 4;
			_ = fs.Position;
			if (i != 0)
			{
				fs.Seek(offset, SeekOrigin.Begin);
				num4 = Helper.readUInt32(br, endian);
			}
			else
			{
				num4 = 0L;
			}
			num3 = Helper.readUInt32(br, endian);
			long position = fs.Position;
			if (i != count - 1)
			{
				fs.Seek(offset2, SeekOrigin.Begin);
				num5 = Helper.readUInt32(br, endian);
			}
			else
			{
				num5 = num2;
			}
			if (num5 == num3)
			{
				for (int j = 0; j < count - i; j++)
				{
					num5 = ((j != count - i - 1) ? Helper.readUInt32(br, endian) : num2);
					if (num5 != num3)
					{
						break;
					}
				}
			}
			fs.Seek(position, SeekOrigin.Begin);
			Type type = Type.Unk;
			long num7 = num3;
			long num8 = num5;
			if (num3 != num4 && num3 != num2)
			{
				fs.Seek(num7, SeekOrigin.Begin);
				fHeader = Helper.readUInt32B(br);
				fHeader2 = Helper.readUInt32B(br);
				type = GetFileType(1u, fHeader, fHeader2);
				text = GetFileName(fHeader, fHeader2, i, 1u);
				tv.Nodes.Add(text);
				uint num9 = 0u;
				num9 = (uint)((i == count - 1 && num3 == num2) ? num2 : ((num4 != num3) ? num8 : num7));
				entry.Size = (uint)(num9 - num7);
			}
			else
			{
				type = GetFileType(0u, fHeader, fHeader2);
				text = GetFileName(fHeader, fHeader2, i, 0u);
				tv.Nodes.Add(text);
				entry.Size = 0u;
			}
			entry.Name = text;
			entry.Offset = (uint)num7;
			entry.Type = type;
			fileEntries.Add(entry);
			num++;
			fs.Seek(position, SeekOrigin.Begin);
		}
	}

	private static string GetFileName(uint fHeader, uint fHeader2, int idx, uint size)
	{
		string text = ".unk";
		uint num = fHeader & 0xFFFF;
		if (size != 0)
		{
			text = ".unk";
			if (fHeader2 == 1869377131)
			{
				text = ".olk";
			}
			else if (fHeader2 == 128 || fHeader2 == 2048 || fHeader2 == 2147483648u || fHeader2 == 524288)
			{
				text = ".dtp";
			}
			else if (fHeader2 == 858796082 || fHeader2 == 842018867 || fHeader2 == 842018866 || fHeader2 == 842018866)
			{
				text = ".mot";
			}
			else
			{
				switch (fHeader)
				{
				case 1835886336u:
					text = ".mmg";
					break;
				case 1835890688u:
					text = ".mmx";
					break;
				case 1835888640u:
					text = ".mmp";
					break;
				case 1447905070u:
					text = ".vmg";
					break;
				case 1447909422u:
					text = ".vmx";
					break;
				default:
					if (num == 3080 || num == 3593)
					{
						text = ".vmp";
						break;
					}
					switch (fHeader)
					{
					case 1819304448u:
						text = ".lpb";
						break;
					case 1987338752u:
						text = ".vtb";
						break;
					case 1447515182u:
						text = ".vgt";
						break;
					case 1346458112u:
						text = ".par";
						break;
					}
					break;
				}
			}
			return "File" + (idx + 1) + text;
		}
		return "*";
	}

	private static Type GetFileType(uint Size, uint fHeader, uint fHeader2)
	{
		Type result = Type.Unk;
		uint num = fHeader & 0xFFFF;
		if (Size != 0)
		{
			if (fHeader2 == 1869377131)
			{
				result = Type.Olk;
			}
			else if (fHeader2 == 128 || fHeader2 == 2048 || fHeader2 == 2147483648u || fHeader2 == 524288)
			{
				result = Type.Dtp;
			}
			else if (fHeader2 == 858796082 || fHeader2 == 842018867 || fHeader2 == 842018866 || fHeader2 == 842018866)
			{
				result = Type.Mot;
			}
			else
			{
				switch (fHeader)
				{
				case 1835886336u:
					result = Type.Mmg;
					break;
				case 1835890688u:
					result = Type.Mmx;
					break;
				case 1835888640u:
					result = Type.Mmp;
					break;
				case 1447905070u:
					result = Type.Vmg;
					break;
				case 1447909422u:
					result = Type.Vmx;
					break;
				default:
					if (num == 3080 || num == 3593)
					{
						result = Type.Vmp;
						break;
					}
					switch (fHeader)
					{
					case 1819304448u:
						result = Type.Lpb;
						break;
					case 1987338752u:
						result = Type.Vtb;
						break;
					case 1447515182u:
						result = Type.Vgt;
						break;
					default:
						if (num == 1026)
						{
							result = Type.Vpt;
						}
						else if (fHeader == 1346458112)
						{
							result = Type.Par;
						}
						break;
					}
					break;
				}
			}
		}
		else
		{
			result = Type.Null;
		}
		return result;
	}

	public static void Extract(string dtpFileName, string destFileName, uint Offset, int Size)
	{
		new Helper();
		byte[] buffer = null;
		using (FileStream fileStream = new FileStream(dtpFileName, FileMode.Open))
		{
			BinaryReader binaryReader = new BinaryReader(fileStream);
			fileStream.Seek(Offset, SeekOrigin.Begin);
			buffer = binaryReader.ReadBytes(Size);
		}
		using FileStream output = new FileStream(destFileName, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8, leaveOpen: false);
		binaryWriter.Write(buffer);
		buffer = null;
		GC.Collect();
	}

	public static void Replace(string dtpFileName, string srcFileName, int idx, int Offset, int Size)
	{
		byte[] array = null;
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		using (FileStream fileStream = new FileStream(srcFileName, FileMode.Open))
		{
			BinaryReader binaryReader = new BinaryReader(fileStream);
			num = (int)fileStream.Length;
			num3 = (Offset + Size) % 128;
			if (num3 != 0)
			{
				num3 = 128 - num3;
			}
			num7 = Offset + Size + num3;
			num4 = (Offset + num) % 128;
			if (num4 != 0)
			{
				num4 = 128 - num4;
			}
			num8 = Offset + num + num4;
			num5 = num % 128;
			if (num5 != 0)
			{
				num5 = 128 - num5;
			}
			num6 = num + num5;
			if (fileStream.Length > Size)
			{
				flag = true;
				num2 = num8 - num7;
			}
			array = binaryReader.ReadBytes(num);
			Array.Resize(ref array, num6);
		}
		using FileStream fileStream2 = new FileStream(dtpFileName, FileMode.Open);
		using BinaryReader binaryReader2 = new BinaryReader(fileStream2);
		using (BinaryWriter binaryWriter = new BinaryWriter(fileStream2, Encoding.UTF8, leaveOpen: false))
		{
			if (!flag)
			{
				fileStream2.Seek(Offset, SeekOrigin.Begin);
				binaryWriter.Write(array);
			}
			else
			{
				byte[] array2 = null;
				byte[] array3 = null;
				num3 = (Offset + Size) % 128;
				if (num3 != 0)
				{
					num3 = 128 - num3;
				}
				num7 = Offset + Size + num3;
				int num9 = (int)fileStream2.Length - num7;
				fileStream2.Seek(0L, SeekOrigin.End);
				_ = new FileInfo(dtpFileName).Length;
				fileStream2.Seek(0L, SeekOrigin.Begin);
				array2 = binaryReader2.ReadBytes(Offset);
				fileStream2.Seek(num7, SeekOrigin.Begin);
				array3 = binaryReader2.ReadBytes(num9);
				fileStream2.Seek(0L, SeekOrigin.Begin);
				binaryWriter.Write(array2);
				binaryWriter.Write(array);
				binaryWriter.Write(array3);
				fileStream2.Seek(0L, SeekOrigin.Begin);
				int num10 = Helper.readInt32(binaryReader2, endian);
				int num11 = 4 + idx * 4;
				fileStream2.Seek(num11, SeekOrigin.Begin);
				int num12 = Helper.readInt32(binaryReader2, endian);
				for (int i = idx + 1; i < num10; i++)
				{
					int num13 = 4 + i * 4;
					fileStream2.Seek(num13, SeekOrigin.Begin);
					int num14 = Helper.readInt32(binaryReader2, endian);
					if (num14 != num12)
					{
						num14 += num2;
						fileStream2.Seek(num13, SeekOrigin.Begin);
						Helper.writeInt32(binaryWriter, num14, endian);
					}
				}
				fileStream2.Seek(0L, SeekOrigin.End);
				uint val = (uint)fileStream2.Position;
				fileStream2.Seek((num10 + 1) * 4, SeekOrigin.Begin);
				Helper.writeUInt32(binaryWriter, val, endian);
				array2 = null;
				array3 = null;
			}
			array = null;
			fileStream2.Flush();
		}
		GC.Collect();
	}
}
