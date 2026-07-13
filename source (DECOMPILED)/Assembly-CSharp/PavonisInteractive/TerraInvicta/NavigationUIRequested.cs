using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D1 RID: 1489
	public class NavigationUIRequested : GameEvent
	{
		// Token: 0x060027C9 RID: 10185 RVA: 0x000D8BF6 File Offset: 0x000D6DF6
		public NavigationUIRequested(TISpaceBodyState spaceBody)
		{
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001D84 RID: 7556
		public TISpaceBodyState spaceBody;
	}
}
