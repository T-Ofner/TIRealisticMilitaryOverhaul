using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000667 RID: 1639
	public class SpaceFacilityMapObjectSelected : GameEvent
	{
		// Token: 0x06002862 RID: 10338 RVA: 0x000D977B File Offset: 0x000D797B
		public SpaceFacilityMapObjectSelected(TIRegionSpaceFacilityState regionSpaceFacility)
		{
			this.regionSpaceFacility = regionSpaceFacility;
		}

		// Token: 0x04001E58 RID: 7768
		public TIRegionSpaceFacilityState regionSpaceFacility;
	}
}
