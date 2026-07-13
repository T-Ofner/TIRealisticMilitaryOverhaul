using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000682 RID: 1666
	public class MissionOptionsForTargetRequested : GameEvent
	{
		// Token: 0x0600287D RID: 10365 RVA: 0x000D9917 File Offset: 0x000D7B17
		public MissionOptionsForTargetRequested(TIGameState target)
		{
			this.target = target;
		}

		// Token: 0x04001E74 RID: 7796
		public TIGameState target;
	}
}
