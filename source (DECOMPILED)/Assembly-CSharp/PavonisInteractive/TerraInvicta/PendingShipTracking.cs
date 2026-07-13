using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000754 RID: 1876
	public struct PendingShipTracking
	{
		// Token: 0x0600312F RID: 12591 RVA: 0x00108284 File Offset: 0x00106484
		public PendingShipTracking(string pendingShipDataName, TIHabModuleState shipyard, bool costPaid)
		{
			this.pendingShipDataName = pendingShipDataName;
			this.shipyard = shipyard;
			this.costPaid = costPaid;
			this.tempFleet = null;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x001082A2 File Offset: 0x001064A2
		public TISpaceShipTemplate pendingShipTemplate
		{
			get
			{
				return TemplateManager.Find<TISpaceShipTemplate>(this.pendingShipDataName, false);
			}
		}

		// Token: 0x04002205 RID: 8709
		public string pendingShipDataName;

		// Token: 0x04002206 RID: 8710
		public TIHabModuleState shipyard;

		// Token: 0x04002207 RID: 8711
		public TISpaceFleetState tempFleet;

		// Token: 0x04002208 RID: 8712
		public bool costPaid;
	}
}
