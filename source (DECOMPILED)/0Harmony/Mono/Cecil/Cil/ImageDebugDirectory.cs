using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E8 RID: 744
	internal struct ImageDebugDirectory
	{
		// Token: 0x04000972 RID: 2418
		public const int Size = 28;

		// Token: 0x04000973 RID: 2419
		public int Characteristics;

		// Token: 0x04000974 RID: 2420
		public int TimeDateStamp;

		// Token: 0x04000975 RID: 2421
		public short MajorVersion;

		// Token: 0x04000976 RID: 2422
		public short MinorVersion;

		// Token: 0x04000977 RID: 2423
		public ImageDebugType Type;

		// Token: 0x04000978 RID: 2424
		public int SizeOfData;

		// Token: 0x04000979 RID: 2425
		public int AddressOfRawData;

		// Token: 0x0400097A RID: 2426
		public int PointerToRawData;
	}
}
