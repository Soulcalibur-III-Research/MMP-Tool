using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SC2GCTools.Common;

internal class VMG
{
	public class Header
	{
		public uint Magic;

		public byte Version;

		public byte Unk01;

		public byte Unk02;

		public byte Unk03;

		public byte Unk04;

		public byte Contents;

		public short MatricesCount;

		public short Objects1Count;

		public short Objects2Count;

		public short Objects3Count;

		public short BonesCount;

		public short MaterialsCount;

		public short MeshCount;

		public int VGTOffset;

		public int MaterialOffset;

		public int TextureTableOffset;

		public int MatrixTableOffset;

		public int Unk01Offset;

		public int Object1Offset;

		public int Object2Offset;

		public int Object3Offset;

		public int WeightTableOffset;

		public int Unk02Offset;

		public int BoneOffset;

		public int NameOffset;

		public int Unk03Offset;

		public Header()
		{
			Magic = 1447905070u;
			Version = 3;
			Unk01 = 0;
			Unk02 = 0;
			Unk03 = 0;
			Unk04 = 0;
			Contents = 0;
			MatricesCount = 0;
			Objects1Count = 0;
			Objects2Count = 0;
			Objects3Count = 0;
			BonesCount = 0;
			MaterialsCount = 0;
			MeshCount = 0;
			VGTOffset = 0;
			MaterialOffset = 0;
			TextureTableOffset = 0;
			MatrixTableOffset = 0;
			Unk01Offset = 0;
			Object1Offset = 0;
			Object2Offset = 0;
			Object3Offset = 0;
			WeightTableOffset = 0;
			Unk02Offset = 0;
			BoneOffset = 0;
			NameOffset = 0;
			Unk03Offset = 0;
		}

		public Header(BinaryReader br)
		{
			Magic = Helper.readUInt32B(br);
			Version = br.ReadByte();
			Unk01 = br.ReadByte();
			Unk02 = br.ReadByte();
			Unk03 = br.ReadByte();
			Unk04 = br.ReadByte();
			Contents = br.ReadByte();
			MatricesCount = Helper.readInt16B(br);
			Objects1Count = Helper.readInt16B(br);
			Objects2Count = Helper.readInt16B(br);
			Objects3Count = Helper.readInt16B(br);
			BonesCount = Helper.readInt16B(br);
			MaterialsCount = Helper.readInt16B(br);
			MeshCount = Helper.readInt16B(br);
			VGTOffset = Helper.readInt32B(br);
			MaterialOffset = Helper.readInt32B(br);
			TextureTableOffset = Helper.readInt32B(br);
			MatrixTableOffset = Helper.readInt32B(br);
			Unk01Offset = Helper.readInt32B(br);
			Object1Offset = Helper.readInt32B(br);
			Object2Offset = Helper.readInt32B(br);
			Object3Offset = Helper.readInt32B(br);
			WeightTableOffset = Helper.readInt32B(br);
			Unk02Offset = Helper.readInt32B(br);
			BoneOffset = Helper.readInt32B(br);
			NameOffset = Helper.readInt32B(br);
			Unk03Offset = Helper.readInt32B(br);
		}

		public Header(VMX.Header hdr)
		{
			Magic = 1447905070u;
			Version = 3;
			Unk01 = hdr.Unk01;
			Unk02 = hdr.Unk02;
			Unk03 = hdr.Unk03;
			Unk04 = hdr.Unk04;
			Contents = hdr.Contents;
			MatricesCount = hdr.MatricesCount;
			Objects1Count = hdr.Objects1Count;
			Objects2Count = hdr.Objects2Count;
			Objects3Count = hdr.Objects3Count;
			BonesCount = hdr.BonesCount;
			MaterialsCount = hdr.MaterialsCount;
			MeshCount = hdr.MeshCount;
			VGTOffset = hdr.VXTOffset;
			MaterialOffset = hdr.MaterialOffset;
			TextureTableOffset = hdr.TextureTableOffset;
			MatrixTableOffset = hdr.MatrixTableOffset;
			Unk01Offset = hdr.Unk01Offset;
			Object1Offset = hdr.Object1Offset;
			Object2Offset = hdr.Object2Offset;
			Object3Offset = hdr.Object3Offset;
			WeightTableOffset = hdr.WeightTableOffset;
			Unk02Offset = hdr.Unk02Offset;
			BoneOffset = hdr.BoneOffset;
			NameOffset = hdr.NameOffset;
			Unk03Offset = hdr.Unk03Offset;
		}
	}

	public class Obj
	{
		public byte Unk0;

		public byte Unk1;

		public byte Unk2;

		public byte Unk3;

		public byte Unk4;

		public byte Unk5;

		public byte Unk6;

		public byte Unk7;

		public byte Unk8;

		public byte Unk9;

		public byte UnkA;

		public byte UnkB;

		public byte UnkC;

		public byte UnkD;

		public ushort FaceCount;

		public uint MatrixOffset;

		public uint MaterialOffset;

		public uint Buffer1Offset;

		public uint Buffer2Offset;

		public uint Buffer3Offset;

		public uint Buffer4Offset;

		public uint Buffer5Offset;

		public uint Buffer6Offset;

		public uint FaceOffset;

		public uint UnkE;

		public Obj()
		{
			Unk0 = 0;
			Unk1 = 0;
			Unk2 = 0;
			Unk3 = 0;
			Unk4 = 0;
			Unk5 = 0;
			Unk6 = 0;
			Unk7 = 0;
			Unk8 = 0;
			Unk9 = 0;
			UnkA = 2;
			UnkB = 2;
			UnkC = 2;
			UnkD = 2;
			FaceCount = 0;
			MatrixOffset = 0u;
			MaterialOffset = 0u;
			Buffer1Offset = 0u;
			Buffer2Offset = 0u;
			Buffer3Offset = 0u;
			Buffer4Offset = 0u;
			Buffer5Offset = 0u;
			Buffer6Offset = 0u;
			FaceOffset = 0u;
			UnkE = 0u;
		}

		public Obj(BinaryReader br)
		{
			Unk0 = br.ReadByte();
			Unk1 = br.ReadByte();
			Unk2 = br.ReadByte();
			Unk3 = br.ReadByte();
			Unk4 = br.ReadByte();
			Unk5 = br.ReadByte();
			Unk6 = br.ReadByte();
			Unk7 = br.ReadByte();
			Unk8 = br.ReadByte();
			Unk9 = br.ReadByte();
			UnkA = br.ReadByte();
			UnkB = br.ReadByte();
			UnkC = br.ReadByte();
			UnkD = br.ReadByte();
			FaceCount = Helper.readUInt16B(br);
			MatrixOffset = Helper.readUInt32B(br);
			MaterialOffset = Helper.readUInt32B(br);
			Buffer1Offset = Helper.readUInt32B(br);
			Buffer2Offset = Helper.readUInt32B(br);
			Buffer3Offset = Helper.readUInt32B(br);
			Buffer4Offset = Helper.readUInt32B(br);
			Buffer5Offset = Helper.readUInt32B(br);
			Buffer6Offset = Helper.readUInt32B(br);
			FaceOffset = Helper.readUInt32B(br);
			UnkE = Helper.readUInt32B(br);
		}

