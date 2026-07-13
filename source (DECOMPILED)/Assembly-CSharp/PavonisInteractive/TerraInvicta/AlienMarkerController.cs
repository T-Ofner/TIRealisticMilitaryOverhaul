using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000545 RID: 1349
	public class AlienMarkerController : SingleMarkerController
	{
		// Token: 0x06002290 RID: 8848 RVA: 0x000B34D4 File Offset: 0x000B16D4
		public override void InitializeWithRegion(RegionController regionController, MarkerContainerController container)
		{
			base.InitializeWithRegion(regionController, container);
			this.alienFacility = base.region.alienFacility;
			this.alienLanding = base.region.alienLanding;
			this.alienCrashdown = base.region.alienCrashdown;
			this.alienActivity = base.region.alienActivity;
			this.xenoforming = base.region.xenoforming;
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.UpdateAllMarkersForMapActivation), null, null, true, false);
			GameControl.eventManager.AddListener<AlienCrashdownInRegion>(new EventManager.EventDelegate<AlienCrashdownInRegion>(this.UpdateForCrashdown), null, base.region, true, false);
			GameControl.eventManager.AddListener<ArmyTargetAlienAsset>(new EventManager.EventDelegate<ArmyTargetAlienAsset>(this.ActivateAssetTargetsForArmy), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorTargetAlienActivity>(new EventManager.EventDelegate<CouncilorTargetAlienActivity>(this.ActivateActivityTargetsForCouncilor), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorTargetAlienAsset>(new EventManager.EventDelegate<CouncilorTargetAlienAsset>(this.ActivateAssetTargetsForCouncilor), null, null, true, false);
			GameControl.eventManager.AddListener<DeTargetAlienActivity>(new EventManager.EventDelegate<DeTargetAlienActivity>(this.DeactivateActivityTargets), null, null, true, false);
			GameControl.eventManager.AddListener<DeTargetAlienAssets>(new EventManager.EventDelegate<DeTargetAlienAssets>(this.DeactivateAssetTargets), null, null, true, false);
			GameControl.eventManager.AddListener<MissionTargettedEvent>(new EventManager.EventDelegate<MissionTargettedEvent>(this.OnNewTargetSelected), null, base.region, true, false);
			this.UpdateAllMarkers();
			this.currentTargetList = new List<TIGameState>();
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x000B3639 File Offset: 0x000B1839
		public void Update()
		{
			if (this.markerDataDirty)
			{
				this.UpdateMarker();
				this.markerDataDirty = false;
			}
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x000B3650 File Offset: 0x000B1850
		public void AttemptUpdateMarker()
		{
			if (base.gameObject.activeSelf)
			{
				this.markerDataDirty = true;
				return;
			}
			this.UpdateMarker();
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x000B366D File Offset: 0x000B186D
		public override void UpdateMarker()
		{
			this.UpdateAllMarkers();
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000B3675 File Offset: 0x000B1875
		public void UpdateAllMarkersForActivityEvent(AlienRegionEntityUpdated e)
		{
			this.UpdateAllMarkers();
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000B367D File Offset: 0x000B187D
		public void UpdateForCrashdown(AlienCrashdownInRegion e)
		{
			this.crashdownVisualizationFired = false;
			this.UpdateAlienCrashdownMarker();
			if (this.alienCrashdownMarker != null)
			{
				this.alienCrashdownMarker.TriggerTouchdown(this);
			}
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000B36A8 File Offset: 0x000B18A8
		public void UpdateAllMarkersForMapActivation(MapActivationChangedEvent e)
		{
			if (e.active)
			{
				this.AttemptUpdateMarker();
				GameControl.eventManager.AddListener<AlienRegionEntityUpdated>(new EventManager.EventDelegate<AlienRegionEntityUpdated>(this.UpdateAllMarkersForActivityEvent), null, base.region, true, false);
				GameControl.eventManager.AddListener<RegionXenoformingIntelUpdate>(new EventManager.EventDelegate<RegionXenoformingIntelUpdate>(this.UpdateXenoformingMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<AlienFacilityDamaged>(new EventManager.EventDelegate<AlienFacilityDamaged>(this.OnAlienFacilityDamaged), null, this.alienFacility, false, false);
				GameControl.eventManager.AddListener<AlienLandingDamaged>(new EventManager.EventDelegate<AlienLandingDamaged>(this.OnAlienLandingDamaged), null, this.alienLanding, false, false);
				GameControl.eventManager.AddListener<XenoformingDamaged>(new EventManager.EventDelegate<XenoformingDamaged>(this.OnXenoformingDamaged), null, this.xenoforming, false, false);
				GameControl.eventManager.AddListener<XenoformingDestroyed>(new EventManager.EventDelegate<XenoformingDestroyed>(this.OnXenoformingDestroyed), null, this.xenoforming, false, false);
				GameControl.eventManager.AddListener<TIGameStateAttacking>(new EventManager.EventDelegate<TIGameStateAttacking>(this.OnXenoformingAttacking), null, this.xenoforming, false, false);
				return;
			}
			GameControl.eventManager.RemoveListener<AlienRegionEntityUpdated>(new EventManager.EventDelegate<AlienRegionEntityUpdated>(this.UpdateAllMarkersForActivityEvent), null);
			GameControl.eventManager.RemoveListener<RegionXenoformingIntelUpdate>(new EventManager.EventDelegate<RegionXenoformingIntelUpdate>(this.UpdateXenoformingMarker), null);
			GameControl.eventManager.RemoveListener<AlienFacilityDamaged>(new EventManager.EventDelegate<AlienFacilityDamaged>(this.OnAlienFacilityDamaged), null);
			GameControl.eventManager.RemoveListener<AlienLandingDamaged>(new EventManager.EventDelegate<AlienLandingDamaged>(this.OnAlienLandingDamaged), null);
			GameControl.eventManager.RemoveListener<XenoformingDamaged>(new EventManager.EventDelegate<XenoformingDamaged>(this.OnXenoformingDamaged), null);
			GameControl.eventManager.RemoveListener<XenoformingDestroyed>(new EventManager.EventDelegate<XenoformingDestroyed>(this.OnXenoformingDestroyed), null);
			GameControl.eventManager.RemoveListener<TIGameStateAttacking>(new EventManager.EventDelegate<TIGameStateAttacking>(this.OnXenoformingAttacking), null);
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x000B3841 File Offset: 0x000B1A41
		public void UpdateAllMarkers()
		{
			this.UpdateAlienFacilityMarker();
			this.UpdateAlienActivityMarker();
			this.UpdateAlienLandingMarker();
			this.UpdateAlienCrashdownMarker();
			this.UpdateXenoformingMarker();
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000B3864 File Offset: 0x000B1A64
		public void ActivateAssetTargetsForCouncilor(CouncilorTargetAlienAsset e)
		{
			this.councilorTargetingAlienSurfaceAssetMode = true;
			this.targetingCouncilor = e.councilor;
			this.missionTemplate = e.missionTemplate;
			this.currentTargetList = (List<TIGameState>)this.missionTemplate.GetValidTargets(this.targetingCouncilor);
			if (this.currentTargetList.Contains(this.alienFacility))
			{
				this.UpdateAlienFacilityMarker();
			}
			if (this.currentTargetList.Contains(this.alienLanding))
			{
				this.UpdateAlienLandingMarker();
			}
			if (this.currentTargetList.Contains(this.xenoforming))
			{
				this.UpdateXenoformingMarker();
			}
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x000B38F7 File Offset: 0x000B1AF7
		public void ActivateAssetTargetsForArmy(ArmyTargetAlienAsset e)
		{
			this.armyTargetingAlienSurfaceAssetMode = true;
			this.targetingArmy = e.army;
			this.operationTemplate = e.operationTemplate;
			this.currentTargetList = this.operationTemplate.GetPossibleTargets(this.targetingArmy, null);
			this.UpdateMarker();
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x000B3938 File Offset: 0x000B1B38
		public void ActivateActivityTargetsForCouncilor(CouncilorTargetAlienActivity e)
		{
			this.councilorTargetingAlienActivity = true;
			this.targetingCouncilor = e.councilor;
			this.missionTemplate = e.missionTemplate;
			this.currentTargetList = (List<TIGameState>)this.missionTemplate.GetValidTargets(this.targetingCouncilor);
			if (this.currentTargetList.Contains(this.alienActivity))
			{
				this.UpdateAlienActivityMarker();
			}
			if (this.currentTargetList.Contains(this.alienCrashdown))
			{
				this.UpdateAlienCrashdownMarker();
			}
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x000B39B4 File Offset: 0x000B1BB4
		public void DeactivateActivityTargets(DeTargetAlienActivity e)
		{
			if (this.councilorTargetingAlienActivity)
			{
				this.councilorTargetingAlienActivity = false;
				this.ShutdownAllTargetingAnimations();
				if (this.currentTargetList.Contains(this.alienActivity))
				{
					this.UpdateAlienActivityMarker();
				}
				if (this.currentTargetList.Contains(this.alienCrashdown))
				{
					this.UpdateAlienCrashdownMarker();
				}
				this.currentTargetList.Clear();
			}
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x000B3A14 File Offset: 0x000B1C14
		public void DeactivateAssetTargets(DeTargetAlienAssets e)
		{
			this.armyTargetingAlienSurfaceAssetMode = false;
			this.councilorTargetingAlienSurfaceAssetMode = false;
			this.ShutdownAllTargetingAnimations();
			if (this.currentTargetList.Contains(this.alienFacility))
			{
				this.UpdateAlienFacilityMarker();
			}
			if (this.currentTargetList.Contains(this.alienLanding))
			{
				this.UpdateAlienLandingMarker();
			}
			if (this.currentTargetList.Contains(this.xenoforming))
			{
				this.UpdateXenoformingMarker();
			}
			this.currentTargetList.Clear();
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x000B3A8B File Offset: 0x000B1C8B
		private void OnAlienFacilityDamaged(AlienFacilityDamaged e)
		{
			if (this.alienFacilityMarker != null && this.alienFacility.VisibleToFaction(base.activePlayer))
			{
				this.alienFacilityMarker.TriggerExplosion();
			}
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x000B3AB9 File Offset: 0x000B1CB9
		private void OnAlienLandingDamaged(AlienLandingDamaged e)
		{
			if (this.alienLandingMarker != null)
			{
				this.alienLandingMarker.TriggerExplosion();
			}
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x000B3AD4 File Offset: 0x000B1CD4
		private void OnXenoformingDamaged(XenoformingDamaged e)
		{
			if (this.xenoformingMarker != null)
			{
				this.xenoformingMarker.TriggerExplosion();
				this.UpdateXenoformingMarker();
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000B3AF5 File Offset: 0x000B1CF5
		private void OnXenoformingDestroyed(XenoformingDestroyed e)
		{
			if (this.xenoformingMarker != null)
			{
				this.xenoformingMarker.TriggerExplosion();
				this.xenoformingMarker.TriggerDestruction();
				this.UpdateXenoformingMarker();
			}
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000B3B21 File Offset: 0x000B1D21
		private void OnXenoformingAttacking(TIGameStateAttacking e)
		{
			if (this.xenoformingMarker != null)
			{
				this.xenoformingMarker.TriggerAttacking();
			}
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000B3B3C File Offset: 0x000B1D3C
		public void OnNewTargetSelected(MissionTargettedEvent e)
		{
			if (!(e.councilor.faction == base.activePlayer))
			{
				this.ShutdownAllTargetingAnimations();
				return;
			}
			if (e.target.isRegionAlienEntity)
			{
				this.SetCouncilorTargeting(this.alienCrashdownMarker);
				this.SetCouncilorTargeting(this.alienLandingMarker);
				this.SetCouncilorTargeting(this.alienActivityMarker);
				this.SetCouncilorTargeting(this.alienFacilityMarker);
				this.SetCouncilorTargeting(this.xenoformingMarker);
				this.SetAnimationOnMarker(this.alienCrashdownMarker);
				this.SetAnimationOnMarker(this.alienLandingMarker);
				this.SetAnimationOnMarker(this.alienActivityMarker);
				this.SetAnimationOnMarker(this.alienFacilityMarker);
				this.SetAnimationOnMarker(this.xenoformingMarker);
				return;
			}
			this.ShutdownAllTargetingAnimations();
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000B3BFC File Offset: 0x000B1DFC
		public void UpdateXenoformingMarker(RegionXenoformingIntelUpdate e)
		{
			if (e.faction == base.activePlayer)
			{
				this.UpdateXenoformingMarker();
			}
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000B3C18 File Offset: 0x000B1E18
		public void ShutdownAllTargetingAnimations()
		{
			if (this.alienActivityMarker != null)
			{
				this.alienActivityMarker.StopSelectionAnimation();
				this.alienActivityMarker.SetTooltip(() => this.alienActivityMarker.BuildTooltipText(this.alienActivity.displayName, base.activePlayer, TIMissionPhaseState.InMissionPhase(), this.alienActivity));
				this.SetAnimationOnMarker(this.alienActivityMarker);
			}
			if (this.alienFacilityMarker != null)
			{
				this.alienFacilityMarker.StopSelectionAnimation();
				this.alienFacilityMarker.SetTooltip(() => this.alienFacilityMarker.BuildTooltipText(this.alienFacility.displayName, base.activePlayer, TIMissionPhaseState.InMissionPhase(), this.alienFacility));
				this.SetAnimationOnMarker(this.alienFacilityMarker);
			}
			if (this.alienCrashdownMarker != null)
			{
				this.alienCrashdownMarker.StopSelectionAnimation();
				this.alienCrashdownMarker.SetTooltip(() => this.alienCrashdownMarker.BuildTooltipText(this.alienCrashdown.displayName, base.activePlayer, TIMissionPhaseState.InMissionPhase(), this.alienCrashdown));
				this.SetAnimationOnMarker(this.alienCrashdownMarker);
			}
			if (this.alienLandingMarker != null)
			{
				this.alienLandingMarker.StopSelectionAnimation();
				this.alienLandingMarker.SetTooltip(() => this.alienLandingMarker.BuildTooltipText(this.alienLanding.displayName, base.activePlayer, TIMissionPhaseState.InMissionPhase(), this.alienLanding));
				this.SetAnimationOnMarker(this.alienLandingMarker);
			}
			if (this.xenoformingMarker != null && this.xenoformingMarker.centralIcon.isActiveAndEnabled)
			{
				this.xenoformingMarker.StopSelectionAnimation();
				this.xenoformingMarker.SetTooltip(() => this.xenoformingMarker.BuildTooltipText(this.xenoforming.description, base.activePlayer, TIMissionPhaseState.InMissionPhase(), this.xenoforming));
				this.SetAnimationOnMarker(this.xenoformingMarker);
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x000B3D63 File Offset: 0x000B1F63
		private void AlertAnimation(MarkerController marker)
		{
			marker.selectionAnim.gameObject.SetActive(true);
			marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.AlienChevron);
			marker.StartSelectionAnimation();
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x000B3D83 File Offset: 0x000B1F83
		private void TargetingAnimation(MarkerController marker)
		{
			marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.Targeting);
			marker.StartSelectionAnimation();
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000B3D94 File Offset: 0x000B1F94
		private void SetAnimationOnMarker(MarkerController marker)
		{
			if (marker != null)
			{
				if (marker.associatedState == base.globalCurrentTarget)
				{
					this.TargetingAnimation(marker);
					return;
				}
				marker.StopSelectionAnimation();
				if (marker == this.xenoformingMarker)
				{
					if (this.xenoformingMarker.centralIcon.gameObject.activeInHierarchy && this.xenoforming.xenoformingLevel >= TIRegionXenoformingState.stage3Xenoforming)
					{
						this.AlertAnimation(this.xenoformingMarker);
						return;
					}
					this.xenoformingMarker.StopCentralIconAnimation();
					return;
				}
				else
				{
					this.AlertAnimation(marker);
				}
			}
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x000B3E24 File Offset: 0x000B2024
		public void UpdateAlienMarker(MarkerController marker, TIRegionAlienEntityState alienEntity)
		{
			marker.associatedState = alienEntity;
			marker.SetCentralIcon(alienEntity.GetIcon(base.activePlayer));
			marker.centralIcon.raycastTarget = true;
			this.SetAnimationOnMarker(marker);
			marker.centralButton.enabled = true;
			marker.SetTooltip(() => marker.BuildTooltipText(alienEntity.isRegionXenoformingState ? new StringBuilder(alienEntity.displayName).AppendLine().AppendLine(alienEntity.ref_xenoforming.severityDescription).ToString() : alienEntity.displayName, this.activePlayer, TIMissionPhaseState.InMissionPhase(), alienEntity));
			marker.SetHoverSprite(base.activePlayer.shouldNeverAttackAliens ? 2 : 1);
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x000B3EDC File Offset: 0x000B20DC
		public void UpdateAlienActivityMarker()
		{
			bool flag = this.alienActivity != null && this.alienActivity.VisibleToFaction(base.activePlayer);
			this.alienActivityMarker = base.container.ManageMarkerStack(this.alienActivityMarker, !flag, MarkerType.AlienActivity, base.region, "alienActivity", -1, false);
			if (flag)
			{
				this.UpdateAlienMarker(this.alienActivityMarker, this.alienActivity);
				this.alienActivityMarker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnAlienActivityClicked));
				this.alienActivityMarker.TriggerAlienLights(5);
				if (!this.SetCouncilorTargeting(this.alienActivityMarker))
				{
					this.alienActivityMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				}
			}
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x000B3F90 File Offset: 0x000B2190
		private void UpdateAlienLandingMarker()
		{
			bool flag = this.alienLanding != null && this.alienLanding.VisibleToFaction(base.activePlayer);
			this.alienLandingMarker = base.container.ManageMarkerStack(this.alienLandingMarker, !flag, MarkerType.AlienLanding, base.region, "alienLanding", -1, false);
			if (flag)
			{
				this.UpdateAlienMarker(this.alienLandingMarker, this.alienLanding);
				this.alienLandingMarker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnAlienLandingClicked));
				this.alienLandingMarker.TriggerAlienLights(8);
				if (!this.SetCouncilorTargeting(this.alienLandingMarker) && !this.SetArmyTargeting(this.alienLandingMarker))
				{
					this.alienLandingMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				}
				base.container.InitializeGeoscapeModel(this.alienLandingMarker, "3dearthmodels/geoscape_alien_assault_carrier");
			}
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000B4068 File Offset: 0x000B2268
		private void UpdateAlienCrashdownMarker()
		{
			bool flag = this.alienCrashdown != null && this.alienCrashdown.VisibleToFaction(base.activePlayer);
			this.alienCrashdownMarker = base.container.ManageMarkerStack(this.alienCrashdownMarker, !flag, MarkerType.AlienCrashdown, base.region, "alienCrashdown", -1, false);
			if (flag)
			{
				this.UpdateAlienMarker(this.alienCrashdownMarker, this.alienCrashdown);
				this.alienCrashdownMarker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnAlienCrashdownClicked));
				TIDateTime crashdownTime = this.alienCrashdown.crashdownTime;
				if (crashdownTime != null && crashdownTime.DifferenceInSeconds(this.gameTime.currentTime) < (double)60 && !this.crashdownVisualizationFired)
				{
					this.alienCrashdownMarker.TriggerTouchdown(this);
				}
				else
				{
					TIDateTime crashdownTime2 = this.alienCrashdown.crashdownTime;
					if (crashdownTime2 != null && crashdownTime2.DifferenceInDays(this.gameTime.currentTime) < (double)60)
					{
						this.alienCrashdownMarker.TriggerLinearFires();
					}
				}
				if (!this.SetCouncilorTargeting(this.alienCrashdownMarker))
				{
					this.alienCrashdownMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				}
				base.container.InitializeGeoscapeModel(this.alienCrashdownMarker, "3dearthmodels/geoscape_alien_UFO");
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000B419C File Offset: 0x000B239C
		private void UpdateAlienFacilityMarker()
		{
			bool flag = this.alienFacility != null && this.alienFacility.built && this.alienFacility.VisibleToFaction(base.activePlayer);
			this.alienFacilityMarker = base.container.ManageMarkerStack(this.alienFacilityMarker, !flag, MarkerType.AlienFacility, base.region, "alienFacility", -1, false);
			if (flag)
			{
				this.UpdateAlienMarker(this.alienFacilityMarker, this.alienFacility);
				this.alienFacilityMarker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnAlienFacilityClicked));
				this.alienFacilityMarker.TriggerAlienLights(7);
				if (!this.SetCouncilorTargeting(this.alienFacilityMarker) && !this.SetArmyTargeting(this.alienFacilityMarker))
				{
					this.alienFacilityMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				}
				base.container.InitializeGeoscapeModel(this.alienFacilityMarker, "3dearthmodels/geoscape_alien_facilities");
			}
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000B4280 File Offset: 0x000B2480
		private void UpdateXenoformingMarker()
		{
			bool flag = this.xenoforming != null && this.xenoforming.xenoformingLevel > 0f && this.xenoforming.VisibleToFaction(base.activePlayer);
			this.xenoformingMarker = base.container.ManageMarkerStack(this.xenoformingMarker, !flag, MarkerType.Xenoforming, base.region, "xenoforming", -1, false);
			if (flag)
			{
				this.UpdateAlienMarker(this.xenoformingMarker, this.xenoforming);
				this.xenoformingMarker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnXenoformingMarkerClicked));
				if (!this.SetCouncilorTargeting(this.xenoformingMarker) && !this.SetArmyTargeting(this.xenoformingMarker))
				{
					this.xenoformingMarker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
				}
			}
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000B4348 File Offset: 0x000B2548
		private bool SetCouncilorTargeting(MarkerController marker)
		{
			if (marker != null && ((this.councilorTargetingAlienActivity && (marker == this.alienActivityMarker || marker == this.alienCrashdownMarker)) || (this.councilorTargetingAlienSurfaceAssetMode && (marker == this.alienLandingMarker || marker == this.xenoformingMarker || marker == this.alienFacilityMarker))))
			{
				TIGameState state = marker.associatedState;
				if (this.currentTargetList.Contains(state))
				{
					marker.SetToHitNumber(this.missionTemplate.resolutionMethod.GetSuccessChanceString(this.missionTemplate, this.targetingCouncilor, state, 0f, false, 2), this.missionTemplate.resolutionMethod.automaticSuccess, (base.globalCurrentTarget == state) ? ClearFlag.TurnOff : ClearFlag.TurnOn, 0);
				}
				else
				{
					marker.SetToHitNumber("", true, ClearFlag.TurnOff, 0);
					marker.SetTooltip(() => MarkerController.BuildInvalidTargetTooltip(this.missionTemplate.target.ValidateSingleTarget(this.missionTemplate, this.targetingCouncilor, state)));
				}
				return true;
			}
			return false;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000B4468 File Offset: 0x000B2668
		private bool SetArmyTargeting(MarkerController marker)
		{
			if (marker != null && this.armyTargetingAlienSurfaceAssetMode && (marker == this.alienLandingMarker || marker == this.xenoformingMarker || marker == this.alienFacilityMarker))
			{
				if (!this.currentTargetList.Contains(marker.associatedState))
				{
					marker.SetTooltip(() => Loc.T("TIMissionTargeting_InvalidTarget", new object[] { marker.associatedState.displayName }));
				}
				return true;
			}
			return false;
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x000B4503 File Offset: 0x000B2703
		private bool Targeting
		{
			get
			{
				return this.armyTargetingAlienSurfaceAssetMode || this.councilorTargetingAlienActivity || this.councilorTargetingAlienSurfaceAssetMode;
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000B4520 File Offset: 0x000B2720
		private bool TargetingButInvalidTarget(MarkerController marker)
		{
			return !this.currentTargetList.Contains(marker.associatedState) && ((this.armyTargetingAlienSurfaceAssetMode && (marker == this.alienLandingMarker || marker == this.xenoformingMarker || marker == this.alienFacilityMarker)) || (this.councilorTargetingAlienActivity && (marker == this.alienActivityMarker || marker == this.alienCrashdownMarker)) || (this.councilorTargetingAlienSurfaceAssetMode && (marker == this.alienLandingMarker || marker == this.xenoformingMarker || marker == this.alienFacilityMarker)));
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000B45D4 File Offset: 0x000B27D4
		private void TriggerUIEffects(MarkerController controller)
		{
			if (this.Targeting)
			{
				if (this.TargetingButInvalidTarget(controller))
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_AlienEarthObjectSelect", false, false);
				}
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_AlienEarthObjectSelect", false, false);
			}
			GeneralControlsController.SetSelectedState(controller.associatedState, true);
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000B4628 File Offset: 0x000B2828
		private void OnAlienFacilityClicked(MarkerController controller)
		{
			this.TriggerUIEffects(controller);
			AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Alien_Activity_Earth", false, false);
			GameControl.eventManager.TriggerEvent(new AlienAssetTargetSelected(this.alienFacility), null, Array.Empty<object>());
			GameControl.eventManager.TriggerEvent(new AlienRegionMapEntitySelected(this.alienFacility), null, Array.Empty<object>());
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000B467E File Offset: 0x000B287E
		private void OnAlienActivityClicked(MarkerController controller)
		{
			this.TriggerUIEffects(controller);
			AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Alien_Activity_Earth", false, false);
			GameControl.eventManager.TriggerEvent(new AlienRegionMapEntitySelected(this.alienActivity), null, Array.Empty<object>());
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000B46AE File Offset: 0x000B28AE
		private void OnAlienLandingClicked(MarkerController controller)
		{
			this.TriggerUIEffects(controller);
			GameControl.eventManager.TriggerEvent(new AlienAssetTargetSelected(this.alienLanding), null, Array.Empty<object>());
			GameControl.eventManager.TriggerEvent(new AlienRegionMapEntitySelected(this.alienLanding), null, Array.Empty<object>());
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000B46ED File Offset: 0x000B28ED
		private void OnAlienCrashdownClicked(MarkerController controller)
		{
			this.TriggerUIEffects(controller);
			AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Alien_Activity_Earth", false, false);
			GameControl.eventManager.TriggerEvent(new AlienRegionMapEntitySelected(this.alienCrashdown), null, Array.Empty<object>());
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000B4720 File Offset: 0x000B2920
		private void OnXenoformingMarkerClicked(MarkerController controller)
		{
			this.TriggerUIEffects(controller);
			AudioManager.PlayOneShot("event:/SFX/Environment/trig_SFX_Alien_Xenoforming", false, false);
			GameControl.eventManager.TriggerEvent(new AlienAssetTargetSelected(this.xenoforming), null, Array.Empty<object>());
			GameControl.eventManager.TriggerEvent(new AlienRegionMapEntitySelected(this.xenoforming), null, Array.Empty<object>());
		}

		// Token: 0x040019EF RID: 6639
		public MarkerController alienFacilityMarker;

		// Token: 0x040019F0 RID: 6640
		private TIRegionAlienFacilityState alienFacility;

		// Token: 0x040019F1 RID: 6641
		public MarkerController alienActivityMarker;

		// Token: 0x040019F2 RID: 6642
		private TIRegionAlienActivityState alienActivity;

		// Token: 0x040019F3 RID: 6643
		public MarkerController alienLandingMarker;

		// Token: 0x040019F4 RID: 6644
		private TIRegionUFOLandingState alienLanding;

		// Token: 0x040019F5 RID: 6645
		public MarkerController alienCrashdownMarker;

		// Token: 0x040019F6 RID: 6646
		private TIRegionUFOCrashdownState alienCrashdown;

		// Token: 0x040019F7 RID: 6647
		public MarkerController xenoformingMarker;

		// Token: 0x040019F8 RID: 6648
		private TIRegionXenoformingState xenoforming;

		// Token: 0x040019F9 RID: 6649
		private bool councilorTargetingAlienSurfaceAssetMode;

		// Token: 0x040019FA RID: 6650
		private bool councilorTargetingAlienActivity;

		// Token: 0x040019FB RID: 6651
		private bool armyTargetingAlienSurfaceAssetMode;

		// Token: 0x040019FC RID: 6652
		private TICouncilorState targetingCouncilor;

		// Token: 0x040019FD RID: 6653
		private TIMissionTemplate missionTemplate;

		// Token: 0x040019FE RID: 6654
		private List<TIGameState> currentTargetList;

		// Token: 0x040019FF RID: 6655
		private TIArmyState targetingArmy;

		// Token: 0x04001A00 RID: 6656
		private IOperation operationTemplate;

		// Token: 0x04001A01 RID: 6657
		private GameTimeManager gameTime;

		// Token: 0x04001A02 RID: 6658
		private bool markerDataDirty;

		// Token: 0x04001A03 RID: 6659
		public bool crashdownVisualizationFired;
	}
}
