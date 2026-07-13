using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000706 RID: 1798
	public class StrategyShipController : CombatantShipController
	{
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000E876D File Offset: 0x000E696D
		// (set) Token: 0x06002ACC RID: 10956 RVA: 0x000E8775 File Offset: 0x000E6975
		public Hull hull { get; private set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06002ACD RID: 10957 RVA: 0x000E877E File Offset: 0x000E697E
		// (set) Token: 0x06002ACE RID: 10958 RVA: 0x000E8786 File Offset: 0x000E6986
		public override List<Collider> hitColliders { get; protected set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x000E878F File Offset: 0x000E698F
		// (set) Token: 0x06002AD0 RID: 10960 RVA: 0x000E8797 File Offset: 0x000E6997
		public override TISpaceShipState ShipState { get; protected set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002AD1 RID: 10961 RVA: 0x000E87A0 File Offset: 0x000E69A0
		// (set) Token: 0x06002AD2 RID: 10962 RVA: 0x000E87A8 File Offset: 0x000E69A8
		public ShipVisController VisController { get; private set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x000E87B1 File Offset: 0x000E69B1
		public override IDamageableType damageableType
		{
			get
			{
				return IDamageableType.Ship;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000E87B4 File Offset: 0x000E69B4
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x000E87C1 File Offset: 0x000E69C1
		public override ShipModelController ModelController
		{
			get
			{
				return this.VisController.ModelController;
			}
			protected set
			{
				this.VisController.ModelController = value;
			}
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000E87CF File Offset: 0x000E69CF
		public override CombatTargetableState GetCombatantState()
		{
			return this.ShipState;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000E87D7 File Offset: 0x000E69D7
		public override IDamageableType GetCombatantType()
		{
			return IDamageableType.Ship;
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x000E87DA File Offset: 0x000E69DA
		public override SpaceCombatAssetUIController UIController()
		{
			return this.VisController.UIController;
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000E87E7 File Offset: 0x000E69E7
		public override Vector3 positionAtTime(DateTime currentTime)
		{
			return (Vector3)this.ShipState.currentFleetOffset;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002ADA RID: 10970 RVA: 0x000E87F9 File Offset: 0x000E69F9
		// (set) Token: 0x06002ADB RID: 10971 RVA: 0x000E8801 File Offset: 0x000E6A01
		public override Vector3 velocityVector { get; protected set; } = Vector3.zero;

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x000E880A File Offset: 0x000E6A0A
		public override Vector3 velocityVector_kps { get; } = Vector3.zero;

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000E8812 File Offset: 0x000E6A12
		public override Vector3 accelerationVector { get; } = Vector3.zero;

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000E881A File Offset: 0x000E6A1A
		public override Vector3 accelerationVector_kps { get; } = Vector3.zero;

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000E8822 File Offset: 0x000E6A22
		public override Transform GetDamageableTransform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000E882C File Offset: 0x000E6A2C
		public void Initialize(GameObject visPrefab, TISpaceShipState shipState, FleetVisController fleetVisController, bool uiOnly = false)
		{
			base.WeaponCarrierState = shipState;
			this.ShipState = shipState;
			this.FleetVisController = fleetVisController;
			this.initializedUiOnly = uiOnly;
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			base.transform.SetLayer(LayerMask.NameToLayer("Solar System"), true);
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(visPrefab, base.transform, false);
			this.VisController = gameObject.GetComponent<ShipVisController>();
			this.VisController.InitializeShipVisualizer(this.ShipState.template, this.ShipState, this.FleetVisController, this, true);
			this.ShipState.CreateVisualizer(this.VisController);
			this.hitColliders = this.ModelController.GetComponentsInChildren<Collider>().ToList<Collider>();
			this.hull = StrategyShipController.CreateHull(shipState);
			for (int i = 0; i < shipState.noseWeapons.Count; i++)
			{
				this.hull.AddComponentMap<IWeapon>(ComponentMap.single, "Nose" + i.ToString());
			}
			for (int j = 0; j < shipState.hullWeapons.Count; j++)
			{
				this.hull.AddComponentMap<IWeapon>(ComponentMap.single, "Lateral" + j.ToString());
			}
			this.UpdateAllCouncilors(null);
			this.SetAllCouncilorsActive(!this.initializedUiOnly);
			this.AddListeners();
			bool activeSelf = base.gameObject.activeSelf;
			base.gameObject.SetActive(true);
			base.gameObject.SetActive(false);
			base.gameObject.SetActive(activeSelf);
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x000E89A9 File Offset: 0x000E6BA9
		public static Hull CreateHull(TISpaceShipState ship)
		{
			return new Hull(TISpaceShipState.SetUpArmorSections(ship), ship);
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000E89B7 File Offset: 0x000E6BB7
		public void DisableStratController()
		{
			base.enabled = false;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000E89C0 File Offset: 0x000E6BC0
		private void AddListeners()
		{
			if (!this.initializedUiOnly)
			{
				GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateAllCouncilors), null, this.ShipState, true, false);
				GameControl.eventManager.AddListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.UpdateAllCouncilors), null, this.ShipState, true, false);
				GameControl.eventManager.AddListener<ShipEntersCombat>(new EventManager.EventDelegate<ShipEntersCombat>(this.EnterCombat), this.ShipState.ID.ToString(), this.ShipState, true, false);
				GameControl.eventManager.AddListener<ShipLeavesCombat>(new EventManager.EventDelegate<ShipLeavesCombat>(this.PostCombat), this.ShipState.ID.ToString(), this.ShipState, false, false);
				GameControl.eventManager.AddListener<ShipDestroyedByHeat>(new EventManager.EventDelegate<ShipDestroyedByHeat>(this.OnShipDestroyedByHeat), null, this.ShipState, false, false);
			}
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x000E8AA4 File Offset: 0x000E6CA4
		private void RemoveListeners()
		{
			if (!this.initializedUiOnly)
			{
				GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateAllCouncilors), null);
				GameControl.eventManager.RemoveListener<CouncilorDepartsShip>(new EventManager.EventDelegate<CouncilorDepartsShip>(this.UpdateAllCouncilors), null);
				GameControl.eventManager.RemoveListener<ShipEntersCombat>(new EventManager.EventDelegate<ShipEntersCombat>(this.EnterCombat), null);
				GameControl.eventManager.RemoveListener<ShipLeavesCombat>(new EventManager.EventDelegate<ShipLeavesCombat>(this.PostCombat), null);
				GameControl.eventManager.RemoveListener<ShipDestroyedByHeat>(new EventManager.EventDelegate<ShipDestroyedByHeat>(this.OnShipDestroyedByHeat), null);
			}
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x000E8B2C File Offset: 0x000E6D2C
		public void OnShipVisualizationDataDirty(ShipVisualizationDataDirty e)
		{
			this.dataDirty = true;
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x000E8B35 File Offset: 0x000E6D35
		public void EnterCombat(ShipEntersCombat e)
		{
			this.SetAllCouncilorsActive(false);
			this.DisableStratController();
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000E8B44 File Offset: 0x000E6D44
		public void PostCombat(ShipLeavesCombat e)
		{
			if (TIGameState.Valid(e.shipState) && !e.shipState.hull.simpleHull && !e.shipState.ShipDestroyed() && !this.Equals(null))
			{
				this.SetAllCouncilorsActive(true);
				base.enabled = true;
				this.VisController.transform.SetParent(base.transform);
				this.VisController.transform.localPosition = Vector3.zero;
				this.VisController.transform.localRotation = Quaternion.identity;
				return;
			}
			string[] array = new string[1];
			int num = 0;
			string text = "PostCombat failed to process for: ";
			TISpaceShipState shipState = e.shipState;
			array[num] = text + ((shipState != null) ? new GameStateID?(shipState.ID) : null).ToString();
			Debug.LogError(TIUtilities.CombineStrings(array));
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000E8C20 File Offset: 0x000E6E20
		private void UpdateManeuverThrusterFX(TIDateTime currentTime)
		{
			ITrajectory trajectory = this.ShipState.CurrentManeuverSequence.TrajectoryAt(currentTime);
			if (this.previousManeuver != trajectory)
			{
				this.ModelController.DeactivateAllVectorThrusters();
				this.inPreviousCounterBurn = false;
				this.inPreviousBurn = false;
			}
			DriftTrajectory driftTrajectory = trajectory as DriftTrajectory;
			if (driftTrajectory == null)
			{
				if (!(trajectory is BurnTrajectory))
				{
					RotationTrajectory rotationTrajectory = trajectory as RotationTrajectory;
					if (rotationTrajectory != null)
					{
						Vector3 normalized = (this.ShipState.currentRotation * Vector3.forward - base.transform.forward).normalized;
						Vector3 normalized2 = (this.ShipState.currentRotation * Vector3.up - base.transform.up).normalized;
						bool flag = rotationTrajectory.InCounterBurn(currentTime);
						if (this.inPreviousCounterBurn != flag)
						{
							this.ModelController.DeactivateRollRightVectorThrusters();
							this.ModelController.DeactivateRollLeftVectorThrusters();
							this.ModelController.DeactivatePitchUpVectorThrusters();
							this.ModelController.DeactivatePitchDownVectorThrusters();
							this.ModelController.DeactivateRightTurnVectorThrusters();
							this.ModelController.DeactivateLeftTurnVectorThrusters();
						}
						this.inPreviousCounterBurn = flag;
						if (normalized2.x > 0f)
						{
							if (flag)
							{
								this.ModelController.ActivateRollLeftVectorThrusters();
							}
							else
							{
								this.ModelController.ActivateRollRightVectorThrusters();
							}
						}
						else if (normalized2.x < 0f)
						{
							if (flag)
							{
								this.ModelController.ActivateRollRightVectorThrusters();
							}
							else
							{
								this.ModelController.ActivateRollLeftVectorThrusters();
							}
						}
						else
						{
							this.ModelController.DeactivateRollRightVectorThrusters();
							this.ModelController.DeactivateRollLeftVectorThrusters();
						}
						if (normalized.y > 0f)
						{
							if (flag)
							{
								this.ModelController.ActivatePitchDownVectorThrusters();
							}
							else
							{
								this.ModelController.ActivatePitchUpVectorThrusters();
							}
						}
						else if (normalized.y < 0f)
						{
							if (flag)
							{
								this.ModelController.ActivatePitchUpVectorThrusters();
							}
							else
							{
								this.ModelController.ActivatePitchDownVectorThrusters();
							}
						}
						else
						{
							this.ModelController.DeactivatePitchUpVectorThrusters();
							this.ModelController.DeactivatePitchDownVectorThrusters();
						}
						if (normalized.x > 0f)
						{
							if (flag)
							{
								this.ModelController.ActivateRightTurnVectorThrusters();
							}
							else
							{
								this.ModelController.ActivateLeftTurnVectorThrusters();
							}
						}
						else if (normalized.x < 0f)
						{
							if (flag)
							{
								this.ModelController.ActivateLeftTurnVectorThrusters();
							}
							else
							{
								this.ModelController.ActivateRightTurnVectorThrusters();
							}
						}
						else
						{
							this.ModelController.DeactivateRightTurnVectorThrusters();
							this.ModelController.DeactivateLeftTurnVectorThrusters();
						}
					}
				}
				else
				{
					if (trajectory.IsInBurn(currentTime))
					{
						if (!this.inPreviousBurn)
						{
							this.ModelController.ActivateThrusters(true);
							this.inPreviousBurn = true;
						}
					}
					else
					{
						this.ModelController.DeactivateThrusters();
						this.inPreviousBurn = false;
					}
					this.inPreviousCounterBurn = false;
				}
			}
			else
			{
				bool flag2 = driftTrajectory.InCounterBurn(currentTime);
				if (this.inPreviousCounterBurn != flag2)
				{
					this.ModelController.DeactivateSlideUpVectorThrusters();
					this.ModelController.DeactivateSlideDownVectorThrusters();
					this.ModelController.DeactivateSlideRightVectorThrusters();
					this.ModelController.DeactivateSlideLeftVectorThrusters();
				}
				this.inPreviousCounterBurn = flag2;
				Vector3 normalized3 = (this.cameraManager.ScaledPosition_DoNotTouchCache(this.ShipState.globalPosition) - base.transform.position).normalized;
				if (normalized3.y > 0.01f)
				{
					if (flag2)
					{
						this.ModelController.ActivateSlideDownVectorThrusters();
					}
					else
					{
						this.ModelController.ActivateSlideUpVectorThrusters();
					}
				}
				else if (normalized3.y < -0.01f)
				{
					if (flag2)
					{
						this.ModelController.ActivateSlideUpVectorThrusters();
					}
					else
					{
						this.ModelController.ActivateSlideDownVectorThrusters();
					}
				}
				else
				{
					this.ModelController.DeactivateSlideUpVectorThrusters();
					this.ModelController.DeactivateSlideDownVectorThrusters();
				}
				if (normalized3.x > 0.01f)
				{
					if (flag2)
					{
						this.ModelController.ActivateSlideLeftVectorThrusters();
					}
					else
					{
						this.ModelController.ActivateSlideRightVectorThrusters();
					}
				}
				else if (normalized3.x < -0.01f)
				{
					if (flag2)
					{
						this.ModelController.ActivateSlideRightVectorThrusters();
					}
					else
					{
						this.ModelController.ActivateSlideLeftVectorThrusters();
					}
				}
				else
				{
					this.ModelController.DeactivateSlideRightVectorThrusters();
					this.ModelController.DeactivateSlideLeftVectorThrusters();
				}
			}
			this.previousManeuver = trajectory;
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000E9040 File Offset: 0x000E7240
		private void UpdateFleetOffsetFX(TIDateTime currentTime)
		{
			double num = this.ShipState.CurrentManeuverCompletePercentage(currentTime);
			Vector3 eulerAngles = (base.transform.rotation * Quaternion.Inverse(this.ShipState.currentRotation)).eulerAngles;
			if (num < 0.25)
			{
				if (this._stratLayerThrusterPhase != 1)
				{
					this._stratLayerThrusterPhase = 1;
					if (eulerAngles.y > 0f)
					{
						this.ModelController.ActivateRightTurnVectorThrusters();
					}
					else if (eulerAngles.y < 0f)
					{
						this.ModelController.ActivateLeftTurnVectorThrusters();
					}
					if (eulerAngles.x > 0f)
					{
						this.ModelController.ActivatePitchUpVectorThrusters();
						return;
					}
					if (eulerAngles.x < 0f)
					{
						this.ModelController.ActivatePitchDownVectorThrusters();
						return;
					}
				}
			}
			else if (num > 0.75 && num < 0.9)
			{
				if (this._stratLayerThrusterPhase != 2)
				{
					this._stratLayerThrusterPhase = 2;
					if (eulerAngles.y < 0f)
					{
						this.ModelController.ActivateRightTurnVectorThrusters();
					}
					else if (eulerAngles.y > 0f)
					{
						this.ModelController.ActivateLeftTurnVectorThrusters();
					}
					if (eulerAngles.x < 0f)
					{
						this.ModelController.ActivatePitchUpVectorThrusters();
						return;
					}
					if (eulerAngles.x > 0f)
					{
						this.ModelController.ActivatePitchDownVectorThrusters();
						return;
					}
				}
			}
			else if (this._stratLayerThrusterPhase != 0)
			{
				this._stratLayerThrusterPhase = 0;
				this.ModelController.DeactivateLeftTurnVectorThrusters();
				this.ModelController.DeactivateRightTurnVectorThrusters();
				this.ModelController.DeactivateRollLeftVectorThrusters();
				this.ModelController.DeactivateRollRightVectorThrusters();
				this.ModelController.DeactivatePitchDownVectorThrusters();
				this.ModelController.DeactivatePitchUpVectorThrusters();
			}
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000E91EC File Offset: 0x000E73EC
		public void SetAllCouncilorsActive(bool active)
		{
			if (this.VisController != null && this.VisController.UIVisualizationOnly)
			{
				foreach (SpaceCouncilorController spaceCouncilorController in base.transform.GetComponentsInChildren<SpaceCouncilorController>(true))
				{
					spaceCouncilorController.gameObject.SetActive(active && TIGameState.Valid(spaceCouncilorController.councilor));
				}
				return;
			}
			foreach (SpaceCouncilorController spaceCouncilorController2 in this.councilorControllers.Keys)
			{
				if (spaceCouncilorController2 != null)
				{
					spaceCouncilorController2.gameObject.SetActive(active && TIGameState.Valid(spaceCouncilorController2.councilor));
				}
			}
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000E92C0 File Offset: 0x000E74C0
		public void UpdateAllCouncilors(CouncilorPositionUpdated e)
		{
			this.UpdateAllCouncilors(e.councilor);
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000E92CE File Offset: 0x000E74CE
		public void UpdateAllCouncilors(CouncilorDepartsShip e)
		{
			this.UpdateAllCouncilors(e.councilor);
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000E92DC File Offset: 0x000E74DC
		public void UpdateAllCouncilors(TICouncilorState conditionalCouncilor = null)
		{
			if (!this.VisController.UIVisualizationOnly)
			{
				List<TICouncilorState> list = this.ShipState.CouncilorStatesPresentAndKnownToFaction(GameControl.control.activePlayer);
				List<TICouncilorState> list2 = (from x in this.councilorControllers.Keys
					where x.councilor != null
					select x.councilor).ToList<TICouncilorState>();
				if (!(conditionalCouncilor == null) && !list.Contains(conditionalCouncilor) && !list2.Contains(conditionalCouncilor))
				{
					return;
				}
				List<TICouncilorState> list3 = list2.Except<TICouncilorState>(list).ToList<TICouncilorState>();
				foreach (SpaceCouncilorController spaceCouncilorController in this.councilorControllers.Keys)
				{
					if (list3.Contains(spaceCouncilorController.councilor))
					{
						spaceCouncilorController.currentlyActive = false;
						spaceCouncilorController.primaryCanvas.enabled = false;
						spaceCouncilorController.StopCentralIconAnimation();
						spaceCouncilorController.councilor = null;
						spaceCouncilorController.gameObject.SetActive(false);
					}
					if (list.Contains(spaceCouncilorController.councilor))
					{
						spaceCouncilorController.currentlyActive = true;
						spaceCouncilorController.primaryCanvas.enabled = true;
						spaceCouncilorController.gameObject.SetActive(true);
					}
				}
				using (List<TICouncilorState>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						TICouncilorState ticouncilorState = enumerator2.Current;
						if (!list2.Contains(ticouncilorState))
						{
							int num = 0;
							for (int i = 0; i <= 48; i++)
							{
								if (!this.councilorControllers.Values.Contains(i))
								{
									num = i;
									break;
								}
							}
							this.councilorControllers.Add(this.ModelController.AddCouncilorMarker(ticouncilorState, this.ShipState, num), num);
						}
					}
					return;
				}
			}
			this.SetAllCouncilorsActive(false);
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000E94E8 File Offset: 0x000E76E8
		public override float ApplyDamage(DamageSource source)
		{
			float num = 0f;
			if (base.destructionTriggered)
			{
				return num;
			}
			num += this.hull.ApplyDamage(source, base.transform);
			if (this.hull.IsDestroyed())
			{
				this.TriggerShipDestruction();
			}
			return num;
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000E9530 File Offset: 0x000E7730
		private void TriggerShipDestruction()
		{
			GameControl.eventManager.TriggerEvent(new ShipDestroyed(this.ShipState, null, null, null), null, Array.Empty<object>());
			base.destructionTriggered = true;
			this.VisController.DisableAllThrusterFX();
			this.ShipState.DeactivateThrusters();
			this.DestroyShipVisualization();
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000E957E File Offset: 0x000E777E
		private void OnShipDestroyedByHeat(ShipDestroyedByHeat e)
		{
			this.TriggerShipDestruction();
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000E9588 File Offset: 0x000E7788
		private void DestroyShipVisualization()
		{
			if (this.ModelController.destructionEffectController)
			{
				this.ModelController.StartDestructionSequence();
				return;
			}
			this.ToggleExplosions();
			base.Invoke("DestroyShipParts", 0.75f);
			base.StartCoroutine(this.RemoveShipObject());
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000E95D8 File Offset: 0x000E77D8
		private void ToggleExplosions()
		{
			foreach (ParticleSystem particleSystem in this.ModelController.smallExplosionParticleSystems)
			{
				particleSystem.gameObject.SetActive(false);
				particleSystem.transform.localPosition = new Vector3(particleSystem.transform.localPosition.x - 0.1f + TIUtilities.RandomRange(0f, 0.2f), particleSystem.transform.localPosition.y - 0.1f + TIUtilities.RandomRange(0f, 0.2f), particleSystem.transform.localPosition.z - 0.2f + TIUtilities.RandomRange(0f, 0.4f));
				particleSystem.transform.localScale = particleSystem.transform.localScale * TIUtilities.RandomRange(0.5f, 1.5f);
				base.StartCoroutine(this.Boom(particleSystem, TIUtilities.RandomRange(0f, 2f)));
				base.StartCoroutine(this.Boom(particleSystem, TIUtilities.RandomRange(2f, 4f)));
			}
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000E9730 File Offset: 0x000E7930
		private IEnumerator Boom(ParticleSystem explosion, float delay)
		{
			yield return new WaitForSeconds(delay);
			while (explosion.isPlaying)
			{
				yield return null;
			}
			explosion.gameObject.SetActive(false);
			explosion.gameObject.SetActive(true);
			yield break;
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000E9748 File Offset: 0x000E7948
		private void DestroyShipParts()
		{
			this.ModelController.destructionExplosionParticleSystem.transform.localScale = this.ModelController.destructionExplosionParticleSystem.transform.localScale * TIUtilities.RandomRange(2f, 3f);
			this.ModelController.destructionExplosionParticleSystem.gameObject.SetActive(true);
			this.ModelController.OnDestructionStart();
			this.visualizationOff = true;
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000E97BB File Offset: 0x000E79BB
		private IEnumerator RemoveShipObject()
		{
			while (!this.visualizationOff)
			{
				yield return null;
			}
			while (this.ModelController.destructionExplosionParticleSystem.isPlaying)
			{
				yield return null;
			}
			this.ModelController.OnDestructionComplete();
			yield break;
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x000E97CC File Offset: 0x000E79CC
		private void Update()
		{
			if (this.VisController == null)
			{
				this.DisableStratController();
				return;
			}
			if (!this.VisController.UIVisualizationOnly)
			{
				TISpaceShipState shipState = this.ShipState;
				if (shipState != null && !shipState.ShipDestroyed())
				{
					if (this.dataDirty)
					{
						if (this.ShipState.fleet != null && this.ShipState.fleet.inTransfer && (this.ShipState.fleet.inAccelerationPhase || this.ShipState.fleet.inDecelerationPhase))
						{
							this.ModelController.ActivateThrusters(true);
						}
						else
						{
							this.ModelController.DeactivateThrusters();
							this.ModelController.DeactivateAllVectorThrusters();
						}
						this.dataDirty = false;
					}
					if (this.ShipState.inManeuver)
					{
						TIDateTime tidateTime = TITimeState.Now();
						if (this.ShipState.inManeuverSequence)
						{
							this.UpdateManeuverThrusterFX(tidateTime);
						}
						else
						{
							this.UpdateFleetOffsetFX(tidateTime);
						}
					}
					else if (this.previousManeuver != null)
					{
						this.ModelController.DeactivateAllVectorThrusters();
						this.previousManeuver = null;
					}
					this.VisController.transform.localPosition = (Vector3)this.ShipState.currentFleetOffset;
					base.transform.localRotation = this.ShipState.currentRotation;
					return;
				}
			}
			this.VisController.DisableAllThrusterFX();
			this.DisableStratController();
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000E991F File Offset: 0x000E7B1F
		public void SetDirty()
		{
			this.dataDirty = true;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000E9928 File Offset: 0x000E7B28
		private void OnEnable()
		{
			this.dataDirty = true;
			this.SetAllCouncilorsActive(true);
			GameControl.eventManager.AddListener<ShipVisualizationDataDirty>(new EventManager.EventDelegate<ShipVisualizationDataDirty>(this.OnShipVisualizationDataDirty), null, this.ShipState, true, false);
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000E9957 File Offset: 0x000E7B57
		private void OnDisable()
		{
			if (this.VisController != null && this.ModelController != null)
			{
				this.ModelController.StopThrusterAudio();
			}
			GameControl.eventManager.RemoveListener<ShipVisualizationDataDirty>(new EventManager.EventDelegate<ShipVisualizationDataDirty>(this.OnShipVisualizationDataDirty), null);
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000E9997 File Offset: 0x000E7B97
		private void OnDestroy()
		{
			this.RemoveListeners();
		}

		// Token: 0x04002090 RID: 8336
		private const int Accelerate_Thrusters_Phase = 1;

		// Token: 0x04002091 RID: 8337
		private const int Deccelerate_Thrusters_Phase = 2;

		// Token: 0x04002092 RID: 8338
		private const int Idle_Thrusters_Phase = 0;

		// Token: 0x04002093 RID: 8339
		private CameraManager cameraManager;

		// Token: 0x04002094 RID: 8340
		private bool dataDirty;

		// Token: 0x04002095 RID: 8341
		private bool initializedUiOnly;

		// Token: 0x04002096 RID: 8342
		private int _stratLayerThrusterPhase;

		// Token: 0x04002097 RID: 8343
		private bool inPreviousBurn;

		// Token: 0x04002098 RID: 8344
		private bool inPreviousCounterBurn;

		// Token: 0x04002099 RID: 8345
		private ITrajectory previousManeuver;

		// Token: 0x0400209A RID: 8346
		private bool visualizationOff;

		// Token: 0x0400209C RID: 8348
		public FleetVisController FleetVisController;

		// Token: 0x0400209D RID: 8349
		public Dictionary<SpaceCouncilorController, int> councilorControllers = new Dictionary<SpaceCouncilorController, int>();
	}
}
