using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085A RID: 2138
	public class SellResourceListItemController : MonoBehaviour
	{
		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06004F29 RID: 20265 RVA: 0x00222121 File Offset: 0x00220321
		// (set) Token: 0x06004F2A RID: 20266 RVA: 0x00222129 File Offset: 0x00220329
		public FactionResource resource { get; private set; }

		// Token: 0x06004F2B RID: 20267 RVA: 0x00222132 File Offset: 0x00220332
		public void Initialize(GeneralControlsController controller, FactionResource resource)
		{
			this.controller = controller;
			this.resource = resource;
			this.resourceName.SetText(TIUtilities.GetResourceString(resource));
			GameControl.assetLoader.LoadAssetForImageAssignment(TIUtilities.PathResourceIcon(resource), this.resourceIcon);
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x0022216C File Offset: 0x0022036C
		public void UpdateListItem(int numberToSell)
		{
			this.numberToSellInput.text = numberToSell.ToString();
			float modifiedResourceMarketValueForSelling = TIGlobalValuesState.GlobalValues.GetModifiedResourceMarketValueForSelling(this.controller.activePlayer, this.resource);
			this.totalSaleValueText.SetText(((float)numberToSell * modifiedResourceMarketValueForSelling).ToString("N2"));
			this.perUnitSaleValueText.SetText(Loc.T("UI.GeneralControls.PerUnit", new object[] { modifiedResourceMarketValueForSelling.ToString(TIUtilities.DecimalPlaces((double)modifiedResourceMarketValueForSelling, 7, 0)) }));
			this.increaseButton.interactable = this.controller.activePlayer.GetCurrentResourceAmount(this.resource) > (float)numberToSell;
			this.decreaseButton.interactable = numberToSell > 0;
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x00222228 File Offset: 0x00220428
		public void OnMinusButtonSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			int num = -100;
			if (TIInputManager.IsShiftKeyDown)
			{
				if (TIInputManager.IsControlKeyDown)
				{
					num = -10000;
				}
				else if (TIInputManager.IsAltKeyDown)
				{
					num = -10;
				}
				else
				{
					num = -1000;
				}
			}
			else if (TIInputManager.IsAltKeyDown)
			{
				num = -1;
			}
			this.controller.ChangeProposedSale(this.resource, num, true);
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x0022228C File Offset: 0x0022048C
		public void OnPlusButtonSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			int num = 100;
			if (TIInputManager.IsShiftKeyDown)
			{
				if (TIInputManager.IsControlKeyDown)
				{
					num = 10000;
				}
				else if (TIInputManager.IsAltKeyDown)
				{
					num = 10;
				}
				else
				{
					num = 1000;
				}
			}
			else if (TIInputManager.IsAltKeyDown)
			{
				num = 1;
			}
			this.controller.ChangeProposedSale(this.resource, num, true);
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x002222F0 File Offset: 0x002204F0
		public void OnAmountChanged()
		{
			string text = this.numberToSellInput.text.Replace("-", "");
			if (text == null || text == string.Empty || this.resource == FactionResource.None)
			{
				return;
			}
			int num = int.Parse(text);
			if ((float)num > this.controller.activePlayer.GetCurrentResourceAmount(this.resource))
			{
				num = (int)this.controller.activePlayer.GetCurrentResourceAmount(this.resource);
				this.numberToSellInput.text = num.ToString();
			}
			this.controller.ChangeProposedSale(this.resource, num, false);
		}

		// Token: 0x0400327B RID: 12923
		private GeneralControlsController controller;

		// Token: 0x0400327D RID: 12925
		public TMP_Text resourceName;

		// Token: 0x0400327E RID: 12926
		public Image resourceIcon;

		// Token: 0x0400327F RID: 12927
		public TMP_InputField numberToSellInput;

		// Token: 0x04003280 RID: 12928
		public TMP_Text numberToSellText;

		// Token: 0x04003281 RID: 12929
		public TMP_Text totalSaleValueText;

		// Token: 0x04003282 RID: 12930
		public TMP_Text perUnitSaleValueText;

		// Token: 0x04003283 RID: 12931
		public Button increaseButton;

		// Token: 0x04003284 RID: 12932
		public Button decreaseButton;
	}
}
