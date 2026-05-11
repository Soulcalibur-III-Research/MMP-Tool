namespace SC2GCTools.Common;

internal class GX
{
	public enum TexFormat : byte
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

	public enum TexPalette : byte
	{
		IA8,
		RGB565,
		RGB5A3
	}

	public enum TexFilter : byte
	{
		Nearest,
		Linear,
		NearestMipmapNearest,
		NearestMipmapLinear,
		LinearMipmapNearest,
		LinearMipmapLinear
	}

	public enum WrapMode : byte
	{
		ClampToEdge,
		Repeat,
		MirroredRepeat
	}
}
