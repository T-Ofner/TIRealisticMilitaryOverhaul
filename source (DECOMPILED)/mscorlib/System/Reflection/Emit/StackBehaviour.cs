using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200037E RID: 894
	[ComVisible(true)]
	[Serializable]
	public enum StackBehaviour
	{
		// Token: 0x040015E6 RID: 5606
		Pop0,
		// Token: 0x040015E7 RID: 5607
		Pop1,
		// Token: 0x040015E8 RID: 5608
		Pop1_pop1,
		// Token: 0x040015E9 RID: 5609
		Popi,
		// Token: 0x040015EA RID: 5610
		Popi_pop1,
		// Token: 0x040015EB RID: 5611
		Popi_popi,
		// Token: 0x040015EC RID: 5612
		Popi_popi8,
		// Token: 0x040015ED RID: 5613
		Popi_popi_popi,
		// Token: 0x040015EE RID: 5614
		Popi_popr4,
		// Token: 0x040015EF RID: 5615
		Popi_popr8,
		// Token: 0x040015F0 RID: 5616
		Popref,
		// Token: 0x040015F1 RID: 5617
		Popref_pop1,
		// Token: 0x040015F2 RID: 5618
		Popref_popi,
		// Token: 0x040015F3 RID: 5619
		Popref_popi_popi,
		// Token: 0x040015F4 RID: 5620
		Popref_popi_popi8,
		// Token: 0x040015F5 RID: 5621
		Popref_popi_popr4,
		// Token: 0x040015F6 RID: 5622
		Popref_popi_popr8,
		// Token: 0x040015F7 RID: 5623
		Popref_popi_popref,
		// Token: 0x040015F8 RID: 5624
		Push0,
		// Token: 0x040015F9 RID: 5625
		Push1,
		// Token: 0x040015FA RID: 5626
		Push1_push1,
		// Token: 0x040015FB RID: 5627
		Pushi,
		// Token: 0x040015FC RID: 5628
		Pushi8,
		// Token: 0x040015FD RID: 5629
		Pushr4,
		// Token: 0x040015FE RID: 5630
		Pushr8,
		// Token: 0x040015FF RID: 5631
		Pushref,
		// Token: 0x04001600 RID: 5632
		Varpop,
		// Token: 0x04001601 RID: 5633
		Varpush,
		// Token: 0x04001602 RID: 5634
		Popref_popi_pop1
	}
}
