using System;

namespace Mono.Cecil
{
	// Token: 0x02000276 RID: 630
	internal enum SecurityAction : ushort
	{
		// Token: 0x040004E3 RID: 1251
		Request = 1,
		// Token: 0x040004E4 RID: 1252
		Demand,
		// Token: 0x040004E5 RID: 1253
		Assert,
		// Token: 0x040004E6 RID: 1254
		Deny,
		// Token: 0x040004E7 RID: 1255
		PermitOnly,
		// Token: 0x040004E8 RID: 1256
		LinkDemand,
		// Token: 0x040004E9 RID: 1257
		InheritDemand,
		// Token: 0x040004EA RID: 1258
		RequestMinimum,
		// Token: 0x040004EB RID: 1259
		RequestOptional,
		// Token: 0x040004EC RID: 1260
		RequestRefuse,
		// Token: 0x040004ED RID: 1261
		PreJitGrant,
		// Token: 0x040004EE RID: 1262
		PreJitDeny,
		// Token: 0x040004EF RID: 1263
		NonCasDemand,
		// Token: 0x040004F0 RID: 1264
		NonCasLinkDemand,
		// Token: 0x040004F1 RID: 1265
		NonCasInheritance
	}
}
