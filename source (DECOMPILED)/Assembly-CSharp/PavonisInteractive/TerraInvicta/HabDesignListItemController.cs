using System;
using System.Linq;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085F RID: 2143
	internal class HabDesignListItemController : MonoBehaviour
	{
		// Token: 0x06004F45 RID: 20293 RVA: 0x002229F4 File Offset: 0x00220BF4
		public void SetListItem(TIHabTemplate template, HabitatsScreenController controller, int listIndex)
		{
			this.controller = controller;
			this.habTemplate = template;
			this.applyTemplateButton.interactable = this.controller.habToDisplay.CanApplySavedTemplate(this.habTemplate);
			this.applyTemplateButtonText.SetText(Loc.T("UI.Habs.CopyHabButton"));
			this.designName.SetText(template.displayName);
			this.backgroundImage.enabled = listIndex % 2 == 0;
			GameControl.assetLoader.LoadAssetForImageAssignment((template.habType == HabType.Base) ? TemplateManager.global.pathGeoscapeBase_gui : TemplateManager.global.pathGeoscapeStation_gui, this.icon);
			this.spaceObjectIcon.sprite = template.naturalSpaceObject.icon;
			this.benefitsList.SetText(template.simpleBenefitsString);
			this.allModulesList.SetText("BodyText", TIUtilities.ConstructTextList((from x in template.AllModuleTemplates(false)
				select x.displayName).ToList<string>(), true, false));
			int num = 0;
			for (int i = 0; i < template.sectors.Length; i++)
			{
				for (int j = 0; j < template.sectors[i].habModules.Length; j++)
				{
					if (template.sectors[i].habModules[j] != null)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(template.sectors[i].habModules[j].iconResource(template.habType), this.moduleIcons[num]);
						this.moduleIcons[num++].enabled = true;
					}
					else
					{
						this.moduleIcons[num++].enabled = false;
					}
				}
			}
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x00222BAB File Offset: 0x00220DAB
		public void OnClickRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.ShowRenameTemplatePanel();
			if (this.habTemplate != null)
			{
				this.renameInputField.text = this.habTemplate.displayName;
			}
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x00222BDD File Offset: 0x00220DDD
		public void OnClickRevertRename()
		{
			this.renameTemplatePanel.SetActive(false);
			this.renameInputField.text = "";
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x00222BFC File Offset: 0x00220DFC
		public void OnClickSaveName()
		{
			if (this.habTemplate == null)
			{
				return;
			}
			this.renameTemplatePanel.SetActive(false);
			GameControl.control.activePlayer.playerControl.StartAction(new RenameHabDesignAction(this.habTemplate, this.renameInputField.text));
			this.designName.SetText(this.habTemplate.displayName);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.controller.RefreshHabTemplateManagerList();
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x00222C75 File Offset: 0x00220E75
		public void ShowRenameTemplatePanel()
		{
			this.renameTemplatePanel.SetActive(true);
			this.renameInputField.Select();
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x00222C90 File Offset: 0x00220E90
		public void OnDeleteClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			GameControl.control.activePlayer.playerControl.StartAction(new DeleteHabDesignAction(GameControl.control.activePlayer, this.habTemplate));
			this.controller.RefreshHabTemplateManagerList();
		}

		// Token: 0x06004F4B RID: 20299 RVA: 0x00222CDD File Offset: 0x00220EDD
		public void OnClickApplyTemplate()
		{
			if (this.habTemplate == null)
			{
				return;
			}
			this.controller.OnCopyHabButtonPressed();
			this.controller.SetSelectedTemplateInDropdown(this.habTemplate);
		}

		// Token: 0x04003295 RID: 12949
		public Button applyTemplateButton;

		// Token: 0x04003296 RID: 12950
		public TMP_Text applyTemplateButtonText;

		// Token: 0x04003297 RID: 12951
		public Image icon;

		// Token: 0x04003298 RID: 12952
		public Image spaceObjectIcon;

		// Token: 0x04003299 RID: 12953
		public TMP_Text designName;

		// Token: 0x0400329A RID: 12954
		private TIHabTemplate habTemplate;

		// Token: 0x0400329B RID: 12955
		public TooltipTrigger allModulesList;

		// Token: 0x0400329C RID: 12956
		private HabitatsScreenController controller;

		// Token: 0x0400329D RID: 12957
		public TMP_Text benefitsList;

		// Token: 0x0400329E RID: 12958
		public Image[] moduleIcons;

		// Token: 0x0400329F RID: 12959
		public GameObject renameTemplatePanel;

		// Token: 0x040032A0 RID: 12960
		public TMP_InputField renameInputField;

		// Token: 0x040032A1 RID: 12961
		public Image backgroundImage;
	}
}
