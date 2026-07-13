using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062D RID: 1581
	public class StationSymbolVisibilityChange : GameEvent
	{
		// Token: 0x06002825 RID: 10277 RVA: 0x000D9276 File Offset: 0x000D7476
		public StationSymbolVisibilityChange(TIHabState hab, bool active)
		{
			this.hab = hab;
			this.active = active;
		}

		// Token: 0x04001E03 RID: 7683
		public TIHabState hab;

		// Token: 0x04001E04 RID: 7684
		public bool active;
	}
}
