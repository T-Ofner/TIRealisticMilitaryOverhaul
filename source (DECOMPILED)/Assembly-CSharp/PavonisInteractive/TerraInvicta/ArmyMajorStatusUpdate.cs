using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061B RID: 1563
	public class ArmyMajorStatusUpdate : GameEvent
	{
		// Token: 0x06002813 RID: 10259 RVA: 0x000D911B File Offset: 0x000D731B
		public ArmyMajorStatusUpdate(TIArmyState army)
		{
			this.army = army;
		}

		// Token: 0x04001DE6 RID: 7654
		public TIArmyState army;
	}
}
