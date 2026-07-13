using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000635 RID: 1589
	public class STOFireMission_Base : GameEvent
	{
		// Token: 0x0600282D RID: 10285 RVA: 0x000D935C File Offset: 0x000D755C
		public STOFireMission_Base(TIHabModuleState shooter, TISpaceShipState target, TIDateTime time)
		{
			this.shooter = shooter;
			this.target = target;
			this.time = time;
		}

		// Token: 0x04001E17 RID: 7703
		public TIHabModuleState shooter;

		// Token: 0x04001E18 RID: 7704
		public TISpaceShipState target;

		// Token: 0x04001E19 RID: 7705
		public TIDateTime time;
	}
}
