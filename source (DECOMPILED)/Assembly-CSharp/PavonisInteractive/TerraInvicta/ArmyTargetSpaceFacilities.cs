using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000691 RID: 1681
	public class ArmyTargetSpaceFacilities : GameEvent
	{
		// Token: 0x0600288C RID: 10380 RVA: 0x000D9A31 File Offset: 0x000D7C31
		public ArmyTargetSpaceFacilities(TIArmyState army, IOperation operationTemplate)
		{
			this.army = army;
			this.operationTemplate = operationTemplate;
		}

		// Token: 0x04001E8B RID: 7819
		public TIArmyState army;

		// Token: 0x04001E8C RID: 7820
		public IOperation operationTemplate;
	}
}
