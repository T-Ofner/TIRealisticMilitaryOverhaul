using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000803 RID: 2051
	public class SkirmishModeSettings
	{
		// Token: 0x06004A04 RID: 18948 RVA: 0x001EF5F9 File Offset: 0x001ED7F9
		public SkirmishModeSettings(List<TISpaceFleetTemplate> fleetTemplates, TIHabTemplate habTemplate, List<TISpaceShipTemplate> importedShips)
		{
			this.fleetTemplates = fleetTemplates;
			this.habTemplate = habTemplate;
			this.importedShips = importedShips;
		}

		// Token: 0x04002AED RID: 10989
		public List<TISpaceFleetTemplate> fleetTemplates;

		// Token: 0x04002AEE RID: 10990
		public TIHabTemplate habTemplate;

		// Token: 0x04002AEF RID: 10991
		public List<TISpaceShipTemplate> importedShips;
	}
}
