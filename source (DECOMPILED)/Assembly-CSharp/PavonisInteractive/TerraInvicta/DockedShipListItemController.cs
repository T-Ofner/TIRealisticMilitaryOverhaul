using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000843 RID: 2115
	public class DockedShipListItemController : MonoBehaviour
	{
		// Token: 0x06004C9A RID: 19610 RVA: 0x00207D5F File Offset: 0x00205F5F
		public void Init(FleetsScreenController controller, TISpaceShipTemplate design, TISpaceShipState shipState, string shipDisplayName)
		{
			this.controller = controller;
			this.design = design;
			this.shipState = shipState;
			this.shipDisplayName = shipDisplayName;
		}

		// Token: 0x06004C9B RID: 19611 RVA: 0x00207D80 File Offset: 0x00205F80
		public void UpdateListItem()
		{
			this.shipName.SetText(this.shipDisplayName);
			this.shipClassName.SetText(this.design.fullClassName);
			this.role.SetText(this.design.roleStr);
			if (this.shipState != null)
			{
				this.location.gameObject.SetActive(true);
				this.location.SetText(TIUtilities.GetLocationString(this.shipState.fleet.location, false, false));
				return;
			}
			this.location.gameObject.SetActive(false);
		}

		// Token: 0x06004C9C RID: 19612 RVA: 0x00207E1D File Offset: 0x0020601D
		public void OnListItemClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.designToRefitTo = null;
			this.controller.SetSelectedShipClassFromClassList(this.design, true, this.shipState, TIInputManager.IsShiftKeyDown);
		}

		// Token: 0x06004C9D RID: 19613 RVA: 0x00207E54 File Offset: 0x00206054
		public void HighlightButtonAfterSelection(TISpaceShipState shipToRefit)
		{
			this.idleButtonImage.sprite = ((this.shipState == shipToRefit) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x06004C9E RID: 19614 RVA: 0x00207E98 File Offset: 0x00206098
		public void HighlightButtonAfterSelection(List<TISpaceShipState> multiSelectedShips)
		{
			this.idleButtonImage.sprite = (multiSelectedShips.Contains(this.shipState) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x00207ED9 File Offset: 0x002060D9
		public void DeSelectButton()
		{
			this.idleButtonImage.sprite = this.defaultButtonSprite;
		}

		// Token: 0x04002F22 RID: 12066
		private FleetsScreenController controller;

		// Token: 0x04002F23 RID: 12067
		public TMP_Text shipName;

		// Token: 0x04002F24 RID: 12068
		public TMP_Text shipClassName;

		// Token: 0x04002F25 RID: 12069
		public TMP_Text role;

		// Token: 0x04002F26 RID: 12070
		public TMP_Text location;

		// Token: 0x04002F27 RID: 12071
		private TISpaceShipTemplate design;

		// Token: 0x04002F28 RID: 12072
		public TISpaceShipState shipState;

		// Token: 0x04002F29 RID: 12073
		public Sprite defaultButtonSprite;

		// Token: 0x04002F2A RID: 12074
		private string shipDisplayName;

		// Token: 0x04002F2B RID: 12075
		public Image idleButtonImage;

		// Token: 0x04002F2C RID: 12076
		public Button button;
	}
}
