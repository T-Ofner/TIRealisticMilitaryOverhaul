using System;

namespace System.Security.Policy
{
	// Token: 0x0200056C RID: 1388
	internal interface IBuiltInEvidence
	{
		// Token: 0x06003E59 RID: 15961
		int GetRequiredSize(bool verbose);

		// Token: 0x06003E5A RID: 15962
		int InitFromBuffer(char[] buffer, int position);

		// Token: 0x06003E5B RID: 15963
		int OutputToBuffer(char[] buffer, int position, bool verbose);
	}
}
