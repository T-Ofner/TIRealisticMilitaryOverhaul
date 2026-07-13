using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000678 RID: 1656
	public class DeTargetHabSites : GameEvent
	{
		// Token: 0x06002873 RID: 10355 RVA: 0x000D98B2 File Offset: 0x000D7AB2
		public DeTargetHabSites(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001E71 RID: 7793
		public TIFactionState faction;
	}
}
