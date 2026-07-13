using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000660 RID: 1632
	public class ArmyMapItemSelected : GameEvent
	{
		// Token: 0x0600285A RID: 10330 RVA: 0x000D9665 File Offset: 0x000D7865
		public ArmyMapItemSelected(TIArmyState army)
		{
			this.army = army;
		}

		// Token: 0x04001E51 RID: 7761
		public TIArmyState army;
	}
}
