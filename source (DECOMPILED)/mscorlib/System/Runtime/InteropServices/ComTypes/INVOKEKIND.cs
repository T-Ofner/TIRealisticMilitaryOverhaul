using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200099B RID: 2459
	[Flags]
	[Serializable]
	public enum INVOKEKIND
	{
		// Token: 0x04002EC1 RID: 11969
		INVOKE_FUNC = 1,
		// Token: 0x04002EC2 RID: 11970
		INVOKE_PROPERTYGET = 2,
		// Token: 0x04002EC3 RID: 11971
		INVOKE_PROPERTYPUT = 4,
		// Token: 0x04002EC4 RID: 11972
		INVOKE_PROPERTYPUTREF = 8
	}
}
