using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F7 RID: 1527
	public class CouncilorValuesChanged : GameEvent
	{
		// Token: 0x060027EF RID: 10223 RVA: 0x000D8E8D File Offset: 0x000D708D
		public CouncilorValuesChanged(TICouncilorState councilor)
		{
			this.councilor = councilor;
		}

		// Token: 0x04001DB7 RID: 7607
		public TICouncilorState councilor;
	}
}
