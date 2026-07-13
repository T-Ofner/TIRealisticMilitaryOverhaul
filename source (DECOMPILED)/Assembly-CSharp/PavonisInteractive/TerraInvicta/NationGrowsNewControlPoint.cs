using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FA RID: 1530
	public class NationGrowsNewControlPoint : GameEvent
	{
		// Token: 0x060027F2 RID: 10226 RVA: 0x000D8EC1 File Offset: 0x000D70C1
		public NationGrowsNewControlPoint(TIControlPoint controlPoint)
		{
			this.controlPoint = controlPoint;
		}

		// Token: 0x04001DBB RID: 7611
		public TIControlPoint controlPoint;
	}
}
