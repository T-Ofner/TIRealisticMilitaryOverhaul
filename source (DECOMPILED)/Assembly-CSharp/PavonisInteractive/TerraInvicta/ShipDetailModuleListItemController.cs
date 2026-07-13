using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084D RID: 2125
	public class ShipDetailModuleListItemController : MonoBehaviour
	{
		// Token: 0x06004DE3 RID: 19939 RVA: 0x0021714C File Offset: 0x0021534C
		public void Init(FleetsScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x00217158 File Offset: 0x00215358
		public void UpdateListItem(ModuleDataEntry module, TIShipPartTemplate part, TISpaceShipState ship)
		{
			if (part.isWeapon && part.ref_projectileWeapon != null && part.ref_projectileWeapon.hasMagazine())
			{
				this.ModuleDataText.SetText(part.displayName);
				int num = part.ref_projectileWeapon.FullAmmoCount_Current(ship);
				int num2 = part.ref_projectileWeapon.FullAmmoCount_Max(ship.template);
				if (num == num2)
				{
					this.rightquantityText.SetText(Loc.T("UI.Fleets.TwoValues", new object[]
					{
						ship.ammo[module].ToString(),
						num.ToString()
					}));
				}
				else
				{
					this.rightquantityText.SetText(Loc.T("UI.Fleets.ThreeValues", new object[]
					{
						ship.ammo[module].ToString(),
						num.ToString(),
						num2.ToString()
					}));
				}
				if (ship.GetPartDamage(module) > 0f)
				{
					this.ModuleDataText.SetText(TIUtilities.RedLine(this.ModuleDataText.text));
					this.rightquantityText.SetText(TIUtilities.RedLine(this.rightquantityText.text));
				}
				else
				{
					this.ModuleDataText.SetText(TIUtilities.CyanLine(this.ModuleDataText.text));
					this.rightquantityText.SetText(TIUtilities.CyanLine(this.rightquantityText.text));
				}
			}
			else
			{
				this.rightquantityText.text = "";
				if (ship.GetPartFunction(module) <= 0f)
				{
					this.ModuleDataText.SetText(TIUtilities.RedLine(part.displayName));
				}
				else if (ship.GetPartFunction(module) < 1f)
				{
					this.ModuleDataText.SetText(TIUtilities.YellowLine(part.displayName));
				}
				else
				{
					this.ModuleDataText.SetText(part.displayName);
				}
			}
			if (part.iconResource != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(part.iconResource, this.moduleIcon);
				return;
			}
			Debug.LogError("Icon path missing for " + part.displayName);
		}

		// Token: 0x04003165 RID: 12645
		private FleetsScreenController controller;

		// Token: 0x04003166 RID: 12646
		public TMP_Text ModuleDataText;

		// Token: 0x04003167 RID: 12647
		public TMP_Text rightquantityText;

		// Token: 0x04003168 RID: 12648
		public Image moduleIcon;

		// Token: 0x04003169 RID: 12649
		public int systemIndex;
	}
}
