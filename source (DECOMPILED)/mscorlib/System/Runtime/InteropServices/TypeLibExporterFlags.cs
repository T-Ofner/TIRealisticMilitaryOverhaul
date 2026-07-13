using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000929 RID: 2345
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TypeLibExporterFlags
	{
		// Token: 0x04002DF1 RID: 11761
		OnlyReferenceRegistered = 1,
		// Token: 0x04002DF2 RID: 11762
		None = 0,
		// Token: 0x04002DF3 RID: 11763
		CallerResolvedReferences = 2,
		// Token: 0x04002DF4 RID: 11764
		OldNames = 4,
		// Token: 0x04002DF5 RID: 11765
		ExportAs32Bit = 16,
		// Token: 0x04002DF6 RID: 11766
		ExportAs64Bit = 32
	}
}
