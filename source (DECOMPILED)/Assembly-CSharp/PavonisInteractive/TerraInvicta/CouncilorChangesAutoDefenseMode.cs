using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005EF RID: 1519
	public class CouncilorChangesAutoDefenseMode : GameEvent
	{
		// Token: 0x060027E7 RID: 10215 RVA: 0x000D8DD5 File Offset: 0x000D6FD5
		public CouncilorChangesAutoDefenseMode(TICouncilorState councilor, bool setting)
		{
			this.councilor = councilor;
			this.setting = setting;
		}

		// Token: 0x04001DA6 RID: 7590
		public TICouncilorState councilor;

		// Token: 0x04001DA7 RID: 7591
		public bool setting;
	}
}
