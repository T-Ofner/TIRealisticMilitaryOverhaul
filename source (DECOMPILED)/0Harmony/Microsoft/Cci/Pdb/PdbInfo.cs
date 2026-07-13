using System;
using System.Collections.Generic;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200041F RID: 1055
	internal class PdbInfo
	{
		// Token: 0x04000F90 RID: 3984
		public PdbFunction[] Functions;

		// Token: 0x04000F91 RID: 3985
		public Dictionary<uint, PdbTokenLine> TokenToSourceMapping;

		// Token: 0x04000F92 RID: 3986
		public string SourceServerData;

		// Token: 0x04000F93 RID: 3987
		public int Age;

		// Token: 0x04000F94 RID: 3988
		public Guid Guid;

		// Token: 0x04000F95 RID: 3989
		public byte[] SourceLinkData;
	}
}
