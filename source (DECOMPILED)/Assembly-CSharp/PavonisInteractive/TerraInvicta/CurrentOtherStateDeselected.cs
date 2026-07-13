using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066B RID: 1643
	public class CurrentOtherStateDeselected : GameEvent
	{
		// Token: 0x06002866 RID: 10342 RVA: 0x000D97BE File Offset: 0x000D79BE
		public CurrentOtherStateDeselected(TIGameState oldSelectedState, TIGameState newSelectedState = null)
		{
			this.oldSelectedState = oldSelectedState;
			this.newSelectedState = newSelectedState;
		}

		// Token: 0x04001E5D RID: 7773
		public TIGameState oldSelectedState;

		// Token: 0x04001E5E RID: 7774
		public TIGameState newSelectedState;
	}
}
