using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000603 RID: 1539
	public class NuclearLaunch : GameEvent
	{
		// Token: 0x060027FB RID: 10235 RVA: 0x000D8F7B File Offset: 0x000D717B
		public NuclearLaunch(TIRegionState launchingRegion)
		{
			this.launchingRegion = launchingRegion;
		}

		// Token: 0x04001DC6 RID: 7622
		public TIRegionState launchingRegion;
	}
}
