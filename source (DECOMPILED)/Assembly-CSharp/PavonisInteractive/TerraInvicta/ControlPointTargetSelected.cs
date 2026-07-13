using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200068F RID: 1679
	public class ControlPointTargetSelected : GameEvent
	{
		// Token: 0x0600288A RID: 10378 RVA: 0x000D9A0C File Offset: 0x000D7C0C
		public ControlPointTargetSelected(TIControlPoint controlPoint)
		{
			this.controlPoint = controlPoint;
		}

		// Token: 0x04001E88 RID: 7816
		public TIControlPoint controlPoint;
	}
}
