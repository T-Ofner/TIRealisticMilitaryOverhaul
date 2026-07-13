using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000657 RID: 1623
	public class GameStateNameChanged : GameEvent
	{
		// Token: 0x06002851 RID: 10321 RVA: 0x000D95DE File Offset: 0x000D77DE
		public GameStateNameChanged(TIGameState state)
		{
			this.state = state;
		}

		// Token: 0x04001E48 RID: 7752
		public TIGameState state;
	}
}
