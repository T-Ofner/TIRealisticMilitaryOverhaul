using System;

namespace UnityEngine
{
	// Token: 0x02000143 RID: 323
	[Flags]
	public enum ComputeBufferType
	{
		// Token: 0x040003CF RID: 975
		Default = 0,
		// Token: 0x040003D0 RID: 976
		Raw = 1,
		// Token: 0x040003D1 RID: 977
		Append = 2,
		// Token: 0x040003D2 RID: 978
		Counter = 4,
		// Token: 0x040003D3 RID: 979
		Constant = 8,
		// Token: 0x040003D4 RID: 980
		Structured = 16,
		// Token: 0x040003D5 RID: 981
		[Obsolete("Enum member DrawIndirect has been deprecated. Use IndirectArguments instead (UnityUpgradable) -> IndirectArguments", false)]
		DrawIndirect = 256,
		// Token: 0x040003D6 RID: 982
		IndirectArguments = 256,
		// Token: 0x040003D7 RID: 983
		[Obsolete("Enum member GPUMemory has been deprecated. All compute buffers now follow the behavior previously defined by this member.", false)]
		GPUMemory = 512
	}
}
