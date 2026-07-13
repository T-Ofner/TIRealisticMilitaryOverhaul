using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E4 RID: 1508
	public class ControlPointDataUpdated : GameEvent
	{
		// Token: 0x060027DC RID: 10204 RVA: 0x000D8D29 File Offset: 0x000D6F29
		public ControlPointDataUpdated(TIControlPoint controlPoint)
		{
			this.controlPoint = controlPoint;
		}

		// Token: 0x04001D9A RID: 7578
		public TIControlPoint controlPoint;
	}
}
