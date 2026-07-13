using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000597 RID: 1431
	public class SectorDataPanelController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600267C RID: 9852 RVA: 0x000D18DA File Offset: 0x000CFADA
		public void Awake()
		{
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			base.gameObject.SetActive(true);
			this.sectorFactionName.enabled = false;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000D1904 File Offset: 0x000CFB04
		public void Initialize(TISectorState sector, HabModelController modelController)
		{
			this.sector = sector;
			this.habModelController = modelController;
			this.spaceObjectSelection = World.Active.GetExistingManager<SpaceObjectSelection>();
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.SetSectorData), null, sector.hab, true, false);
			GameControl.eventManager.AddListener<HabEntersCombat>(new EventManager.EventDelegate<HabEntersCombat>(this.DisableData), null, sector.hab, true, false);
			GameControl.eventManager.AddListener<HabDefendInterestsUpdated>(new EventManager.EventDelegate<HabDefendInterestsUpdated>(this.OnHabDefendInterestsUpdated), null, sector.hab, true, false);
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000D198C File Offset: 0x000CFB8C
		private void DisableData(HabEntersCombat e)
		{
			this.TurnOffSectorData();
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000D1994 File Offset: 0x000CFB94
		private void SetSectorData(SectorAssignedToFaction e)
		{
			if (e.sector == this.sector)
			{
				this.SetSectorData();
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000D19B0 File Offset: 0x000CFBB0
		public void SetSectorData()
		{
			if (this.sector.faction == null || this.sector.sectorNum != 0)
			{
				this.primaryCanvas.enabled = false;
				return;
			}
			this.factionIcon.sprite = this.sector.faction.factionIcon128;
			if (this.sector.sectorNum == 0)
			{
				this.habName.SetText(this.sector.hab.GetDisplayName(GameControl.control.activePlayer));
				this.sectorFactionName.SetText(this.sector.faction.displayNameCapitalized);
				if (this.sector.hab.coreDefended)
				{
					this.defendedIcon.SetActive(true);
					this.tooltip.SetDelegate("BodyText", () => Loc.T("UI.Habs.DefendedTip", new object[]
					{
						this.sector.faction.displayNameCapitalizedWithColor,
						this.sector.hab.coreDefendExpiration.ToCustomDateString()
					}));
					this.tooltip.enabled = true;
				}
				else
				{
					this.defendedIcon.SetActive(false);
					this.tooltip.enabled = false;
				}
			}
			else
			{
				this.sectorFactionName.SetText(this.sector.faction.displayNameCapitalized);
			}
			this.sectorFactionName.enabled = false;
			this.primaryCanvas.enabled = true;
			if (this.habName != null)
			{
				this.habName.enabled = false;
			}
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000D1B04 File Offset: 0x000CFD04
		public void TurnOffSectorData()
		{
			this.primaryCanvas.enabled = false;
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000D1B12 File Offset: 0x000CFD12
		public void TurnOnSectorData()
		{
			this.SetSectorData();
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000D1B1C File Offset: 0x000CFD1C
		public void OnClicked()
		{
			this.spaceObjectSelection.BlockThisFrame = true;
			SoundEffectController.PlaySelectSound(this.sector.hab);
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				if (GeneralControlsController.UITargetingMode.TargetedGameStates().Contains(typeof(TIHabState)))
				{
					GameControl.eventManager.TriggerEvent(new HabSelectedEvent(this.sector.hab), null, new object[] { this.sector.hab });
					return;
				}
				if (GeneralControlsController.UITargetingMode.TargetedGameStates().Contains(typeof(TISectorState)))
				{
					GameControl.eventManager.TriggerEvent(new SectorSelectedEvent(this.sector), null, new object[] { this.sector });
					return;
				}
			}
			else
			{
				GameControl.eventManager.TriggerEvent(new HabSelectedEvent(this.sector.hab), null, new object[] { this.sector.hab });
				TIUtilities.GotoSelectedStateUI(this.sector.hab, true);
			}
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000D1C1C File Offset: 0x000CFE1C
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.habModelController != null)
			{
				this.habModelController.mouseOverHabUIIcon = true;
				if (this.habName != null)
				{
					this.habName.enabled = true;
				}
				this.sectorFactionName.enabled = true;
				if (this.sector.sectorNum == 0)
				{
					this.habName.SetText(this.sector.hab.GetDisplayName(GameControl.control.activePlayer));
				}
			}
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000D1C9C File Offset: 0x000CFE9C
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.habModelController != null)
			{
				this.habModelController.mouseOverHabUIIcon = false;
				if (this.habName != null)
				{
					this.habName.enabled = false;
				}
				this.sectorFactionName.enabled = false;
			}
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x000D1CE9 File Offset: 0x000CFEE9
		public void OnHabDefendInterestsUpdated(HabDefendInterestsUpdated e)
		{
			if (this.sector.sectorNum == 0)
			{
				if (this.sector.hab.coreDefended)
				{
					this.defendedIcon.SetActive(true);
					return;
				}
				this.defendedIcon.SetActive(false);
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000D1D23 File Offset: 0x000CFF23
		public void Update()
		{
			if (this.primaryCanvas.enabled)
			{
				base.transform.rotation = this.cameraManager.BillboardRotation;
			}
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000D1D48 File Offset: 0x000CFF48
		public void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.SetSectorData), null);
		}

		// Token: 0x04001C4E RID: 7246
		public Canvas primaryCanvas;

		// Token: 0x04001C4F RID: 7247
		public Image factionIcon;

		// Token: 0x04001C50 RID: 7248
		public Button primaryButton;

		// Token: 0x04001C51 RID: 7249
		public TMP_Text sectorFactionName;

		// Token: 0x04001C52 RID: 7250
		public TMP_Text habName;

		// Token: 0x04001C53 RID: 7251
		private CameraManager cameraManager;

		// Token: 0x04001C54 RID: 7252
		private TISectorState sector;

		// Token: 0x04001C55 RID: 7253
		private HabModelController habModelController;

		// Token: 0x04001C56 RID: 7254
		private SpaceObjectSelection spaceObjectSelection;

		// Token: 0x04001C57 RID: 7255
		public GameObject defendedIcon;

		// Token: 0x04001C58 RID: 7256
		public TooltipTrigger tooltip;
	}
}
