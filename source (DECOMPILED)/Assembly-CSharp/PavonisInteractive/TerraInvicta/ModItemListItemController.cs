using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000881 RID: 2177
	public class ModItemListItemController : MonoBehaviour
	{
		// Token: 0x06005152 RID: 20818 RVA: 0x0023ABD4 File Offset: 0x00238DD4
		public void Init(ModMenuController controller)
		{
			this.controller = controller;
			this.modEnableText.SetText(Loc.T("UI.StartScreen.Mods.Enable"));
			this.modDisableText.SetText(Loc.T("UI.StartScreen.Mods.Disable"));
			this.modDeleteText.SetText(Loc.T("UI.Save.Delete"));
			this.modDisableButton.gameObject.SetActive(true);
			this.modEnableButton.gameObject.SetActive(true);
			this.modDeleteButton.gameObject.SetActive(true);
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x0023AC5A File Offset: 0x00238E5A
		public void ItemSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x0023AC68 File Offset: 0x00238E68
		public void OnClickDisable()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.controller.modManager.DisableMod(this.modName.text);
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x0023AC91 File Offset: 0x00238E91
		public void OnClickEnable()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			this.controller.modManager.EnableMod(this.modName.text);
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x0023ACBA File Offset: 0x00238EBA
		public void OnClickDelete()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Decline", false, false);
			this.controller.modManager.DeleteMod(this.modName.text);
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x0023ACE4 File Offset: 0x00238EE4
		public void UpdateListItem(ModItemListItemController.ModStatus modStatus, bool steamWorkshop = false)
		{
			this.modStatus = modStatus;
			if (modStatus == ModItemListItemController.ModStatus.Enabled)
			{
				this.modStatusText.SetText(TIUtilities.GreenLine(Loc.T("UI.StartScreen.Mods.Enabled")));
			}
			else
			{
				this.modStatusText.SetText(TIUtilities.RedLine(Loc.T("UI.StartScreen.Mods.Disabled")));
			}
			if (steamWorkshop)
			{
				this.modWorkshopText.SetText(TIUtilities.YellowLine(Loc.T("UI.StartScreen.Mods.Subscribed")));
			}
			else
			{
				this.modWorkshopText.SetText("");
			}
			this.modEnableButton.interactable = modStatus == ModItemListItemController.ModStatus.Disabled;
			this.modDisableButton.interactable = modStatus == ModItemListItemController.ModStatus.Enabled;
			this.modDeleteButton.interactable = modStatus == ModItemListItemController.ModStatus.Disabled;
		}

		// Token: 0x040035D9 RID: 13785
		private ModMenuController controller;

		// Token: 0x040035DA RID: 13786
		public TMP_Text modName;

		// Token: 0x040035DB RID: 13787
		public TMP_Text modDesc;

		// Token: 0x040035DC RID: 13788
		public TMP_Text modStatusText;

		// Token: 0x040035DD RID: 13789
		public TMP_Text modEnableText;

		// Token: 0x040035DE RID: 13790
		public TMP_Text modDisableText;

		// Token: 0x040035DF RID: 13791
		public TMP_Text modDeleteText;

		// Token: 0x040035E0 RID: 13792
		public TMP_Text modWorkshopText;

		// Token: 0x040035E1 RID: 13793
		public Button modEnableButton;

		// Token: 0x040035E2 RID: 13794
		public Button modDisableButton;

		// Token: 0x040035E3 RID: 13795
		public Button modDeleteButton;

		// Token: 0x040035E4 RID: 13796
		public Image enabledImage;

		// Token: 0x040035E5 RID: 13797
		public ModItemListItemController.ModStatus modStatus;

		// Token: 0x020010C2 RID: 4290
		public enum ModStatus
		{
			// Token: 0x0400646D RID: 25709
			Enabled,
			// Token: 0x0400646E RID: 25710
			Disabled
		}
	}
}
