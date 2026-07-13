using System;

namespace Mono.Cecil
{
	// Token: 0x02000267 RID: 615
	[Flags]
	internal enum ParameterAttributes : ushort
	{
		// Token: 0x040004A2 RID: 1186
		None = 0,
		// Token: 0x040004A3 RID: 1187
		In = 1,
		// Token: 0x040004A4 RID: 1188
		Out = 2,
		// Token: 0x040004A5 RID: 1189
		Lcid = 4,
		// Token: 0x040004A6 RID: 1190
		Retval = 8,
		// Token: 0x040004A7 RID: 1191
		Optional = 16,
		// Token: 0x040004A8 RID: 1192
		HasDefault = 4096,
		// Token: 0x040004A9 RID: 1193
		HasFieldMarshal = 8192,
		// Token: 0x040004AA RID: 1194
		Unused = 53216
	}
}
