using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B6 RID: 1462
	public class MapActivationChangedEvent : GameEvent
	{
		// Token: 0x060027AE RID: 10158 RVA: 0x000D8A30 File Offset: 0x000D6C30
		public MapActivationChangedEvent(bool active, MapController map)
		{
			this.active = active;
			this.map = map;
		}

		// Token: 0x04001D62 RID: 7522
		public bool active;

		// Token: 0x04001D63 RID: 7523
		public MapController map;
	}
}
