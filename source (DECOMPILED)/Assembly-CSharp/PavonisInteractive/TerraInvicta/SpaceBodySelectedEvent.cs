using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000663 RID: 1635
	public class SpaceBodySelectedEvent : GameEvent
	{
		// Token: 0x0600285D RID: 10333 RVA: 0x000D9692 File Offset: 0x000D7892
		public SpaceBodySelectedEvent(TISpaceBodyState spaceBody)
		{
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E54 RID: 7764
		public TISpaceBodyState spaceBody;
	}
}
