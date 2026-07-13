using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061D RID: 1565
	public class ArmyPathChanged : GameEvent
	{
		// Token: 0x06002815 RID: 10261 RVA: 0x000D9139 File Offset: 0x000D7339
		public ArmyPathChanged(TIArmyState army)
		{
			this.army = army;
		}

		// Token: 0x04001DE8 RID: 7656
		public TIArmyState army;
	}
}
