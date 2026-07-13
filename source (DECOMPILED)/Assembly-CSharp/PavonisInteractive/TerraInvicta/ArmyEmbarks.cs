using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000616 RID: 1558
	public class ArmyEmbarks : GameEvent
	{
		// Token: 0x0600280E RID: 10254 RVA: 0x000D90C2 File Offset: 0x000D72C2
		public ArmyEmbarks(TIArmyState army)
		{
			this.army = army;
		}

		// Token: 0x04001DDF RID: 7647
		public TIArmyState army;
	}
}
