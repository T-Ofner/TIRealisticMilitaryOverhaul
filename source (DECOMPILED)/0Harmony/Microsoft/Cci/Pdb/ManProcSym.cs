using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003D9 RID: 985
	internal struct ManProcSym
	{
		// Token: 0x04000E1F RID: 3615
		internal uint parent;

		// Token: 0x04000E20 RID: 3616
		internal uint end;

		// Token: 0x04000E21 RID: 3617
		internal uint next;

		// Token: 0x04000E22 RID: 3618
		internal uint len;

		// Token: 0x04000E23 RID: 3619
		internal uint dbgStart;

		// Token: 0x04000E24 RID: 3620
		internal uint dbgEnd;

		// Token: 0x04000E25 RID: 3621
		internal uint token;

		// Token: 0x04000E26 RID: 3622
		internal uint off;

		// Token: 0x04000E27 RID: 3623
		internal ushort seg;

		// Token: 0x04000E28 RID: 3624
		internal byte flags;

		// Token: 0x04000E29 RID: 3625
		internal ushort retReg;

		// Token: 0x04000E2A RID: 3626
		internal string name;
	}
}