		public Obj(BinaryReader br, bool old)
		{
			Unk0 = br.ReadByte();
			Unk1 = br.ReadByte();
			Unk2 = br.ReadByte();
			Unk3 = br.ReadByte();
			Unk4 = br.ReadByte();
			Unk5 = br.ReadByte();
			Unk6 = br.ReadByte();
			Unk7 = br.ReadByte();
			Unk8 = br.ReadByte();
			Unk9 = br.ReadByte();
			UnkA = br.ReadByte();
			UnkB = br.ReadByte();
			UnkC = br.ReadByte();
			UnkD = br.ReadByte();
			FaceCount = Helper.readUInt16B(br);
			MatrixOffset = Helper.readUInt32B(br);
			MaterialOffset = Helper.readUInt32B(br);
			Buffer1Offset = Helper.readUInt32B(br);
			Buffer2Offset = Helper.readUInt32B(br);
			Buffer3Offset = Helper.readUInt32B(br);
			Buffer4Offset = Helper.readUInt32B(br);
			Buffer5Offset = Helper.readUInt32B(br);
			Buffer6Offset = Helper.readUInt32B(br);
			FaceOffset = Helper.readUInt32B(br);
			if (!old)
			{
				UnkE = Helper.readUInt32B(br);
			}
		}

		public Obj(VMX.Obj obj)
		{
			Unk0 = 0;
			Unk1 = 12;
			Unk2 = 4;
			Unk3 = 0;
			Unk4 = 3;
			Unk5 = 1;
			Unk6 = 6;
			Unk7 = 4;
			Unk8 = 3;
			Unk9 = 11;
			UnkA = 2;
			UnkB = 2;
			UnkC = 2;
			UnkD = 2;
			FaceCount = (ushort)obj.FaceCount;
			MatrixOffset = obj.MatrixOffset;
			MaterialOffset = obj.MaterialOffset;
			Buffer1Offset = obj.Buffer1Offset;
			Buffer2Offset = obj.Buffer2Offset;
			Buffer3Offset = obj.Buffer3Offset;
			Buffer4Offset = obj.Buffer4Offset;
			Buffer5Offset = 0u;
			Buffer6Offset = 0u;
			FaceOffset = obj.FaceOffset;
			UnkE = obj.UnkE;
		}
	}

	public class Bone
	{
		public uint EndX;

		public uint EndY;

		public uint EndZ;

		public uint EndScale;

		public uint StartX;

		public uint StartY;

		public uint StartZ;

		public uint StartScale;

		public uint RotX;

		public uint RotY;

		public uint RotZ;

		public int NameOffset;

		public uint UnkF1;

		public uint UnkF2;

		public uint UnkF3;

		public byte Unk1;

		public byte ParentIdx;

		public byte Idx;

		public byte Unk3;

		public string Name;

		public Bone()
		{
		}

		public Bone(BinaryReader br)
		{
			EndX = Helper.readUInt32B_NoAlign(br);
			EndY = Helper.readUInt32B_NoAlign(br);
			EndZ = Helper.readUInt32B_NoAlign(br);
			EndScale = Helper.readUInt32B_NoAlign(br);
			StartX = Helper.readUInt32B_NoAlign(br);
			StartY = Helper.readUInt32B_NoAlign(br);
			StartZ = Helper.readUInt32B_NoAlign(br);
			StartScale = Helper.readUInt32B_NoAlign(br);
			RotX = Helper.readUInt32B_NoAlign(br);
			RotY = Helper.readUInt32B_NoAlign(br);
			RotZ = Helper.readUInt32B_NoAlign(br);
			NameOffset = Helper.readInt32B_NoAlign(br);
			UnkF1 = Helper.readUInt32B_NoAlign(br);
			UnkF2 = Helper.readUInt32B_NoAlign(br);
			UnkF3 = Helper.readUInt32B_NoAlign(br);
			Unk1 = br.ReadByte();
			ParentIdx = br.ReadByte();
			Idx = br.ReadByte();
			Unk3 = br.ReadByte();
		}
	}

	public class TexInfo
	{
		public short Type;

		public short Size;

		public uint TileU;

		public uint TileV;

		public uint Unk0;

		public uint Unk1;

		public uint Unk2;

		public uint Unk3;

		public uint Unk4;

		public uint Unk5;

		public uint Unk6;

		public TexInfo()
		{
		}

		public TexInfo(BinaryReader br)
		{
			Type = Helper.readInt16B(br);
			Size = Helper.readInt16B(br);
			if (Type != -1)
			{
				TileU = Helper.readUInt32B(br);
				TileV = Helper.readUInt32B(br);
				Unk0 = Helper.readUInt32B(br);
				Unk1 = Helper.readUInt32B(br);
				Unk2 = Helper.readUInt32B(br);
				Unk3 = Helper.readUInt32B(br);
				Unk4 = Helper.readUInt32B(br);
				Unk5 = Helper.readUInt32B(br);
				Unk6 = Helper.readUInt32B(br);
			}
		}

		public TexInfo(VMX.TexInfo texInfo)
		{
			Type = texInfo.Type;
			Size = texInfo.Size;
			TileU = texInfo.TileU;
			TileV = texInfo.TileV;
			Unk0 = texInfo.Unk0;
			Unk1 = texInfo.Unk1;
			Unk2 = texInfo.Unk2;
			Unk3 = texInfo.Unk3;
			Unk4 = texInfo.Unk4;
			Unk5 = texInfo.Unk5;
			Unk6 = texInfo.Unk6;
		}
	}

	public class WeightInfo
	{
		public int VertCount1;

		public int VertCount2;

		public int VertCount3;

		public int VertCount4;

		public int BufferOffset;

		public int VertBuffer1Off;

		public int VertBuffer2Off;

		public int NormalBuffer1Off;

		public int NormalBuffer2Off;

		public WeightInfo()
		{
		}

		public WeightInfo(BinaryReader br)
		{
			VertCount1 = Helper.readInt32B(br);
			VertCount2 = Helper.readInt32B(br);
			VertCount3 = Helper.readInt32B(br);
			VertCount4 = Helper.readInt32B(br);
			BufferOffset = Helper.readInt32B(br);
			VertBuffer1Off = Helper.readInt32B(br);
			VertBuffer2Off = Helper.readInt32B(br);
			NormalBuffer1Off = Helper.readInt32B(br);
			NormalBuffer2Off = Helper.readInt32B(br);
		}
	}

	public class Weight
	{
		public short PosX;

		public short PosY;

		public short PosZ;

		public short BoneWeight;

		public short NmlX;

		public short NmlY;

		public short NmlZ;

		public short BoneIdx;

		public Weight()
		{
		}

		public Weight(BinaryReader br)
		{
			PosX = Helper.readInt16B(br);
			PosY = Helper.readInt16B(br);
			PosZ = Helper.readInt16B(br);
			BoneWeight = Helper.readInt16B(br);
			NmlX = Helper.readInt16B(br);
			NmlY = Helper.readInt16B(br);
			NmlZ = Helper.readInt16B(br);
			BoneIdx = Helper.readInt16B(br);
		}
	}

	public class Material
	{
		public uint Type;

