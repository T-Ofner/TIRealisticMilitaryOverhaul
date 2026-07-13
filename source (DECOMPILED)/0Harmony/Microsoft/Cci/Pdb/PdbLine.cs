using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000420 RID: 1056
	internal struct PdbLine
	{
		// Token: 0x0600168D RID: 5773 RVA: 0x000476F5 File Offset: 0x000458F5
		internal PdbLine(uint offset, uint lineBegin, ushort colBegin, uint lineEnd, ushort colEnd)
		{
			this.offset = offset;
			this.lineBegin = lineBegin;
			this.colBegin = colBegin;
			this.lineEnd = lineEnd;
			this.colEnd = colEnd;
		}

		// Token: 0x04000F96 RID: 3990
		internal uint offset;

		// Token: 0x04000F97 RID: 3991
		internal uint lineBegin;

		// Token: 0x04000F98 RID: 3992
		internal uint lineEnd;

		// Token: 0x04000F99 RID: 3993
		internal ushort colBegin;

		// Token: 0x04000F9A RID: 3994
		internal ushort colEnd;
	}
}
