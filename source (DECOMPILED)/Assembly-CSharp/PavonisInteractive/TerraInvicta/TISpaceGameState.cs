using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B3 RID: 1971
	public abstract class TISpaceGameState : TIGameState
	{
		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x001BD158 File Offset: 0x001BB358
		// (set) Token: 0x06004429 RID: 17449 RVA: 0x001BD160 File Offset: 0x001BB360
		public virtual TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x001BD169 File Offset: 0x001BB369
		public override bool isSpaceGameState
		{
			get
			{
				return true;
			}
		}
	}
}
