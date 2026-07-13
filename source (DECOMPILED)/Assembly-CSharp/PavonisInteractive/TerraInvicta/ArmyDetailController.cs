using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000825 RID: 2085
	public class ArmyDetailController : CanvasControllerBase
	{
		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06004A9C RID: 19100 RVA: 0x001F0F3D File Offset: 0x001EF13D
		// (set) Token: 0x06004A9D RID: 19101 RVA: 0x001F0F44 File Offset: 0x001EF144
		public static ArmyDetailController Singleton { get; private set; }

		// Token: 0x06004A9E RID: 19102 RVA: 0x001F0F4C File Offset: 0x001EF14C
		public override void Initialize()
		{
			ArmyDetailController.Singleton = this;
			base.Initialize();
			GameControl.eventManager.AddListener<ArmyMapItemSelected>(new EventManager.EventDelegate<ArmyMapItemSelected>(this.ArmySelected), null, null, true, false);
			this.myArmyInfoPanel.gameObject.SetActive(true);
			this.myArmyInfoPanel.enabled = false;
			this.otherArmyInfoPanel.gameObject.SetActive(true);
			this.otherArmyInfoPanel.enabled = false;
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.ArmyDetail, new Action(this.CloseOtherArmyDisplay));
			base.canvasManager.RegisterAssetPanelDisableOrder(AssetPanel.MyArmy, new Action(this.CloseMyArmyDisplay));
			this.SetArmyPanelHeader(this.myArmy, this.myArmyHeaderText);
			this.SetArmyPanelHeader(this.otherArmy, this.otherArmyHeaderText);
			this.myArmyNavalTooltip.SetText("BodyText", Loc.T("UI.Nation.ArmiesTab.NavyPresent"));
			this.otherArmyNavalTooltip.SetText("BodyText", Loc.T("UI.Nation.ArmiesTab.NavyPresent"));
			this.myArmyStandingOrdersTip.SetDelegate("BodyText", () => Loc.T("UI.Army.HuntingXenosTip"));
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x001F1070 File Offset: 0x001EF270
		public override void Show()
		{
			base.Show();
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, true, false);
			this.myArmyInfoPanel.gameObject.SetActive(true);
			this.otherArmyInfoPanel.gameObject.SetActive(true);
			this.Refresh();
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x001F10C8 File Offset: 0x001EF2C8
		public override void Hide()
		{
			GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null);
			this.myArmyInfoPanel.gameObject.SetActive(false);
			this.otherArmyInfoPanel.gameObject.SetActive(false);
			base.Hide();
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x001F1114 File Offset: 0x001EF314
		public override void Refresh()
		{
			if (this.myArmy != null)
			{
				if (this.myArmyDataDirty && this.myArmyInfoPanel.enabled)
				{
					this.UpdateMyArmyDisplay();
				}
				this.myArmyDataDirty = false;
			}
			if (this.otherArmy != null)
			{
				if (this.otherArmyDataDirty && this.otherArmyInfoPanel.enabled)
				{
					this.UpdateOtherArmyDisplay();
				}
				this.otherArmyDataDirty = false;
			}
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x001F1181 File Offset: 0x001EF381
		public void OnClickRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.nameInputField.text = this.myArmy.GetDisplayName(this.myArmy.faction);
			this.ShowRenameMyArmyPanel();
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x001F11B6 File Offset: 0x001EF3B6
		public void OnClickRevertRename()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.RevertRename();
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x001F11CA File Offset: 0x001EF3CA
		public void RevertRename()
		{
			this.renameMyArmyPanel.SetActive(false);
			this.nameInputField.text = "";
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x001F11E8 File Offset: 0x001EF3E8
		public void OnClickSaveName()
		{
			if (this.myArmy == null)
			{
				this.RevertRename();
				return;
			}
			this.renameMyArmyPanel.SetActive(false);
			this.myArmy.faction.playerControl.StartAction(new ChangeArmyBio(this.myArmy, this.nameInputField.text, this.nameInputField.text));
			this.UpdateMyArmyDisplay();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x001F125E File Offset: 0x001EF45E
		public void ShowRenameMyArmyPanel()
		{
			this.renameMyArmyPanel.SetActive(true);
			this.nameInputField.Select();
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x001F1277 File Offset: 0x001EF477
		public void OnSelectInputBox()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x001F127E File Offset: 0x001EF47E
		public void OnDeSelectInputBox()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x001F1285 File Offset: 0x001EF485
		private void OnMyArmyUpdated(ArmyStatusUpdate e)
		{
			this.myArmyDataDirty = true;
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x001F128E File Offset: 0x001EF48E
		private void OnOtherArmyUpdated(ArmyStatusUpdate e)
		{
			this.otherArmyDataDirty = true;
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x001F1298 File Offset: 0x001EF498
		private void ArmySelected(TIArmyState army)
		{
			if (army == null)
			{
				this.CheckForCanvasShutdown();
				return;
			}
			if (!this.Visible())
			{
				this.Show();
				this.myArmyInfoPanel.enabled = this.myArmy != null;
				this.otherArmyInfoPanel.enabled = this.otherArmy != null;
			}
			if (army.faction == base.activePlayer)
			{
				this.RemoveMyArmyListeners();
				this.myArmy = army;
				GeneralControlsController.SetUISelectedAssetState(this.myArmy);
				this.AddMyArmyListeners();
				this.UpdateMyArmyDisplay();
				return;
			}
			this.RemoveOtherArmyListeners();
			this.otherArmy = army;
			GeneralControlsController.SetUIOtherSelectedState(this.otherArmy);
			this.AddOtherArmyListeners();
			this.UpdateOtherArmyDisplay();
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x001F134D File Offset: 0x001EF54D
		private void ArmySelected(ArmyMapItemSelected e)
		{
			this.ArmySelected(e.army);
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x001F135B File Offset: 0x001EF55B
		private void OnInfoScreenOpened(InfoScreenOpened e)
		{
			if (this.Visible())
			{
				this.Hide();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreArmyDetailCanvas), null, null, true, false);
			}
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x001F1385 File Offset: 0x001EF585
		private void RestoreArmyDetailCanvas(InfoScreenClosed e)
		{
			this.Show();
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreArmyDetailCanvas), null);
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x001F13A4 File Offset: 0x001EF5A4
		private void OnMyArmyDestroyed(ArmyMajorStatusUpdate e)
		{
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x06004AB0 RID: 19120 RVA: 0x001F13B7 File Offset: 0x001EF5B7
		private void OnOtherArmyDestroyed(ArmyMajorStatusUpdate e)
		{
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06004AB1 RID: 19121 RVA: 0x001F13CC File Offset: 0x001EF5CC
		private void AddMyArmyListeners()
		{
			GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnMyArmyUpdated), this.myArmy.armyStatusUpdateEventName, this.myArmy, true, false);
			GameControl.eventManager.AddListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnMyArmyDestroyed), null, this.myArmy, false, false);
		}

		// Token: 0x06004AB2 RID: 19122 RVA: 0x001F1424 File Offset: 0x001EF624
		private void RemoveMyArmyListeners()
		{
			if (this.myArmy != null)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnMyArmyUpdated), this.myArmy.armyStatusUpdateEventName);
			}
			GameControl.eventManager.RemoveListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnMyArmyDestroyed), null);
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x001F1478 File Offset: 0x001EF678
		private void AddOtherArmyListeners()
		{
			GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnOtherArmyUpdated), this.otherArmy.armyStatusUpdateEventName, this.otherArmy, true, false);
			GameControl.eventManager.AddListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnOtherArmyDestroyed), null, this.otherArmy, false, false);
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x001F14D0 File Offset: 0x001EF6D0
		private void RemoveOtherArmyListeners()
		{
			if (this.otherArmy != null)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnOtherArmyUpdated), this.otherArmy.armyStatusUpdateEventName);
			}
			GameControl.eventManager.RemoveListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnOtherArmyDestroyed), null);
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x001F1523 File Offset: 0x001EF723
		private void SetArmyPanelHeader(TIArmyState army, TMP_Text textItem)
		{
			textItem.SetText(Loc.T("UI.Army.Header"));
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x001F1535 File Offset: 0x001EF735
		private void SetIllustration(TIArmyState army, Image illustrationImage)
		{
			if (!string.IsNullOrEmpty(army.illustration))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(army.illustration, illustrationImage);
				illustrationImage.color = Color.white;
				return;
			}
			illustrationImage.color = Color.black;
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x001F156C File Offset: 0x001EF76C
		private void SetArmyName(TIArmyState army, TMP_Text textItem)
		{
			textItem.SetText(army.GetDisplayName(base.activePlayer));
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x001F1580 File Offset: 0x001EF780
		private void SetNavalImage(TIArmyState army, Image imageItem)
		{
			imageItem.enabled = army.deploymentType == DeploymentType.Naval;
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x001F1591 File Offset: 0x001EF791
		private void SetNationFlag(TIArmyState army, Image flagImage, GameObject flagContainer)
		{
			if (army.AlienMegafaunaArmy && !army.faction.IsAlienFaction)
			{
				flagImage.enabled = false;
				flagContainer.SetActive(false);
				return;
			}
			flagImage.sprite = army.homeNation.flag;
			flagContainer.SetActive(true);
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x001F15D0 File Offset: 0x001EF7D0
		private void SetArmyNationText(TIArmyState army, TMP_Text textItem)
		{
			if (!army.AlienMegafaunaArmy)
			{
				textItem.SetText(army.homeNation.displayName);
				return;
			}
			if (army.faction.IsAlienFaction)
			{
				textItem.SetText(Loc.T("UI.Army.MegafaunaHomeNation"));
				return;
			}
			textItem.SetText(Loc.T("UI.Army.MegafaunaHomeNation1"));
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x001F1628 File Offset: 0x001EF828
		private void SetArmyFactionControlIcon(TIArmyState army, Image factionImage, Image factionGradientImage)
		{
			if (army.faction != null && !army.AlienMegafaunaArmy)
			{
				factionImage.sprite = army.faction.factionIcon64UI;
				factionImage.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(army.faction.template.gradientPath, factionGradientImage);
				return;
			}
			factionImage.enabled = false;
			GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathUndecidedGradient, factionGradientImage);
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x001F169B File Offset: 0x001EF89B
		private void SetArmyForeground(TIArmyState army, Image foregroundImage)
		{
			foregroundImage.sprite = army.GetForegroundIcon();
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x001F16AC File Offset: 0x001EF8AC
		private void SetArmyMiltech(TIArmyState army, TMP_Text textItem)
		{
			ArmyType armyType = army.armyType;
			if (armyType - ArmyType.AlienMegafauna <= 1)
			{
				textItem.SetText(army.techLevel.ToString("N1"));
				return;
			}
			textItem.SetText(army.homeNation.GetMilitaryDescriptiveStringAndValue(1));
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x001F16F4 File Offset: 0x001EF8F4
		private void SetHQRegionText(TIArmyState army, TMP_Text textItem, Image HQIcon)
		{
			if (army.AlienMegafaunaArmy || army.homeRegion == null)
			{
				HQIcon.enabled = false;
				textItem.enabled = false;
				return;
			}
			HQIcon.enabled = true;
			textItem.SetText(army.homeRegion.displayName);
			textItem.enabled = true;
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x001F1748 File Offset: 0x001EF948
		private void SetStrengthText(TIArmyState army, TMP_Text textItem)
		{
			string text = army.strength.ToPercent("P0");
			if (army.IsFighting(true))
			{
				text = TIUtilities.RedLine(text);
			}
			else if (army.CanHeal())
			{
				text = TIUtilities.GreenLine(text);
			}
			textItem.SetText(text);
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x001F1790 File Offset: 0x001EF990
		private void SetLocationText(TIArmyState army, TMP_Text textItem)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (army.atSea)
			{
				stringBuilder.Append(Loc.T("UI.Army.AtSea"));
			}
			else
			{
				stringBuilder.Append(army.currentRegion.displayName);
				if (army.currentRegion.terrain == TerrainType.Rugged)
				{
					stringBuilder.Append(" ").Append(TemplateManager.global.ruggedRegionInlineSpritePath);
				}
			}
			textItem.SetText(stringBuilder);
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x001F1800 File Offset: 0x001EFA00
		private string SetHabTooltip(TIArmyState army)
		{
			return Loc.T("UI.Army.HabTooltip", new object[] { army.LEOHabBonus.ToString("N2") ?? "0" });
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x001F183C File Offset: 0x001EFA3C
		private void SetHabBonus(TIArmyState army, Image habImage, TMP_Text textItem, TooltipTrigger tooltip)
		{
			if (!army.AlienMegafaunaArmy)
			{
				float leohabBonus = army.LEOHabBonus;
				if (leohabBonus > 0f)
				{
					textItem.SetText(Loc.T("UI.Army.AdviserBonus", new object[] { leohabBonus.ToString("N2") }));
					tooltip.SetDelegate("BodyText", () => this.SetHabTooltip(army));
					textItem.enabled = true;
					habImage.enabled = true;
					tooltip.enabled = true;
					return;
				}
			}
			textItem.enabled = false;
			habImage.enabled = false;
			tooltip.enabled = false;
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x001F18E8 File Offset: 0x001EFAE8
		private string SetAdviserTooltip(TIArmyState army)
		{
			string text = "UI.Army.AdviserTooltip";
			object[] array = new object[1];
			int num = 0;
			TINationState homeNation = army.homeNation;
			array[num] = ((homeNation != null) ? homeNation.adviserCommandBonus.ToString("N2") : null) ?? "0";
			return Loc.T(text, array);
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x001F1930 File Offset: 0x001EFB30
		private void SetAdviserBonus(TIArmyState army, Image adviserImage, TMP_Text textItem, TooltipTrigger tooltip)
		{
			if (!army.AlienMegafaunaArmy)
			{
				TINationState homeNation = army.homeNation;
				float num = ((homeNation != null) ? homeNation.adviserCommandBonus : 0f);
				if (num > 0f)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(army.homeNation.advisingCouncilors.MaxBy<TICouncilorState, int>((TICouncilorState x) => x.GetAttribute(CouncilorAttribute.Command, true, true, true, false, false, false)).iconResource, adviserImage);
					textItem.SetText(Loc.T("UI.Army.AdviserBonus", new object[] { num.ToString("N2") }));
					tooltip.SetDelegate("BodyText", () => this.SetAdviserTooltip(army));
					textItem.enabled = true;
					adviserImage.enabled = true;
					tooltip.enabled = true;
					return;
				}
			}
			textItem.enabled = false;
			adviserImage.enabled = false;
			tooltip.enabled = false;
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x001F1A38 File Offset: 0x001EFC38
		private void SetOperationData(TIArmyState army, Image opIcon, TMP_Text textItem)
		{
			textItem.SetText(army.OperationDescription());
			if (army.CurrentOperations().Count > 0)
			{
				IOperation operation = army.CurrentOperations()[0].operation;
				GameControl.assetLoader.LoadAssetForImageAssignment(operation.GetOperationIconImagePath_Off(), opIcon);
				opIcon.gameObject.SetActive(true);
				return;
			}
			if (army.InBattleWithArmies())
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathArmyCombatIcon, opIcon);
				opIcon.gameObject.SetActive(true);
				return;
			}
			if (army.OccupyingRegion(true))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathOccupationIcon, opIcon);
				opIcon.gameObject.SetActive(true);
				return;
			}
			if (army.huntingXenofauna)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(OperationsManager.operationsLookup[typeof(SetHuntXenoformingOperation)].GetOperationIconImagePath_Off(), opIcon);
				opIcon.gameObject.SetActive(true);
				return;
			}
			opIcon.gameObject.SetActive(false);
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x001F1B2C File Offset: 0x001EFD2C
		private void UpdateMyArmyDisplay()
		{
			if (this.myArmy != null && !this.myArmy.destroyed && this.myArmy.faction == base.activePlayer)
			{
				if (!this.myArmyInfoPanel.enabled)
				{
					base.canvasManager.SetActiveAssetPanel(AssetPanel.MyArmy, this.myArmyInfoPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
					this.myArmyInfoPanel.enabled = true;
				}
				this.SetIllustration(this.myArmy, this.myArmyIllustration);
				this.SetArmyName(this.myArmy, this.myArmyName);
				this.SetNavalImage(this.myArmy, this.myArmyNavalImage);
				this.SetNationFlag(this.myArmy, this.myArmyFlag, this.myArmyFlagContainer);
				this.SetArmyNationText(this.myArmy, this.myArmyNationName);
				this.SetArmyFactionControlIcon(this.myArmy, this.myArmyFaction, this.myArmyFactionGradient);
				this.SetArmyForeground(this.myArmy, this.myArmyImage);
				this.myArmyImageBackground.color = this.myArmy.GetIconBackgroundResourceColor;
				this.SetArmyMiltech(this.myArmy, this.myArmyTechLevel);
				this.SetHQRegionText(this.myArmy, this.myArmyHomeRegion, this.myArmyHomeRegionIcon);
				this.SetStrengthText(this.myArmy, this.myArmyStrength);
				this.SetLocationText(this.myArmy, this.myArmyLocation);
				this.SetAdviserBonus(this.myArmy, this.myArmyAdviserIcon, this.myArmyAdviserBonus, this.myArmyAdviserTooltip);
				this.SetOperationData(this.myArmy, this.myArmyOperationIcon, this.myArmyOperation);
				this.myArmyStandingOrders.gameObject.SetActive(this.myArmy.huntingXenofauna);
				this.SetHabBonus(this.myArmy, this.myArmyHabsIcon, this.myArmyHabsBonus, this.myArmyHabsBonusTip);
				this.RevertRename();
				base.canvasManager.ActiveAssetPanelResized(this.myArmyInfoPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
				return;
			}
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x001F1D50 File Offset: 0x001EFF50
		private void UpdateOtherArmyDisplay()
		{
			if (this.otherArmy != null && this.otherArmy.faction != base.activePlayer && !this.otherArmy.destroyed)
			{
				if (!this.otherArmyInfoPanel.enabled)
				{
					this.otherArmyInfoPanel.enabled = true;
					base.canvasManager.SetActiveInfoPanel(InfoPanel.ArmyDetail, this.otherArmyInfoPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
				}
				this.SetArmyName(this.otherArmy, this.otherArmyName);
				this.SetIllustration(this.otherArmy, this.otherArmyIllustration);
				this.SetNavalImage(this.otherArmy, this.otherArmyNavalImage);
				this.SetNationFlag(this.otherArmy, this.otherArmyFlag, this.otherArmyFlagContainer);
				this.SetArmyNationText(this.otherArmy, this.otherArmyNationName);
				this.SetArmyFactionControlIcon(this.otherArmy, this.otherArmyFaction, this.otherArmyFactionGradient);
				this.SetArmyForeground(this.otherArmy, this.otherArmyImage);
				this.otherArmyImageBackground.color = this.otherArmy.GetIconBackgroundResourceColor;
				this.SetArmyMiltech(this.otherArmy, this.otherArmyTechLevel);
				this.SetHQRegionText(this.otherArmy, this.otherArmyHomeRegion, this.otherArmyHomeRegionIcon);
				this.SetStrengthText(this.otherArmy, this.otherArmyStrength);
				this.SetLocationText(this.otherArmy, this.otherArmyLocation);
				this.SetAdviserBonus(this.otherArmy, this.otherArmyAdviserIcon, this.otherArmyAdviserBonus, this.otherArmyAdviserTooltip);
				this.SetHabBonus(this.otherArmy, this.otherArmyHabsIcon, this.otherArmyHabsBonus, this.otherArmyHabsBonusTip);
				this.SetOperationData(this.otherArmy, this.otherArmyOperationIcon, this.otherArmyOperation);
				return;
			}
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x001F1F2C File Offset: 0x001F012C
		public void OnClickOtherArmyFlag()
		{
			TIUtilities.GotoGameState(this.otherArmy.homeRegion, true, true, true, true, false, -1f);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseLarge", false, false);
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x001F1F54 File Offset: 0x001F0154
		public void OnClickOtherArmyGoto()
		{
			TIUtilities.GotoGameState(this.otherArmy, true, true, true, true, false, -1f);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OtherHumanArmySelect", false, false);
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x001F1F77 File Offset: 0x001F0177
		public void OnClickMyArmyFlag()
		{
			TIUtilities.GotoGameState(this.myArmy.homeRegion, true, true, true, true, false, -1f);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x001F1F9F File Offset: 0x001F019F
		public void OnClickMyArmyGoto()
		{
			TIUtilities.GotoGameState(this.myArmy, true, true, true, true, false, -1f);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyArmySelect", false, false);
		}

		// Token: 0x06004ACC RID: 19148 RVA: 0x001F1FC2 File Offset: 0x001F01C2
		public void OnClickCloseMyArmyDisplay()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x001F1FE1 File Offset: 0x001F01E1
		public void CloseMyArmyDisplay()
		{
			this.myArmy = null;
			if (this.myArmyInfoPanel != null)
			{
				this.myArmyInfoPanel.enabled = false;
			}
			this.CheckForCanvasShutdown();
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x001F200A File Offset: 0x001F020A
		public void OnClickExitOtherArmyDisplay()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06004ACF RID: 19151 RVA: 0x001F2029 File Offset: 0x001F0229
		public void CloseOtherArmyDisplay()
		{
			if (this.otherArmyInfoPanel != null)
			{
				this.otherArmyInfoPanel.enabled = false;
			}
			this.otherArmy = null;
			this.CheckForCanvasShutdown();
		}

		// Token: 0x06004AD0 RID: 19152 RVA: 0x001F2052 File Offset: 0x001F0252
		public void CheckForCanvasShutdown()
		{
			if (this.myArmyInfoPanel != null && !this.myArmyInfoPanel.enabled && this.otherArmyInfoPanel != null && !this.otherArmyInfoPanel.enabled)
			{
				this.Hide();
			}
		}

		// Token: 0x04002B2F RID: 11055
		[Header("My Army Data")]
		public TIArmyState myArmy;

		// Token: 0x04002B30 RID: 11056
		public Canvas myArmyInfoPanel;

		// Token: 0x04002B31 RID: 11057
		public TMP_Text myArmyHeaderText;

		// Token: 0x04002B32 RID: 11058
		public Image myArmyIllustration;

		// Token: 0x04002B33 RID: 11059
		public TMP_Text myArmyName;

		// Token: 0x04002B34 RID: 11060
		public Image myArmyNavalImage;

		// Token: 0x04002B35 RID: 11061
		public TooltipTrigger myArmyNavalTooltip;

		// Token: 0x04002B36 RID: 11062
		public Image myArmyImage;

		// Token: 0x04002B37 RID: 11063
		public Image myArmyImageBackground;

		// Token: 0x04002B38 RID: 11064
		public GameObject myArmyFlagContainer;

		// Token: 0x04002B39 RID: 11065
		public Image myArmyFlag;

		// Token: 0x04002B3A RID: 11066
		public Image myArmyFaction;

		// Token: 0x04002B3B RID: 11067
		public Image myArmyFactionGradient;

		// Token: 0x04002B3C RID: 11068
		public TMP_Text myArmyNationName;

		// Token: 0x04002B3D RID: 11069
		public TMP_Text myArmyTechLevel;

		// Token: 0x04002B3E RID: 11070
		public TMP_Text myArmyStrength;

		// Token: 0x04002B3F RID: 11071
		public Image myArmyHabsIcon;

		// Token: 0x04002B40 RID: 11072
		public TMP_Text myArmyHabsBonus;

		// Token: 0x04002B41 RID: 11073
		public TooltipTrigger myArmyHabsBonusTip;

		// Token: 0x04002B42 RID: 11074
		public Image myArmyAdviserIcon;

		// Token: 0x04002B43 RID: 11075
		public TMP_Text myArmyAdviserBonus;

		// Token: 0x04002B44 RID: 11076
		public TooltipTrigger myArmyAdviserTooltip;

		// Token: 0x04002B45 RID: 11077
		public Image myArmyHomeRegionIcon;

		// Token: 0x04002B46 RID: 11078
		public TMP_Text myArmyHomeRegion;

		// Token: 0x04002B47 RID: 11079
		public TMP_Text myArmyLocation;

		// Token: 0x04002B48 RID: 11080
		public Image myArmyOperationIcon;

		// Token: 0x04002B49 RID: 11081
		public TMP_Text myArmyOperation;

		// Token: 0x04002B4A RID: 11082
		public Image myArmyStandingOrders;

		// Token: 0x04002B4B RID: 11083
		public TooltipTrigger myArmyStandingOrdersTip;

		// Token: 0x04002B4C RID: 11084
		[Header("Other Army Data")]
		public TIArmyState otherArmy;

		// Token: 0x04002B4D RID: 11085
		public Canvas otherArmyInfoPanel;

		// Token: 0x04002B4E RID: 11086
		public TMP_Text otherArmyHeaderText;

		// Token: 0x04002B4F RID: 11087
		public Image otherArmyIllustration;

		// Token: 0x04002B50 RID: 11088
		public TMP_Text otherArmyName;

		// Token: 0x04002B51 RID: 11089
		public Image otherArmyNavalImage;

		// Token: 0x04002B52 RID: 11090
		public TooltipTrigger otherArmyNavalTooltip;

		// Token: 0x04002B53 RID: 11091
		public Image otherArmyImage;

		// Token: 0x04002B54 RID: 11092
		public Image otherArmyImageBackground;

		// Token: 0x04002B55 RID: 11093
		public GameObject otherArmyFlagContainer;

		// Token: 0x04002B56 RID: 11094
		public Image otherArmyFlag;

		// Token: 0x04002B57 RID: 11095
		public Image otherArmyFaction;

		// Token: 0x04002B58 RID: 11096
		public Image otherArmyFactionGradient;

		// Token: 0x04002B59 RID: 11097
		public TMP_Text otherArmyNationName;

		// Token: 0x04002B5A RID: 11098
		public TMP_Text otherArmyTechLevel;

		// Token: 0x04002B5B RID: 11099
		public TMP_Text otherArmyStrength;

		// Token: 0x04002B5C RID: 11100
		public Image otherArmyHabsIcon;

		// Token: 0x04002B5D RID: 11101
		public TMP_Text otherArmyHabsBonus;

		// Token: 0x04002B5E RID: 11102
		public TooltipTrigger otherArmyHabsBonusTip;

		// Token: 0x04002B5F RID: 11103
		public Image otherArmyAdviserIcon;

		// Token: 0x04002B60 RID: 11104
		public TMP_Text otherArmyAdviserBonus;

		// Token: 0x04002B61 RID: 11105
		public TooltipTrigger otherArmyAdviserTooltip;

		// Token: 0x04002B62 RID: 11106
		public TMP_Text otherArmyHomeRegion;

		// Token: 0x04002B63 RID: 11107
		public Image otherArmyHomeRegionIcon;

		// Token: 0x04002B64 RID: 11108
		public TMP_Text otherArmyLocation;

		// Token: 0x04002B65 RID: 11109
		public Image otherArmyOperationIcon;

		// Token: 0x04002B66 RID: 11110
		public TMP_Text otherArmyOperation;

		// Token: 0x04002B67 RID: 11111
		[Header("My Army Customization")]
		public GameObject renameMyArmyPanel;

		// Token: 0x04002B68 RID: 11112
		public TMP_InputField nameInputField;

		// Token: 0x04002B69 RID: 11113
		private bool myArmyDataDirty;

		// Token: 0x04002B6A RID: 11114
		private bool otherArmyDataDirty;
	}
}
