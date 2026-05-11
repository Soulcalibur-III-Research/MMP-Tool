using System.Collections.Generic;
using System.IO;

namespace SC2GCTools.Common;

internal class VMX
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

		public int VXTOffset;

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
			Magic = 1447909422u;
			Version = 4;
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
			VXTOffset = 0;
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
			Magic = Helper.readUInt32L(br);
			Version = br.ReadByte();
			Unk01 = br.ReadByte();
			Unk02 = br.ReadByte();
			Unk03 = br.ReadByte();
			Unk04 = br.ReadByte();
			Contents = br.ReadByte();
			MatricesCount = br.ReadInt16();
			Objects1Count = br.ReadInt16();
			Objects2Count = br.ReadInt16();
			Objects3Count = br.ReadInt16();
			BonesCount = br.ReadInt16();
			MaterialsCount = br.ReadInt16();
			MeshCount = br.ReadInt16();
			VXTOffset = Helper.readInt32L(br);
			MaterialOffset = Helper.readInt32L(br);
			TextureTableOffset = Helper.readInt32L(br);
			MatrixTableOffset = Helper.readInt32L(br);
			Unk01Offset = Helper.readInt32L(br);
			Object1Offset = Helper.readInt32L(br);
			Object2Offset = Helper.readInt32L(br);
			Object3Offset = Helper.readInt32L(br);
			WeightTableOffset = Helper.readInt32L(br);
			Unk02Offset = Helper.readInt32L(br);
			BoneOffset = Helper.readInt32L(br);
			NameOffset = Helper.readInt32L(br);
			Unk03Offset = Helper.readInt32L(br);
		}
	}

	public class Obj
	{
		public short ObjType;

		public short PrimType;

		public int FaceCount;

		public uint MatrixOffset;

		public uint MaterialOffset;

		public uint FaceOffset;

		public uint Buffer1Offset;

		public uint Buffer2Offset;

		public uint Buffer3Offset;

		public uint Buffer4Offset;

		public uint UnkE;

		public Obj()
		{
			ObjType = 0;
			PrimType = 0;
			FaceCount = 0;
			MatrixOffset = 0u;
			MaterialOffset = 0u;
			FaceOffset = 0u;
			Buffer1Offset = 0u;
			Buffer2Offset = 0u;
			Buffer3Offset = 0u;
			Buffer4Offset = 0u;
			UnkE = 0u;
		}

		public Obj(BinaryReader br)
		{
			ObjType = br.ReadInt16();
			PrimType = br.ReadInt16();
			FaceCount = Helper.readInt32L(br);
			MatrixOffset = Helper.readUInt32L(br);
			MaterialOffset = Helper.readUInt32L(br);
			FaceOffset = Helper.readUInt32L(br);
			Buffer1Offset = Helper.readUInt32L(br);
			Buffer2Offset = Helper.readUInt32L(br);
			Buffer3Offset = Helper.readUInt32L(br);
			Buffer4Offset = Helper.readUInt32L(br);
			UnkE = Helper.readUInt32L(br);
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
			Type = br.ReadInt16();
			Size = br.ReadInt16();
			if (Type != -1)
			{
				TileU = Helper.readUInt32L(br);
				TileV = Helper.readUInt32L(br);
				Unk0 = Helper.readUInt32L(br);
				Unk1 = Helper.readUInt32L(br);
				Unk2 = Helper.readUInt32L(br);
				Unk3 = Helper.readUInt32L(br);
				Unk4 = Helper.readUInt32L(br);
				Unk5 = Helper.readUInt32L(br);
			}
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

		public WeightInfo()
		{
		}

		public WeightInfo(BinaryReader br)
		{
			VertCount1 = Helper.readInt32L(br);
			VertCount2 = Helper.readInt32L(br);
			VertCount3 = Helper.readInt32L(br);
			VertCount4 = Helper.readInt32L(br);
			BufferOffset = Helper.readInt32L(br);
			VertBuffer1Off = Helper.readInt32L(br);
			VertBuffer2Off = Helper.readInt32L(br);
		}
	}

	public class Material
	{
		public uint Type;

		public uint OpacitySrc;

		public int VXTOffset1;

		public int VXTOffset2;

		public int VXTOffset3;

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
			OpacitySrc = Helper.readUInt32L(br);
			VXTOffset1 = Helper.readInt32L(br);
			VXTOffset2 = Helper.readInt32L(br);
			VXTOffset3 = Helper.readInt32L(br);
			Map1Offset = Helper.readInt32L(br);
			Map2Offset = Helper.readInt32L(br);
			Map3Offset = Helper.readInt32L(br);
			Color1R = Helper.readUInt32L(br);
			Color1G = Helper.readUInt32L(br);
			Color1B = Helper.readUInt32L(br);
			Color1A = Helper.readUInt32L(br);
			Color2R = Helper.readUInt32L(br);
			Color2G = Helper.readUInt32L(br);
			Color2B = Helper.readUInt32L(br);
			Color2A = Helper.readUInt32L(br);
			Color3R = Helper.readUInt32L(br);
			Color3G = Helper.readUInt32L(br);
			Color3B = Helper.readUInt32L(br);
			Color3A = Helper.readUInt32L(br);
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

		public uint NameOffset;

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
			EndX = Helper.readUInt32L_NoAlign(br);
			EndY = Helper.readUInt32L_NoAlign(br);
			EndZ = Helper.readUInt32L_NoAlign(br);
			EndScale = Helper.readUInt32L_NoAlign(br);
			StartX = Helper.readUInt32L_NoAlign(br);
			StartY = Helper.readUInt32L_NoAlign(br);
			StartZ = Helper.readUInt32L_NoAlign(br);
			StartScale = Helper.readUInt32L_NoAlign(br);
			RotX = Helper.readUInt32L_NoAlign(br);
			RotY = Helper.readUInt32L_NoAlign(br);
			RotZ = Helper.readUInt32L_NoAlign(br);
			NameOffset = Helper.readUInt32L_NoAlign(br);
			UnkF1 = Helper.readUInt32L_NoAlign(br);
			UnkF2 = Helper.readUInt32L_NoAlign(br);
			UnkF3 = Helper.readUInt32L_NoAlign(br);
			Unk1 = br.ReadByte();
			ParentIdx = br.ReadByte();
			Idx = br.ReadByte();
			Unk3 = br.ReadByte();
		}
	}

	public class Vert
	{
		public uint PosX;

		public uint PosY;

		public uint PosZ;

		public uint PosScale;

		public uint NmlX;

		public uint NmlY;

		public uint NmlZ;

		public uint NmlScale;

		public Vert()
		{
		}

		public Vert(BinaryReader br)
		{
			PosX = Helper.readUInt32L(br);
			PosY = Helper.readUInt32L(br);
			PosZ = Helper.readUInt32L(br);
			PosScale = Helper.readUInt32L(br);
			NmlX = Helper.readUInt32L(br);
			NmlY = Helper.readUInt32L(br);
			NmlZ = Helper.readUInt32L(br);
			NmlScale = Helper.readUInt32L(br);
		}
	}

	public class Tvert
	{
		public byte R;

		public byte G;

		public byte B;

		public byte A;

		public uint U;

		public uint V;

		public Tvert()
		{
		}

		public Tvert(BinaryReader br)
		{
			R = br.ReadByte();
			G = br.ReadByte();
			B = br.ReadByte();
			A = br.ReadByte();
			U = Helper.readUInt32L(br);
			V = Helper.readUInt32L(br);
		}
	}

	public class ObjBuffer
	{
		public uint PosX;

		public uint PosY;

		public uint PosZ;

		public float NmlX;

		public float NmlY;

		public float NmlZ;

		public byte R;

		public byte G;

		public byte B;

		public byte A;

		public float U;

		public float V;

		public uint Unk;

		public ObjBuffer()
		{
		}

		public ObjBuffer(BinaryReader br)
		{
			PosX = Helper.readUInt32L(br);
			PosY = Helper.readUInt32L(br);
			PosZ = Helper.readUInt32L(br);
			NmlX = Helper.readFloatL(br);
			NmlY = Helper.readFloatL(br);
			NmlZ = Helper.readFloatL(br);
			R = br.ReadByte();
			G = br.ReadByte();
			B = br.ReadByte();
			A = br.ReadByte();
			U = Helper.readFloatL(br);
			V = Helper.readFloatL(br);
			Unk = Helper.readUInt32L(br);
		}
	}

	public class Weight
	{
		public uint PosX;

		public uint PosY;

		public uint PosZ;

		public uint BoneWeight;

		public uint NmlX;

		public uint NmlY;

		public uint NmlZ;

		public uint BoneIdx;

		public Weight()
		{
		}

		public Weight(BinaryReader br)
		{
			PosX = Helper.readUInt32L(br);
			PosY = Helper.readUInt32L(br);
			PosZ = Helper.readUInt32L(br);
			BoneWeight = Helper.readUInt32L(br);
			NmlX = Helper.readUInt32L(br);
			NmlY = Helper.readUInt32L(br);
			NmlZ = Helper.readUInt32L(br);
			BoneIdx = Helper.readUInt32L(br);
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
			F0 = Helper.readUInt32L(br);
			F1 = Helper.readUInt32L(br);
			F2 = Helper.readUInt32L(br);
			F3 = Helper.readUInt32L(br);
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

		public byte[] Pad = new byte[320];

		public Matrix()
		{
		}

		public Matrix(BinaryReader br)
		{
			Unk0 = br.ReadByte();
			BoneIdx = br.ReadByte();
			Unk1 = br.ReadInt16();
			Unk2 = Helper.readInt32L(br);
			Unk3 = Helper.readInt32L(br);
			Unk4 = Helper.readInt32L(br);
			M0 = new Vec4(br);
			M1 = new Vec4(br);
			M2 = new Vec4(br);
			M3 = new Vec4(br);
			Pad = br.ReadBytes(320);
		}
	}

	public static void ReadObjects(BinaryReader br, List<Obj> Objs, int Count)
	{
		for (int i = 0; i < Count; i++)
		{
			Obj item = new Obj(br);
			Objs.Add(item);
		}
	}
}
