using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F5 RID: 1525
	public class CouncilorPositionUpdated : GameEvent
	{
		// Token: 0x060027ED RID: 10221 RVA: 0x000D8E52 File Offset: 0x000D7052
		public CouncilorPositionUpdated(TICouncilorState councilor, TIGameState location)
		{
			this.councilor = councilor;
			this.location = location;
		}

		// Token: 0x04001DB1 RID: 7601
		public TICouncilorState councilor;

		// Token: 0x04001DB2 RID: 7602
		public TIGameState location;
	}
}
