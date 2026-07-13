using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x02000917 RID: 2327
	public class ShipModuleDragDestination : DragDestination
	{
		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x060058C2 RID: 22722 RVA: 0x0028A7CA File Offset: 0x002889CA
		// (set) Token: 0x060058C3 RID: 22723 RVA: 0x0028A7D2 File Offset: 0x002889D2
		[HideInInspector]
		public bool empty { get; private set; }

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x060058C4 RID: 22724 RVA: 0x0028A7DB File Offset: 0x002889DB
		// (set) Token: 0x060058C5 RID: 22725 RVA: 0x0028A7E3 File Offset: 0x002889E3
		[HideInInspector]
		public bool blocked { get; private set; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x060058C6 RID: 22726 RVA: 0x0028A7EC File Offset: 0x002889EC
		public bool IsArmor
		{
			get
			{
				return this.shipModuleSlotType == ShipModuleSlotType.NoseArmor || this.shipModuleSlotType == ShipModuleSlotType.LateralArmor || this.shipModuleSlotType == ShipModuleSlotType.TailArmor;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x060058C7 RID: 22727 RVA: 0x0028A80B File Offset: 0x00288A0B
		public Vector2Int SlotCoordinates
		{
			get
			{
				return this.slotCoordinates;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x060058C8 RID: 22728 RVA: 0x0028A813 File Offset: 0x00288A13
		public bool hasSpinner
		{
			get
			{
				return this.spinnerPanel != null;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060058C9 RID: 22729 RVA: 0x0028A821 File Offset: 0x00288A21
		public FleetsScreenController FleetsScreenController
		{
			get
			{
				return base.GetComponentInParent<FleetsScreenController>();
			}
		}

		// Token: 0x060058CA RID: 22730 RVA: 0x0028A82C File Offset: 0x00288A2C
		private void Awake()
		{
			this.slotImage = base.GetComponent<Image>();
			this.tooltip = base.GetComponent<TooltipTrigger>();
			this.tooltip.enabled = false;
			if (base.transform.childCount > 0)
			{
				this.spinnerPanel = base.transform.GetChild(0).gameObject;
				this.spinnerPanel.SetActive(false);
			}
		}

		// Token: 0x060058CB RID: 22731 RVA: 0x0028A88E File Offset: 0x00288A8E
		public override void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
			this.fleetsController = (FleetsScreenController)canvasControllerBase;
		}

		// Token: 0x060058CC RID: 22732 RVA: 0x0028A89C File Offset: 0x00288A9C
		public static string EmptySlotIconName(ShipModuleSlotType shipModuleSlotType)
		{
			switch (shipModuleSlotType)
			{
			case ShipModuleSlotType.Utility:
				return "shipbuildericons/empty_Utility";
			case ShipModuleSlotType.PowerPlant:
				return "shipbuildericons/empty_Power_Plant";
			case ShipModuleSlotType.Radiator:
				return "shipbuildericons/empty_Radiators";
			case ShipModuleSlotType.Drive:
				return "shipbuildericons/empty_Drive";
			case ShipModuleSlotType.NoseArmor:
			case ShipModuleSlotType.LateralArmor:
			case ShipModuleSlotType.TailArmor:
				return "shipbuildericons/empty_Armor";
			case ShipModuleSlotType.NoseHardPoint:
				return "shipbuildericons/empty_Nose_Hard_Point";
			case ShipModuleSlotType.HullHardPoint:
				return "shipbuildericons/empty_Hull_Hard_Point";
			default:
				return "";
			}
		}

		// Token: 0x060058CD RID: 22733 RVA: 0x0028A908 File Offset: 0x00288B08
		public static string HighlightSlotIconName(ShipModuleSlotType shipModuleSlotType)
		{
			switch (shipModuleSlotType)
			{
			case ShipModuleSlotType.Utility:
				return "shipbuildericons/select_Utility";
			case ShipModuleSlotType.PowerPlant:
				return "shipbuildericons/select_Power_Plant";
			case ShipModuleSlotType.Radiator:
				return "shipbuildericons/select_Radiators";
			case ShipModuleSlotType.Drive:
				return "shipbuildericons/select_Drive";
			case ShipModuleSlotType.NoseArmor:
			case ShipModuleSlotType.LateralArmor:
			case ShipModuleSlotType.TailArmor:
				return "shipbuildericons/select_Armor";
			case ShipModuleSlotType.NoseHardPoint:
				return "shipbuildericons/select_Nose_Hard_Point";
			case ShipModuleSlotType.HullHardPoint:
				return "shipbuildericons/select_Hull_Hard_Point";
			default:
				return "";
			}
		}

		// Token: 0x060058CE RID: 22734 RVA: 0x0028A974 File Offset: 0x00288B74
		public void OnIncreasePressed()
		{
			int num = 1;
			if (TIInputManager.IsShiftKeyDown)
			{
				if (TIInputManager.IsControlKeyDown)
				{
					num = 50;
				}
				else
				{
					num = 10;
				}
			}
			else if (TIInputManager.IsControlKeyDown)
			{
				num = 5;
			}
			switch (this.shipModuleSlotType)
			{
			case ShipModuleSlotType.Drive:
				if (this.fleetsController.newShipTemplate.driveTemplate != null && this.fleetsController.newShipTemplate.thrusterCount < 6)
				{
					TIDriveTemplate tidriveTemplate = this.fleetsController.newShipTemplate.driveTemplate.AddThruster(this.fleetsController.newShipTemplate, 1);
					if (tidriveTemplate == null)
					{
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					}
					else
					{
						this.fleetsController.SetModuleInSlot(tidriveTemplate, this, true);
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
					}
				}
				else
				{
					if (this.fleetsController.newShipTemplate.driveTemplate == null)
					{
						this.spinnerValueInput.SetTextWithoutNotify("0");
					}
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.NoseArmor:
				if (this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num) > 0)
				{
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.noseArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.LateralArmor:
				if (this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num) > 0)
				{
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.lateralArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.TailArmor:
				if (this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num) > 0)
				{
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.tailArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.Propellant:
				this.fleetsController.newShipTemplate.propellantTanks += num;
				this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.propellantTanks);
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				break;
			}
			this.fleetsController.changesMadeToExistingClass = true;
			this.fleetsController.designerSaveDesignButton.interactable = this.fleetsController.CanSaveCurrentDesign;
			this.fleetsController.SetSelectedDragDestination(this);
			this.fleetsController.newShipTemplate.CacheTemplateValues(false);
			this.fleetsController.UpdateShipDesignDataPanelAndImage(this.shipModuleSlotType == ShipModuleSlotType.Drive, false, false);
			this.FleetsScreenController.UpdateTransferInfo();
		}

		// Token: 0x060058CF RID: 22735 RVA: 0x0028AC20 File Offset: 0x00288E20
		public void OnDecreasePressed()
		{
			int num = 1;
			if (TIInputManager.IsShiftKeyDown)
			{
				if (TIInputManager.IsControlKeyDown)
				{
					num = 50;
				}
				else
				{
					num = 10;
				}
			}
			else if (TIInputManager.IsControlKeyDown)
			{
				num = 5;
			}
			switch (this.shipModuleSlotType)
			{
			case ShipModuleSlotType.Drive:
				if (this.fleetsController.newShipTemplate.driveTemplate != null && this.fleetsController.newShipTemplate.thrusterCount > 1)
				{
					this.fleetsController.SetModuleInSlot(this.fleetsController.newShipTemplate.driveTemplate.RemoveThruster(this.fleetsController.newShipTemplate, 1), this, true);
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.thrusterCount);
					this.fleetsController.UpdateShipDesignDataPanelAndImage(true, false, false);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
				}
				else
				{
					if (this.fleetsController.newShipTemplate.driveTemplate == null)
					{
						this.spinnerValueInput.SetTextWithoutNotify("0");
					}
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.NoseArmor:
				if (this.fleetsController.newShipTemplate.noseArmor.armorValue > 0)
				{
					TISpaceShipTemplate newShipTemplate = this.fleetsController.newShipTemplate;
					newShipTemplate.noseArmor.armorValue = newShipTemplate.noseArmor.armorValue - Mathf.Min(num, this.fleetsController.newShipTemplate.noseArmor.armorValue);
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.noseArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
					FleetsScreenController fleetsScreenController = this.fleetsController;
					TIShipArmorTemplate materialTemplate = this.fleetsController.newShipTemplate.noseArmor.materialTemplate;
					fleetsScreenController.UpdateShipDesignDataPanelAndImage(materialTemplate != null && materialTemplate.hasModel, false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.LateralArmor:
				if (this.fleetsController.newShipTemplate.lateralArmor.armorValue > 0)
				{
					TISpaceShipTemplate newShipTemplate2 = this.fleetsController.newShipTemplate;
					newShipTemplate2.lateralArmor.armorValue = newShipTemplate2.lateralArmor.armorValue - Mathf.Min(num, this.fleetsController.newShipTemplate.lateralArmor.armorValue);
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.lateralArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
					FleetsScreenController fleetsScreenController2 = this.fleetsController;
					TIShipArmorTemplate materialTemplate2 = this.fleetsController.newShipTemplate.lateralArmor.materialTemplate;
					fleetsScreenController2.UpdateShipDesignDataPanelAndImage(materialTemplate2 != null && materialTemplate2.hasModel, false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.TailArmor:
				if (this.fleetsController.newShipTemplate.tailArmor.armorValue > 0)
				{
					TISpaceShipTemplate newShipTemplate3 = this.fleetsController.newShipTemplate;
					newShipTemplate3.tailArmor.armorValue = newShipTemplate3.tailArmor.armorValue - Mathf.Min(num, this.fleetsController.newShipTemplate.tailArmor.armorValue);
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.tailArmor.armorValue);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
					FleetsScreenController fleetsScreenController3 = this.fleetsController;
					TIShipArmorTemplate materialTemplate3 = this.fleetsController.newShipTemplate.tailArmor.materialTemplate;
					fleetsScreenController3.UpdateShipDesignDataPanelAndImage(materialTemplate3 != null && materialTemplate3.hasModel, false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			case ShipModuleSlotType.Propellant:
				if (this.fleetsController.newShipTemplate.propellantTanks > 0)
				{
					this.fleetsController.newShipTemplate.propellantTanks -= Mathf.Min(num, this.fleetsController.newShipTemplate.propellantTanks);
					this.UpdateSpinnerValue(this.fleetsController.newShipTemplate.propellantTanks);
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
					this.fleetsController.UpdateShipDesignDataPanelAndImage(false, false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				break;
			}
			this.fleetsController.newShipTemplate.CacheTemplateValues(false);
			this.fleetsController.changesMadeToExistingClass = true;
			this.fleetsController.SetSelectedDragDestination(this);
			this.fleetsController.designerSaveDesignButton.interactable = this.fleetsController.CanSaveCurrentDesign;
			this.FleetsScreenController.UpdateTransferInfo();
		}

		// Token: 0x060058D0 RID: 22736 RVA: 0x0028B038 File Offset: 0x00289238
		public void OnAmountChanged()
		{
			string text = this.spinnerValueInput.text.Replace("-", "");
			if (text == null || text == string.Empty)
			{
				return;
			}
			int num = int.Parse(text);
			switch (this.shipModuleSlotType)
			{
			case ShipModuleSlotType.Drive:
				if (this.fleetsController.newShipTemplate.driveTemplate != null)
				{
					int num2 = num - this.fleetsController.newShipTemplate.driveTemplate.thrusters;
					TIDriveTemplate tidriveTemplate = null;
					if (num2 > 0)
					{
						tidriveTemplate = this.fleetsController.newShipTemplate.driveTemplate.AddThruster(this.fleetsController.newShipTemplate, num2);
					}
					else if (num2 < 0)
					{
						tidriveTemplate = this.fleetsController.newShipTemplate.driveTemplate.RemoveThruster(this.fleetsController.newShipTemplate, Mathf.Abs(num2));
					}
					if (tidriveTemplate != null)
					{
						this.fleetsController.SetModuleInSlot(tidriveTemplate, this, true);
						this.spinnerValueInput.SetTextWithoutNotify(tidriveTemplate.thrusters.ToString());
					}
					else
					{
						this.spinnerValueInput.SetTextWithoutNotify(this.fleetsController.newShipTemplate.driveTemplate.thrusters.ToString());
					}
				}
				else
				{
					this.spinnerValueInput.SetTextWithoutNotify("0");
				}
				break;
			case ShipModuleSlotType.NoseArmor:
			{
				int num3 = num - this.fleetsController.newShipTemplate.noseArmor.armorValue;
				this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num3);
				this.spinnerValueInput.SetTextWithoutNotify(this.fleetsController.newShipTemplate.noseArmor.armorValue.ToString());
				break;
			}
			case ShipModuleSlotType.LateralArmor:
			{
				int num4 = num - this.fleetsController.newShipTemplate.lateralArmor.armorValue;
				this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num4);
				this.spinnerValueInput.SetTextWithoutNotify(this.fleetsController.newShipTemplate.lateralArmor.armorValue.ToString());
				break;
			}
			case ShipModuleSlotType.TailArmor:
			{
				int num5 = num - this.fleetsController.newShipTemplate.tailArmor.armorValue;
				this.fleetsController.newShipTemplate.TryAddArmorPoints(this.shipModuleSlotType, num5);
				this.spinnerValueInput.SetTextWithoutNotify(this.fleetsController.newShipTemplate.tailArmor.armorValue.ToString());
				break;
			}
			case ShipModuleSlotType.Propellant:
				this.fleetsController.newShipTemplate.propellantTanks = num;
				this.spinnerValueInput.SetTextWithoutNotify(this.fleetsController.newShipTemplate.propellantTanks.ToString());
				break;
			}
			this.fleetsController.changesMadeToExistingClass = true;
			this.fleetsController.designerSaveDesignButton.interactable = this.fleetsController.CanSaveCurrentDesign;
			this.fleetsController.SetSelectedDragDestination(this);
			this.fleetsController.newShipTemplate.CacheTemplateValues(false);
			this.fleetsController.UpdateShipDesignDataPanelAndImage(false, false, false);
			this.FleetsScreenController.UpdateTransferInfo();
		}

		// Token: 0x060058D1 RID: 22737 RVA: 0x0028B33A File Offset: 0x0028953A
		public void OnClickDestination()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.fleetsController.SetSelectedDragDestination(this);
		}

		// Token: 0x060058D2 RID: 22738 RVA: 0x0028B354 File Offset: 0x00289554
		public void OnRightClickDestination()
		{
			if (!this.empty)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_ShipDesignerClearModule", false, false);
				this.fleetsController.ClearSlot(this.SlotCoordinates);
			}
		}

		// Token: 0x060058D3 RID: 22739 RVA: 0x0028B37B File Offset: 0x0028957B
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (DragManager.currentItem != null && DragManager.currentItem as ShipModuleListItem != null && (DragManager.currentItem as ShipModuleListItem).draggable)
			{
				base.OnPointerEnter(eventData);
				this.HighlightDestination();
			}
		}

		// Token: 0x060058D4 RID: 22740 RVA: 0x0028B3BA File Offset: 0x002895BA
		public override void OnPointerExit(PointerEventData eventData)
		{
			this.DeHiglightDestination();
			base.OnPointerExit(eventData);
		}

		// Token: 0x060058D5 RID: 22741 RVA: 0x0028B3C9 File Offset: 0x002895C9
		private void SetEmptyTooltipValue()
		{
			this.tooltip.SetDelegate("BodyText", () => Loc.T(new StringBuilder("UI.Fleets.").Append(this.shipModuleSlotType.ToString()).ToString()));
		}

		// Token: 0x060058D6 RID: 22742 RVA: 0x0028B3E8 File Offset: 0x002895E8
		public void EnableDestination(ShipModuleSlotType slotType, Vector2Int slotCoordinates)
		{
			this.shipModuleSlotType = slotType;
			this.slotCoordinates = slotCoordinates;
			this.slotImage.rectTransform.localPosition = this.defaultPosition;
			this.slotImage.enabled = true;
			this.SetImage(ShipModuleDragDestination.EmptySlotIconName(this.shipModuleSlotType), Mount.Standard);
			this.empty = true;
			this.blocked = false;
			this.tooltip.enabled = true;
			this.SetEmptyTooltipValue();
			if (this.IsArmor || slotType == ShipModuleSlotType.Propellant || slotType == ShipModuleSlotType.Drive)
			{
				this.spinnerPanel.SetActive(true);
				this.UpdateSpinnerValue(0);
				if (slotType != ShipModuleSlotType.Drive)
				{
					this.spinnerValueText.raycastTarget = false;
					return;
				}
			}
			else if (this.hasSpinner)
			{
				this.spinnerPanel.SetActive(false);
			}
		}

		// Token: 0x060058D7 RID: 22743 RVA: 0x0028B4A0 File Offset: 0x002896A0
		public void UpdateSpinnerValue(int value)
		{
			if (this.shipModuleSlotType == ShipModuleSlotType.Propellant)
			{
				if (value == -1)
				{
					value = this.fleetsController.newShipTemplate.propellantTanks;
				}
				this.spinnerValueInput.text = value.ToString();
				this.spinnerValueText.SetText(Loc.T("UI.Fleets.DesignerPropellantTanks").Split(new char[] { '\n' })[0]);
				return;
			}
			if (this.IsArmor)
			{
				float num;
				int maxAllowedArmorBySlot = this.fleetsController.newShipTemplate.GetMaxAllowedArmorBySlot(this.shipModuleSlotType, out num, null);
				if (this.fleetsController.newShipTemplate.GetArmorFacingTemplateInSlot(this.shipModuleSlotType).materialTemplate != null)
				{
					if (value == -1)
					{
						value = this.fleetsController.newShipTemplate.GetArmorFacingTemplateInSlot(this.shipModuleSlotType).armorValue;
					}
					value = Mathf.Clamp(value, 0, maxAllowedArmorBySlot);
				}
				else
				{
					value = 0;
				}
				this.spinnerValueInput.text = value.ToString();
				this.spinnerValueText.SetText(Loc.T("UI.Fleets.ArmorOnFacing", new object[] { maxAllowedArmorBySlot }));
				return;
			}
			if (this.shipModuleSlotType == ShipModuleSlotType.Drive && value == -1)
			{
				value = this.fleetsController.newShipTemplate.driveTemplate.thrusters;
			}
			this.spinnerValueInput.text = value.ToString();
		}

		// Token: 0x060058D8 RID: 22744 RVA: 0x0028B5E9 File Offset: 0x002897E9
		public void HighlightDestination()
		{
			if (this.slotImage.enabled && this.empty)
			{
				this.SetImage(ShipModuleDragDestination.HighlightSlotIconName(this.shipModuleSlotType), Mount.Standard);
			}
		}

		// Token: 0x060058D9 RID: 22745 RVA: 0x0028B614 File Offset: 0x00289814
		public void DeHiglightDestination()
		{
			if (this.slotImage.enabled && this.empty && (this.fleetsController.selectedDragDestination != null || this.fleetsController.selectedShipPart == null || !this.fleetsController.selectedShipPart.allowedSlots.Contains(this.shipModuleSlotType)))
			{
				this.SetImage(ShipModuleDragDestination.EmptySlotIconName(this.shipModuleSlotType), Mount.Standard);
			}
		}

		// Token: 0x060058DA RID: 22746 RVA: 0x0028B688 File Offset: 0x00289888
		public void DisableDestination()
		{
			this.slotImage.enabled = false;
			this.shipModuleSlotType = ShipModuleSlotType.None;
			this.cornerIcon.gameObject.SetActive(false);
			this.tooltip.enabled = false;
			if (this.hasSpinner)
			{
				this.spinnerPanel.SetActive(false);
			}
		}

		// Token: 0x060058DB RID: 22747 RVA: 0x0028B6D9 File Offset: 0x002898D9
		public void BlockDestination()
		{
			this.blocked = true;
			this.slotImage.enabled = false;
		}

		// Token: 0x060058DC RID: 22748 RVA: 0x0028B6EE File Offset: 0x002898EE
		public void UnBlockDestination()
		{
			this.blocked = false;
			this.slotImage.enabled = true;
		}

		// Token: 0x060058DD RID: 22749 RVA: 0x0028B704 File Offset: 0x00289904
		public void SetEmpty()
		{
			this.empty = true;
			this.currentPart = null;
			this.cornerIcon.gameObject.SetActive(false);
			Mount mount = Mount.Standard;
			if (this.shipModuleSlotType == ShipModuleSlotType.NoseHardPoint)
			{
				mount = Mount.OneNose;
			}
			else if (this.shipModuleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				mount = Mount.OneHull;
			}
			this.SetImage(ShipModuleDragDestination.EmptySlotIconName(this.shipModuleSlotType), mount);
			this.SetEmptyTooltipValue();
			if (this.IsArmor)
			{
				this.UpdateSpinnerValue(0);
			}
			if (this.blocked)
			{
				this.UnBlockDestination();
			}
		}

		// Token: 0x060058DE RID: 22750 RVA: 0x0028B780 File Offset: 0x00289980
		public void SetFilled()
		{
			this.empty = false;
			if (this.shipModuleSlotType == ShipModuleSlotType.NoseHardPoint || this.shipModuleSlotType == ShipModuleSlotType.HullHardPoint)
			{
				this.cornerIcon.gameObject.SetActive(true);
			}
		}

		// Token: 0x060058DF RID: 22751 RVA: 0x0028B7B0 File Offset: 0x002899B0
		public void SetImage(string iconPath, Mount mount = Mount.Standard)
		{
			if (this.blocked || this.shipModuleSlotType == ShipModuleSlotType.Propellant || iconPath == string.Empty)
			{
				this.slotImage.enabled = false;
				return;
			}
			this.slotImage.enabled = true;
			GameControl.assetLoader.LoadAssetForImageAssignment(iconPath, this.slotImage);
			int num = this.iconSize;
			int num2 = this.iconSize;
			switch (mount)
			{
			default:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)num, (float)num2);
				return;
			case Mount.OneHull:
			case Mount.OneNose:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)num, (float)num2);
				this.slotImage.rectTransform.localPosition = this.defaultPosition;
				return;
			case Mount.TwoHullHoriz:
			case Mount.TwoNoseHoriz:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)(num * 2), (float)num2);
				this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.right * (float)(this.iconSize / 2);
				return;
			case Mount.TwoHullVert:
			case Mount.TwoNoseVert:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)num, (float)(num2 * 2));
				this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.down * (float)(this.iconSize / 2);
				return;
			case Mount.ThreeHullHoriz:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)(num * 3), (float)num2);
				return;
			case Mount.FourHull:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)(num * 2), (float)(num2 * 2));
				this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.down * (float)(this.iconSize / 2) + Vector2.right * (float)(this.iconSize / 2);
				return;
			case Mount.ThreeNoseAngle:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)(num * 2), (float)(num2 * 2));
				this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.down * (float)(this.iconSize / 2) + Vector2.right * ((float)this.iconSize * 0.375f);
				return;
			case Mount.FourNose:
				this.slotImage.rectTransform.sizeDelta = new Vector2((float)(num * 2), (float)(num2 * 4));
				this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.down * (float)this.iconSize + Vector2.right * (float)(this.iconSize / 2);
				return;
			}
		}

		// Token: 0x060058E0 RID: 22752 RVA: 0x0028BA89 File Offset: 0x00289C89
		public void SetLayoutOffset(float xOffset, float yOffset)
		{
			this.slotImage.rectTransform.localPosition = Vector2.zero + Vector2.right * xOffset + Vector2.down * yOffset;
		}

		// Token: 0x060058E1 RID: 22753 RVA: 0x0028BAC5 File Offset: 0x00289CC5
		public override void OnDrop(PointerEventData eventData)
		{
			if (!base.gameObject.activeInHierarchy || !DragManager.canDropCurrentItem)
			{
				return;
			}
			this.fleetsController.OnDropModuleInSlot(this);
		}

		// Token: 0x060058E2 RID: 22754 RVA: 0x0028BAE8 File Offset: 0x00289CE8
		protected override bool CanDropItemHere()
		{
			return base.gameObject.activeSelf && DragManager.currentDragItemType == this.dragItemType && DragManager.currentItem.GetComponent<ShipModuleListItem>().GetModuleTemplate().allowedSlots.Contains(this.shipModuleSlotType) && !this.blocked;
		}

		// Token: 0x060058E3 RID: 22755 RVA: 0x0028BB3C File Offset: 0x00289D3C
		public bool LegalModuleForSlot(TIShipPartTemplate moduleTemplate, bool allowAlts, out Vector2Int coordinates)
		{
			if (!moduleTemplate.allowedSlots.Contains(this.shipModuleSlotType))
			{
				coordinates = this.slotCoordinates;
				return false;
			}
			if (this.shipModuleSlotType != ShipModuleSlotType.NoseHardPoint && this.shipModuleSlotType != ShipModuleSlotType.HullHardPoint)
			{
				coordinates = this.slotCoordinates;
				return true;
			}
			TIShipWeaponTemplate tishipWeaponTemplate = moduleTemplate as TIShipWeaponTemplate;
			if (tishipWeaponTemplate.mount == Mount.OneHull || tishipWeaponTemplate.mount == Mount.OneNose)
			{
				coordinates = this.slotCoordinates;
				return true;
			}
			List<List<TIShipHullTemplate.ShipModuleSlot>> list = this.fleetsController.newShipTemplate.hullTemplate.ValidBigWeaponSlotSets(tishipWeaponTemplate.mount);
			if (list.Count > 0)
			{
				foreach (List<TIShipHullTemplate.ShipModuleSlot> list2 in list)
				{
					if (list2[0].slotPosition == this.slotCoordinates && list2.All<TIShipHullTemplate.ShipModuleSlot>((TIShipHullTemplate.ShipModuleSlot x) => this.fleetsController.newShipTemplate.GetPartInHullSlot(new Vector2((float)x.x, (float)x.y), true) == null))
					{
						coordinates = this.slotCoordinates;
						return true;
					}
				}
				if (allowAlts)
				{
					foreach (List<TIShipHullTemplate.ShipModuleSlot> list3 in list)
					{
						foreach (TIShipHullTemplate.ShipModuleSlot shipModuleSlot in list3)
						{
							if (shipModuleSlot.slotPosition == this.slotCoordinates && list3.All<TIShipHullTemplate.ShipModuleSlot>((TIShipHullTemplate.ShipModuleSlot x) => this.fleetsController.newShipTemplate.GetPartInHullSlot(new Vector2((float)x.x, (float)x.y), true) == null))
							{
								coordinates = list3[0].slotPosition;
								return true;
							}
						}
					}
				}
			}
			IL_0190:
			coordinates = this.slotCoordinates;
			return false;
		}

		// Token: 0x04003FEB RID: 16363
		public ShipModuleSlotType shipModuleSlotType;

		// Token: 0x04003FEC RID: 16364
		public TooltipTrigger tooltip;

		// Token: 0x04003FED RID: 16365
		public GameObject spinnerPanel;

		// Token: 0x04003FEE RID: 16366
		public TMP_Text spinnerValueText;

		// Token: 0x04003FEF RID: 16367
		public TMP_InputField spinnerValueInput;

		// Token: 0x04003FF0 RID: 16368
		public Image cornerIcon;

		// Token: 0x04003FF1 RID: 16369
		private Image slotImage;

		// Token: 0x04003FF2 RID: 16370
		private Vector2Int slotCoordinates;

		// Token: 0x04003FF3 RID: 16371
		private FleetsScreenController fleetsController;

		// Token: 0x04003FF5 RID: 16373
		[HideInInspector]
		public Vector3 defaultPosition;

		// Token: 0x04003FF6 RID: 16374
		[HideInInspector]
		public TIShipPartTemplate currentPart;

		// Token: 0x04003FF8 RID: 16376
		public int iconSize = 72;
	}
}