		public uint OpacitySrc;

		public int VGTOffset1;

		public int VGTOffset2;

		public int VGTOffset3;

		public int Map1Offset;

		public int Map2Offset;

		public int Map3Offset;

		public uint Color1R;

		public uint Color1G;

		public uint Color1B;

		public uint Color1A;

		public uint Color2R;

		public uint Color2G;

		public uint Color2B;

		public uint Color2A;

		public uint Color3R;

		public uint Color3G;

		public uint Color3B;

		public uint Color3A;

		public Material()
		{
		}

		public Material(BinaryReader br)
		{
			Type = Helper.readUInt32B(br);
			OpacitySrc = Helper.readUInt32B(br);
			VGTOffset1 = Helper.readInt32B(br);
			VGTOffset2 = Helper.readInt32B(br);
			VGTOffset3 = Helper.readInt32B(br);
			Map1Offset = Helper.readInt32B(br);
			Map2Offset = Helper.readInt32B(br);
			Map3Offset = Helper.readInt32B(br);
			Color1R = Helper.readUInt32B(br);
			Color1G = Helper.readUInt32B(br);
			Color1B = Helper.readUInt32B(br);
			Color1A = Helper.readUInt32B(br);
			Color2R = Helper.readUInt32B(br);
			Color2G = Helper.readUInt32B(br);
			Color2B = Helper.readUInt32B(br);
			Color2A = Helper.readUInt32B(br);
			Color3R = Helper.readUInt32B(br);
			Color3G = Helper.readUInt32B(br);
			Color3B = Helper.readUInt32B(br);
			Color3A = Helper.readUInt32B(br);
		}

		public Material(VMX.Material mat)
		{
			Type = mat.Type;
			OpacitySrc = mat.OpacitySrc;
			VGTOffset1 = mat.VXTOffset1;
			VGTOffset2 = mat.VXTOffset2;
			VGTOffset3 = mat.VXTOffset3;
			Map1Offset = mat.Map1Offset;
			Map2Offset = mat.Map2Offset;
			Map3Offset = mat.Map3Offset;
			Color1R = mat.Color1R;
			Color1G = mat.Color1G;
			Color1B = mat.Color1B;
			Color1A = mat.Color1A;
			Color2R = mat.Color2R;
			Color2G = mat.Color2G;
			Color2B = mat.Color2B;
			Color2A = mat.Color2A;
			Color3R = mat.Color3R;
			Color3G = mat.Color3G;
			Color3B = mat.Color3B;
			Color3A = mat.Color3A;
		}
	}

	public class Byte3
	{
		public byte X;

		public byte Y;

		public byte Z;

		public Byte3()
		{
		}

		public Byte3(byte x, byte y, byte z)
		{
			X = x;
			Y = y;
			Z = z;
		}
	}

	public class Byte4
	{
		public byte R;

		public byte G;

		public byte B;

		public byte A;

		public Byte4()
		{
		}

		public Byte4(byte r, byte g, byte b, byte a)
		{
			R = r;
			G = g;
			B = b;
			A = a;
		}
	}

	public class Half2
	{
		public short U;

		public short V;

		public Half2()
		{
		}

		public Half2(short u, short v)
		{
			U = u;
			V = v;
		}
	}

	public class Vec3
	{
		public uint X;

		public uint Y;

		public uint Z;

		public Vec3()
		{
		}

		public Vec3(uint x, uint y, uint z)
		{
			X = x;
			Y = y;
			Z = z;
		}
	}

	public class Vec4
	{
		public uint F0;

		public uint F1;

		public uint F2;

		public uint F3;

		public Vec4()
		{
		}

		public Vec4(BinaryReader br)
		{
			F0 = Helper.readUInt32B(br);
			F1 = Helper.readUInt32B(br);
			F2 = Helper.readUInt32B(br);
			F3 = Helper.readUInt32B(br);
		}

		public Vec4(VMX.Vec4 vec)
		{
			F0 = vec.F0;
			F1 = vec.F1;
			F2 = vec.F2;
			F3 = vec.F3;
		}
	}

	public class Matrix
	{
		public byte Unk0;

		public byte BoneIdx;

		public short Unk1;

		public int Unk2;

		public int Unk3;

		public int Unk4;

		public Vec4 M0;

		public Vec4 M1;

		public Vec4 M2;

		public Vec4 M3;

		public byte[] Pad = new byte[256];

		public Matrix()
		{
		}

		public Matrix(BinaryReader br)
		{
			Unk0 = br.ReadByte();
			BoneIdx = br.ReadByte();
			Unk1 = Helper.readInt16B(br);
			Unk2 = Helper.readInt32B(br);
			Unk3 = Helper.readInt32B(br);
			Unk4 = Helper.readInt32B(br);
			M0 = new Vec4(br);
			M1 = new Vec4(br);
			M2 = new Vec4(br);
			M3 = new Vec4(br);
			Pad = br.ReadBytes(256);
		}

		public Matrix(VMX.Matrix mtx)
		{
			Unk0 = mtx.Unk0;
			BoneIdx = mtx.BoneIdx;
			Unk1 = mtx.Unk1;
			Unk2 = mtx.Unk2;
			Unk3 = mtx.Unk3;
			Unk4 = mtx.Unk4;
			M0 = new Vec4(mtx.M0);
			M1 = new Vec4(mtx.M1);
			M2 = new Vec4(mtx.M2);
			M3 = new Vec4(mtx.M3);
			Pad = new byte[256];
		}
	}

	public static Header vmgHeader = new Header();

	public static Header headerSrc = new Header();

	public static long vgtOffset = 0L;

	public static List<Obj> obj1Entries = new List<Obj>();

	public static List<Obj> obj2Entries = new List<Obj>();

	public static List<Obj> obj3Entries = new List<Obj>();

	public static List<Bone> boneEntries = new List<Bone>();

	public static List<Bone> boneSrcEntries = new List<Bone>();

	public static List<Material> matEntries = new List<Material>();

	public static List<Matrix> matrices = new List<Matrix>();

	private static List<string> ignoreBoneNames = new List<string>
	{
		"KUBI", "ATAMA", "MIKEN_R", "MAYU_R", "EYE_R", "MABUTA_UP_R", "MABUTA_UN_R", "HOHO_R", "BIKON_R", "CHOBO_R",
		"MIKEN_L", "MAYU_L", "EYE_L", "MABUTA_UP_L", "MABUTA_UN_L", "HOHO_L", "BIKON_L", "CHOBO_L", "KUCHI_UP", "KUCHI_UP_R",
		"KUCHI_UP_L", "AGO", "KUCHI_UN_R", "KUCHI_R", "KUCHI_UN_L", "KUCHI_L", "BERO1", "BERO2"
	};

	private static List<string> ignoreFaceNames = new List<string>
	{
		"MIKEN_R", "MAYU_R", "EYE_R", "MABUTA_UP_R", "MABUTA_UN_R", "HOHO_R", "BIKON_R", "CHOBO_R", "MIKEN_L", "MAYU_L",
		"EYE_L", "MABUTA_UP_L", "MABUTA_UN_L", "HOHO_L", "BIKON_L", "CHOBO_L", "KUCHI_UP", "KUCHI_UP_R", "KUCHI_UP_L", "AGO",
		"KUCHI_UN_R", "KUCHI_R", "KUCHI_UN_L", "KUCHI_L", "BERO1", "BERO2"
	};

