using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062E RID: 1582
	public class MoonSymbolVisibilityChange : GameEvent
	{
		// Token: 0x06002826 RID: 10278 RVA: 0x000D928C File Offset: 0x000D748C
		public MoonSymbolVisibilityChange(TISpaceBodyState moon, bool active)
		{
			this.moon = moon;
			this.active = active;
		}

		// Token: 0x04001E05 RID: 7685
		public TISpaceBodyState moon;

		// Token: 0x04001E06 RID: 7686
		public bool active;
	}
}
