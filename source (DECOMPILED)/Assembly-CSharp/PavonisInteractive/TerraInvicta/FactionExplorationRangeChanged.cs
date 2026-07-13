using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000652 RID: 1618
	public class FactionExplorationRangeChanged : GameEvent
	{
		// Token: 0x0600284C RID: 10316 RVA: 0x000D9585 File Offset: 0x000D7785
		public FactionExplorationRangeChanged(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001E41 RID: 7745
		public TIFactionState faction;
	}
}