	public static bool Load(string fileName, bool isDst)
	{
		using (FileStream fileStream = new FileStream(fileName, FileMode.Open))
		{
			using BinaryReader br = new BinaryReader(fileStream);
			uint num = 0u;
			fileStream.Seek(0L, SeekOrigin.Begin);
			if (isDst)
			{
				vmgHeader = new Header(br);
				num = vmgHeader.Magic;
			}
			else
			{
				headerSrc = new Header(br);
				num = headerSrc.Magic;
			}
			if (num != 1447905070)
			{
				return false;
			}
			if (isDst)
			{
				ReadObjEntries(fileStream, br, vmgHeader);
				ReadBones(fileStream, br, vmgHeader, boneEntries);
				ReadMaterials(fileStream, br, vmgHeader, matEntries);
				ReadMatrices(fileStream, br, vmgHeader, matrices);
			}
			else
			{
				ReadBones(fileStream, br, headerSrc, boneSrcEntries);
			}
		}
		return true;
	}

	public static void ReadObjEntries(FileStream fs, BinaryReader br, Header Hdr)
	{
		int objects1Count = Hdr.Objects1Count;
		int objects2Count = Hdr.Objects2Count;
		int objects3Count = Hdr.Objects3Count;
		bool old = false;
		obj1Entries.Clear();
		obj2Entries.Clear();
		obj3Entries.Clear();
		if (Hdr.Version == 2)
		{
			old = true;
		}
		fs.Seek(Hdr.Object1Offset, SeekOrigin.Begin);
		for (int i = 0; i < objects1Count; i++)
		{
			Obj item = new Obj(br, old);
			obj1Entries.Add(item);
		}
		fs.Seek(Hdr.Object2Offset, SeekOrigin.Begin);
		for (int j = 0; j < objects2Count; j++)
		{
			Obj item2 = new Obj(br, old);
			obj2Entries.Add(item2);
		}
		fs.Seek(Hdr.Object3Offset, SeekOrigin.Begin);
		for (int k = 0; k < objects3Count; k++)
		{
			Obj item3 = new Obj(br, old);
			obj3Entries.Add(item3);
		}
	}

	public static void WriteObjectEntries(BinaryWriter bw, List<Obj> objEntries, int cnt, bool old)
	{
		for (int i = 0; i < cnt; i++)
		{
			WriteObjEntry(bw, objEntries[i], old);
		}
	}

	public static void WriteObjEntry(BinaryWriter bw, Obj objEntry, bool old)
	{
		bw.Write(objEntry.Unk0);
		bw.Write(objEntry.Unk1);
		bw.Write(objEntry.Unk2);
		bw.Write(objEntry.Unk3);
		bw.Write(objEntry.Unk4);
		bw.Write(objEntry.Unk5);
		bw.Write(objEntry.Unk6);
		bw.Write(objEntry.Unk7);
		bw.Write(objEntry.Unk8);
		bw.Write(objEntry.Unk9);
		bw.Write(objEntry.UnkA);
		bw.Write(objEntry.UnkB);
		bw.Write(objEntry.UnkC);
		bw.Write(objEntry.UnkD);
		Helper.writeUInt16B(bw, objEntry.FaceCount);
		Helper.writeUInt32B(bw, objEntry.MatrixOffset);
		Helper.writeUInt32B(bw, objEntry.MaterialOffset);
		Helper.writeUInt32B(bw, objEntry.Buffer1Offset);
		Helper.writeUInt32B(bw, objEntry.Buffer2Offset);
		Helper.writeUInt32B(bw, objEntry.Buffer3Offset);
		Helper.writeUInt32B(bw, objEntry.Buffer4Offset);
		Helper.writeUInt32B(bw, objEntry.Buffer5Offset);
		Helper.writeUInt32B(bw, objEntry.Buffer6Offset);
		Helper.writeUInt32B(bw, objEntry.FaceOffset);
		if (!old)
		{
			Helper.writeUInt32B(bw, objEntry.UnkE);
		}
	}

	public static string ReadBoneName(FileStream fs, BinaryReader br, uint offset, int idx)
	{
		string text = "";
		if (offset != 0)
		{
			fs.Seek(offset, SeekOrigin.Begin);
			while (true)
			{
				char c = br.ReadChar();
				if (c == '\0')
				{
					break;
				}
				text += c;
			}
		}
		else
		{
			text = $"{idx:X4}";
		}
		return text;
	}

	public static void ReadBones(FileStream fs, BinaryReader br, Header Hdr, List<Bone> BoneEntries)
	{
		int bonesCount = Hdr.BonesCount;
		BoneEntries.Clear();
		fs.Seek(Hdr.BoneOffset, SeekOrigin.Begin);
		for (int i = 0; i < bonesCount; i++)
		{
			int num = Hdr.BoneOffset + i * 64;
			fs.Seek(num, SeekOrigin.Begin);
			Bone bone = new Bone(br);
			bone.Name = ReadBoneName(fs, br, (uint)bone.NameOffset, i);
			BoneEntries.Add(bone);
		}
	}

