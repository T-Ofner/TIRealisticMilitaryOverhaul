using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000664 RID: 1636
	public class LagrangePointSelectedEvent : GameEvent
	{
		// Token: 0x0600285E RID: 10334 RVA: 0x000D96A1 File Offset: 0x000D78A1
		public LagrangePointSelectedEvent(TILagrangePointState lagrangePoint)
		{
			this.lagrangePoint = lagrangePoint;
		}

		// Token: 0x04001E55 RID: 7765
		public TILagrangePointState lagrangePoint;
	}
}
