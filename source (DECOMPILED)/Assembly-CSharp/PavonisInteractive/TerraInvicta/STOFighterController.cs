using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200057D RID: 1405
	public class STOFighterController : HumanShipController
	{
		// Token: 0x060024FA RID: 9466 RVA: 0x000C7204 File Offset: 0x000C5404
		public void SetFlagMaterial(TINationState nation)
		{
			this.customMaterial = global::UnityEngine.Object.Instantiate<Material>(this.flagMaterial);
			if (nation != null)
			{
				this.customMaterial.SetTexture("_MainTex", nation.flag.texture);
				this.customMaterial.name = this.flagMaterial.name + nation.templateName;
				this.customMaterial.color = Color.white;
			}
			else
			{
				this.customMaterial.name = this.flagMaterial.name + "NoNation";
				this.customMaterial.color = Colors.Transparent;
			}
			this.customMaterial.hideFlags = HideFlags.DontSave;
			Material[] materials = this.hullModel.GetComponentInChildren<MeshRenderer>().materials;
			materials[1] = this.customMaterial;
			this.hullModel.GetComponentInChildren<MeshRenderer>().materials = materials;
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000C72E1 File Offset: 0x000C54E1
		public override List<GameObject> WhichRadiators(TISpaceShipTemplate ship)
		{
			return new List<GameObject>();
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000C72E8 File Offset: 0x000C54E8
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			return 0;
		}

		// Token: 0x04001B5A RID: 7002
		public Material flagMaterial;

		// Token: 0x04001B5B RID: 7003
		public Material customMaterial;
	}
}