	public static int FindBone(List<Bone> BoneEntries, string BoneName)
	{
		int result = -1;
		int count = BoneEntries.Count;
		for (int i = 0; i < count; i++)
		{
			if (BoneName == BoneEntries[i].Name)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static void MatchBone(FileStream fs, BinaryWriter bw, RichTextBox rtb, int offset, int i)
	{
		int num = FindBone(boneSrcEntries, boneEntries[i].Name);
		if (num >= 0)
		{
			Bone bone = boneSrcEntries[num];
			Bone bone2 = boneEntries[i];
			bone.NameOffset = bone2.NameOffset;
			bone.Unk1 = bone2.Unk1;
			bone.ParentIdx = bone2.ParentIdx;
			bone.Idx = bone2.Idx;
			bone.Unk3 = bone2.Unk3;
			HelperString.WriteToLog(rtb, string.Format("SRC IDX {2:X4} {3} --> DST IDX {0:X4} {1}", i, bone2.Name, num, bone.Name));
			fs.Seek(offset, SeekOrigin.Begin);
			WriteBone(bw, bone);
		}
	}

	public static void WriteBone(BinaryWriter bw, Bone bone)
	{
		Helper.writeUInt32B_NoAlign(bw, bone.EndX);
		Helper.writeUInt32B_NoAlign(bw, bone.EndY);
		Helper.writeUInt32B_NoAlign(bw, bone.EndZ);
		Helper.writeUInt32B_NoAlign(bw, bone.EndScale);
		Helper.writeUInt32B_NoAlign(bw, bone.StartX);
		Helper.writeUInt32B_NoAlign(bw, bone.StartY);
		Helper.writeUInt32B_NoAlign(bw, bone.StartZ);
		Helper.writeUInt32B_NoAlign(bw, bone.StartScale);
		Helper.writeUInt32B_NoAlign(bw, bone.RotX);
		Helper.writeUInt32B_NoAlign(bw, bone.RotY);
		Helper.writeUInt32B_NoAlign(bw, bone.RotZ);
		Helper.writeUInt32B_NoAlign(bw, (uint)bone.NameOffset);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF1);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF2);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF3);
		bw.Write(bone.Unk1);
		bw.Write(bone.ParentIdx);
		bw.Write(bone.Idx);
		bw.Write(bone.Unk3);
	}

	public static void CopyBones(RichTextBox rtb, string DestFileName, bool ignoreHead, bool ignoreFace, bool ignoreNeck)
	{
		int count = boneEntries.Count;
		_ = boneSrcEntries.Count;
		HelperString.WriteToLog(rtb, $"Copying bones to {DestFileName}");
		using (FileStream fileStream = new FileStream(DestFileName, FileMode.Open))
		{
			using BinaryWriter bw = new BinaryWriter(fileStream);
			for (int i = 0; i < count; i++)
			{
				bool flag = false;
				int offset = vmgHeader.BoneOffset + i * 64;
				if (ignoreHead && boneEntries[i].Name == "ATAMA")
				{
					flag = true;
				}
				if (ignoreNeck && boneEntries[i].Name == "KUBI")
				{
					flag = true;
				}
				if (ignoreFace)
				{
					foreach (string ignoreFaceName in ignoreFaceNames)
					{
						if (ignoreFaceName == boneEntries[i].Name)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					MatchBone(fileStream, bw, rtb, offset, i);
				}
			}
		}
		HelperString.WriteToLog(rtb, "Finished!");
	}

	public static void WriteHeader(BinaryWriter bw, Header hdr)
	{
		Helper.writeUInt32B(bw, hdr.Magic);
		bw.Write(hdr.Version);
		bw.Write(hdr.Unk01);
		bw.Write(hdr.Unk02);
		bw.Write(hdr.Unk03);
		bw.Write(hdr.Unk04);
		bw.Write(hdr.Contents);
		Helper.writeInt16B(bw, hdr.MatricesCount);
		Helper.writeInt16B(bw, hdr.Objects1Count);
		Helper.writeInt16B(bw, hdr.Objects2Count);
		Helper.writeInt16B(bw, hdr.Objects3Count);
		Helper.writeInt16B(bw, hdr.BonesCount);
		Helper.writeInt16B(bw, hdr.MaterialsCount);
		Helper.writeInt16B(bw, hdr.MeshCount);
		Helper.writeInt32B(bw, hdr.VGTOffset);
		Helper.writeInt32B(bw, hdr.MaterialOffset);
		Helper.writeInt32B(bw, hdr.TextureTableOffset);
		Helper.writeInt32B(bw, hdr.MatrixTableOffset);
		Helper.writeInt32B(bw, hdr.Unk01Offset);
		Helper.writeInt32B(bw, hdr.Object1Offset);
		Helper.writeInt32B(bw, hdr.Object2Offset);
		Helper.writeInt32B(bw, hdr.Object3Offset);
		Helper.writeInt32B(bw, hdr.WeightTableOffset);
		Helper.writeInt32B(bw, hdr.Unk02Offset);
		Helper.writeInt32B(bw, hdr.BoneOffset);
		Helper.writeInt32B(bw, hdr.NameOffset);
		Helper.writeInt32B(bw, hdr.Unk03Offset);
	}

	public static void WriteBone(BinaryWriter bw, VMX.Bone bone)
	{
		Helper.writeUInt32B_NoAlign(bw, bone.EndX);
		Helper.writeUInt32B_NoAlign(bw, bone.EndY);
		Helper.writeUInt32B_NoAlign(bw, bone.EndZ);
		Helper.writeUInt32B_NoAlign(bw, bone.EndScale);
		Helper.writeUInt32B_NoAlign(bw, bone.StartX);
		Helper.writeUInt32B_NoAlign(bw, bone.StartY);
		Helper.writeUInt32B_NoAlign(bw, bone.StartZ);
		Helper.writeUInt32B_NoAlign(bw, bone.StartScale);
		Helper.writeUInt32B_NoAlign(bw, bone.RotX);
		Helper.writeUInt32B_NoAlign(bw, bone.RotY);
		Helper.writeUInt32B_NoAlign(bw, bone.RotZ);
		Helper.writeUInt32B_NoAlign(bw, bone.NameOffset);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF1);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF2);
		Helper.writeUInt32B_NoAlign(bw, bone.UnkF3);
		bw.Write(bone.Unk1);
		bw.Write(bone.ParentIdx);
		bw.Write(bone.Idx);
		bw.Write(bone.Unk3);
	}

	public static void WriteVec4(BinaryWriter bw, VMX.Vec4 Vec4)
	{
		Helper.writeUInt32B(bw, Vec4.F0);
		Helper.writeUInt32B(bw, Vec4.F1);
		Helper.writeUInt32B(bw, Vec4.F2);
		Helper.writeUInt32B(bw, Vec4.F3);
	}

	public static void WriteMatrix(BinaryWriter bw, VMX.Matrix mtx)
	{
		byte[] buffer = new byte[256];
		bw.Write(mtx.Unk0);
		bw.Write(mtx.BoneIdx);
		Helper.writeInt16B(bw, mtx.Unk1);
		Helper.writeInt32B(bw, mtx.Unk2);
		Helper.writeInt32B(bw, mtx.Unk3);
		Helper.writeInt32B(bw, mtx.Unk4);
		WriteVec4(bw, mtx.M0);
		WriteVec4(bw, mtx.M1);
		WriteVec4(bw, mtx.M2);
		WriteVec4(bw, mtx.M3);
		bw.Write(buffer);
	}

	public static void WriteVec4(BinaryWriter bw, Vec4 Vec4)
	{
		Helper.writeUInt32B(bw, Vec4.F0);
		Helper.writeUInt32B(bw, Vec4.F1);
		Helper.writeUInt32B(bw, Vec4.F2);
		Helper.writeUInt32B(bw, Vec4.F3);
	}

	public static void WriteMatrix(BinaryWriter bw, Matrix mtx)
	{
		byte[] buffer = new byte[256];
		bw.Write(mtx.Unk0);
		bw.Write(mtx.BoneIdx);
		Helper.writeInt16B(bw, mtx.Unk1);
		Helper.writeInt32B(bw, mtx.Unk2);
		Helper.writeInt32B(bw, mtx.Unk3);
		Helper.writeInt32B(bw, mtx.Unk4);
		WriteVec4(bw, mtx.M0);
		WriteVec4(bw, mtx.M1);
		WriteVec4(bw, mtx.M2);
		WriteVec4(bw, mtx.M3);
		bw.Write(buffer);
	}

	public static void InjectVGT(string VMGName, string VGTName)
	{
		_ = new byte[16];
		byte[] buffer = new byte[16];
		byte[] buffer2 = new byte[16];
		Header header = new Header();
		List<Bone> list = new List<Bone>();
		int vGTOffset;
		int num2;
		int num;
		using (FileStream fileStream = new FileStream(VMGName, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			fileStream.Seek(0L, SeekOrigin.End);
			num = (int)fileStream.Position;
			fileStream.Seek(0L, SeekOrigin.Begin);
			header = new Header(binaryReader);
			vGTOffset = header.VGTOffset;
			int unk03Offset = header.Unk03Offset;
			num2 = unk03Offset - vGTOffset;
			int count = num - unk03Offset;
			fileStream.Seek(0L, SeekOrigin.Begin);
			binaryReader.ReadBytes(vGTOffset);
			fileStream.Seek(unk03Offset, SeekOrigin.Begin);
			buffer = binaryReader.ReadBytes(count);
			if (header.BonesCount > 0)
			{
				ReadBones(fileStream, binaryReader, header, list);
			}
		}
		int num3;
		using (FileStream fileStream2 = new FileStream(VGTName, FileMode.Open))
		{
			using BinaryReader binaryReader2 = new BinaryReader(fileStream2);
			fileStream2.Seek(0L, SeekOrigin.End);
			num3 = (int)fileStream2.Position;
			fileStream2.Seek(0L, SeekOrigin.Begin);
			buffer2 = binaryReader2.ReadBytes(num3);
		}
		using FileStream fileStream3 = new FileStream(VMGName, FileMode.Open);
		using BinaryWriter binaryWriter = new BinaryWriter(fileStream3);
		fileStream3.Seek(vGTOffset, SeekOrigin.Begin);
		binaryWriter.Write(buffer2);
		binaryWriter.Write(buffer);
		int num4 = num3 - num2;
		if (header.BonesCount > 0)
		{
			header.NameOffset += num4;
		}
		header.Unk03Offset += num4;
		fileStream3.Seek(0L, SeekOrigin.Begin);
		WriteHeader(binaryWriter, header);
		if (header.BonesCount > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num5 = header.BoneOffset + i * 64;
				fileStream3.Seek(num5, SeekOrigin.Begin);
				Bone bone = list[i];
				if (bone.NameOffset > 0)
				{
					bone.NameOffset += num4;
					WriteBone(binaryWriter, bone);
				}
			}
		}
		num += num4;
		int num6 = Helper.AlignInt(num, 128);
		fileStream3.Seek(num, SeekOrigin.Begin);
		Helper.PadBytes(binaryWriter, num6 - num);
		fileStream3.SetLength(num6);
	}

	public static void ExtractVGT(string VMGName, string VGTName)
	{
		byte[] buffer = new byte[16];
		new Header();
		using (FileStream fileStream = new FileStream(VMGName, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			fileStream.Seek(0L, SeekOrigin.Begin);
			Header header = new Header(binaryReader);
			int vGTOffset = header.VGTOffset;
			int count = header.Unk03Offset - vGTOffset;
			fileStream.Seek(vGTOffset, SeekOrigin.Begin);
			buffer = binaryReader.ReadBytes(count);
		}
		using FileStream output = new FileStream(VGTName, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(buffer);
	}

	public static void ReadMaterials(FileStream fs, BinaryReader br, Header Hdr, List<Material> Materials)
	{
		int materialsCount = Hdr.MaterialsCount;
		Materials.Clear();
		fs.Seek(Hdr.MaterialOffset, SeekOrigin.Begin);
		for (int i = 0; i < materialsCount; i++)
		{
			Material item = new Material(br);
			Materials.Add(item);
		}
	}

	public static void ReadMatrices(FileStream fs, BinaryReader br, Header Hdr, List<Matrix> Matrices)
	{
		int matricesCount = Hdr.MatricesCount;
		Matrices.Clear();
		fs.Seek(Hdr.MatrixTableOffset, SeekOrigin.Begin);
		for (int i = 0; i < matricesCount; i++)
		{
			Matrix item = new Matrix(br);
			Matrices.Add(item);
		}
	}

	public static void ReadSubPacket(BinaryReader br, int Size, List<int> pIndices)
	{
		int num = 0;
		switch (Size)
		{
		case 2:
			num = br.ReadByte();
			break;
		case 3:
			num = Helper.readUInt16B(br);
			break;
		default:
			return;
		}
		pIndices.Add(num);
	}

	public static void ExtractObjData(string VMGName, string FilePath, int ObjLayer, int ObjIdx)
	{
		string path = Path.Combine(FilePath, "output.txt");
		string path2 = Path.Combine(FilePath, "header.bin");
		string path3 = Path.Combine(FilePath, "batch.bin");
		string path4 = Path.Combine(FilePath, "pos.bin");
		Path.Combine(FilePath, "pos2.bin");
		string path5 = Path.Combine(FilePath, "nml.bin");
		Path.Combine(FilePath, "nml2.bin");
		string path6 = Path.Combine(FilePath, "col.bin");
		string path7 = Path.Combine(FilePath, "tex.bin");
		string path8 = Path.Combine(FilePath, "unk.bin");
		byte[] buffer = new byte[16];
		byte[] buffer2 = new byte[16];
		byte[] buffer3 = new byte[16];
		_ = new byte[16];
		byte[] buffer4 = new byte[16];
		_ = new byte[16];
		byte[] buffer5 = new byte[16];
		byte[] buffer6 = new byte[16];
		byte[] buffer7 = new byte[16];
		int num = 9001;
		int num2 = 9001;
		int num3 = 9001;
		int num4 = 9001;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		bool flag = true;
		using (FileStream fileStream = new FileStream(VMGName, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			Obj obj = new Obj();
			switch (ObjLayer)
			{
			default:
				return;
			case 0:
				obj = obj1Entries[ObjIdx];
				break;
			case 1:
				obj = obj2Entries[ObjIdx];
				break;
			case 2:
				obj = obj3Entries[ObjIdx];
				break;
			}
			if (obj.Buffer2Offset != 0)
			{
				flag = false;
			}
			int num13 = obj.FaceCount * 32;
			int faceOffset = (int)obj.FaceOffset;
			int num14 = 0;
			int num15 = 0;
			byte unkA = obj.UnkA;
			byte unkB = obj.UnkB;
			byte unkC = obj.UnkC;
			byte unkD = obj.UnkD;
			fileStream.Seek(obj.FaceOffset, SeekOrigin.Begin);
			for (; num15 < num13; num15 = (int)fileStream.Position - faceOffset)
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				List<int> list4 = new List<int>();
				switch ((obj.Unk0 != 2) ? binaryReader.ReadByte() : Helper.readInt16B(binaryReader))
				{
				case 144:
				case 152:
				{
					short num16 = Helper.readInt16B(binaryReader);
					for (int i = 0; i < num16; i++)
					{
						ReadSubPacket(binaryReader, unkA, list);
						ReadSubPacket(binaryReader, unkB, list2);
						ReadSubPacket(binaryReader, unkC, list3);
						ReadSubPacket(binaryReader, unkD, list4);
						if (list[i] < num)
						{
							num = list[i];
						}
						if (list2[i] < num2)
						{
							num2 = list2[i];
						}
						if (list3[i] < num3)
						{
							num3 = list3[i];
						}
						if (list4[i] < num4)
						{
							num4 = list4[i];
						}
						if (list[i] > num5)
						{
							num5 = list[i];
						}
						if (list2[i] > num6)
						{
							num6 = list2[i];
						}
						if (list3[i] > num7)
						{
							num7 = list3[i];
						}
						if (list4[i] > num8)
						{
							num8 = list4[i];
						}
					}
					continue;
				}
				}
				break;
			}
			num5++;
			num6++;
			num7++;
			num8++;
			num9 = num5 - num;
			num10 = num6 - num2;
			num11 = num7 - num3;
			num12 = num8 - num4;
			num14 = (int)fileStream.Position - faceOffset;
			num14 = Helper.AlignInt(num14, 16);
			fileStream.Seek(vmgHeader.Object1Offset + ObjIdx * 56, SeekOrigin.Begin);
			buffer = binaryReader.ReadBytes(56);
			fileStream.Seek(faceOffset, SeekOrigin.Begin);
			buffer2 = binaryReader.ReadBytes(num14);
			if (flag)
			{
				fileStream.Seek(obj.Buffer1Offset, SeekOrigin.Begin);
				buffer3 = binaryReader.ReadBytes(num5 * 12);
				fileStream.Seek(obj.Buffer3Offset, SeekOrigin.Begin);
				buffer4 = binaryReader.ReadBytes(num6 * 3);
				fileStream.Seek(obj.UnkE, SeekOrigin.Begin);
				buffer7 = binaryReader.ReadBytes(16);
			}
			else
			{
				fileStream.Seek(obj.Buffer1Offset, SeekOrigin.Begin);
				buffer3 = binaryReader.ReadBytes(num5 * 16);
				fileStream.Seek(obj.Buffer2Offset, SeekOrigin.Begin);
				binaryReader.ReadBytes(num5 * 16);
				fileStream.Seek(obj.Buffer3Offset, SeekOrigin.Begin);
				buffer4 = binaryReader.ReadBytes(num6 * 16);
				fileStream.Seek(obj.Buffer4Offset, SeekOrigin.Begin);
				binaryReader.ReadBytes(num6 * 16);
			}
			fileStream.Seek(obj.Buffer5Offset, SeekOrigin.Begin);
			buffer5 = binaryReader.ReadBytes(num7 * 4);
			fileStream.Seek(obj.Buffer6Offset, SeekOrigin.Begin);
			buffer6 = binaryReader.ReadBytes(num8 * 4);
		}
		using (FileStream output = new FileStream(path2, FileMode.Create))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			binaryWriter.Write(buffer);
		}
		using (FileStream output2 = new FileStream(path3, FileMode.Create))
		{
			using BinaryWriter binaryWriter2 = new BinaryWriter(output2);
			binaryWriter2.Write(buffer2);
		}
		using (FileStream output3 = new FileStream(path4, FileMode.Create))
		{
			using BinaryWriter binaryWriter3 = new BinaryWriter(output3);
			binaryWriter3.Write(buffer3);
		}
		using (FileStream output4 = new FileStream(path5, FileMode.Create))
		{
			using BinaryWriter binaryWriter4 = new BinaryWriter(output4);
			binaryWriter4.Write(buffer4);
		}
		if (flag)
		{
			using FileStream output5 = new FileStream(path8, FileMode.Create);
			using BinaryWriter binaryWriter5 = new BinaryWriter(output5);
			binaryWriter5.Write(buffer7);
		}
		using (FileStream output6 = new FileStream(path6, FileMode.Create))
		{
			using BinaryWriter binaryWriter6 = new BinaryWriter(output6);
			binaryWriter6.Write(buffer5);
		}
		using (FileStream output7 = new FileStream(path7, FileMode.Create))
		{
			using BinaryWriter binaryWriter7 = new BinaryWriter(output7);
			binaryWriter7.Write(buffer6);
		}
		using StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.WriteLine($"FIRST: pos: {num:X4} nml: {num2:X4} col: {num3:X4} texcoord: {num4:X4}");
		streamWriter.WriteLine($" LAST: pos: {num5:X4} nml: {num6:X4} col: {num7:X4} texcoord: {num8:X4}");
		streamWriter.WriteLine($"  CNT: pos: {num9:X4} nml: {num10:X4} col: {num11:X4} texcoord: {num12:X4}");
	}

	public static int UpdateOffsetDiff(int orig, int diff)
	{
		if (orig > 0)
		{
			orig += diff;
		}
		return orig;
	}

	public static int UpdateOffset(int orig, int val)
	{
		if (orig > 0)
		{
			orig = val;
		}
		return orig;
	}

	public static void UpdateMaterialOffsets(int diff)
	{
		int materialsCount = vmgHeader.MaterialsCount;
		for (int i = 0; i < materialsCount; i++)
		{
			matEntries[i].VGTOffset1 = UpdateOffsetDiff(matEntries[i].VGTOffset1, diff);
			matEntries[i].VGTOffset2 = UpdateOffsetDiff(matEntries[i].VGTOffset2, diff);
			matEntries[i].VGTOffset3 = UpdateOffsetDiff(matEntries[i].VGTOffset3, diff);
			matEntries[i].Map1Offset = UpdateOffsetDiff(matEntries[i].Map1Offset, diff);
			matEntries[i].Map2Offset = UpdateOffsetDiff(matEntries[i].Map2Offset, diff);
			matEntries[i].Map3Offset = UpdateOffsetDiff(matEntries[i].Map3Offset, diff);
		}
	}

	public static void UpdateMaterialTest()
	{
		int materialsCount = vmgHeader.MaterialsCount;
		int vGTOffset = matEntries[0].VGTOffset1;
		for (int i = 0; i < materialsCount; i++)
		{
			int vGTOffset2 = matEntries[i].VGTOffset1;
			int vGTOffset3 = matEntries[i].VGTOffset2;
			int vGTOffset4 = matEntries[i].VGTOffset3;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (vGTOffset2 > 0 && vGTOffset2 != vGTOffset)
			{
				num = (vGTOffset2 - vGTOffset) / 32;
			}
			if (vGTOffset3 > 0 && vGTOffset3 != vGTOffset)
			{
				num2 = (vGTOffset3 - vGTOffset) / 32;
			}
			if (vGTOffset4 > 0 && vGTOffset4 != vGTOffset)
			{
				num3 = (vGTOffset4 - vGTOffset) / 32;
			}
			vGTOffset2 = vGTOffset + num * 68;
			vGTOffset3 = vGTOffset + num2 * 68;
			vGTOffset4 = vGTOffset + num3 * 68;
			matEntries[i].VGTOffset1 = UpdateOffset(matEntries[i].VGTOffset1, vGTOffset2);
			matEntries[i].VGTOffset2 = UpdateOffset(matEntries[i].VGTOffset2, vGTOffset3);
			matEntries[i].VGTOffset3 = UpdateOffset(matEntries[i].VGTOffset3, vGTOffset4);
		}
	}

	public static void WriteMaterial(BinaryWriter bw, Material m)
	{
		Helper.writeUInt32B(bw, m.Type);
		Helper.writeUInt32B(bw, m.OpacitySrc);
		Helper.writeInt32B(bw, m.VGTOffset1);
		Helper.writeInt32B(bw, m.VGTOffset2);
		Helper.writeInt32B(bw, m.VGTOffset3);
		Helper.writeInt32B(bw, m.Map1Offset);
		Helper.writeInt32B(bw, m.Map2Offset);
		Helper.writeInt32B(bw, m.Map3Offset);
		Helper.writeUInt32B(bw, m.Color1R);
		Helper.writeUInt32B(bw, m.Color1G);
		Helper.writeUInt32B(bw, m.Color1B);
		Helper.writeUInt32B(bw, m.Color1A);
		Helper.writeUInt32B(bw, m.Color2R);
		Helper.writeUInt32B(bw, m.Color2G);
		Helper.writeUInt32B(bw, m.Color2B);
		Helper.writeUInt32B(bw, m.Color2A);
		Helper.writeUInt32B(bw, m.Color3R);
		Helper.writeUInt32B(bw, m.Color3G);
		Helper.writeUInt32B(bw, m.Color3B);
		Helper.writeUInt32B(bw, m.Color3A);
	}

	public static void UpdateMatrixOffsets(int diff)
	{
		int matricesCount = vmgHeader.MatricesCount;
		for (int i = 0; i < matricesCount; i++)
		{
			matrices[i].Unk2 = UpdateOffsetDiff(matrices[i].Unk2, diff);
		}
	}

	public static void UpdateObjectEntriesOffsets(List<Obj> o, int count, uint diff)
	{
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				o[i].MatrixOffset = (uint)UpdateOffsetDiff((int)o[i].MatrixOffset, (int)diff);
				o[i].MaterialOffset = (uint)UpdateOffsetDiff((int)o[i].MaterialOffset, (int)diff);
				o[i].Buffer1Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer1Offset, (int)diff);
				o[i].Buffer2Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer2Offset, (int)diff);
				o[i].Buffer3Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer3Offset, (int)diff);
				o[i].Buffer4Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer4Offset, (int)diff);
				o[i].Buffer5Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer5Offset, (int)diff);
				o[i].Buffer6Offset = (uint)UpdateOffsetDiff((int)o[i].Buffer6Offset, (int)diff);
				o[i].FaceOffset = (uint)UpdateOffsetDiff((int)o[i].FaceOffset, (int)diff);
				o[i].UnkE = (uint)UpdateOffsetDiff((int)o[i].UnkE, (int)diff);
			}
		}
	}

	public static void ConvertOld(string SrcFileName, string DstFileName)
	{
		byte[] buffer = new byte[16];
		int num = 0;
		int num2 = 0;
		using (FileStream fileStream = new FileStream(SrcFileName, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			int num3 = ((vmgHeader.Objects3Count > 0) ? (vmgHeader.Object3Offset + vmgHeader.Objects3Count * 52) : ((vmgHeader.Objects2Count <= 0) ? (vmgHeader.Object1Offset + vmgHeader.Objects1Count * 52) : (vmgHeader.Object2Offset + vmgHeader.Objects2Count * 52)));
			fileStream.Seek(0L, SeekOrigin.End);
			num = (int)fileStream.Position - num3;
			fileStream.Seek(num3, SeekOrigin.Begin);
			buffer = binaryReader.ReadBytes(num);
			int num4 = vmgHeader.Objects1Count * 52 + vmgHeader.Objects2Count * 52 + vmgHeader.Objects3Count * 52;
			num2 = Helper.AlignInt(vmgHeader.Objects1Count * 56 + vmgHeader.Objects2Count * 56 + vmgHeader.Objects3Count * 56 - num4, 16);
		}
		vmgHeader.Version = 3;
		vmgHeader.VGTOffset += num2;
		vmgHeader.MaterialOffset += num2;
		vmgHeader.TextureTableOffset += num2;
		vmgHeader.MatrixTableOffset += num2;
		vmgHeader.Unk01Offset += num2;
		vmgHeader.Object2Offset = vmgHeader.Object1Offset + vmgHeader.Objects1Count * 56;
		vmgHeader.Object3Offset = vmgHeader.Object2Offset + vmgHeader.Objects2Count * 56;
		vmgHeader.WeightTableOffset += num2;
		vmgHeader.Unk03Offset += num2;
		UpdateMatrixOffsets(num2);
		UpdateObjectEntriesOffsets(obj1Entries, vmgHeader.Objects1Count, (uint)num2);
		UpdateObjectEntriesOffsets(obj2Entries, vmgHeader.Objects2Count, (uint)num2);
		UpdateObjectEntriesOffsets(obj3Entries, vmgHeader.Objects3Count, (uint)num2);
		UpdateMaterialOffsets(num2);
		UpdateMaterialTest();
		using FileStream fileStream2 = new FileStream(DstFileName, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(fileStream2);
		WriteHeader(binaryWriter, vmgHeader);
		WriteObjectEntries(binaryWriter, obj1Entries, vmgHeader.Objects1Count, old: false);
		WriteObjectEntries(binaryWriter, obj2Entries, vmgHeader.Objects2Count, old: false);
		WriteObjectEntries(binaryWriter, obj3Entries, vmgHeader.Objects3Count, old: false);
		int num5 = Helper.AlignInt((int)fileStream2.Position, 16);
		fileStream2.Seek(num5, SeekOrigin.Begin);
		binaryWriter.Write(buffer);
		fileStream2.Seek(vmgHeader.MatrixTableOffset, SeekOrigin.Begin);
		int matricesCount = vmgHeader.MatricesCount;
		for (int i = 0; i < matricesCount; i++)
		{
			WriteMatrix(binaryWriter, matrices[i]);
		}
		fileStream2.Seek(vmgHeader.MaterialOffset, SeekOrigin.Begin);
		int materialsCount = vmgHeader.MaterialsCount;
		for (int j = 0; j < materialsCount; j++)
		{
			WriteMaterial(binaryWriter, matEntries[j]);
		}
	}

	public static void MaterialTest(string FileName)
	{
		UpdateMaterialTest();
		using FileStream fileStream = new FileStream(FileName, FileMode.Open);
		using BinaryWriter bw = new BinaryWriter(fileStream);
		fileStream.Seek(vmgHeader.MaterialOffset, SeekOrigin.Begin);
		int materialsCount = vmgHeader.MaterialsCount;
		for (int i = 0; i < materialsCount; i++)
		{
			WriteMaterial(bw, matEntries[i]);
		}
	}

	public static void ObjConvertVMX(List<VMX.Obj> vmxObjs, List<Obj> vmgObjs, int Count)
	{
		for (int i = 0; i < Count; i++)
		{
			Obj item = new Obj(vmxObjs[i]);
			vmgObjs.Add(item);
		}
	}

	public static void WriteTexInfo(BinaryWriter bw, List<TexInfo> texInfo)
	{
		for (int i = 0; i < texInfo.Count; i++)
		{
			Helper.writeInt16B(bw, texInfo[i].Type);
			Helper.writeInt16B(bw, texInfo[i].Size);
			Helper.writeUInt32B(bw, texInfo[i].TileU);
			Helper.writeUInt32B(bw, texInfo[i].TileV);
			Helper.writeUInt32B(bw, texInfo[i].Unk0);
			Helper.writeUInt32B(bw, texInfo[i].Unk1);
			Helper.writeUInt32B(bw, texInfo[i].Unk2);
			Helper.writeUInt32B(bw, texInfo[i].Unk3);
			Helper.writeUInt32B(bw, texInfo[i].Unk4);
			Helper.writeUInt32B(bw, texInfo[i].Unk5);
		}
	}
}
