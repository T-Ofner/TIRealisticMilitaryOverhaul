using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000669 RID: 1641
	public class AlienRegionMapEntitySelected : GameEvent
	{
		// Token: 0x06002864 RID: 10340 RVA: 0x000D9799 File Offset: 0x000D7999
		public AlienRegionMapEntitySelected(TIRegionAlienEntityState alienEntity)
		{
			this.alienEntity = alienEntity;
		}

		// Token: 0x04001E5A RID: 7770
		public TIRegionAlienEntityState alienEntity;
	}
}
