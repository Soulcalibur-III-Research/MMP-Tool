using System.IO;
using System.Windows.Forms;

namespace SC2GCTools.Common;

internal class BTI
{
	public class Header
	{
		public GX.TexFormat Format { get; set; }

		public bool AlphaEnabled { get; set; }

		public short Width { get; set; }

		public short Height { get; set; }

		public GX.WrapMode WrapS { get; set; }

		public GX.WrapMode WrapT { get; set; }

		public bool PalettesEnabled { get; set; }

		public GX.TexPalette PaletteFormat { get; set; }

		public short PaletteCount { get; set; }

		public int PaletteOffset { get; set; }

		public bool MipmapEnable { get; set; }

		public bool DoEdgeLOD { get; set; }

		public bool BiasClamp { get; set; }

		public byte MaxAnisotropy { get; set; }

		public GX.TexFilter MinFilter { get; set; }

		public GX.TexFilter MagFilter { get; set; }

		public byte MinLOD { get; set; }

		public byte MaxLOD { get; set; }

		public byte MipmapCount { get; set; }

		public byte Unk0 { get; set; }

		public short LODBias { get; set; }

		public int TextureDataOffset { get; set; }

		public Header()
		{
			Format = GX.TexFormat.I4;
			AlphaEnabled = false;
			Width = 0;
			Height = 0;
			WrapS = GX.WrapMode.ClampToEdge;
			WrapT = GX.WrapMode.ClampToEdge;
			PalettesEnabled = false;
			PaletteFormat = GX.TexPalette.IA8;
			PaletteCount = 0;
			PaletteOffset = 0;
			MipmapEnable = false;
			DoEdgeLOD = false;
			BiasClamp = false;
			MaxAnisotropy = 0;
			MinFilter = GX.TexFilter.Nearest;
			MagFilter = GX.TexFilter.Nearest;
			MinLOD = 0;
			MaxLOD = 0;
			MipmapCount = 0;
			Unk0 = 0;
			LODBias = 0;
			TextureDataOffset = 32;
		}

		public Header(VGT.Entry vgtEntry)
		{
			if (vgtEntry.dType == GX.TexFormat.C8)
			{
				Format = GX.TexFormat.I8;
			}
			else if (vgtEntry.dType == GX.TexFormat.C4)
			{
				Format = GX.TexFormat.I4;
			}
			else
			{
				Format = vgtEntry.dType;
			}
			AlphaEnabled = false;
			Width = (short)vgtEntry.dX;
			Height = (short)vgtEntry.dY;
			WrapS = GX.WrapMode.ClampToEdge;
			WrapT = GX.WrapMode.ClampToEdge;
			PalettesEnabled = false;
			PaletteFormat = GX.TexPalette.IA8;
			PaletteCount = 0;
			PaletteOffset = 0;
			MipmapEnable = false;
			DoEdgeLOD = false;
			BiasClamp = false;
			MaxAnisotropy = 0;
			MinFilter = GX.TexFilter.Nearest;
			MagFilter = GX.TexFilter.Nearest;
			MinLOD = 0;
			MaxLOD = 0;
			MipmapCount = 0;
			Unk0 = 0;
			LODBias = 0;
			TextureDataOffset = 32;
		}

		public Header(BinaryReader br)
		{
			Format = (GX.TexFormat)br.ReadByte();
			AlphaEnabled = br.ReadBoolean();
			Width = Helper.readInt16B(br);
			Height = Helper.readInt16B(br);
			WrapS = (GX.WrapMode)br.ReadByte();
			WrapT = (GX.WrapMode)br.ReadByte();
			PalettesEnabled = br.ReadBoolean();
			PaletteFormat = (GX.TexPalette)br.ReadByte();
			PaletteCount = Helper.readInt16B(br);
			PaletteOffset = Helper.readInt32B(br);
			MipmapEnable = br.ReadBoolean();
			DoEdgeLOD = br.ReadBoolean();
			BiasClamp = br.ReadBoolean();
			MaxAnisotropy = br.ReadByte();
			MinFilter = (GX.TexFilter)br.ReadByte();
			MagFilter = (GX.TexFilter)br.ReadByte();
			MinLOD = br.ReadByte();
			MaxLOD = br.ReadByte();
			MipmapCount = br.ReadByte();
			Unk0 = br.ReadByte();
			LODBias = Helper.readInt16B(br);
			TextureDataOffset = Helper.readInt32B(br);
		}
	}

