using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000666 RID: 1638
	public class CouncilorSelectedOffMap : GameEvent
	{
		// Token: 0x06002861 RID: 10337 RVA: 0x000D976C File Offset: 0x000D796C
		public CouncilorSelectedOffMap(TICouncilorState councilor)
		{
			this.councilor = councilor;
		}

		// Token: 0x04001E57 RID: 7767
		public TICouncilorState councilor;
	}
}
