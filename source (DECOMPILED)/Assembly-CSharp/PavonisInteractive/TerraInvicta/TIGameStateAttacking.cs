using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060D RID: 1549
	public class TIGameStateAttacking : GameEvent
	{
		// Token: 0x06002805 RID: 10245 RVA: 0x000D9018 File Offset: 0x000D7218
		public TIGameStateAttacking(TIGameState gameState)
		{
			this.gameState = gameState;
		}

		// Token: 0x04001DD1 RID: 7633
		public TIGameState gameState;
	}
}