	public static void Write(BinaryWriter bw, Header btiHeader)
	{
		bw.Write((byte)btiHeader.Format);
		bw.Write(btiHeader.AlphaEnabled);
		Helper.writeInt16B(bw, btiHeader.Width);
		Helper.writeInt16B(bw, btiHeader.Height);
		bw.Write((byte)btiHeader.WrapS);
		bw.Write((byte)btiHeader.WrapT);
		bw.Write(btiHeader.PalettesEnabled);
		bw.Write((byte)btiHeader.PaletteFormat);
		Helper.writeInt16B(bw, btiHeader.PaletteCount);
		Helper.writeInt32B(bw, btiHeader.PaletteOffset);
		bw.Write(btiHeader.MipmapEnable);
		bw.Write(btiHeader.DoEdgeLOD);
		bw.Write(btiHeader.BiasClamp);
		bw.Write(btiHeader.MaxAnisotropy);
		bw.Write((byte)btiHeader.MinFilter);
		bw.Write((byte)btiHeader.MagFilter);
		bw.Write(btiHeader.MinLOD);
		bw.Write(btiHeader.MaxLOD);
		bw.Write(btiHeader.MipmapCount);
		bw.Write(btiHeader.Unk0);
		Helper.writeInt16B(bw, btiHeader.LODBias);
		Helper.writeInt32B(bw, btiHeader.TextureDataOffset);
	}

	public static bool Import(string destFileName, string srcFileName, int idx)
	{
		byte[] buffer = new byte[16];
		byte[] buffer2 = new byte[16];
		byte[] buffer3 = new byte[16];
		int num = 0;
		Header header;
		using (FileStream fileStream = new FileStream(srcFileName, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			fileStream.Seek(0L, SeekOrigin.Begin);
			header = new Header(binaryReader);
			long num2 = 0L;
			if (header.Format == GX.TexFormat.C4 || header.Format == GX.TexFormat.C8)
			{
				MessageBox.Show($"{header.Format} format not supported!");
				return false;
			}
			if (header.MaxLOD != 0)
			{
				MessageBox.Show($"BTI with mipmaps not supported!");
				return false;
			}
			if (header.PalettesEnabled)
			{
				MessageBox.Show($"BTI with palette not supported!");
				return false;
			}
			num2 = new FileInfo(srcFileName).Length;
			num = (int)num2 - header.TextureDataOffset;
			fileStream.Seek(header.TextureDataOffset, SeekOrigin.Begin);
			buffer3 = binaryReader.ReadBytes(num);
		}
		long length = new FileInfo(destFileName).Length;
		int dSize = VGT.vgtEntries[idx].dSize;
		int num3 = num - dSize;
		long length2 = length + num3;
		using (FileStream fileStream2 = new FileStream(destFileName, FileMode.Open))
		{
			using BinaryReader binaryReader2 = new BinaryReader(fileStream2);
			int num4 = (int)VGT.vgtEntries[idx].dOffset;
			int num5 = VGT.vgtEntries[idx].dSize + num4;
			int count = (int)(length - num5);
			fileStream2.Seek(0L, SeekOrigin.Begin);
			buffer = binaryReader2.ReadBytes(num4);
			fileStream2.Seek(num5, SeekOrigin.Begin);
			buffer2 = binaryReader2.ReadBytes(count);
		}
		using (FileStream fileStream3 = new FileStream(destFileName, FileMode.Open))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(fileStream3);
			fileStream3.Seek(0L, SeekOrigin.Begin);
			binaryWriter.Write(buffer);
			binaryWriter.Write(buffer3);
			binaryWriter.Write(buffer2);
			int num6 = 68;
			int num7 = idx * num6 + (int)VGT.vgtHeader.Offset;
			int format = (int)header.Format;
			int num8 = header.Width - 1;
			int num9 = header.Height - 1;
			uint value = (uint)((num8 & 0x3FF) | ((num9 & 0x3FF) << 10) | ((format & 0xF) << 20));
			fileStream3.Seek(num7 + 12, SeekOrigin.Begin);
			Helper.writeUInt32B(binaryWriter, value);
			if (header.Format != GX.TexFormat.C4 || header.Format != GX.TexFormat.C8)
			{
				fileStream3.Seek(num7 + 20, SeekOrigin.Begin);
				Helper.writeInt16B(binaryWriter, 0);
			}
			fileStream3.Seek(num7 + 22, SeekOrigin.Begin);
			Helper.writeInt16B(binaryWriter, (short)format);
			fileStream3.Seek(num7 + 26, SeekOrigin.Begin);
			Helper.writeInt16B(binaryWriter, (short)format);
			if (num3 != 0)
			{
				for (int i = idx + 1; i < VGT.entryCount; i++)
				{
					int offset = (int)VGT.vgtEntries[i].Offset1;
					int offset2 = (int)VGT.vgtEntries[i].Offset2;
					num7 = i * num6 + (int)VGT.vgtHeader.Offset;
					offset += num3;
					fileStream3.Seek(num7 + 16, SeekOrigin.Begin);
					Helper.writeInt32B(binaryWriter, offset);
					if (offset2 != 0)
					{
						offset2 += num3;
						fileStream3.Seek(num7 = 48, SeekOrigin.Begin);
						Helper.writeInt32B(binaryWriter, offset2);
					}
				}
			}
			fileStream3.SetLength(length2);
		}
		return true;
	}
}
