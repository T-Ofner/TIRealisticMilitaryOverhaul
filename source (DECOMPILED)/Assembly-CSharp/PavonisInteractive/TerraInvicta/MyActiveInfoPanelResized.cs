using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C5 RID: 1477
	public class MyActiveInfoPanelResized : GameEvent
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x000D8B42 File Offset: 0x000D6D42
		public MyActiveInfoPanelResized(float height_px)
		{
			this.height_px = height_px;
		}

		// Token: 0x04001D78 RID: 7544
		public float height_px;
	}
}
