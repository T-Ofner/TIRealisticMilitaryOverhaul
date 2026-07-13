using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005CB RID: 1483
	public class CouncilorDetailRequested : GameEvent
	{
		// Token: 0x060027C3 RID: 10179 RVA: 0x000D8B95 File Offset: 0x000D6D95
		public CouncilorDetailRequested(TICouncilorState councilor)
		{
			this.councilor = councilor;
		}

		// Token: 0x04001D7D RID: 7549
		public TICouncilorState councilor;
	}
}
