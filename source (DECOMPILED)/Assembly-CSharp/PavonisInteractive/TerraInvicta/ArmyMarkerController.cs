using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Animations;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000546 RID: 1350
	public class ArmyMarkerController : SingleMarkerController
	{
		// Token: 0x060022BE RID: 8894 RVA: 0x000B484C File Offset: 0x000B2A4C
		private string ambientSFXPath(TIArmyState army)
		{
			string text = null;
			if (!army.AlienRegularArmy && !army.AlienMegafaunaArmy)
			{
				if (army.InBattleWithArmies())
				{
					if (army.techLevel < 2f)
					{
						text = "event:/SFX/Environment/trig_SFX_WW2_Tanks_In_Battle";
					}
					else if (army.techLevel < 4f)
					{
						text = "event:/SFX/Environment/trig_SFX_Modern_Tanks_In_Battle";
					}
					else if (army.techLevel < 6f)
					{
						text = "event:/SFX/Environment/trig_SFX_SciFi_Tanks_In_Battle";
					}
					else if (army.techLevel < 8f)
					{
						text = "event:/SFX/Environment/trig_SFX_Hover_Tanks_In_Battle";
					}
				}
				else if (army.IsMoving)
				{
					if (army.techLevel < 2f)
					{
						text = "event:/SFX/Environment/trig_SFX_WW2_Tanks_Moving";
					}
					else if (army.techLevel < 4f)
					{
						text = "event:/SFX/Environment/trig_SFX_Modern_Tanks_Moving";
					}
					else if (army.techLevel < 6f)
					{
						text = "event:/SFX/Environment/trig_SFX_WW2_Tanks_Moving";
					}
					else if (army.techLevel < 8f)
					{
						text = "event:/SFX/Environment/trig_SFX_Hover_Tanks_Moving";
					}
				}
			}
			else if (army.InBattleWithArmies())
			{
				if (army.AlienRegularArmy)
				{
					text = "event:/SFX/Environment/trig_SFX_Alien_Mecha_Tanks_In_Battle";
				}
				else if (army.AlienMegafaunaArmy)
				{
					text = "event:/SFX/Environment/trig_SFX_Kaiju_Monster_In_Battle";
				}
			}
			else if (army.IsMoving)
			{
				if (army.AlienRegularArmy)
				{
					text = "event:/SFX/Environment/trig_SFX_Alien_Mecha_Tanks_Moving";
				}
				else if (army.AlienMegafaunaArmy)
				{
					text = "event:/SFX/Environment/trig_SFX_Kaiju_Monster_Moving";
				}
			}
			return text;
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x000B498D File Offset: 0x000B2B8D
		public override void InitializeWithRegion(RegionController regionController, MarkerContainerController container)
		{
			base.InitializeWithRegion(regionController, container);
			this.UpdateMarker();
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.UpdateMarker), null, null, true, false);
			base.name = base.region.displayName;
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000B49C8 File Offset: 0x000B2BC8
		private void Update()
		{
			if (this.armyDataDirty)
			{
				this.UpdateMarker();
				this.armyDataDirty = false;
				this.defendingArmyDataDirty = false;
				this.attackingArmyDataDirty = false;
				this.megafaunaArmyDataDirty = false;
			}
			else
			{
				if (this.attackingArmyDataDirty)
				{
					this.UpdateAttackingArmyMarker();
					this.attackingArmyDataDirty = false;
					base.container.Refresh();
				}
				else if (TIFrameCounter.FrameCount % 100 == (int)base.region.ID % 100)
				{
					this.VisualizeBattle(this.attackingMarker);
				}
				if (this.defendingArmyDataDirty)
				{
					this.UpdateDefendingArmyMarker();
					this.defendingArmyDataDirty = false;
					base.container.Refresh();
				}
				else if (TIFrameCounter.FrameCount % 100 == (int)base.region.ID % 100)
				{
					this.VisualizeBattle(this.defendingMarker);
				}
				if (this.megafaunaArmyDataDirty)
				{
					this.UpdateMegafaunaArmyMarker();
					this.megafaunaArmyDataDirty = false;
					base.container.Refresh();
				}
				else if (TIFrameCounter.FrameCount % 100 == (int)base.region.ID % 100)
				{
					this.VisualizeBattle(this.alienMegafaunaMarker);
				}
			}
			if (this.topMarker != null && this.topMarker.ambientSFX.isValid() && GameControl.control.viewMgr.currentView == ViewType.PoliticalMap)
			{
				this.topMarker.SetModelSFXVolume(base.container.DistanceForCamera());
			}
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000B4B2D File Offset: 0x000B2D2D
		private void AttemptUpdateMarker()
		{
			if (base.gameObject.activeSelf)
			{
				this.armyDataDirty = true;
				return;
			}
			this.UpdateMarker();
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000B4B4C File Offset: 0x000B2D4C
		private void UpdateMarker(MapActivationChangedEvent e)
		{
			if (e.active)
			{
				GameControl.eventManager.AddListener<ArmyArrivesInRegion>(new EventManager.EventDelegate<ArmyArrivesInRegion>(this.UpdateMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<RegionControlChanged>(new EventManager.EventDelegate<RegionControlChanged>(this.UpdateMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<ForceAllArmyUpdateInRegion>(new EventManager.EventDelegate<ForceAllArmyUpdateInRegion>(this.UpdateMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<ArmySeaTransitCancelled>(new EventManager.EventDelegate<ArmySeaTransitCancelled>(this.UpdateMarker), null, base.region, true, false);
				GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateMarker), base.region.ArmyEmbarkEventName, null, true, false);
				GameControl.eventManager.AddListener<OccupationStatusChange>(new EventManager.EventDelegate<OccupationStatusChange>(this.UpdateMarker), null, base.region, true, false);
				this.AttemptUpdateMarker();
				return;
			}
			if (this.topMarker != null)
			{
				this.topMarker.TurnOffAmbientVolume();
			}
			GameControl.eventManager.RemoveListener<ArmyArrivesInRegion>(new EventManager.EventDelegate<ArmyArrivesInRegion>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<RegionControlChanged>(new EventManager.EventDelegate<RegionControlChanged>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<ForceAllArmyUpdateInRegion>(new EventManager.EventDelegate<ForceAllArmyUpdateInRegion>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<ArmySeaTransitCancelled>(new EventManager.EventDelegate<ArmySeaTransitCancelled>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.UpdateMarker), base.region.ArmyEmbarkEventName);
			GameControl.eventManager.RemoveListener<OccupationStatusChange>(new EventManager.EventDelegate<OccupationStatusChange>(this.UpdateMarker), null);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000B4CD7 File Offset: 0x000B2ED7
		private void UpdateMarker(TimeEventStart e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000B4CDF File Offset: 0x000B2EDF
		private void UpdateMarker(ArmyArrivesInRegion e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000B4CE7 File Offset: 0x000B2EE7
		private void UpdateMarker(RegionControlChanged e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000B4CEF File Offset: 0x000B2EEF
		private void UpdateMarker(ForceAllArmyUpdateInRegion e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000B4CF7 File Offset: 0x000B2EF7
		private void UpdateMarker(ArmySeaTransitCancelled e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000B4CFF File Offset: 0x000B2EFF
		private void UpdateMarker(OccupationStatusChange e)
		{
			this.AttemptUpdateMarker();
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000B4D07 File Offset: 0x000B2F07
		public override void UpdateMarker()
		{
			this.UpdateDefendingArmyMarker();
			this.UpdateAttackingArmyMarker();
			this.UpdateMegafaunaArmyMarker();
			base.container.Refresh();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000B4D28 File Offset: 0x000B2F28
		private void VisualizeBattle(MarkerController marker)
		{
			if (marker != null)
			{
				if (marker.associatedState.ref_army.IsFighting(false))
				{
					if (marker.primaryCentralIconObject.activeSelf && !marker.animating)
					{
						marker.StartAnimations("Fire");
						return;
					}
					if (marker.modelActive && marker.modelAnimatorController.GetAnimationState != ModelAnimatorController.AnimationState.Attack)
					{
						marker.TriggerAttacking();
						return;
					}
				}
				else
				{
					if (marker.primaryCentralIconObject.activeSelf && marker.animating && marker.cachedAnimTrigger == "Fire")
					{
						marker.StopCentralIconAnimation();
						return;
					}
					if (marker.modelActive && marker.modelAnimatorController.GetAnimationState == ModelAnimatorController.AnimationState.Attack)
					{
						marker.modelAnimatorController.PlayAnimationState(ModelAnimatorController.AnimationState.Idle);
					}
				}
			}
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000B4DE4 File Offset: 0x000B2FE4
		private void VisualizeAttackingArmyDamage(ArmyTakesDamage e)
		{
			if (this.attackingMarker != null)
			{
				if (e.state == this.topAttackingArmy && e.state.strength <= 0f)
				{
					this.attackingMarker.TriggerDestruction();
					return;
				}
				this.attackingMarker.TriggerExplosion();
			}
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x000B4E3C File Offset: 0x000B303C
		private void VisualizeDefendingArmyDamage(ArmyTakesDamage e)
		{
			if (this.defendingMarker != null)
			{
				if (e.state == this.topDefendingArmy && e.state.strength <= 0f)
				{
					this.defendingMarker.TriggerDestruction();
					return;
				}
				this.defendingMarker.TriggerExplosion();
			}
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x000B4E94 File Offset: 0x000B3094
		private void VisualizeMegafaunaArmyDamage(ArmyTakesDamage e)
		{
			if (this.alienMegafaunaMarker != null)
			{
				if (e.state == this.topMegafaunaArmy && e.state.strength <= 0f)
				{
					this.alienMegafaunaMarker.TriggerDestruction();
					return;
				}
				this.alienMegafaunaMarker.TriggerExplosion();
			}
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x000B4EEC File Offset: 0x000B30EC
		private void FrontNewAttackingArmy()
		{
			if (this.attackingArmies[this.topAttackingArmyIndex].deleted)
			{
				this.UpdateAttackingArmyMarker();
				return;
			}
			this.UpdateTopArmyInfo(this.attackingMarker, this.attackingArmies[this.topAttackingArmyIndex], this.attackingArmies.Count);
			this.attackingMarker.markerTooltipTrigger.ForceRefreshTooltip();
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x000B4F50 File Offset: 0x000B3150
		private void FrontNewDefendingArmy()
		{
			if (this.defendingArmies[this.topDefendingArmyIndex].deleted)
			{
				this.UpdateDefendingArmyMarker();
				return;
			}
			this.UpdateTopArmyInfo(this.defendingMarker, this.defendingArmies[this.topDefendingArmyIndex], this.defendingArmies.Count);
			this.defendingMarker.markerTooltipTrigger.ForceRefreshTooltip();
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000B4FB4 File Offset: 0x000B31B4
		private void FrontNewMegaFaunaArmy()
		{
			if (this.megafaunaArmies[this.topMegafaunaArmyIndex].deleted)
			{
				this.UpdateMegafaunaArmyMarker();
				return;
			}
			this.UpdateTopArmyInfo(this.alienMegafaunaMarker, this.megafaunaArmies[this.topMegafaunaArmyIndex], this.megafaunaArmies.Count);
			this.alienMegafaunaMarker.markerTooltipTrigger.ForceRefreshTooltip();
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000B5018 File Offset: 0x000B3218
		public void MoveToFront(TIArmyState army)
		{
			if (this.attackingArmies.Contains(army))
			{
				this.topAttackingArmy = army;
				this.topAttackingArmyIndex = this.attackingArmies.IndexOf(this.topAttackingArmy);
				this.UpdateTopArmyInfo(this.attackingMarker, army, this.attackingArmies.Count);
				return;
			}
			if (this.defendingArmies.Contains(army))
			{
				this.topDefendingArmy = army;
				this.topDefendingArmyIndex = this.defendingArmies.IndexOf(this.topDefendingArmy);
				this.UpdateTopArmyInfo(this.defendingMarker, army, this.defendingArmies.Count);
				return;
			}
			if (this.megafaunaArmies.Contains(army))
			{
				this.topMegafaunaArmy = army;
				this.topMegafaunaArmyIndex = this.megafaunaArmies.IndexOf(this.topMegafaunaArmy);
				this.UpdateTopArmyInfo(this.alienMegafaunaMarker, army, this.megafaunaArmies.Count);
			}
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000B50F4 File Offset: 0x000B32F4
		private string ArmyStackTooltip(IList<TIArmyState> armies, TIArmyState top)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (armies.Count > 1)
			{
				armies.Remove(top);
				armies.Insert(0, top);
			}
			foreach (TIArmyState tiarmyState in armies)
			{
				if (!tiarmyState.destroyed)
				{
					float attackValue = tiarmyState.GetAttackValue();
					if (tiarmyState.AlienMegafaunaArmy)
					{
						stringBuilder.AppendLine(Loc.T("UI.Markers.MonsterArmy", new object[] { tiarmyState.CanHeal() ? TIUtilities.GreenLine(tiarmyState.strength.ToPercent("P0")) : tiarmyState.strength.ToPercent("P0") }));
					}
					else
					{
						if (tiarmyState.deploymentType == DeploymentType.Naval)
						{
							stringBuilder.Append(TemplateManager.global.navyInlineSpritePath);
						}
						if (tiarmyState.faction == null)
						{
							stringBuilder.AppendLine(Loc.T("UI.Markers.NoFactionArmy", new object[]
							{
								tiarmyState.displayName,
								tiarmyState.homeNation.displayName,
								tiarmyState.CanHeal() ? TIUtilities.GreenLine(tiarmyState.strength.ToPercent("P0")) : tiarmyState.strength.ToPercent("P0"),
								attackValue.ToString("N3")
							}));
						}
						else
						{
							stringBuilder.AppendLine(Loc.T("UI.Markers.FactionArmy", new object[]
							{
								tiarmyState.displayName,
								tiarmyState.homeNation.displayName,
								tiarmyState.faction.displayNameCapitalizedWithColor,
								tiarmyState.CanHeal() ? TIUtilities.GreenLine(tiarmyState.strength.ToPercent("P0")) : tiarmyState.strength.ToPercent("P0"),
								attackValue.ToString("N3")
							}));
						}
						if (tiarmyState.CurrentOperations().Count > 0)
						{
							stringBuilder.Append("    ").AppendLine(tiarmyState.OperationDescription());
						}
						if (tiarmyState == top)
						{
							stringBuilder.Append(tiarmyState.CombatBreakdown_Army());
							if (tiarmyState.CanHeal())
							{
								StringBuilder stringBuilder2 = new StringBuilder(Loc.T("UI.Army.HealRate", new object[] { TIUtilities.GreenLine(tiarmyState.dailyHealRate.ToPercent("N2")) }));
								if (tiarmyState.HumanArmy)
								{
									stringBuilder2.Append(Loc.T("UI.Army.HealRate_Human"));
								}
								stringBuilder.AppendLine().AppendLine(stringBuilder2.ToString());
							}
							if (armies.Count > 1)
							{
								stringBuilder.AppendLine();
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000B539C File Offset: 0x000B359C
		private void UpdateTopArmyInfo(MarkerController marker, TIArmyState army, int stackSize)
		{
			this.topMarker = marker;
			marker.SetCentralIcon(army.GetForegroundIcon());
			marker.SetPrimaryIconBackground(army.GetIconBackgroundSprite, army.GetIconBackgroundResourceColor, ClearFlag.TurnOn);
			marker.SetCentralIconShadow(stackSize > 1);
			marker.SetNumber((stackSize == 1) ? string.Empty : stackSize.ToString(), (stackSize == 1) ? ClearFlag.TurnOff : ClearFlag.TurnOn, false);
			marker.SetPercentage(army.strength, (army.strength < 1f) ? ClearFlag.TurnOn : ClearFlag.TurnOff);
			marker.SetPercentColor((army.strength < 0.5f) ? Color.red : Color.green);
			marker.SetButtonPressed(new MarkerController.OnMarkerButtonPressed(this.OnArmyButtonClick));
			marker.associatedState = army;
			marker.SetHoverSpriteByFaction(army.faction);
			GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(army.GetModelResource());
			marker.cachedModel = gameObject;
			marker.SetMarkerModel(this.ambientSFXPath(army));
			marker.SetModelSFXVolume(base.container.DistanceForCamera());
			if (!this.rotationInitialized && !army.UseAttackingVisuals)
			{
				marker.model.transform.Rotate(0f, 180f, 0f);
				this.rotationInitialized = true;
			}
			if (!army.AlienMegafaunaArmy)
			{
				marker.SetNationImage(army.homeNation.flag, ClearFlag.TurnOn);
				if (army.faction != null)
				{
					marker.SetArmyFactionImage(army.faction.factionIcon128, ClearFlag.TurnOn);
				}
				else
				{
					marker.SetArmyFactionImage(null, ClearFlag.TurnOff);
				}
			}
			else
			{
				marker.SetNationImage(null, ClearFlag.TurnOff);
				marker.SetArmyFactionImage(null, ClearFlag.TurnOff);
			}
			if (army.deploymentType == DeploymentType.Naval)
			{
				marker.SetTopRightIcon(AssetCacheManager.navalArmyIcon, ClearFlag.TurnOn);
			}
			else
			{
				marker.SetTopRightIcon(null, ClearFlag.TurnOff);
			}
			marker.SetTooltip(() => this.ArmyStackTooltip((marker == this.attackingMarker) ? this.attackingArmies : ((marker == this.defendingMarker) ? this.defendingArmies : this.megafaunaArmies), (marker == this.attackingMarker) ? this.topAttackingArmy : ((marker == this.defendingMarker) ? this.topDefendingArmy : this.topMegafaunaArmy)));
			if (army.IsMoving)
			{
				marker.AssignAnimationToCentralIconSprite(army, false, false);
				marker.StartAnimations("Move");
				marker.armyMovementArrowImage.enabled = true;
				TIRegionState tiregionState = army.currentOperations[0].target as TIRegionState;
				this.UpdateHeading(marker, army);
				marker.armyMovementArrowImage.color = (army.FriendlyRegion(tiregionState) ? new Color32(91, 109, 133, byte.MaxValue) : new Color32(236, 33, 0, byte.MaxValue));
				if (marker.model.activeSelf)
				{
					marker.backgroundIcon.color = Color.clear;
					marker.StopCentralIconAnimation();
				}
			}
			else
			{
				marker.armyMovementArrowImage.enabled = false;
				if (army.IsFighting(true))
				{
					marker.AssignAnimationToCentralIconSprite(army, true, false);
					marker.StartAnimations("Fire");
					if (marker.model.activeSelf)
					{
						marker.backgroundIcon.color = Color.clear;
						marker.StopCentralIconAnimation();
					}
				}
				else
				{
					if (marker.model.activeSelf)
					{
						marker.backgroundIcon.color = Color.clear;
					}
					else
					{
						marker.centralIcon.enabled = true;
					}
					marker.StopCentralIconAnimation();
				}
			}
			if (!this.attackingArmies.Any<TIArmyState>((TIArmyState x) => x.IsFighting(true)))
			{
				if (!this.defendingArmies.Any<TIArmyState>((TIArmyState x) => x.IsFighting(true)))
				{
					if (!this.megafaunaArmies.Any<TIArmyState>((TIArmyState x) => x.IsFighting(true)))
					{
						marker.StopArtilleryFlashes();
						goto IL_0451;
					}
				}
			}
			marker.TriggerArtilleryFlashes();
			IL_0451:
			if (GeneralControlsController.UISelectedAssetState == army)
			{
				marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.GreenSquare);
				marker.StartSelectionAnimation();
				return;
			}
			if (GeneralControlsController.UIOtherSelectedState == army)
			{
				if (army.faction != null)
				{
					marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.RedSquare);
				}
				else
				{
					marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
				}
				marker.StartSelectionAnimation();
				return;
			}
			if (GeneralControlsController.UITargetedState == army)
			{
				marker.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.Targeting);
				marker.StartSelectionAnimation();
				return;
			}
			marker.StopSelectionAnimation();
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000B5890 File Offset: 0x000B3A90
		public static Vector3 GetHeading(TIArmyState army)
		{
			RegionController controller = army.currentRegion.Controller;
			RegionController controller2 = (army.CurrentOperations()[0].target as TIRegionState).Controller;
			if (controller == null || controller2 == null)
			{
				return new Vector3(1f, 0f, 0f);
			}
			Vector3 vector2;
			if (!army.atSea)
			{
				Vector3 vector;
				controller.GetArmyLocation(out vector);
				vector2 = controller.transform.TransformPoint(vector);
			}
			else if (army.SeaTransitStage() == ArmySeaTransitStage.Sea_HomeRegion)
			{
				Vector3 vector3;
				controller.GetSeaLocation(out vector3);
				vector2 = controller.transform.TransformPoint(vector3);
			}
			else
			{
				Vector3 vector4;
				controller2.GetSeaLocation(out vector4);
				vector2 = controller2.transform.TransformPoint(vector4);
			}
			Vector3 normalized = (vector2 - army.ref_spaceBody.controller.transform.position).normalized;
			Vector3 vector5;
			controller2.GetArmyLocation(out vector5);
			Vector3 vector6 = controller2.transform.TransformPoint(vector5) - vector2;
			return vector6 - Vector3.Dot(vector6, normalized) * normalized;
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000B599C File Offset: 0x000B3B9C
		private void UpdateHeading(MarkerController marker, TIArmyState army)
		{
			TerrestrialUnitModel unitModel = marker.model.GetComponent<ModelAnimatorController>().unitModel;
			Vector3 heading = ArmyMarkerController.GetHeading(army);
			unitModel.transform.localRotation = Quaternion.identity;
			float num = Vector3.SignedAngle(unitModel.transform.rotation * Vector3.forward, heading, unitModel.transform.rotation * Vector3.up);
			unitModel.transform.localRotation = Quaternion.AngleAxis(num, Vector3.up);
			marker.armyMovementArrow.transform.localRotation = Quaternion.identity;
			num = Vector3.SignedAngle(marker.armyMovementArrow.transform.rotation * Vector3.up, heading, marker.armyMovementArrow.transform.rotation * Vector3.forward);
			marker.armyMovementArrow.transform.localRotation = Quaternion.AngleAxis(num, Vector3.forward);
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000B5A83 File Offset: 0x000B3C83
		private void OnAttackingArmyStatusUpdate(ArmyStatusUpdate e)
		{
			this.attackingArmyDataDirty = true;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x000B5A8C File Offset: 0x000B3C8C
		private void UpdateAttackingArmyMarker()
		{
			foreach (TIArmyState tiarmyState in this.attackingArmies)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnAttackingArmyStatusUpdate), tiarmyState.armyStatusUpdateEventName);
				GameControl.eventManager.RemoveListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeAttackingArmyDamage), tiarmyState.armyDamageEventName);
			}
			this.attackingArmies.Clear();
			base.region.IsFullyOccupied();
			this.attackingArmies = base.region.armies.Where<TIArmyState>((TIArmyState x) => x.UseAttackingVisuals && !x.AlienMegafaunaArmy && x.strength > 0f && !x.atSea).ToList<TIArmyState>();
			if (this.attackingArmies.Count > 0)
			{
				if (this.topAttackingArmy == null || this.topAttackingArmy.currentRegion != base.region || this.topAttackingArmy.atSea || !this.attackingArmies.Contains(this.topAttackingArmy))
				{
					this.topAttackingArmy = this.attackingArmies[0];
				}
			}
			else
			{
				this.topAttackingArmy = null;
			}
			foreach (TIArmyState tiarmyState2 in this.attackingArmies)
			{
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnAttackingArmyStatusUpdate), tiarmyState2.armyStatusUpdateEventName, tiarmyState2, true, false);
				GameControl.eventManager.AddListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeAttackingArmyDamage), tiarmyState2.armyDamageEventName, tiarmyState2, true, false);
			}
			this.attackingMarker = base.container.ManageMarkerStack(this.attackingMarker, this.attackingArmies.Count == 0, MarkerType.Army, base.region, "attackingArmy", 1, false);
			if (this.attackingMarker != null)
			{
				this.UpdateTopArmyInfo(this.attackingMarker, this.topAttackingArmy, this.attackingArmies.Count);
			}
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x000B5CA8 File Offset: 0x000B3EA8
		private void OnDefendingArmyStatusUpdate(ArmyStatusUpdate e)
		{
			this.defendingArmyDataDirty = true;
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x000B5CB4 File Offset: 0x000B3EB4
		private void UpdateDefendingArmyMarker()
		{
			foreach (TIArmyState tiarmyState in this.defendingArmies)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnDefendingArmyStatusUpdate), tiarmyState.armyStatusUpdateEventName);
				GameControl.eventManager.RemoveListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeDefendingArmyDamage), tiarmyState.armyDamageEventName);
			}
			this.defendingArmies.Clear();
			base.region.IsFullyOccupied();
			this.defendingArmies = base.region.armies.Where<TIArmyState>((TIArmyState x) => !x.UseAttackingVisuals && !x.AlienMegafaunaArmy && x.strength > 0f && !x.atSea).ToList<TIArmyState>();
			if (this.defendingArmies.Count > 0)
			{
				if (this.topDefendingArmy == null || this.topDefendingArmy.currentRegion != base.region || this.topDefendingArmy.atSea || !this.defendingArmies.Contains(this.topDefendingArmy))
				{
					this.topDefendingArmy = this.defendingArmies[0];
				}
			}
			else
			{
				this.topDefendingArmy = null;
			}
			foreach (TIArmyState tiarmyState2 in this.defendingArmies)
			{
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnDefendingArmyStatusUpdate), tiarmyState2.armyStatusUpdateEventName, tiarmyState2, true, false);
				GameControl.eventManager.AddListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeDefendingArmyDamage), tiarmyState2.armyDamageEventName, tiarmyState2, true, false);
			}
			this.defendingMarker = base.container.ManageMarkerStack(this.defendingMarker, this.defendingArmies.Count == 0, MarkerType.Army, base.region, "defendingArmy", 0, false);
			if (this.defendingMarker != null)
			{
				this.UpdateTopArmyInfo(this.defendingMarker, this.topDefendingArmy, this.defendingArmies.Count);
			}
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x000B5ED0 File Offset: 0x000B40D0
		private void OnAlienMegafaunaArmyStatusUpdate(ArmyStatusUpdate e)
		{
			this.megafaunaArmyDataDirty = true;
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x000B5EDC File Offset: 0x000B40DC
		private void UpdateMegafaunaArmyMarker()
		{
			foreach (TIArmyState tiarmyState in this.megafaunaArmies)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnAlienMegafaunaArmyStatusUpdate), tiarmyState.armyStatusUpdateEventName);
				GameControl.eventManager.RemoveListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeMegafaunaArmyDamage), tiarmyState.armyDamageEventName);
			}
			this.megafaunaArmies.Clear();
			int num = 0;
			foreach (TIArmyState tiarmyState2 in from x in base.region.MegafaunaArmiesPresent()
				where x.strength > 0f
				select x)
			{
				TIMegafaunaArmyState timegafaunaArmyState = tiarmyState2 as TIMegafaunaArmyState;
				if (this.topMegafaunaArmy == null || this.topMegafaunaArmy.currentRegion != base.region || this.topMegafaunaArmy.atSea)
				{
					this.topMegafaunaArmy = timegafaunaArmyState;
				}
				this.megafaunaArmies.Add(timegafaunaArmyState);
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.OnAlienMegafaunaArmyStatusUpdate), tiarmyState2.armyStatusUpdateEventName, timegafaunaArmyState, true, false);
				GameControl.eventManager.AddListener<ArmyTakesDamage>(new EventManager.EventDelegate<ArmyTakesDamage>(this.VisualizeMegafaunaArmyDamage), tiarmyState2.armyDamageEventName, timegafaunaArmyState, true, false);
				num++;
			}
			this.alienMegafaunaMarker = base.container.ManageMarkerStack(this.alienMegafaunaMarker, num == 0, MarkerType.Army, base.region, "megafaunaArmy", 2, false);
			if (this.alienMegafaunaMarker != null)
			{
				this.UpdateTopArmyInfo(this.alienMegafaunaMarker, this.topMegafaunaArmy, num);
			}
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000B60B4 File Offset: 0x000B42B4
		private void OnArmyButtonClick(MarkerController controller)
		{
			if (controller == this.attackingMarker && this.attackingArmies.Count > 0)
			{
				this.topAttackingArmyIndex++;
				if (this.topAttackingArmyIndex < 0 || this.topAttackingArmyIndex >= this.attackingArmies.Count)
				{
					this.topAttackingArmyIndex = 0;
				}
				this.topAttackingArmy = this.attackingArmies[this.topAttackingArmyIndex];
				SoundEffectController.PlaySelectSound(this.topAttackingArmy);
				TIUtilities.GotoGameState(this.topAttackingArmy, false, true, true, true, false, -1f);
				GameControl.eventManager.TriggerEvent(new ArmyMapItemSelected(this.topAttackingArmy), null, Array.Empty<object>());
				this.FrontNewAttackingArmy();
			}
			if (controller == this.defendingMarker)
			{
				this.topDefendingArmyIndex++;
				if (this.topDefendingArmyIndex < 0 || this.topDefendingArmyIndex >= this.defendingArmies.Count)
				{
					this.topDefendingArmyIndex = 0;
				}
				this.topDefendingArmy = this.defendingArmies[this.topDefendingArmyIndex];
				SoundEffectController.PlaySelectSound(this.topDefendingArmy);
				TIUtilities.GotoGameState(this.topDefendingArmy, false, true, true, true, false, -1f);
				GameControl.eventManager.TriggerEvent(new ArmyMapItemSelected(this.topDefendingArmy), null, Array.Empty<object>());
				this.FrontNewDefendingArmy();
			}
			if (controller == this.alienMegafaunaMarker)
			{
				this.topMegafaunaArmyIndex++;
				if (this.topMegafaunaArmyIndex < 0 || this.topMegafaunaArmyIndex >= this.megafaunaArmies.Count)
				{
					this.topMegafaunaArmyIndex = 0;
				}
				this.topMegafaunaArmy = this.megafaunaArmies[this.topMegafaunaArmyIndex];
				SoundEffectController.PlaySelectSound(this.topMegafaunaArmy);
				TIUtilities.GotoGameState(this.topMegafaunaArmy, false, true, true, true, false, -1f);
				GameControl.eventManager.TriggerEvent(new ArmyMapItemSelected(this.topMegafaunaArmy), null, Array.Empty<object>());
				this.FrontNewMegaFaunaArmy();
			}
		}

		// Token: 0x04001A04 RID: 6660
		public MarkerController defendingMarker;

		// Token: 0x04001A05 RID: 6661
		public TIArmyState topDefendingArmy;

		// Token: 0x04001A06 RID: 6662
		public List<TIArmyState> defendingArmies = new List<TIArmyState>();

		// Token: 0x04001A07 RID: 6663
		public int topDefendingArmyIndex;

		// Token: 0x04001A08 RID: 6664
		public MarkerController attackingMarker;

		// Token: 0x04001A09 RID: 6665
		public TIArmyState topAttackingArmy;

		// Token: 0x04001A0A RID: 6666
		public List<TIArmyState> attackingArmies = new List<TIArmyState>();

		// Token: 0x04001A0B RID: 6667
		public int topAttackingArmyIndex;

		// Token: 0x04001A0C RID: 6668
		public MarkerController alienMegafaunaMarker;

		// Token: 0x04001A0D RID: 6669
		public TIArmyState topMegafaunaArmy;

		// Token: 0x04001A0E RID: 6670
		public List<TIArmyState> megafaunaArmies = new List<TIArmyState>();

		// Token: 0x04001A0F RID: 6671
		public int topMegafaunaArmyIndex;

		// Token: 0x04001A10 RID: 6672
		private bool armyDataDirty;

		// Token: 0x04001A11 RID: 6673
		private bool defendingArmyDataDirty;

		// Token: 0x04001A12 RID: 6674
		private bool attackingArmyDataDirty;

		// Token: 0x04001A13 RID: 6675
		private bool megafaunaArmyDataDirty;

		// Token: 0x04001A14 RID: 6676
		private MarkerController topMarker;

		// Token: 0x04001A15 RID: 6677
		private bool rotationInitialized;
	}
}
