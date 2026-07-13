using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000905 RID: 2309
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.INVOKEKIND instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum INVOKEKIND
	{
		// Token: 0x04002D5B RID: 11611
		INVOKE_FUNC = 1,
		// Token: 0x04002D5C RID: 11612
		INVOKE_PROPERTYGET,
		// Token: 0x04002D5D RID: 11613
		INVOKE_PROPERTYPUT = 4,
		// Token: 0x04002D5E RID: 11614
		INVOKE_PROPERTYPUTREF = 8
	}
}
