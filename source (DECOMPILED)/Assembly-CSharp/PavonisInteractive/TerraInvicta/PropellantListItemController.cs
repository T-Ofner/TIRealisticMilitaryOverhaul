using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008AB RID: 2219
	public class PropellantListItemController : MonoBehaviour
	{
		// Token: 0x0600547A RID: 21626 RVA: 0x002654B8 File Offset: 0x002636B8
		public void SetListItem(PropellantGroup propellantGroup, OperationCanvasController controller, int idx)
		{
			this.idx = idx;
			this.controller = controller;
			if (propellantGroup.ships.Count == 1)
			{
				this.propellantName.SetText(Loc.T("UI.Operations.PropellantGroupNameSingle", new object[]
				{
					propellantGroup.ToString(),
					propellantGroup.ships.Count.ToString("N0")
				}));
			}
			else
			{
				this.propellantName.SetText(Loc.T("UI.Operations.PropellantGroupName", new object[]
				{
					propellantGroup.ToString(),
					propellantGroup.ships.Count.ToString("N0")
				}));
			}
			this.defaultSprite = this.buttonImage.sprite;
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x00265580 File Offset: 0x00263780
		public void OnPropellantButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.OnPropellantSelected(this.idx, false);
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x002655A0 File Offset: 0x002637A0
		public void SetButtonHighlight(bool highlight)
		{
			this.buttonImage.sprite = (highlight ? this.propellantButton.spriteState.pressedSprite : this.defaultSprite);
		}

		// Token: 0x04003A95 RID: 14997
		public TMP_Text propellantName;

		// Token: 0x04003A96 RID: 14998
		private OperationCanvasController controller;

		// Token: 0x04003A97 RID: 14999
		public Button propellantButton;

		// Token: 0x04003A98 RID: 15000
		public Image buttonImage;

		// Token: 0x04003A99 RID: 15001
		[HideInInspector]
		public int idx;

		// Token: 0x04003A9A RID: 15002
		private Sprite defaultSprite;
	}
}
