using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003C2 RID: 962
	internal struct AttrManyRegSym
	{
		// Token: 0x04000DB5 RID: 3509
		internal uint typind;

		// Token: 0x04000DB6 RID: 3510
		internal uint offCod;

		// Token: 0x04000DB7 RID: 3511
		internal ushort segCod;

		// Token: 0x04000DB8 RID: 3512
		internal ushort flags;

		// Token: 0x04000DB9 RID: 3513
		internal byte count;

		// Token: 0x04000DBA RID: 3514
		internal byte[] reg;

		// Token: 0x04000DBB RID: 3515
		internal string name;
	}
}
