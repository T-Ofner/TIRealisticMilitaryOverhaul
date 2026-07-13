using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003C3 RID: 963
	internal struct AttrManyRegSym2
	{
		// Token: 0x04000DBC RID: 3516
		internal uint typind;

		// Token: 0x04000DBD RID: 3517
		internal uint offCod;

		// Token: 0x04000DBE RID: 3518
		internal ushort segCod;

		// Token: 0x04000DBF RID: 3519
		internal ushort flags;

		// Token: 0x04000DC0 RID: 3520
		internal ushort count;

		// Token: 0x04000DC1 RID: 3521
		internal ushort[] reg;

		// Token: 0x04000DC2 RID: 3522
		internal string name;
	}
}
