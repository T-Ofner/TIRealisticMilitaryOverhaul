using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F6 RID: 1526
	public class CouncilCompositionChanged : GameEvent
	{
		// Token: 0x060027EE RID: 10222 RVA: 0x000D8E68 File Offset: 0x000D7068
		public CouncilCompositionChanged(TIFactionState council, TICouncilorState councilor, TIGameState location, bool joining)
		{
			this.council = council;
			this.councilor = councilor;
			this.joining = joining;
			this.location = location;
		}

		// Token: 0x04001DB3 RID: 7603
		public TIFactionState council;

		// Token: 0x04001DB4 RID: 7604
		public TIGameState location;

		// Token: 0x04001DB5 RID: 7605
		public TICouncilorState councilor;

		// Token: 0x04001DB6 RID: 7606
		public bool joining;
	}
}
