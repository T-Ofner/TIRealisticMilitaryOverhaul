using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000692 RID: 1682
	public class ArmyTargetAlienAsset : GameEvent
	{
		// Token: 0x0600288D RID: 10381 RVA: 0x000D9A47 File Offset: 0x000D7C47
		public ArmyTargetAlienAsset(TIArmyState army, IOperation operationTemplate)
		{
			this.army = army;
			this.operationTemplate = operationTemplate;
		}

		// Token: 0x04001E8D RID: 7821
		public TIArmyState army;

		// Token: 0x04001E8E RID: 7822
		public IOperation operationTemplate;
	}
}
