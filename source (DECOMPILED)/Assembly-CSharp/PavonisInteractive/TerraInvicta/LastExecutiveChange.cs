using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000764 RID: 1892
	public struct LastExecutiveChange
	{
		// Token: 0x0600395D RID: 14685 RVA: 0x00152DE2 File Offset: 0x00150FE2
		public LastExecutiveChange(TIFactionState faction, TIDateTime date, ControlPointChangeCause cause)
		{
			this.newExecutive = faction;
			this.date = date;
			this.cause = cause;
		}

		// Token: 0x040024EE RID: 9454
		public TIFactionState newExecutive;

		// Token: 0x040024EF RID: 9455
		public TIDateTime date;

		// Token: 0x040024F0 RID: 9456
		public ControlPointChangeCause cause;
	}
}
