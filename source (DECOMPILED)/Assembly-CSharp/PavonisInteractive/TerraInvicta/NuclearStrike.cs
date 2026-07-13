using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000604 RID: 1540
	public class NuclearStrike : GameEvent
	{
		// Token: 0x060027FC RID: 10236 RVA: 0x000D8F8A File Offset: 0x000D718A
		public NuclearStrike(TINationState attackingNation, TIRegionState targetRegion)
		{
			this.attackingNation = attackingNation;
			this.targetRegion = targetRegion;
		}

		// Token: 0x04001DC7 RID: 7623
		public TINationState attackingNation;

		// Token: 0x04001DC8 RID: 7624
		public TIRegionState targetRegion;
	}
}
