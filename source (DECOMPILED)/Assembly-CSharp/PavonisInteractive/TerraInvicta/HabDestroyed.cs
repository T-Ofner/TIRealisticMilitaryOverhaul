using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200064A RID: 1610
	public class HabDestroyed : GameEvent
	{
		// Token: 0x06002844 RID: 10308 RVA: 0x000D9506 File Offset: 0x000D7706
		public HabDestroyed(TIHabState hab, TISpaceFleetState byFleet)
		{
			this.hab = hab;
			this.byFleet = byFleet;
		}

		// Token: 0x04001E38 RID: 7736
		public TIHabState hab;

		// Token: 0x04001E39 RID: 7737
		public TISpaceFleetState byFleet;
	}
}
