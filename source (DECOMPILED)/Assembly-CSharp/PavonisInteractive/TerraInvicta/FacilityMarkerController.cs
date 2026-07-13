using System;
using System.Text;
using FMOD.Studio;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200054A RID: 1354
	public class FacilityMarkerController : SingleMarkerController
	{
		// Token: 0x0600231A RID: 8986 RVA: 0x000B9098 File Offset: 0x000B7298
		public override void InitializeWithRegion(RegionController regionController, MarkerContainerController container)
		{
			base.InitializeWithRegion(regionController, container);
			this.launchState = base.region.boostFacility;
			this.missionControlState = base.region.missionControlFacility;
			this.laserState = base.region.spaceDefenseFacility;
			TIRegionSpaceFacilityState tiregionSpaceFacilityState = this.launchState;
			TIRegionSpaceFacilityState tiregionSpaceFacilityState2 = this.missionControlState;
			this.laserState.FacilityMarkerController = this;
			tiregionSpaceFacilityState2.FacilityMarkerController = this;
			tiregionSpaceFacilityState.FacilityMarkerController = this;
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.UpdateMarker), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorTargetSpaceFacilities>(new EventManager.EventDelegate<CouncilorTargetSpaceFacilities>(this.ActivateFacilityButtons), null, null, false, false);
			GameControl.eventManager.AddListener<ArmyTargetSpaceFacilities>(new EventManager.EventDelegate<ArmyTargetSpaceFacilities>(this.ActivateFacilityButtonsForArmy), null, null, false, false);
			GameControl.eventManager.AddListener<DeTargetSpaceFacilities>(new EventManager.EventDelegate<DeTargetSpaceFacilities>(this.DeactivateFacilityButtons), null, null, false, false);
			GameControl.eventManager.AddListener<MissionTargettedEvent>(new EventManager.EventDelegate<MissionTargettedEvent>(this.OnNewTargetSelected), null, base.region, true, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.LaunchRocket), "Launch Rocket to Orbit", null, true, false);
			GameControl.eventManager.AddListener<LaunchRocketEvent>(new EventManager.EventDelegate<LaunchRocketEvent>(this.LaunchRocket), null, this.launchState, true, false);
			GameControl.eventManager.AddListener<CombatStarts>(new EventManager.EventDelegate<CombatStarts>(this.OnCombatBegins), null, null, true, false);
			this.UpdateMarker();
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x000B91EC File Offset: 0x000B73EC
		private void Update()
		{
			if (this.launchDataDirty)
			{
				this.UpdateBoostMarker();
				this.launchDataDirty = false;
				base.container.Refresh();
			}
			if (this.missionControlDataDirty)
			{
				this.UpdateMissionControlMarker();
				base.container.Refresh();
				this.missionControlDataDirty = false;
			}
			if (this.spaceDefensesDataDirty)
			{
				this.UpdateLaserMarker();
				base.container.Refresh();
				this.spaceDefensesDataDirty = false;
			}
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000B9259 File Offset: 0x000B7459
		private void UpdateMarker(RegionDataUpdated e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000B9264 File Offset: 0x000B7464
		private void UpdateMarker(MapActivationChangedEvent e)
		{
			if (e.active)
			{
				this.AttemptUpdateMarker();
				GameControl.eventManager.AddListener<RegionDataUpdated>(new EventManager.EventDelegate<RegionDataUpdated>(this.UpdateMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnLaunchFacilityDamaged), null, this.launchState, true, false);
				GameControl.eventManager.AddListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnMCFacilityDamaged), null, this.missionControlState, true, false);
				GameControl.eventManager.AddListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnSpaceDefensesDamaged), null, this.laserState, true, false);
				GameControl.eventManager.AddListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnLaunchDataUpdated), null, this.launchState, true, false);
				GameControl.eventManager.AddListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnMCDataUpdated), null, this.missionControlState, true, false);
				GameControl.eventManager.AddListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnSpaceDefenseDataUpdated), null, this.laserState, true, false);
				return;
			}
			GameControl.eventManager.RemoveListener<RegionDataUpdated>(new EventManager.EventDelegate<RegionDataUpdated>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnLaunchFacilityDamaged), null);
			GameControl.eventManager.RemoveListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnMCFacilityDamaged), null);
			GameControl.eventManager.RemoveListener<SpaceFacilityTakesDamage>(new EventManager.EventDelegate<SpaceFacilityTakesDamage>(this.OnSpaceDefensesDamaged), null);
			GameControl.eventManager.RemoveListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnLaunchDataUpdated), null);
			GameControl.eventManager.RemoveListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnMCDataUpdated), null);
			GameControl.eventManager.RemoveListener<RegionEntityUpdated>(new EventManager.EventDelegate<RegionEntityUpdated>(this.OnSpaceDefenseDataUpdated), null);
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x000B93FD File Offset: 0x000B75FD
		public void AttemptUpdateMarker()
		{
			if (base.gameObject.activeSelf)
			{
				this.launchDataDirty = true;
				this.missionControlDataDirty = true;
				this.spaceDefensesDataDirty = true;
				return;
			}
			this.UpdateMarker();
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x000B9428 File Offset: 0x000B7628
		public override void UpdateMarker()
		{
			this.UpdateBoostMarker();
			this.UpdateMissionControlMarker();
			this.UpdateLaserMarker();
			base.container.Refresh();
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x000B9447 File Offset: 0x000B7647
		public void OnLaunchDataUpdated(RegionEntityUpdated e)
		{
			this.launchDataDirty = true;
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x000B9450 File Offset: 0x000B7650
		public void OnMCDataUpdated(RegionEntityUpdated e)
		{
			this.missionControlDataDirty = true;
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x000B9459 File Offset: 0x000B7659
		public void OnSpaceDefenseDataUpdated(RegionEntityUpdated e)
		{
			this.spaceDefensesDataDirty = true;
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x000B9462 File Offset: 0x000B7662
		public void OnLaunchFacilityDamaged(SpaceFacilityTakesDamage e)
		{
			if (this.boostMarker != null)
			{
				this.boostMarker.TriggerExplosion();
			}
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000B947D File Offset: 0x000B767D
		public void OnMCFacilityDamaged(SpaceFacilityTakesDamage e)
		{
			if (this.missionControlMarker != null)
			{
				this.missionControlMarker.TriggerExplosion();
			}
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000B9498 File Offset: 0x000B7698
		public void OnSpaceDefensesDamaged(SpaceFacilityTakesDamage e)
		{
			if (this.laserMarker != null)
			{
				this.laserMarker.TriggerExplosion();
			}
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x000B94B3 File Offset: 0x000B76B3
		private void RevertBoostMarker()
		{
			this.boostMarker.highPriority = false;
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000B94C1 File Offset: 0x000B76C1
		public void LaunchRocket(TimeEventStart e)
		{
			if (e.eventObject == this.launchState)
			{
				this.LaunchRocket();
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000B94DC File Offset: 0x000B76DC
		public void LaunchRocket(LaunchRocketEvent e)
		{
			this.LaunchRocket();
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000B94E4 File Offset: 0x000B76E4
		public void LaunchRocket()
		{
			if (this.boostMarker == null)
			{
				this.UpdateBoostMarker();
				if (this.boostMarker != null)
				{
					this.boostMarker.highPriority = true;
					this.boostMarker.TriggerLaunch();
					base.Invoke("RevertBoostMarker", 6f);
					return;
				}
			}
			else
			{
				this.boostMarker.TriggerLaunch();
			}
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000B9548 File Offset: 0x000B7748
		public void OnNewTargetSelected(MissionTargettedEvent e)
		{
			if (e.councilor.faction == base.activePlayer && e.target.isRegionSpaceFacility)
			{
				if (this.boostMarker != null)
				{
					if (base.globalCurrentTarget == this.launchState)
					{
						this.boostMarker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.Targeting);
						this.boostMarker.StartSelectionAnimation();
						this.boostMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
					}
					else
					{
						this.boostMarker.StopSelectionAnimation();
						if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(this.launchState))
						{
							this.boostMarker.SetToHitNumber("", true, ClearFlag.TurnOn, 0);
						}
					}
				}
				if (this.laserMarker != null)
				{
					if (base.globalCurrentTarget == this.laserState)
					{
						this.laserMarker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.Targeting);
						this.laserMarker.StartSelectionAnimation();
						this.laserMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
					}
					else
					{
						this.laserMarker.StopSelectionAnimation();
						if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(this.laserState))
						{
							this.laserMarker.SetToHitNumber("", true, ClearFlag.TurnOn, 0);
						}
					}
				}
				if (this.missionControlMarker != null)
				{
					if (base.globalCurrentTarget == this.missionControlState)
					{
						this.missionControlMarker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.Targeting);
						this.missionControlMarker.StartSelectionAnimation();
						this.missionControlMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
						return;
					}
					this.missionControlMarker.StopSelectionAnimation();
					if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(this.missionControlState))
					{
						this.missionControlMarker.SetToHitNumber("", true, ClearFlag.TurnOn, 0);
						return;
					}
				}
			}
			else
			{
				this.ShutDownTargetingAnimations();
			}
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000B970C File Offset: 0x000B790C
		public void ShutDownTargetingAnimations()
		{
			if (this.boostMarker != null)
			{
				this.boostMarker.StopSelectionAnimation();
			}
			if (this.laserMarker != null)
			{
				this.laserMarker.StopSelectionAnimation();
			}
			if (this.missionControlMarker != null)
			{
				this.missionControlMarker.StopSelectionAnimation();
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000B9764 File Offset: 0x000B7964
		public void ActivateFacilityButtons(CouncilorTargetSpaceFacilities e)
		{
			this.targetingCouncilor = e.councilor;
			this.missionTemplate = e.missionTemplate;
			this.AttemptUpdateMarker();
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000B9784 File Offset: 0x000B7984
		public void ActivateFacilityButtonsForArmy(ArmyTargetSpaceFacilities e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000B978C File Offset: 0x000B798C
		public void DeactivateFacilityButtons(DeTargetSpaceFacilities e)
		{
			this.targetingCouncilor = null;
			this.missionTemplate = null;
			this.ShutDownTargetingAnimations();
			this.AttemptUpdateMarker();
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000B97A8 File Offset: 0x000B79A8
		private string LaunchSiteTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Loc.T("UI.Markers.Boost", new object[]
			{
				this.launchState.displayName,
				TemplateManager.global.boostInlineSpritePath,
				TIUtilities.FormatSmallNumber(base.region.boostPerYear_dekatons, 7, 0, true, false)
			}));
			if (this.launchState.region.numSTOFighters > 0)
			{
				stringBuilder.Append(TemplateManager.global.STO_InlineSpritePath).Append(Loc.T("UI.Nation.STOFighters", new object[]
				{
					base.region.availableSTOFighters.ToString(),
					base.region.numSTOFighters.ToString(),
					base.region.maxSTOFighters.ToString()
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000B9884 File Offset: 0x000B7A84
		public void UpdateBoostMarker()
		{
			bool flag = this.launchState.Extant();
			this.boostMarker = base.container.ManageMarkerStack(this.boostMarker, !flag, MarkerType.HumanLaunchFacility, base.region, "boostFacility", -1, false);
			if (flag)
			{
				string text = TIUtilities.FormatSmallNumber(base.region.boostPerYear_dekatons, 1, 0, true, false);
				this.boostMarker.SetTooltip(() => this.LaunchSiteTooltip());
				if (text == "0")
				{
					this.boostMarker.SetNumber("Min", ClearFlag.TurnOff, false);
				}
				else
				{
					this.boostMarker.SetNumber(text, ClearFlag.TurnOn, false);
				}
				this.boostMarker.SetTopRightIcon(AssetCacheManager.STOFighterIcon, (base.region.numSTOFighters > 0) ? ClearFlag.TurnOn : ClearFlag.TurnOff);
				this.ShowSpaceFacilityMarker(this.boostMarker, this.launchState);
				string text2;
				switch (this.launchState.GetSize())
				{
				case 1:
					text2 = "small";
					break;
				case 2:
					text2 = "medium";
					break;
				case 3:
					text2 = "large";
					break;
				default:
					Debug.Log("<color=yellow>Launch facility size not found.</color>");
					text2 = "small";
					break;
				}
				string text3 = new StringBuilder("3dearthmodels/geoscape_space_launch_").Append(text2).ToString();
				base.container.InitializeGeoscapeModel(this.boostMarker, text3);
			}
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000B99D0 File Offset: 0x000B7BD0
		public void UpdateMissionControlMarker()
		{
			bool flag = this.missionControlState.Extant();
			this.missionControlMarker = base.container.ManageMarkerStack(this.missionControlMarker, !flag, MarkerType.HumanMissionControlFacility, base.region, "missionControlFacility", -1, false);
			if (flag)
			{
				string MCValue = base.region.missionControl.ToString("N0");
				this.missionControlMarker.SetNumber(MCValue, ClearFlag.TurnOn, false);
				this.missionControlMarker.SetTooltip(() => Loc.T("UI.Markers.MissionControl", new object[]
				{
					this.missionControlState.displayName,
					TemplateManager.global.missionControlInlineSpritePath,
					MCValue,
					this.region.maxMissionControl.ToString("N0")
				}));
				this.ShowSpaceFacilityMarker(this.missionControlMarker, this.missionControlState);
				base.container.InitializeGeoscapeModel(this.missionControlMarker, "3dearthmodels/geoscape_mission_ctrl");
			}
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000B9A90 File Offset: 0x000B7C90
		public void UpdateLaserMarker()
		{
			bool flag = this.laserState.Extant();
			this.laserMarker = base.container.ManageMarkerStack(this.laserMarker, !flag, MarkerType.HumanLaserFacility, base.region, "laserFacility", -1, false);
			if (flag)
			{
				this.laserMarker.SetTooltip(() => new StringBuilder(this.laserState.displayName).AppendLine().AppendLine((this.laserState as TISpaceDefensesFacilityState).weaponTemplate.displayName).ToString());
				this.laserMarker.SetNumber(string.Empty, ClearFlag.TurnOff, false);
				this.ShowSpaceFacilityMarker(this.laserMarker, this.laserState);
				base.container.InitializeGeoscapeModel(this.laserMarker, "3dearthmodels/geoscape_laser_orbit");
			}
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000B9B28 File Offset: 0x000B7D28
		public void ShowSpaceFacilityMarker(MarkerController marker, TIRegionSpaceFacilityState facility)
		{
			marker.associatedState = facility;
			marker.SetCentralIcon(facility.GetIcon(base.activePlayer));
			marker.enabled = true;
			marker.SetCentralIconShadow(false);
			marker.centralIcon.raycastTarget = true;
			marker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnMarkerClicked));
			if (this.InTargetingFacilityMode())
			{
				if (this.targetingCouncilor != null)
				{
					if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(facility))
					{
						marker.SetHoverSprite(1);
						this.UpdateFacilitySuccessChanceString(marker, facility);
						return;
					}
					marker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
					marker.SetTooltip(() => MarkerController.BuildInvalidTargetTooltip(this.missionTemplate.target.ValidateSingleTarget(this.missionTemplate, this.targetingCouncilor, facility)));
					return;
				}
				else
				{
					marker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
					if (GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(facility))
					{
						marker.SetHoverSprite(1);
						return;
					}
					marker.SetTooltip(() => Loc.T("TIMissionTargeting_InvalidTarget", new object[] { facility.displayName }));
					return;
				}
			}
			else
			{
				marker.SetHoverSprite(0);
				marker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				if (GeneralControlsController.UIOtherSelectedState == facility)
				{
					marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
					marker.StartSelectionAnimation();
					return;
				}
				marker.StopSelectionAnimation();
				return;
			}
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000B9C7C File Offset: 0x000B7E7C
		public void UpdateFacilitySuccessChanceString(MarkerController marker, TIGameState target)
		{
			string successChanceString = this.missionTemplate.resolutionMethod.GetSuccessChanceString(this.missionTemplate, this.targetingCouncilor, target, 0f, false, 2);
			marker.SetToHitNumber(successChanceString, this.missionTemplate.resolutionMethod.automaticSuccess, ClearFlag.TurnOn, 0);
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000B9CC7 File Offset: 0x000B7EC7
		private bool InTargetingFacilityMode()
		{
			return GeneralControlsController.CurrentlyTargetingStateType(typeof(TIRegionSpaceFacilityState));
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000B9CD8 File Offset: 0x000B7ED8
		private void OnMarkerClicked(MarkerController controller)
		{
			if (this.InTargetingFacilityMode())
			{
				if (!GeneralControlsController.UITargetingMode.GetPossibleTargets.Contains(controller.associatedState))
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					controller.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
					controller.StartSelectionAnimation();
				}
				else
				{
					SoundEffectController.PlaySelectSound(controller.associatedState);
				}
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
				controller.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
				controller.StartSelectionAnimation();
			}
			TIGameState associatedState = controller.associatedState;
			SpaceFacilityType? spaceFacilityType;
			if (associatedState == null)
			{
				spaceFacilityType = null;
			}
			else
			{
				TIRegionSpaceFacilityState ref_regionSpaceFacility = associatedState.ref_regionSpaceFacility;
				spaceFacilityType = ((ref_regionSpaceFacility != null) ? new SpaceFacilityType?(ref_regionSpaceFacility.spaceFacilityType) : null);
			}
			SpaceFacilityType? spaceFacilityType2 = spaceFacilityType;
			if (spaceFacilityType2 != null)
			{
				switch (spaceFacilityType2.GetValueOrDefault())
				{
				case SpaceFacilityType.launchFacility:
					AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Rocket_Launch", false, false);
					break;
				case SpaceFacilityType.missionControlFacility:
					AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Mission_Control", false, false);
					break;
				case SpaceFacilityType.spaceDefenseFacility:
					AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Surface_to_Orbit", false, false);
					break;
				}
			}
			TIGameState associatedState2 = controller.associatedState;
			bool flag;
			if (associatedState2 == null)
			{
				flag = false;
			}
			else
			{
				TIRegionSpaceFacilityState ref_regionSpaceFacility2 = associatedState2.ref_regionSpaceFacility;
				spaceFacilityType2 = ((ref_regionSpaceFacility2 != null) ? new SpaceFacilityType?(ref_regionSpaceFacility2.spaceFacilityType) : null);
				SpaceFacilityType spaceFacilityType3 = SpaceFacilityType.missionControlFacility;
				flag = (spaceFacilityType2.GetValueOrDefault() == spaceFacilityType3) & (spaceFacilityType2 != null);
			}
			if (flag)
			{
				AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Mission_Control", false, false);
			}
			GeneralControlsController.SetSelectedState(controller.associatedState, true);
			GameControl.eventManager.TriggerEvent(new SpaceFacilityMapObjectSelected(controller.associatedState.ref_regionSpaceFacility), null, Array.Empty<object>());
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000B9E40 File Offset: 0x000B8040
		public Vector3 BombardmentTargetPosition_Display(TISpaceFleetState fleet)
		{
			return base.cameraManager.ScaledPosition_DoNotTouchCache(base.region.GetGlobalPosition(TITimeState.Now()));
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000B9E64 File Offset: 0x000B8064
		public void DisplaySTOBeam(TISpaceShipState target, TIDateTime shotTime)
		{
			if (this.weaponController != null)
			{
				return;
			}
			if (this.modelController == null && base.region != null && base.region.ref_spaceBody.controller.modelLink != null)
			{
				this.modelController = base.region.ref_spaceBody.controller.modelLink.GetComponent<SpaceBodyController>();
			}
			if (this.modelController != null)
			{
				SpaceBodyController spaceBodyController = this.modelController;
				Func<TISpaceFleetState, Vector3> func = new Func<TISpaceFleetState, Vector3>(this.BombardmentTargetPosition_Display);
				TIRegionState region = base.region;
				TISpaceObjectState ref_spaceBody = base.region.ref_spaceBody;
				TISpaceDefensesFacilityState tispaceDefensesFacilityState = this.laserState as TISpaceDefensesFacilityState;
				this.weaponController = spaceBodyController.RequestSTOBeam(func, region, target, ref_spaceBody, shotTime, (tispaceDefensesFacilityState != null) ? tispaceDefensesFacilityState.weaponTemplate : null);
				base.Invoke("CeaseDisplayingSTOBeam", 1f);
			}
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000B9F3E File Offset: 0x000B813E
		public void CeaseDisplayingSTOBeam()
		{
			if (this.modelController != null)
			{
				this.modelController.ReleaseSTOBeamController(this.weaponController);
				this.weaponController = null;
			}
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x000B9F66 File Offset: 0x000B8166
		public void OnCombatBegins(CombatStarts e)
		{
			if (this.weaponController != null)
			{
				this.CeaseDisplayingSTOBeam();
			}
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x000B9F7C File Offset: 0x000B817C
		public void Facility3DModelHandler(string assetPath, TIRegionSpaceFacilityState facility)
		{
		}

		// Token: 0x04001A37 RID: 6711
		public MarkerController boostMarker;

		// Token: 0x04001A38 RID: 6712
		public MarkerController missionControlMarker;

		// Token: 0x04001A39 RID: 6713
		public MarkerController laserMarker;

		// Token: 0x04001A3A RID: 6714
		public TIRegionSpaceFacilityState launchState;

		// Token: 0x04001A3B RID: 6715
		public TIRegionSpaceFacilityState missionControlState;

		// Token: 0x04001A3C RID: 6716
		public TIRegionSpaceFacilityState laserState;

		// Token: 0x04001A3D RID: 6717
		private TICouncilorState targetingCouncilor;

		// Token: 0x04001A3E RID: 6718
		private TIMissionTemplate missionTemplate;

		// Token: 0x04001A3F RID: 6719
		private EventInstance eventInstance;

		// Token: 0x04001A40 RID: 6720
		private BeamWeaponController weaponController;

		// Token: 0x04001A41 RID: 6721
		private BeamWeapon weapon;

		// Token: 0x04001A42 RID: 6722
		private SpaceBodyController modelController;

		// Token: 0x04001A43 RID: 6723
		private bool launchDataDirty;

		// Token: 0x04001A44 RID: 6724
		private bool missionControlDataDirty;

		// Token: 0x04001A45 RID: 6725
		private bool spaceDefensesDataDirty;

		// Token: 0x04001A46 RID: 6726
		private const string RevertBoostMarkerStr = "RevertBoostMarker";
	}
}
