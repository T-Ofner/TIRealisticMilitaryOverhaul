using System;

namespace Mono.Cecil
{
	// Token: 0x02000256 RID: 598
	internal interface IModifierType
	{
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000DDC RID: 3548
		TypeReference ModifierType { get; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000DDD RID: 3549
		TypeReference ElementType { get; }
	}
}
