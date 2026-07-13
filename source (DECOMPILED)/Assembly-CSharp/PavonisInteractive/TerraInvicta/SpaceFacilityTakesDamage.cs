using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061E RID: 1566
	public class SpaceFacilityTakesDamage : GameEvent
	{
		// Token: 0x06002816 RID: 10262 RVA: 0x000D9148 File Offset: 0x000D7348
		public SpaceFacilityTakesDamage(TIRegionSpaceFacilityState state)
		{
			this.state = state;
		}

		// Token: 0x04001DE9 RID: 7657
		public TIRegionSpaceFacilityState state;
	}
}
