using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B9 RID: 1465
	public class GameStateArchived : GameEvent
	{
		// Token: 0x060027B1 RID: 10161 RVA: 0x000D8A64 File Offset: 0x000D6C64
		public GameStateArchived(TIGameState gameState)
		{
			this.gameState = gameState;
		}

		// Token: 0x04001D66 RID: 7526
		public TIGameState gameState;
	}
}
