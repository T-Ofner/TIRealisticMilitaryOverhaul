using System;
using System.IO;

namespace System.Reflection.Emit
{
	// Token: 0x02000345 RID: 837
	internal struct MonoResource
	{
		// Token: 0x0400138D RID: 5005
		public byte[] data;

		// Token: 0x0400138E RID: 5006
		public string name;

		// Token: 0x0400138F RID: 5007
		public string filename;

		// Token: 0x04001390 RID: 5008
		public ResourceAttributes attrs;

		// Token: 0x04001391 RID: 5009
		public int offset;

		// Token: 0x04001392 RID: 5010
		public Stream stream;
	}
}
