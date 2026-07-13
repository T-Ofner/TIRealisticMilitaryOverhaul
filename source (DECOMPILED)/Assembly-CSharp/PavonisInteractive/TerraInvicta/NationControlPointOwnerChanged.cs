using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F9 RID: 1529
	public class NationControlPointOwnerChanged : GameEvent
	{
		// Token: 0x060027F1 RID: 10225 RVA: 0x000D8EAB File Offset: 0x000D70AB
		public NationControlPointOwnerChanged(TINationState nation, TIControlPoint controlPoint)
		{
			this.nation = nation;
			this.controlPoint = controlPoint;
		}

		// Token: 0x04001DB9 RID: 7609
		public TINationState nation;

		// Token: 0x04001DBA RID: 7610
		public TIControlPoint controlPoint;
	}
}
