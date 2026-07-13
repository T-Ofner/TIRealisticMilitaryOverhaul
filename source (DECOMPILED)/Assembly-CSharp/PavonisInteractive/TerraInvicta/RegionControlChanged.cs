using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FC RID: 1532
	public class RegionControlChanged : GameEvent
	{
		// Token: 0x060027F4 RID: 10228 RVA: 0x000D8EDF File Offset: 0x000D70DF
		public RegionControlChanged(TIRegionState region, TINationState oldNation, TINationState newNation)
		{
			this.region = region;
			this.oldNation = oldNation;
			this.newNation = newNation;
		}

		// Token: 0x04001DBD RID: 7613
		public TIRegionState region;

		// Token: 0x04001DBE RID: 7614
		public TINationState oldNation;

		// Token: 0x04001DBF RID: 7615
		public TINationState newNation;
	}
}
