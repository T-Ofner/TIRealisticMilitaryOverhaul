using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000653 RID: 1619
	public class EarthParticulateThresholdChanges : GameEvent
	{
		// Token: 0x0600284D RID: 10317 RVA: 0x000D9594 File Offset: 0x000D7794
		public EarthParticulateThresholdChanges(int particulates)
		{
			this.particulates = particulates;
		}

		// Token: 0x04001E42 RID: 7746
		public int particulates;
	}
}
