using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000650 RID: 1616
	public class ProspectingBody : GameEvent
	{
		// Token: 0x0600284A RID: 10314 RVA: 0x000D9559 File Offset: 0x000D7759
		public ProspectingBody(TIFactionState faction, TISpaceBodyState spaceBody)
		{
			this.faction = faction;
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E3D RID: 7741
		public TIFactionState faction;

		// Token: 0x04001E3E RID: 7742
		public TISpaceBodyState spaceBody;
	}
}
