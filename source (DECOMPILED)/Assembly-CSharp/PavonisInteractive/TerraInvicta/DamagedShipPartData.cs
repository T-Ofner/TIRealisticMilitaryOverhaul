using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BA RID: 1978
	public class DamagedShipPartData
	{
		// Token: 0x06004664 RID: 18020 RVA: 0x001CBBBB File Offset: 0x001C9DBB
		public DamagedShipPartData(ModuleDataEntry module, float damage)
		{
			this.module = module;
			this.damage = damage;
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x001CBBD1 File Offset: 0x001C9DD1
		public bool SamePart(TIShipPartTemplate comparePart, int compareSlot)
		{
			return comparePart == this.module.moduleTemplate && this.module.slotIndex == compareSlot;
		}

		// Token: 0x04002897 RID: 10391
		public ModuleDataEntry module;

		// Token: 0x04002898 RID: 10392
		public float damage;
	}
}
