using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009D5 RID: 2517
	public class CombatShipController : CombatantShipController
	{
		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06005E4F RID: 24143 RVA: 0x002C3229 File Offset: 0x002C1429
		public override IDamageableType damageableType
		{
			get
			{
				return IDamageableType.Ship;
			}
		}

		// Token: 0x06005E50 RID: 24144 RVA: 0x002C322C File Offset: 0x002C142C
		public override IDamageableType GetCombatantType()
		{
			return IDamageableType.Ship;
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06005E51 RID: 24145 RVA: 0x002C322F File Offset: 0x002C142F
		// (set) Token: 0x06005E52 RID: 24146 RVA: 0x002C3237 File Offset: 0x002C1437
		public ShipVisController visualizationController { get; private set; }

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06005E53 RID: 24147 RVA: 0x002C3240 File Offset: 0x002C1440
		// (set) Token: 0x06005E54 RID: 24148 RVA: 0x002C3248 File Offset: 0x002C1448
		public override ShipModelController ModelController { get; protected set; }

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06005E55 RID: 24149 RVA: 0x002C3251 File Offset: 0x002C1451
		// (set) Token: 0x06005E56 RID: 24150 RVA: 0x002C3259 File Offset: 0x002C1459
		public override Vector3 velocityVector { get; protected set; }

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06005E57 RID: 24151 RVA: 0x002C3262 File Offset: 0x002C1462
		// (set) Token: 0x06005E58 RID: 24152 RVA: 0x002C326A File Offset: 0x002C146A
		public float angularVelocity_kps { get; private set; }

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06005E59 RID: 24153 RVA: 0x002C3273 File Offset: 0x002C1473
		// (set) Token: 0x06005E5A RID: 24154 RVA: 0x002C327B File Offset: 0x002C147B
		public bool thrusting { get; protected set; }

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x06005E5B RID: 24155 RVA: 0x002C3284 File Offset: 0x002C1484
		public bool CanWaypointsBeAdjusted
		{
			get
			{
				return this._waypointNavigationController.CanWaypointsBeAdjusted;
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06005E5C RID: 24156 RVA: 0x002C3291 File Offset: 0x002C1491
		// (set) Token: 0x06005E5D RID: 24157 RVA: 0x002C3299 File Offset: 0x002C1499
		public IHull hull { get; private set; }

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06005E5E RID: 24158 RVA: 0x002C32A2 File Offset: 0x002C14A2
		// (set) Token: 0x06005E5F RID: 24159 RVA: 0x002C32AA File Offset: 0x002C14AA
		public override List<Collider> hitColliders { get; protected set; }

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06005E60 RID: 24160 RVA: 0x002C32B3 File Offset: 0x002C14B3
		// (set) Token: 0x06005E61 RID: 24161 RVA: 0x002C32BB File Offset: 0x002C14BB
		public override TISpaceShipState ShipState { get; protected set; }

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06005E62 RID: 24162 RVA: 0x002C32C4 File Offset: 0x002C14C4
		// (set) Token: 0x06005E63 RID: 24163 RVA: 0x002C32CC File Offset: 0x002C14CC
		public CombatantController primaryTarget { get; set; }

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06005E64 RID: 24164 RVA: 0x002C32D5 File Offset: 0x002C14D5
		// (set) Token: 0x06005E65 RID: 24165 RVA: 0x002C32DD File Offset: 0x002C14DD
		public CombatantController oldPrimaryTarget { get; private set; }

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06005E66 RID: 24166 RVA: 0x002C32E6 File Offset: 0x002C14E6
		// (set) Token: 0x06005E67 RID: 24167 RVA: 0x002C32EE File Offset: 0x002C14EE
		public CombatantController maneuverTarget { get; set; }

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06005E68 RID: 24168 RVA: 0x002C32F7 File Offset: 0x002C14F7
		// (set) Token: 0x06005E69 RID: 24169 RVA: 0x002C32FF File Offset: 0x002C14FF
		public CombatantController oldManeuverTarget { get; private set; }

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06005E6A RID: 24170 RVA: 0x002C3308 File Offset: 0x002C1508
		public TIDateTime TimeOfNextWaypoint
		{
			get
			{
				return this._waypointNavigationController.TimeOfFirstWaypoint;
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06005E6B RID: 24171 RVA: 0x002C3315 File Offset: 0x002C1515
		public override CombatShipController ref_shipController
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06005E6C RID: 24172 RVA: 0x002C3318 File Offset: 0x002C1518
		public override Vector3 positionAtTime(DateTime currentTime)
		{
			return this._waypointNavigationController.PositionAtTime(new TIDateTime(currentTime));
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06005E6D RID: 24173 RVA: 0x002C332B File Offset: 0x002C152B
		public Vector3 heading
		{
			get
			{
				return base.transform.forward;
			}
		}

		// Token: 0x06005E6E RID: 24174 RVA: 0x002C3338 File Offset: 0x002C1538
		public Vector3 headingAtTime(DateTime currentTime)
		{
			return this._waypointNavigationController.HeadingAtTime(new TIDateTime(currentTime));
		}

		// Token: 0x06005E6F RID: 24175 RVA: 0x002C334B File Offset: 0x002C154B
		public Vector3 velocityAtTime(DateTime currentTime)
		{
			return this._waypointNavigationController.VelocityAtTime(new TIDateTime(currentTime));
		}

		// Token: 0x06005E70 RID: 24176 RVA: 0x002C335E File Offset: 0x002C155E
		public Vector3 accelerationAtTime(DateTime currentTime)
		{
			return this._waypointNavigationController.AccelerationAtTime(new TIDateTime(currentTime));
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06005E71 RID: 24177 RVA: 0x002C3371 File Offset: 0x002C1571
		public Quaternion rotation
		{
			get
			{
				return base.transform.rotation;
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x06005E72 RID: 24178 RVA: 0x002C337E File Offset: 0x002C157E
		public float angular_acceleration_rads2
		{
			get
			{
				return this.ShipState.angular_acceleration_rads2;
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06005E73 RID: 24179 RVA: 0x002C338B File Offset: 0x002C158B
		public float max_angular_velocity_rads_s
		{
			get
			{
				return this.ShipState.max_angular_velocity_rad_s;
			}
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06005E74 RID: 24180 RVA: 0x002C3398 File Offset: 0x002C1598
		public float acceleration
		{
			get
			{
				return this.ShipState.combatAcceleration_kps2 * 0.05f;
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06005E75 RID: 24181 RVA: 0x002C33AB File Offset: 0x002C15AB
		public float cruiseAcceleration
		{
			get
			{
				return this.ShipState.cruiseAcceleration_kps2 * 0.05f;
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06005E76 RID: 24182 RVA: 0x002C33BE File Offset: 0x002C15BE
		public bool activePlayerShip
		{
			get
			{
				return this.ShipState.fleet.faction == GameControl.control.activePlayer;
			}
		}

		// Token: 0x06005E77 RID: 24183 RVA: 0x002C33DF File Offset: 0x002C15DF
		public override CombatTargetableState GetCombatantState()
		{
			return this.ShipState;
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06005E78 RID: 24184 RVA: 0x002C33E7 File Offset: 0x002C15E7
		public override Vector3 velocityVector_kps
		{
			get
			{
				return this.velocityVector / 0.05f;
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06005E79 RID: 24185 RVA: 0x002C33F9 File Offset: 0x002C15F9
		public CombatTargetableState primaryTargetState
		{
			get
			{
				return this.primaryTarget.GetCombatantState();
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06005E7A RID: 24186 RVA: 0x002C3406 File Offset: 0x002C1606
		public IList<IHullSection> sections
		{
			get
			{
				return this.hull.sections;
			}
		}

		// Token: 0x06005E7B RID: 24187 RVA: 0x002C3413 File Offset: 0x002C1613
		public override SpaceCombatAssetUIController UIController()
		{
			return this.visualizationController.UIController;
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06005E7C RID: 24188 RVA: 0x002C3420 File Offset: 0x002C1620
		public bool InCollisionAvoidanceManeuver
		{
			get
			{
				return this._waypointNavigationController.TimeOfCollisionPassed != null && this._waypointNavigationController.TimeOfCollisionPassed > this.gameTime.currentTime;
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06005E7D RID: 24189 RVA: 0x002C3452 File Offset: 0x002C1652
		public override Vector3 accelerationVector
		{
			get
			{
				return this._cachedAccelerationVector;
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06005E7E RID: 24190 RVA: 0x002C345A File Offset: 0x002C165A
		public override Vector3 accelerationVector_kps
		{
			get
			{
				return this._cachedAccelerationVector / 0.05f;
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06005E7F RID: 24191 RVA: 0x002C346C File Offset: 0x002C166C
		public IEnumerable<IWeapon> weapons
		{
			get
			{
				return this.hull.IterateByClass<IWeapon>();
			}
		}

		// Token: 0x06005E80 RID: 24192 RVA: 0x002C347C File Offset: 0x002C167C
		public float GetDVConservingAceleration_kps2(bool isProactiveBurn)
		{
			float num = 900f;
			if (!isProactiveBurn)
			{
				num /= 2f;
			}
			float num2 = this.ShipState.AvailableDeltaVForCombat_kps();
			return this.ShipState.GetDVConservingCombatAcceleration_mps2(num, num2) / 1000f;
		}

		// Token: 0x06005E81 RID: 24193 RVA: 0x002C34B9 File Offset: 0x002C16B9
		public float GetDVConservingAceleration_unity(bool isProactiveBurn)
		{
			return this.GetDVConservingAceleration_kps2(isProactiveBurn) * 0.05f;
		}

		// Token: 0x06005E82 RID: 24194 RVA: 0x002C34C8 File Offset: 0x002C16C8
		public AccelerationConstraints GetAccelerationConstraints()
		{
			return new AccelerationConstraints(this.acceleration, this.cruiseAcceleration, this.angular_acceleration_rads2, this.max_angular_velocity_rads_s);
		}

		// Token: 0x06005E83 RID: 24195 RVA: 0x002C34E7 File Offset: 0x002C16E7
		public AccelerationConstraints GetDVConservingAccelerationConstraints(bool isProactiveBurn)
		{
			return new AccelerationConstraints(this.GetDVConservingAceleration_unity(isProactiveBurn), this.cruiseAcceleration, this.angular_acceleration_rads2, this.max_angular_velocity_rads_s);
		}

		// Token: 0x06005E84 RID: 24196 RVA: 0x002C3507 File Offset: 0x002C1707
		private void Start()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x06005E85 RID: 24197 RVA: 0x002C3519 File Offset: 0x002C1719
		private void OnDestroy()
		{
			this._waypointNavigationController.OnShipDestructionTriggered();
		}

		// Token: 0x06005E86 RID: 24198 RVA: 0x002C3528 File Offset: 0x002C1728
		public void Initialize(TISpaceShipState state, Vector3 initialVelocity)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			if (Error.IsInvalidGameState<TISpaceShipState>(state))
			{
				return;
			}
			base.destructionTriggered = false;
			this.inDefensiveManuever = false;
			base.WeaponCarrierState = state;
			this.ShipState = state;
			this.cachedFaction = base.faction;
			state.prevPartsBeingRepaired.Clear();
			state.prevSystemsBeingRepaired.Clear();
			base.name = this.ShipState.ID.ToString();
			base.combatMgr = GameControl.spaceCombat;
			GameObject gameObjectLink = this.ShipState.fleet.gameObjectLink;
			base.combatantTransform = base.transform;
			if (gameObjectLink == null)
			{
				Log.Error("Shipstate:" + base.name + " missing fleetObject for fleet:" + this.ShipState.fleet.ID.ToString(), Array.Empty<object>());
				return;
			}
			if (gameObjectLink.GetComponentInChildren<FleetVisController>(true) == null)
			{
				Log.Error("Shipstate:" + base.name + " missing FleetVisController for fleet:" + this.ShipState.fleet.ID.ToString(), Array.Empty<object>());
				return;
			}
			if (this.ShipState.visualizerLink == null)
			{
				Log.Error("Shipstate:" + base.name + " missing visualizerLink", Array.Empty<object>());
				return;
			}
			this.shipVisualizerTransform = this.ShipState.visualizerLink.transform;
			if (this.shipVisualizerTransform.GetComponentInChildren<ShipModelController>(true) == null)
			{
				Log.Error("Shipstate:" + base.name + " missing ShipModelController", Array.Empty<object>());
				return;
			}
			this.shipVisualizerTransform.GetComponentInChildren<ShipModelController>(true).transform.rotation = Quaternion.identity;
			this.localPositionToRestore = this.shipVisualizerTransform.position;
			this.localScaleToRestore = this.shipVisualizerTransform.localScale;
			this.StrategyShipControllerTransform = this.shipVisualizerTransform.parent.transform;
			this.shipVisualizerTransform.SetParent(base.combatantTransform, true);
			this.shipVisualizerTransform.position = base.combatantTransform.position;
			this.shipVisualizerTransform.localScale = Vector3.one * GameControl.spaceCombat.modelScalingFactor;
			this.visualizationController = this.shipVisualizerTransform.GetComponent<ShipVisController>();
			this.visualizationController.enabled = true;
			this.ModelController = this.visualizationController.ModelController;
			this.ModelController.SetVectorThrusters(state.drive, state.template.designingFaction);
			this.ModelController.DisableRadiatorEmissives();
			this.ModelController.ResetManeuverCommandUI();
			this.hitColliders = this.ModelController.GetComponentsInChildren<Collider>().ToList<Collider>();
			this.rootCollider = this.ModelController.GetComponent<Collider>();
			this.rootCollider.enabled = base.combatMgr.initialized && !base.combatMgr.IsInFormationSelectionMode;
			if (this.activePlayerShip)
			{
				this.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.CyanSquare);
			}
			else
			{
				this.ModelController.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.RedTargetSquare);
			}
			List<IHullSection> list = TISpaceShipState.SetUpArmorSections(this.ShipState);
			this.hull = new Hull(list, this);
			for (int i = 0; i < this.ShipState.noseWeapons.Count; i++)
			{
				this.hull.AddComponentMap<IWeapon>(ComponentMap.single, "Nose" + i.ToString());
			}
			for (int j = 0; j < this.ShipState.hullWeapons.Count; j++)
			{
				this.hull.AddComponentMap<IWeapon>(ComponentMap.single, "Lateral" + j.ToString());
			}
			int num = 0;
			int num2 = 0;
			foreach (ModuleDataEntry moduleDataEntry in this.ShipState.template.allWeapons)
			{
				TIShipWeaponTemplate ref_weapon = moduleDataEntry.moduleTemplate.ref_weapon;
				IWeapon weapon = null;
				if (moduleDataEntry.moduleTemplate is TIBeamWeaponTemplate)
				{
					weapon = new BeamWeapon(this, moduleDataEntry);
				}
				else if (moduleDataEntry.moduleTemplate is TIGunTypeWeaponTemplate)
				{
					weapon = new ProjectileWeapon(this, moduleDataEntry);
				}
				else if (moduleDataEntry.moduleTemplate.ref_missileWeapon != null)
				{
					weapon = new MissileWeapon(this, moduleDataEntry);
				}
				if (weapon != null)
				{
					if (ref_weapon.hullWeapon)
					{
						string text = "Lateral" + num.ToString();
						num++;
						if (!this.hull.Attach<IWeapon>(weapon, text, Array.Empty<IHullSection>()))
						{
							Error.Log(string.Concat(new string[]
							{
								"Could not attach weapon to hull: ",
								this.ShipState.displayName,
								": ",
								ref_weapon.displayName,
								" Slot ",
								moduleDataEntry.slotIndex.ToString()
							}), Array.Empty<object>());
						}
					}
					else if (ref_weapon.noseWeapon)
					{
						string text2 = "Nose" + num2.ToString();
						num2++;
						if (!this.hull.Attach<IWeapon>(weapon, text2, Array.Empty<IHullSection>()))
						{
							Error.Log(string.Concat(new string[]
							{
								"Could not attach weapon to nose: ",
								this.ShipState.displayName,
								": ",
								ref_weapon.displayName,
								" Slot ",
								moduleDataEntry.slotIndex.ToString()
							}), Array.Empty<object>());
						}
					}
				}
			}
			foreach (ShipWeaponVisController shipWeaponVisController in this.ModelController.allWeaponControllers)
			{
				shipWeaponVisController.CreatePrefabs();
			}
			this.ModelController.allWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
			{
				x.ClearStratLayerTarget();
			});
			this.ModelController.allWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
			{
				x.ClearTarget();
			});
			this._spinPortRotation = new Quaternion(0f, -0.7f, 0f, 0.7f);
			this._spinStarboardRotation = new Quaternion(0f, 0.7f, 0f, 0.7f);
			this._spinVentralRotation = new Quaternion(0.4f, 0f, 0f, 0.9f);
			this._spinDorsalRotation = new Quaternion(-0.4f, 0f, 0f, 0.9f);
			this.initialized = true;
			this.alliedCombatants = new List<CombatantController>();
			this.enemyCombatants = new List<CombatantController>();
			this.velocityVector = initialVelocity;
			this.angularVelocity_kps = 0f;
			bool flag;
			if (this.ShipState.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.isMissileWeapon))
			{
				flag = this.ShipState.allWeaponTemplates.All<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.isMissileWeapon || !x.attackMode);
			}
			else
			{
				flag = false;
			}
			this.AI_IsMissileBoat = flag;
			this.InitializeWaypoints(state.ID);
			this.SetupListeners(state);
		}

		// Token: 0x06005E87 RID: 24199 RVA: 0x002C3CB4 File Offset: 0x002C1EB4
		private void SetupListeners(TISpaceShipState state)
		{
			GameControl.eventManager.AddListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnShipDeltaVChange), null, state, false, false);
			GameControl.eventManager.AddListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.OnShipHeatChange), null, state, false, false);
			GameControl.eventManager.AddListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null, state, false, false);
		}

		// Token: 0x06005E88 RID: 24200 RVA: 0x002C3D10 File Offset: 0x002C1F10
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<ShipDeltaVChange>(new EventManager.EventDelegate<ShipDeltaVChange>(this.OnShipDeltaVChange), null);
			GameControl.eventManager.RemoveListener<ShipHeatChange>(new EventManager.EventDelegate<ShipHeatChange>(this.OnShipHeatChange), null);
			GameControl.eventManager.RemoveListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null);
		}

		// Token: 0x06005E89 RID: 24201 RVA: 0x002C3D62 File Offset: 0x002C1F62
		public void SetAccelerationVector()
		{
			this._cachedAccelerationVector = this._waypointNavigationController.VelocityAtTime(new TIDateTime(TITimeState.Now(), 1.0)) - this._waypointNavigationController.VelocityAtTime(new TIDateTime(TITimeState.Now()));
		}

		// Token: 0x06005E8A RID: 24202 RVA: 0x002C3DA2 File Offset: 0x002C1FA2
		public void SetInitialVelocityVector(Vector3 newInitialVelocity)
		{
			this.velocityVector = newInitialVelocity;
			this.ReinitializeWaypoints();
		}

		// Token: 0x06005E8B RID: 24203 RVA: 0x002C3DB4 File Offset: 0x002C1FB4
		private void InitializeWaypoints(GameStateID id)
		{
			bool debug_suppressCombatAI = TemplateManager.global.debug_suppressCombatAI;
			int debug_suppressCombatAIAfterXPasses = TemplateManager.global.debug_suppressCombatAIAfterXPasses;
			bool flag = debug_suppressCombatAI && debug_suppressCombatAIAfterXPasses == -1;
			WaypointSharedData waypointSharedData = new WaypointSharedData((this.activePlayerShip || flag) ? GameControl.spaceCombat.waypointPrefab : GameControl.spaceCombat.enemyWaypointPrefab, base.combatMgr.waypointTimeDelta, this.acceleration, this.cruiseAcceleration, this.angular_acceleration_rads2, this.max_angular_velocity_rads_s);
			this._waypointNavigationController = new WaypointNavigationController(base.name, base.combatMgr.waypointCount, this.velocityVector, base.position, this.gameTime.currentTime, waypointSharedData, this.ShipState, this.BoundingBoxSize, base.combatMgr.mainCamera, this);
			GameObject waypointContainer = this._waypointNavigationController.WaypointContainer;
			base.combatMgr.container.Add(waypointContainer.name, waypointContainer, false, false);
			waypointContainer.transform.localScale = Vector3.one;
			waypointContainer.transform.SetLayer(LayerMask.NameToLayer("Space Combat UI"), true);
			this.UpdateShipPositioning(this.gameTime.currentTime);
		}

		// Token: 0x06005E8C RID: 24204 RVA: 0x002C3ED2 File Offset: 0x002C20D2
		public void ReinitializeWaypoints()
		{
			base.combatMgr.container.Remove(this._waypointNavigationController.WaypointContainer.name, true);
			this._waypointNavigationController.CleanUpWaypoints();
			this.InitializeWaypoints(this.ShipState.ID);
		}

		// Token: 0x06005E8D RID: 24205 RVA: 0x002C3F12 File Offset: 0x002C2112
		public void EnableRootCollider()
		{
			this.rootCollider.enabled = true;
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06005E8E RID: 24206 RVA: 0x002C3F20 File Offset: 0x002C2120
		public Vector3 BoundingBoxSize
		{
			get
			{
				if (this._boundingBoxSize == null)
				{
					Bounds bounds = new Bounds(base.transform.position, Vector3.zero);
					for (int i = 0; i < this.ModelController._shipModalPhysicsColliders.Length; i++)
					{
						Collider collider = this.ModelController._shipModalPhysicsColliders[i] as BoxCollider;
						if (collider != null)
						{
							bounds.Encapsulate(collider.bounds.min);
							bounds.Encapsulate(collider.bounds.max);
						}
						else
						{
							collider = this.ModelController._shipModalPhysicsColliders[i] as CapsuleCollider;
							if (collider != null)
							{
								bounds.Encapsulate(collider.bounds.min);
								bounds.Encapsulate(collider.bounds.max);
							}
							else
							{
								collider = this.ModelController._shipModalPhysicsColliders[i] as SphereCollider;
								if (collider != null)
								{
									bounds.Encapsulate(collider.bounds.min);
									bounds.Encapsulate(collider.bounds.max);
								}
							}
						}
					}
					this._boundingBoxSize = new Vector3?(new Vector3(bounds.size.x * base.transform.localScale.x, bounds.size.y * base.transform.localScale.y, bounds.size.z * base.transform.localScale.z));
				}
				return this._boundingBoxSize.Value;
			}
		}

		// Token: 0x06005E8F RID: 24207 RVA: 0x002C40BD File Offset: 0x002C22BD
		public bool AlwaysShowWaypoints()
		{
			return base.combatMgr.combatHUD.selectedFriendlyShip == this || base.combatMgr.combatHUD.groupSelectedFriendlyShips.Contains(this);
		}

		// Token: 0x06005E90 RID: 24208 RVA: 0x002C40EF File Offset: 0x002C22EF
		public void SetWaypointVisualization(bool setActive)
		{
			this._waypointNavigationController.SetWaypointVisualization(setActive);
		}

		// Token: 0x06005E91 RID: 24209 RVA: 0x002C40FD File Offset: 0x002C22FD
		public void ToggleWaypointVisualization()
		{
			this._waypointNavigationController.ToggleWaypointVisualization();
		}

		// Token: 0x06005E92 RID: 24210 RVA: 0x002C410A File Offset: 0x002C230A
		public void ToggleEnemyShipDetailedPathRendering()
		{
			if (!this.activePlayerShip)
			{
				this._waypointNavigationController.TogglePathRenderer();
			}
		}

		// Token: 0x06005E93 RID: 24211 RVA: 0x002C411F File Offset: 0x002C231F
		private void UpdateWaypoints(TIDateTime currentTime)
		{
			this._waypointNavigationController.UpdateWaypointNavigation(currentTime);
		}

		// Token: 0x06005E94 RID: 24212 RVA: 0x002C412D File Offset: 0x002C232D
		public void ProposePath(Vector3[] path, ProposedWaypoint end, AccelerationConstraints constraints)
		{
			this._waypointNavigationController.ProposePath(this.gameTime.currentTime, path, end, constraints);
		}

		// Token: 0x06005E95 RID: 24213 RVA: 0x002C4148 File Offset: 0x002C2348
		public void ProposeRotation(Quaternion rotation)
		{
			this._waypointNavigationController.ProposeRotation(rotation);
		}

		// Token: 0x06005E96 RID: 24214 RVA: 0x002C4156 File Offset: 0x002C2356
		public void ProposeWaypoint(ProposedWaypoint proposed)
		{
			this._waypointNavigationController.ProposeWaypoint(proposed);
		}

		// Token: 0x06005E97 RID: 24215 RVA: 0x002C4164 File Offset: 0x002C2364
		public void ProposePlacement(Vector3 position)
		{
			this._waypointNavigationController.ProposePlacement(position);
		}

		// Token: 0x06005E98 RID: 24216 RVA: 0x002C4172 File Offset: 0x002C2372
		public void ResetWaypoints()
		{
			this._waypointNavigationController.ResetWaypoints();
		}

		// Token: 0x06005E99 RID: 24217 RVA: 0x002C4180 File Offset: 0x002C2380
		public bool TryToKeepNoseTowardsThreat(List<ProjectileController> threateningProjectiles)
		{
			if (threateningProjectiles.Count == 0 || this.ShipState.AvailableDeltaVForCombat_kps() <= 0f)
			{
				return false;
			}
			Vector3 vector = Vector3.zero;
			float num = float.MaxValue;
			foreach (ProjectileController projectileController in threateningProjectiles)
			{
				float num2 = (base.position - projectileController.position).magnitude / SpaceCombatManager.vector_km_to_scale(projectileController.velocityVector_kps).magnitude;
				num = Mathf.Min(num, num2);
				vector += (base.position - projectileController.position).normalized;
			}
			vector.Normalize();
			this.ResetWaypoints();
			this.ProposeRotation(Quaternion.LookRotation(-vector));
			return true;
		}

		// Token: 0x06005E9A RID: 24218 RVA: 0x002C426C File Offset: 0x002C246C
		public bool TryAssignDefensivePosition(List<ProjectileController> threateningProjectiles, AccelerationConstraints constraints)
		{
			if (threateningProjectiles.Count == 0 || this.ShipState.AvailableDeltaVForCombat_kps() <= 0f)
			{
				return false;
			}
			Vector3 vector = Vector3.zero;
			float num = float.MaxValue;
			foreach (ProjectileController projectileController in threateningProjectiles)
			{
				float num2 = (base.position - projectileController.position).magnitude / SpaceCombatManager.vector_km_to_scale(projectileController.velocityVector_kps).magnitude;
				num = Mathf.Min(num, num2);
				vector += (base.position - projectileController.position).normalized;
			}
			vector.Normalize();
			float num3 = 1.5707964f;
			float num4 = PhysicsHelpers.TimeFromDisplacementAndAcceleration(num3 * 0.5f, constraints.AngularAcceleration);
			float num5 = Mathf.Min(constraints.MaxAngularVelocity, PhysicsHelpers.VelocityFromAccelerationAndTime(constraints.AngularAcceleration, num4));
			float num6 = num3 / num5 + num5 / constraints.AngularAcceleration;
			float num7 = constraints.MaxAngularVelocity / constraints.AngularAcceleration;
			float num8 = Mathf.Max(num6 - num7, 0f) * 2f;
			float num9 = num7 + num8;
			float num10 = num + num9;
			float num11 = Mathf.Min(num, GameControl.spaceCombat.waypointTimeDelta);
			float num12 = PhysicsHelpers.DisplacementFromAccelerationAndTime(constraints.LinearAcceleration, num11);
			float num13 = PhysicsHelpers.DisplacementFromAccelerationAndTime(constraints.LinearAcceleration, num10);
			TIDateTime tidateTime = new TIDateTime(this.TimeOfNextWaypoint);
			Vector3 vector2 = this.positionAtTime(tidateTime.ExportTime());
			Vector3 vector3 = Vector3.Cross(vector, this.velocityVector.normalized).normalized;
			if (vector3.sqrMagnitude < 1E-45f)
			{
				vector3 = Quaternion.Euler(90f, 0f, 0f) * this.velocityVector.normalized;
			}
			Vector3 vector4 = vector2 + vector3 * num12;
			if (num13 > this.ref_shipController.ShipState.hull.length_m * GameControl.spaceCombat.modelScalingFactor)
			{
				this.ProposePlacement(vector4);
				Utilities.DebugDrawPoint(vector2, 1f, Color.green, 5f);
				Utilities.DebugDrawPoint(vector4, 1f, Color.magenta, 5f);
				Debug.DrawRay(base.position, this.velocityVector.normalized, Color.green, 5f);
				Debug.DrawRay(base.position, vector, Color.red, 5f);
				Debug.DrawRay(base.position, vector3, Color.yellow, 5f);
			}
			else
			{
				this.ResetWaypoints();
				this.ProposeRotation(Quaternion.LookRotation(-vector));
				Debug.DrawRay(vector2, vector, Color.red, 5f);
			}
			return true;
		}

		// Token: 0x06005E9B RID: 24219 RVA: 0x002C4538 File Offset: 0x002C2738
		public void BeginDefensiveManuevers()
		{
			this.inDefensiveManuever = true;
			this._waypointNavigationController.BeginDefensiveManeuvers();
		}

		// Token: 0x06005E9C RID: 24220 RVA: 0x002C454C File Offset: 0x002C274C
		public void CancelDefensiveManuevers()
		{
			this.inDefensiveManuever = false;
			this.nextDefensiveManueverUpdateTime = this.gameTime.currentTime;
			this.ShipState.RemoveCombatManeuver(CombatManeuver.DefensiveManuevers);
			this._waypointNavigationController.CancelDefensiveManeuvers();
		}

		// Token: 0x06005E9D RID: 24221 RVA: 0x002C4580 File Offset: 0x002C2780
		public float GetShipEffectiveScaledCombatRange()
		{
			float num = 0f;
			int num2 = 0;
			foreach (ShipWeaponVisController shipWeaponVisController in this.ModelController.allWeaponControllers)
			{
				if (shipWeaponVisController.weaponTemplate != null && base.WeaponCarrierState.WeaponIsOperable(shipWeaponVisController.weaponModuleData) && !shipWeaponVisController.transform.name.Contains("Dorsal") && (shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Focus) || shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense)))
				{
					if (shipWeaponVisController.weaponTemplate.isLaserWeapon && shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense))
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km * 0.6f;
					}
					else
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km * 0.75f;
					}
					num2++;
				}
			}
			return SpaceCombatManager.km_to_scale(num / (float)num2);
		}

		// Token: 0x06005E9E RID: 24222 RVA: 0x002C4698 File Offset: 0x002C2898
		public float GetShipMaxScaledCombatRange()
		{
			float num = 0f;
			int num2 = 0;
			foreach (ShipWeaponVisController shipWeaponVisController in this.ModelController.allWeaponControllers)
			{
				if (shipWeaponVisController.weaponTemplate != null && base.WeaponCarrierState.WeaponIsOperable(shipWeaponVisController.weaponModuleData) && !shipWeaponVisController.transform.name.Contains("Dorsal") && (shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Focus) || shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense)))
				{
					if (shipWeaponVisController.weaponTemplate.isLaserWeapon && shipWeaponVisController.weaponTemplate.GetActualFireModes(false).Contains(FireMode.Offense))
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km;
					}
					else
					{
						num += shipWeaponVisController.weaponTemplate.targetingRange_km;
					}
					num2++;
				}
			}
			return SpaceCombatManager.km_to_scale(num / (float)num2);
		}

		// Token: 0x06005E9F RID: 24223 RVA: 0x002C47A4 File Offset: 0x002C29A4
		public List<ProjectileController> GetAllThreateningProjectiles()
		{
			List<ProjectileController> list = new List<ProjectileController>(4);
			foreach (ProjectileController projectileController in GameControl.spaceCombat._projectiles.Values)
			{
				if (!(projectileController == null) && !projectileController.hasHit && !projectileController.beenDestroyed && projectileController.clearedLauncher && projectileController.projectileState.shootingFaction != base.faction && projectileController.warheadMass_kg > 1f && TIUtilities.WillHitSphere(base.position, this.velocityVector, projectileController.position, projectileController.velocityVector, this.ShipState.hull.length_m) && !this.IsProjectileContested(projectileController))
				{
					list.Add(projectileController);
				}
			}
			return list;
		}

		// Token: 0x06005EA0 RID: 24224 RVA: 0x002C488C File Offset: 0x002C2A8C
		private List<MissileController> GetAllMissilesTargetingMe()
		{
			List<MissileController> list = new List<MissileController>();
			foreach (ProjectileController projectileController in GameControl.spaceCombat._projectiles.Values)
			{
				if (!(projectileController == null) && projectileController.isMissile && !(projectileController.projectileState.shootingFaction == this.cachedFaction) && !projectileController.hasHit && !projectileController.beenDestroyed)
				{
					MissileController missileController = projectileController as MissileController;
					if (missileController.target == this && TIUtilities.MovingTowardsTarget(base.position, this.velocityVector, missileController.position, missileController.velocityVector))
					{
						list.Add(missileController);
					}
				}
			}
			return list;
		}

		// Token: 0x06005EA1 RID: 24225 RVA: 0x002C4958 File Offset: 0x002C2B58
		public void FilterForImminentImpactThreats(ref List<ProjectileController> projectiles)
		{
			List<ProjectileController> list = new List<ProjectileController>(4);
			foreach (ProjectileController projectileController in projectiles)
			{
				float magnitude = (projectileController.velocityVector_kps - this.velocityVector_kps).magnitude;
				if ((projectileController.position - base.position).magnitude / magnitude > base.combatMgr.waypointTimeDelta * 3f)
				{
					list.Add(projectileController);
				}
			}
			foreach (ProjectileController projectileController2 in list)
			{
				projectiles.Remove(projectileController2);
			}
		}

		// Token: 0x06005EA2 RID: 24226 RVA: 0x002C4A3C File Offset: 0x002C2C3C
		public bool IsProjectileContested(ProjectileController projectile)
		{
			foreach (IWeapon weapon in this.hull.IterateByClass<IWeapon>())
			{
				DefenseFireMode defenseFireMode = weapon.currentFireMode as DefenseFireMode;
				if (defenseFireMode != null)
				{
					float num = Vector3.Distance(weapon.combatant.position, projectile.position);
					if (defenseFireMode.GetExpectedDamage(num * 0.05f, projectile) >= projectile.projectileState.originWeapon.minDamageForPDToFire)
					{
						using (List<CombatWeaponCarrierState>.Enumerator enumerator2 = projectile.projectileState.enemiesTargetingMe.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.GetFaction() != base.faction)
								{
									return true;
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x002C4B34 File Offset: 0x002C2D34
		protected void UpdateIsMissileSaturated()
		{
			TIDateTime currentTime = this.gameTime.currentTime;
			if (this.lastTimeChecked < currentTime)
			{
				List<MissileController> allMissilesTargetingMe = this.GetAllMissilesTargetingMe();
				base.isMissileSaturated = this.EstimateShipKillDamageThreshold() < this.EstimatedIncomingMissileDamage(allMissilesTargetingMe);
				this.lastTimeChecked = currentTime;
			}
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x002C4B7E File Offset: 0x002C2D7E
		private float EstimateShipKillDamageThreshold()
		{
			return (float)(this.ShipState.hull.structuralIntegrity * 6) * (1f + this.ShipState.sumArmorValue / 20f);
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x002C4BAC File Offset: 0x002C2DAC
		public int EstimatedMaxProjectilesPointDefenseCanHandle()
		{
			int num = 0;
			foreach (Weapon weapon in from x in this.hull.IterateByClass<IWeapon>()
				select x as Weapon)
			{
				if (this.ShipState.WeaponIsOperable(weapon.weaponData))
				{
					if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x is DefenseFireMode || x is GuardianFireMode))
					{
						num += Mathf.CeilToInt(120f / weapon.weaponData.weaponTemplate.cooldown_s);
					}
				}
			}
			return num;
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x002C4C7C File Offset: 0x002C2E7C
		public float EstimatedIncomingMissileDamage(List<MissileController> incomingMissiles)
		{
			float num = 0f;
			int num2 = this.EstimatedMaxProjectilesPointDefenseCanHandle();
			foreach (MissileController missileController in incomingMissiles.OrderBy<MissileController, float>((MissileController x) => TIUtilities.RandomFloatValue()))
			{
				if (num2 > 0)
				{
					num2--;
				}
				else
				{
					num += missileController.GetEstimatedDamage_Points();
				}
			}
			return num;
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x002C4D04 File Offset: 0x002C2F04
		public override float ApplyDamage(DamageSource source)
		{
			float num = 0f;
			if (base.destructionTriggered)
			{
				return num;
			}
			float num2;
			if (source.damage.weapon != null && source.damage.weapon.isProjectileWeapon && this.ShipState.thrustersActive && (!source.damage.weapon.isMissileWeapon || !source.damage.weapon.ref_missileWeapon.AOEWeapon) && (this.hull as Hull).StruckFacing(source, base.transform.position, base.transform.forward, out num2) == ArmorFacing.Tail)
			{
				ProjectileDamageSource projectileDamageSource = source as ProjectileDamageSource;
				if (projectileDamageSource != null)
				{
					float num3 = this.ShipState.drive.thrustPower_GW * 10f;
					float warheadMass_kg = projectileDamageSource.warheadMass_kg;
					float num4 = Mathf.Min((1f - (180f - Mathf.Abs(num2)) / 45f) * num3 / warheadMass_kg, 0.5f);
					if (TIUtilities.RandomFloatValue() < num4)
					{
						return num;
					}
				}
			}
			num += this.hull.ApplyDamage(source, base.transform);
			this.ModelController.ApplyDamageVisualizations(source.hitPosition, source.damage.type, source.damage.amount / 8f);
			if (this.hull.IsDestroyed())
			{
				this.TriggerShipDestruction(source.attacker.ref_shipCarrier(), source.damage.weapon);
			}
			return num;
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x002C4E8E File Offset: 0x002C308E
		public void ApplyDamageVisualization(Vector3 hitPoint, DamageType damageType, float damageValue)
		{
			if (base.destructionTriggered)
			{
				return;
			}
			this.ModelController.ApplyDamageVisualizations(hitPoint, damageType, damageValue);
		}

		// Token: 0x06005EA9 RID: 24233 RVA: 0x002C4EA7 File Offset: 0x002C30A7
		private void OnShipHeatChange(ShipHeatChange e)
		{
			if (base.destructionTriggered)
			{
				return;
			}
			if (this.hull.IsDestroyed())
			{
				this.TriggerShipDestruction(e.ship, null);
			}
		}

		// Token: 0x06005EAA RID: 24234 RVA: 0x002C4ECC File Offset: 0x002C30CC
		private void OnShipDeltaVChange(ShipDeltaVChange e)
		{
			if (this.ShipState.AvailableDeltaVForCombat_kps() > 0f)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			foreach (CombatManeuver combatManeuver in this.ShipState.activeCombatManeuvers)
			{
				if (combatManeuver <= CombatManeuver.AllStop)
				{
					if (combatManeuver != CombatManeuver.Padlock)
					{
						switch (combatManeuver)
						{
						case CombatManeuver.SpinPort:
							flag4 = true;
							break;
						case CombatManeuver.SpinStarboard:
							flag5 = true;
							break;
						case CombatManeuver.AllStop:
							flag2 = true;
							break;
						}
					}
					else
					{
						flag = true;
					}
				}
				else if (combatManeuver != CombatManeuver.MatchVelocity)
				{
					if (combatManeuver == CombatManeuver.DefensiveManuevers)
					{
						flag6 = true;
					}
				}
				else
				{
					flag3 = true;
				}
			}
			if (flag)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelPadlockPrimaryTargetCommand).OnCommandExecute(this.ShipState, null);
			}
			if (flag2)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelAllStopCommand).OnCommandExecute(this.ShipState, null);
			}
			if (flag3)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelMatchVelocityCommand).OnCommandExecute(this.ShipState, null);
			}
			if (flag4)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelSpinPortCommand).OnCommandExecute(this.ShipState, null);
			}
			if (flag5)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelSpinStarboardCommand).OnCommandExecute(this.ShipState, null);
			}
			if (flag6)
			{
				ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is CancelDefensiveManeuversCommand).OnCommandExecute(this.ShipState, null);
			}
		}

		// Token: 0x06005EAB RID: 24235 RVA: 0x002C50DC File Offset: 0x002C32DC
		private void OnPropulsionValuesUpdated(CombatShipPropulsionValuesUpdated e)
		{
			this._waypointNavigationController.CachePropulsionValues(this.acceleration, this.cruiseAcceleration, this.angular_acceleration_rads2, this.max_angular_velocity_rads_s);
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x002C5104 File Offset: 0x002C3304
		public void ShipDepartureCleanup()
		{
			this._waypointNavigationController.CleanUpWaypoints();
			foreach (CombatShipController combatShipController in base.combatMgr.activeShips)
			{
				if (combatShipController.primaryTarget == this)
				{
					combatShipController.ShipState.faction.playerControl.StartAction(new ClearPrimaryTargetAction(combatShipController.ShipState));
					foreach (IWeapon weapon in combatShipController.hull.IterateByClass<IWeapon>())
					{
						if (weapon.currentFireMode.mode == FireMode.Focus)
						{
							if (weapon.fireModes.Any<IFireMode>((IFireMode x) => x.mode == FireMode.Offense))
							{
								combatShipController.ShipState.faction.playerControl.StartAction(new SetWeaponModeAction(combatShipController.ShipState, weapon as Weapon, FireMode.Offense));
							}
						}
					}
					GameControl.eventManager.TriggerEvent(new ShipPrimaryTargetDestroyed(combatShipController.ShipState), null, new object[] { combatShipController.ShipState });
				}
				if (combatShipController.maneuverTarget == this)
				{
					combatShipController.ShipState.faction.playerControl.StartAction(new ClearManeuverTargetAction(combatShipController.ShipState));
					GameControl.eventManager.TriggerEvent(new ShipManuverTargetDestroyed(combatShipController.ShipState), null, new object[] { combatShipController.ShipState });
				}
			}
			this._waypointNavigationController.OnShipDestructionTriggered();
		}

		// Token: 0x06005EAD RID: 24237 RVA: 0x002C52D0 File Offset: 0x002C34D0
		public void TriggerShipDestruction(TIGameState killerCombatanat, TIShipWeaponTemplate killerWeapon)
		{
			base.combatMgr.combatState.shipDestroyedTriggers++;
			this.killer = killerCombatanat;
			TIGameState tigameState = this.killer;
			this.killerFaction = ((tigameState != null) ? tigameState.ref_faction : null);
			this.killerWeapon = killerWeapon;
			base.destructionTriggered = true;
			this.ModelController.DeactivateThrusters();
			this.ModelController.DeactivateAllVectorThrusters();
			this.ShipState.DeactivateThrusters();
			this.timeOfDeath = new TIDateTime(this.gameTime.currentTime);
			this.positionOfDeath = new Vector3(base.position.x, base.position.y, base.position.z);
			GameControl.eventManager.TriggerEvent(new ShipDestroyed(this.ShipState, this.killer, killerWeapon, this.timeOfDeath), null, Array.Empty<object>());
			GameControl.spaceCombat.PreRemoveShip(this);
			this.DestroyShipVisualization();
			this.ShipDepartureCleanup();
		}

		// Token: 0x06005EAE RID: 24238 RVA: 0x002C53C4 File Offset: 0x002C35C4
		private void HandleShipBeingDestroyed()
		{
			float num = (float)this.gameTime.currentTime.DifferenceInSeconds(this.timeOfDeath);
			base.transform.position = this.positionOfDeath + this.velocityVector * num;
		}

		// Token: 0x06005EAF RID: 24239 RVA: 0x002C540C File Offset: 0x002C360C
		private void DestroyShipVisualization()
		{
			Mood.TriggerEvent(Mood.Event.SDKL_Explosion);
			if (this.ModelController.destructionEffectController)
			{
				this.ModelController.destructionEffectController.OnCompleted += this.OnDestructionComplete;
				this.ModelController.StartDestructionSequence();
				return;
			}
			this.ToggleExplosions();
			base.Invoke("DestroyShipParts", 0.75f);
			base.StartCoroutine(this.RemoveShipObject());
		}

		// Token: 0x06005EB0 RID: 24240 RVA: 0x002C547C File Offset: 0x002C367C
		private void OnDestructionComplete()
		{
			if (this.onDestructionCompleteAlreadyCalled)
			{
				return;
			}
			this.onDestructionCompleteAlreadyCalled = true;
			this.RemoveListeners();
			GameControl.spaceCombat.DestroyShip(this, this.killer, this.killerFaction, this.killerWeapon);
		}

		// Token: 0x06005EB1 RID: 24241 RVA: 0x002C54B1 File Offset: 0x002C36B1
		public void FinishUpImmediately()
		{
			if (base.destructionTriggered)
			{
				this.OnDestructionComplete();
				ShipModelController modelController = this.ModelController;
				if (modelController == null)
				{
					return;
				}
				modelController.OnDestructionComplete();
			}
		}

		// Token: 0x06005EB2 RID: 24242 RVA: 0x002C54D4 File Offset: 0x002C36D4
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

		// Token: 0x06005EB3 RID: 24243 RVA: 0x002C562C File Offset: 0x002C382C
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

		// Token: 0x06005EB4 RID: 24244 RVA: 0x002C5644 File Offset: 0x002C3844
		private void DestroyShipParts()
		{
			this.ModelController.destructionExplosionParticleSystem.transform.localScale = this.ModelController.destructionExplosionParticleSystem.transform.localScale * TIUtilities.RandomRange(2f, 3f);
			this.ModelController.destructionExplosionParticleSystem.gameObject.SetActive(true);
			this.ModelController.OnDestructionStart();
			this.visualizationOff = true;
		}

		// Token: 0x06005EB5 RID: 24245 RVA: 0x002C56B7 File Offset: 0x002C38B7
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
			this.OnDestructionComplete();
			this.ModelController.OnDestructionComplete();
			yield break;
		}

		// Token: 0x06005EB6 RID: 24246 RVA: 0x002C56C8 File Offset: 0x002C38C8
		public void ReturnToStrategyLayerFleet()
		{
			if (!base.destructionTriggered)
			{
				foreach (ShipWeaponVisController shipWeaponVisController in this.ModelController.allWeaponControllers)
				{
					shipWeaponVisController.ClearTarget();
					shipWeaponVisController.RotateToTarget(true);
				}
				this.ModelController.ResetManeuverCommandUI();
				this.ModelController.DeactivateThrusters();
				this.ModelController.DeactivateAllVectorThrusters();
				this.ModelController.transform.localRotation = Quaternion.identity;
				this.shipVisualizerTransform.SetParent(this.StrategyShipControllerTransform);
				this.shipVisualizerTransform.transform.SetPositionAndRotation(this.localPositionToRestore, Quaternion.identity);
				this.shipVisualizerTransform.transform.localScale = this.localScaleToRestore;
				this.shipVisualizerTransform.GetComponent<ShipVisController>().transform.localRotation = Quaternion.identity;
				Vector3d fleetFormationOffset = this.visualizationController.shipState.fleetFormationOffset;
				this.visualizationController.transform.localPosition = (Vector3)fleetFormationOffset;
				this.visualizationController.transform.localScale = Vector3.one;
				Debug.Log(TIUtilities.CombineStrings(new string[]
				{
					"ship returning to strategy layer: ",
					this.ShipState.ID.ToString(),
					", ",
					this.ShipState.displayName
				}));
			}
			this.RemoveListeners();
			global::UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x06005EB7 RID: 24247 RVA: 0x002C5858 File Offset: 0x002C3A58
		public void UpdateShip()
		{
			if (!this.initialized || this.departed)
			{
				return;
			}
			if (base.destructionTriggered)
			{
				this.HandleShipBeingDestroyed();
				return;
			}
			if (this.primaryTarget != null && (this.primaryTarget.isDestroyed || this.primaryTarget.destructionTriggered))
			{
				this.primaryTarget = null;
			}
			if (this.maneuverTarget != null && (this.maneuverTarget.isDestroyed || this.maneuverTarget.destructionTriggered))
			{
				this.maneuverTarget = null;
			}
			this.HandleActiveShipManeuvers();
			this.HandleShipStandardUpdate(base.destructionTriggered);
			this.ModelController.UpdateReticle();
			this.UpdateIsMissileSaturated();
		}

		// Token: 0x06005EB8 RID: 24248 RVA: 0x002C5908 File Offset: 0x002C3B08
		private void HandleShipStandardUpdate(bool destructionTriggered)
		{
			TIDateTime currentTime = this.gameTime.currentTime;
			this.UpdateWaypoints(currentTime);
			if (!destructionTriggered)
			{
				this.UpdateThrusterVisuals(currentTime);
			}
			if (this.gameTime.currentSpeedIndex > 0)
			{
				this.UpdateShipPositioning(currentTime);
			}
		}

		// Token: 0x06005EB9 RID: 24249 RVA: 0x002C5948 File Offset: 0x002C3B48
		private Dictionary<CombatManeuver, bool> GetManeuverStates()
		{
			Dictionary<CombatManeuver, bool> dictionary = new Dictionary<CombatManeuver, bool>();
			IEnumerable<CombatManeuver> enumerable = this.ShipState.activeCombatManeuvers.Where<CombatManeuver>((CombatManeuver m) => !this._handledManeuvers.Contains(m));
			IEnumerable<CombatManeuver> enumerable2 = this._handledManeuvers.Where<CombatManeuver>((CombatManeuver m) => !this.ShipState.activeCombatManeuvers.Contains(m));
			if (this.ShipState.activeCombatManeuvers.Contains(CombatManeuver.AllStop))
			{
				dictionary[CombatManeuver.AllStop] = true;
			}
			if (this.ShipState.activeCombatManeuvers.Contains(CombatManeuver.MatchVelocity))
			{
				dictionary[CombatManeuver.MatchVelocity] = true;
			}
			if (this.ShipState.activeCombatManeuvers.Contains(CombatManeuver.DefensiveManuevers))
			{
				dictionary[CombatManeuver.DefensiveManuevers] = true;
			}
			foreach (CombatManeuver combatManeuver in enumerable)
			{
				dictionary[combatManeuver] = true;
			}
			foreach (CombatManeuver combatManeuver2 in enumerable2)
			{
				dictionary[combatManeuver2] = false;
			}
			return dictionary;
		}

		// Token: 0x06005EBA RID: 24250 RVA: 0x002C5A5C File Offset: 0x002C3C5C
		private void HandleActiveShipManeuvers()
		{
			AccelerationConstraints accelerationConstraints = this.GetAccelerationConstraints();
			if (this.ShipState.combatAIControl)
			{
				accelerationConstraints = this.GetDVConservingAccelerationConstraints(true);
				this.GetDVConservingAccelerationConstraints(false);
			}
			bool flag = false;
			Dictionary<CombatManeuver, bool> maneuverStates = this.GetManeuverStates();
			this._handledManeuvers.RemoveAll((CombatManeuver x) => !this.ShipState.activeCombatManeuvers.Contains(x));
			if (this.primaryTarget != this._waypointNavigationController.PrimaryTarget)
			{
				this._waypointNavigationController.PrimaryTarget = this.primaryTarget;
			}
			if (this.maneuverTarget != this._waypointNavigationController.ManeuverTarget)
			{
				this._waypointNavigationController.ManeuverTarget = this.maneuverTarget;
			}
			foreach (CombatManeuver combatManeuver in this.ShipState.activeCombatManeuvers)
			{
				if (!this._handledManeuvers.Contains(combatManeuver))
				{
					this._handledManeuvers.Add(combatManeuver);
				}
			}
			this.ShipState.activeCombatManeuvers.RemoveAll((CombatManeuver x) => x == CombatManeuver.Roll180 || x == CombatManeuver.Roll90Port || x == CombatManeuver.Roll90Starboard);
			Quaternion quaternion = Quaternion.identity;
			foreach (KeyValuePair<CombatManeuver, bool> keyValuePair in maneuverStates)
			{
				switch (keyValuePair.Key)
				{
				case CombatManeuver.Padlock:
					if (keyValuePair.Value)
					{
						this.ResetWaypoints();
						this._waypointNavigationController.PadlockEnabled = true;
					}
					else
					{
						this._waypointNavigationController.PadlockEnabled = false;
					}
					break;
				case CombatManeuver.Roll90Port:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= Quaternion.Euler(0f, 0f, 90f);
					}
					break;
				case CombatManeuver.Roll90Starboard:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= Quaternion.Euler(0f, 0f, -90f);
					}
					break;
				case CombatManeuver.Roll180:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= Quaternion.Euler(0f, 0f, 180f);
					}
					break;
				case CombatManeuver.SpinDorsal:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= this._spinDorsalRotation;
					}
					else
					{
						quaternion *= Quaternion.Inverse(this._spinDorsalRotation);
					}
					break;
				case CombatManeuver.SpinVentral:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= this._spinVentralRotation;
					}
					else
					{
						quaternion *= Quaternion.Inverse(this._spinVentralRotation);
					}
					break;
				case CombatManeuver.SpinPort:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= this._spinPortRotation;
					}
					else
					{
						quaternion *= Quaternion.Inverse(this._spinPortRotation);
					}
					break;
				case CombatManeuver.SpinStarboard:
					flag = true;
					if (keyValuePair.Value)
					{
						quaternion *= this._spinStarboardRotation;
					}
					else
					{
						quaternion *= Quaternion.Inverse(this._spinStarboardRotation);
					}
					break;
				case CombatManeuver.AllStop:
					if (keyValuePair.Value)
					{
						this._waypointNavigationController.AllStop(accelerationConstraints);
					}
					else
					{
						this._waypointNavigationController.CancelAllStop();
					}
					break;
				case CombatManeuver.FullSpeedAhead:
					if (keyValuePair.Value)
					{
						this._waypointNavigationController.FullSpeedAhead(accelerationConstraints);
					}
					break;
				case CombatManeuver.InterceptCourse:
					if (keyValuePair.Value)
					{
						this._waypointNavigationController.InterceptCourse(accelerationConstraints);
					}
					break;
				case CombatManeuver.MatchVelocity:
					if (keyValuePair.Value)
					{
						this._waypointNavigationController.MatchVelocity();
					}
					else
					{
						this._waypointNavigationController.CancelMatchVelocity();
						this.ShipState.faction.playerControl.StartAction(new ClearManeuverTargetAction(this.ShipState));
					}
					break;
				case CombatManeuver.DefensiveManuevers:
					if (keyValuePair.Value)
					{
						if (!(this.gameTime.currentTime < this.nextDefensiveManueverUpdateTime))
						{
							if (!this.inDefensiveManuever)
							{
								this.inDefensiveManuever = true;
								this.BeginDefensiveManuevers();
							}
							List<ProjectileController> allThreateningProjectiles = this.GetAllThreateningProjectiles();
							this.FilterForImminentImpactThreats(ref allThreateningProjectiles);
							this.TryAssignDefensivePosition(allThreateningProjectiles, this.GetAccelerationConstraints());
							this.nextDefensiveManueverUpdateTime = this.TimeOfNextWaypoint;
						}
					}
					else
					{
						this.CancelDefensiveManuevers();
					}
					break;
				case CombatManeuver.FaceVelocityVector:
					if (keyValuePair.Value)
					{
						this._waypointNavigationController.FaceVelocityVector();
					}
					break;
				}
			}
			if (flag)
			{
				this._waypointNavigationController.SetAppendWaypointRotation(quaternion);
			}
		}

		// Token: 0x06005EBB RID: 24251 RVA: 0x002C5F20 File Offset: 0x002C4120
		private void UpdateThrusterVisuals(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsInBurn(currentTime);
			if (flag && !this.thrusting)
			{
				this.thrusting = true;
				this.ShipState.ActivateThrusters();
				this.ModelController.ActivateThrusters(true);
			}
			else if (!flag && this.thrusting)
			{
				this.thrusting = false;
				this.ShipState.DeactivateThrusters();
				this.ModelController.DeactivateThrusters();
			}
			this.HandleRightLeftAcceleration(currentTime);
			this.HandleUpDownAcceleration(currentTime);
			this.HandleRollAcceleration(currentTime);
		}

		// Token: 0x06005EBC RID: 24252 RVA: 0x002C5FA4 File Offset: 0x002C41A4
		private void HandleRightLeftAcceleration(TIDateTime currentTime)
		{
			HoldTrajectory trajectoryAtTime = this._waypointNavigationController.GetTrajectoryAtTime(currentTime);
			if (trajectoryAtTime is DriftTrajectory)
			{
				if (this.horizontalAccelerationState != AxisState.Drifting)
				{
					this.ModelController.DeactivateRightTurnVectorThrusters();
					this.ModelController.DeactivateLeftTurnVectorThrusters();
					this.horizontalAccelerationState = AxisState.Drifting;
				}
				this.EvaluateRightLeftDrift(currentTime);
				return;
			}
			if (trajectoryAtTime is RotationTrajectory)
			{
				if (this.horizontalAccelerationState != AxisState.Rotating)
				{
					this.ModelController.DeactivateSlideRightVectorThrusters();
					this.ModelController.DeactivateSlideLeftVectorThrusters();
					this.horizontalAccelerationState = AxisState.Rotating;
				}
				this.EvaluateRightLeftRotation(currentTime);
				return;
			}
			if (this.horizontalAccelerationState == AxisState.Drifting)
			{
				this.ModelController.DeactivateSlideRightVectorThrusters();
				this.ModelController.DeactivateSlideLeftVectorThrusters();
				this.horizontalAccelerationState = AxisState.None;
			}
			else if (this.horizontalAccelerationState == AxisState.Rotating)
			{
				this.ModelController.DeactivateRightTurnVectorThrusters();
				this.ModelController.DeactivateLeftTurnVectorThrusters();
				this.horizontalAccelerationState = AxisState.None;
			}
			this.acceleratingRight = false;
			this.acceleratingLeft = false;
			this.acceleratingDown = false;
			this.acceleratingUp = false;
		}

		// Token: 0x06005EBD RID: 24253 RVA: 0x002C6098 File Offset: 0x002C4298
		private bool EvaluateRightLeftDrift(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsAcceleratingRight(currentTime);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = this._waypointNavigationController.IsAcceleratingLeft(currentTime);
			}
			if (!this.acceleratingRight && flag)
			{
				this.ModelController.ActivateSlideRightVectorThrusters();
				this.acceleratingRight = true;
			}
			else if (!this.acceleratingLeft && flag2)
			{
				this.ModelController.ActivateSlideLeftVectorThrusters();
				this.acceleratingLeft = true;
			}
			if (this.acceleratingRight && !flag)
			{
				this.acceleratingRight = false;
				this.ModelController.DeactivateSlideRightVectorThrusters();
			}
			if (this.acceleratingLeft && !flag2)
			{
				this.acceleratingLeft = false;
				this.ModelController.DeactivateSlideLeftVectorThrusters();
			}
			return this.acceleratingRight || this.acceleratingLeft;
		}

		// Token: 0x06005EBE RID: 24254 RVA: 0x002C6150 File Offset: 0x002C4350
		private bool EvaluateRightLeftRotation(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsAcceleratingRight(currentTime);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = this._waypointNavigationController.IsAcceleratingLeft(currentTime);
			}
			if (!this.acceleratingRight && flag)
			{
				if (this.ShipState.faction == GameControl.control.activePlayer)
				{
					this.ModelController.ActivateRightTurnVectorThrusters();
				}
				this.acceleratingRight = true;
			}
			else if (!this.acceleratingLeft && flag2)
			{
				if (this.ShipState.faction == GameControl.control.activePlayer)
				{
					this.ModelController.ActivateLeftTurnVectorThrusters();
				}
				this.acceleratingLeft = true;
			}
			if (this.acceleratingRight && !flag)
			{
				if (this.ShipState.faction == GameControl.control.activePlayer)
				{
					this.acceleratingRight = false;
				}
				this.ModelController.DeactivateRightTurnVectorThrusters();
			}
			if (this.acceleratingLeft && !flag2)
			{
				if (this.ShipState.faction == GameControl.control.activePlayer)
				{
					this.acceleratingLeft = false;
				}
				this.ModelController.DeactivateLeftTurnVectorThrusters();
			}
			return this.acceleratingRight || this.acceleratingLeft;
		}

		// Token: 0x06005EBF RID: 24255 RVA: 0x002C6278 File Offset: 0x002C4478
		private void HandleUpDownAcceleration(TIDateTime currentTime)
		{
			HoldTrajectory trajectoryAtTime = this._waypointNavigationController.GetTrajectoryAtTime(currentTime);
			if (trajectoryAtTime is DriftTrajectory)
			{
				if (this.verticalAccelerationState != AxisState.Drifting)
				{
					this.ModelController.DeactivatePitchUpVectorThrusters();
					this.ModelController.DeactivatePitchDownVectorThrusters();
					this.verticalAccelerationState = AxisState.Drifting;
				}
				this.EvaluateUpDownDrift(currentTime);
				return;
			}
			if (trajectoryAtTime is RotationTrajectory)
			{
				if (this.verticalAccelerationState != AxisState.Rotating)
				{
					this.ModelController.DeactivateSlideUpVectorThrusters();
					this.ModelController.DeactivateSlideDownVectorThrusters();
					this.verticalAccelerationState = AxisState.Rotating;
				}
				this.EvaluateUpDownRotation(currentTime);
				return;
			}
			if (this.verticalAccelerationState == AxisState.Drifting)
			{
				this.ModelController.DeactivateSlideUpVectorThrusters();
				this.ModelController.DeactivateSlideDownVectorThrusters();
				this.verticalAccelerationState = AxisState.None;
				return;
			}
			if (this.verticalAccelerationState == AxisState.Rotating)
			{
				this.ModelController.DeactivatePitchUpVectorThrusters();
				this.ModelController.DeactivatePitchDownVectorThrusters();
				this.verticalAccelerationState = AxisState.None;
			}
		}

		// Token: 0x06005EC0 RID: 24256 RVA: 0x002C6350 File Offset: 0x002C4550
		private bool EvaluateUpDownDrift(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsAcceleratingUp(currentTime);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = this._waypointNavigationController.IsAcceleratingDown(currentTime);
			}
			if (!this.acceleratingUp && flag)
			{
				this.ModelController.ActivateSlideUpVectorThrusters();
				this.acceleratingUp = true;
			}
			else if (!this.acceleratingDown && flag2)
			{
				this.ModelController.ActivateSlideDownVectorThrusters();
				this.acceleratingDown = true;
			}
			if (this.acceleratingUp && !flag)
			{
				this.acceleratingUp = false;
				this.ModelController.DeactivateSlideUpVectorThrusters();
			}
			if (this.acceleratingDown && !flag2)
			{
				this.acceleratingDown = false;
				this.ModelController.DeactivateSlideDownVectorThrusters();
			}
			return this.acceleratingUp || this.acceleratingDown;
		}

		// Token: 0x06005EC1 RID: 24257 RVA: 0x002C6408 File Offset: 0x002C4608
		private bool EvaluateUpDownRotation(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsAcceleratingUp(currentTime);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = this._waypointNavigationController.IsAcceleratingDown(currentTime);
			}
			if (!this.acceleratingUp && flag)
			{
				this.ModelController.ActivatePitchUpVectorThrusters();
				this.acceleratingUp = true;
			}
			else if (!this.acceleratingDown && flag2)
			{
				this.ModelController.ActivatePitchDownVectorThrusters();
				this.acceleratingDown = true;
			}
			if (this.acceleratingUp && !flag)
			{
				this.acceleratingUp = false;
				this.ModelController.DeactivatePitchUpVectorThrusters();
			}
			if (this.acceleratingDown && !flag2)
			{
				this.acceleratingDown = false;
				this.ModelController.DeactivatePitchDownVectorThrusters();
			}
			return this.acceleratingUp || this.acceleratingDown;
		}

		// Token: 0x06005EC2 RID: 24258 RVA: 0x002C64C0 File Offset: 0x002C46C0
		private void HandleRollAcceleration(TIDateTime currentTime)
		{
			if (!(this._waypointNavigationController.GetTrajectoryAtTime(currentTime) is RotationTrajectory))
			{
				if (this.rollAccelerationState == AxisState.Rotating)
				{
					this.ModelController.DeactivateRollRightVectorThrusters();
					this.ModelController.DeactivateRollLeftVectorThrusters();
					this.rollAccelerationState = AxisState.None;
				}
				this.acceleratingRollRight = false;
				this.acceleratingRollLeft = false;
				return;
			}
			if (this.rollAccelerationState == AxisState.None)
			{
				this.rollAccelerationState = AxisState.Rotating;
			}
			this.EvaluateRollRotation(currentTime);
		}

		// Token: 0x06005EC3 RID: 24259 RVA: 0x002C652C File Offset: 0x002C472C
		private bool EvaluateRollRotation(TIDateTime currentTime)
		{
			bool flag = this._waypointNavigationController.IsAcceleratingRollRight(currentTime);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = this._waypointNavigationController.IsAcceleratingRollLeft(currentTime);
			}
			if (!this.acceleratingRollRight && flag)
			{
				this.ModelController.ActivateRollRightVectorThrusters();
				this.acceleratingRollRight = true;
			}
			else if (!this.acceleratingRollLeft && flag2)
			{
				this.ModelController.ActivateRollLeftVectorThrusters();
				this.acceleratingRollLeft = true;
			}
			if (this.acceleratingRollRight && !flag)
			{
				this.acceleratingRollRight = false;
				this.ModelController.DeactivateRollRightVectorThrusters();
			}
			if (this.acceleratingRollLeft && !flag2)
			{
				this.acceleratingRollLeft = false;
				this.ModelController.DeactivateRollLeftVectorThrusters();
			}
			return this.acceleratingRollRight || this.acceleratingRollLeft;
		}

		// Token: 0x06005EC4 RID: 24260 RVA: 0x002C65E4 File Offset: 0x002C47E4
		private void UpdateShipPositioning(TIDateTime currentTime)
		{
			Transform transform = base.transform;
			Vector3 vector = new Vector3(this.velocityVector.x, this.velocityVector.y, this.velocityVector.z);
			this.velocityVector = this._waypointNavigationController.VelocityAtTime(currentTime);
			float num = this._waypointNavigationController.CurrentAcceleration();
			float num2 = SpaceCombatManager.acceleration_kps(vector, this.velocityVector);
			float angularVelocity_kps = this.angularVelocity_kps;
			float num3 = this._waypointNavigationController.AngularVelocityAt_Rad(currentTime);
			this.angularVelocity_kps = num3 * (this.ShipState.hull.length_m / 1000f * 0.5f);
			float num4 = Mathf.Abs(this.angularVelocity_kps - angularVelocity_kps);
			if (this.angularVelocity_kps > this.ShipState.template.maxDamageControlAngularVelocity_mps / 1000f)
			{
				if (!this.ShipState.isDamageControlSuspended)
				{
					GameControl.eventManager.TriggerEvent(new ShipDamageControlRotationStatusChanged(this.ShipState, false), null, new object[] { this.ShipState });
				}
			}
			else if (this.ShipState.isDamageControlSuspended)
			{
				GameControl.eventManager.TriggerEvent(new ShipDamageControlRotationStatusChanged(this.ShipState, true), null, new object[] { this.ShipState });
			}
			this.ShipState.ConsumeDeltaV(num4, true);
			float num5 = num / 0.05f;
			this.ShipState.RunDriveInCombat(num2, num5, this.ShipState.currentMass_kg);
			transform.rotation = this._waypointNavigationController.RotationAtTime(currentTime);
			transform.localPosition = this._waypointNavigationController.PositionAtTime(currentTime);
		}

		// Token: 0x06005EC5 RID: 24261 RVA: 0x002C676B File Offset: 0x002C496B
		public void UpdateActiveWaypointPlacementSegment()
		{
			this._waypointNavigationController.UpdateActiveWaypointPlacementSegment();
		}

		// Token: 0x06005EC6 RID: 24262 RVA: 0x002C6778 File Offset: 0x002C4978
		public void ClearActiveWaypointPlacementSegment()
		{
			this._waypointNavigationController.ClearActiveWaypointPlacementSegment();
		}

		// Token: 0x06005EC7 RID: 24263 RVA: 0x002C6785 File Offset: 0x002C4985
		public SegmentProximityData FindNearestSegment()
		{
			return this._waypointNavigationController.FindNearestSegment();
		}

		// Token: 0x06005EC8 RID: 24264 RVA: 0x002C6792 File Offset: 0x002C4992
		public bool UpdateWaypointPlacementLocation()
		{
			return this._waypointNavigationController.UpdateWaypointPlacementLocation();
		}

		// Token: 0x06005EC9 RID: 24265 RVA: 0x002C679F File Offset: 0x002C499F
		public void FinalizeWaypointPlacement()
		{
			this._waypointNavigationController.FinalizeWaypointPlacement();
		}

		// Token: 0x06005ECA RID: 24266 RVA: 0x002C67AC File Offset: 0x002C49AC
		public string GetGroupMembershipString()
		{
			this.controlGroups = this.controlGroups.OrderBy<int, int>((int x) => x).ToList<int>();
			if (this.controlGroups.Remove(0))
			{
				this.controlGroups.Add(0);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.controlGroups.Count; i++)
			{
				stringBuilder.Append(this.controlGroups[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005ECB RID: 24267 RVA: 0x002C6848 File Offset: 0x002C4A48
		public void SetPrimaryTarget(CombatantController newPrimaryTarget)
		{
			this.oldPrimaryTarget = this.primaryTarget;
			this.primaryTarget = newPrimaryTarget;
			if (this.activePlayerShip)
			{
				if (this.oldPrimaryTarget != null)
				{
					(this.oldPrimaryTarget.UIController().combatantListItemController as EnemyShipListItemController).OnPrimaryTargetSelected();
				}
				if (this.primaryTarget != null)
				{
					(this.primaryTarget.UIController().combatantListItemController as EnemyShipListItemController).OnPrimaryTargetSelected();
				}
				if (this.primaryTarget == null && this.oldPrimaryTarget != null)
				{
					(this.oldPrimaryTarget.UIController().combatantListItemController as EnemyShipListItemController).ClearPrimaryTarget();
				}
			}
		}

		// Token: 0x06005ECC RID: 24268 RVA: 0x002C68FC File Offset: 0x002C4AFC
		public void SetManeuverTarget(CombatantController newManeuverTarget)
		{
			this.oldManeuverTarget = this.maneuverTarget;
			this.maneuverTarget = newManeuverTarget;
			if (this.activePlayerShip)
			{
				if (this.oldManeuverTarget != null)
				{
					this.oldManeuverTarget.UIController().combatantListItemController.OnManeuverTargetSelected();
				}
				if (this.maneuverTarget != null)
				{
					this.maneuverTarget.UIController().combatantListItemController.OnManeuverTargetSelected();
				}
				if (this.maneuverTarget == null && this.oldManeuverTarget != null)
				{
					this.oldManeuverTarget.UIController().combatantListItemController.ClearManeuverTarget();
				}
			}
		}

		// Token: 0x06005ECD RID: 24269 RVA: 0x002C699C File Offset: 0x002C4B9C
		private void OnTriggerEnter(Collider other)
		{
			CombatShipController componentInParent = other.gameObject.GetComponentInParent<CombatShipController>();
			if (componentInParent != null)
			{
				this._waypointNavigationController.AddAgentShipController(componentInParent);
				return;
			}
			HabModuleController componentInParent2 = other.gameObject.GetComponentInParent<HabModuleController>();
			if (componentInParent2 != null)
			{
				this._waypointNavigationController.AddHabModuleController(componentInParent2, other);
			}
		}

		// Token: 0x06005ECE RID: 24270 RVA: 0x002C69F0 File Offset: 0x002C4BF0
		private void OnTriggerExit(Collider other)
		{
			CombatShipController componentInParent = other.gameObject.GetComponentInParent<CombatShipController>();
			if (componentInParent != null)
			{
				this._waypointNavigationController.RemoveAgentShipController(componentInParent);
				return;
			}
			HabModuleController componentInParent2 = other.gameObject.GetComponentInParent<HabModuleController>();
			if (componentInParent2 != null)
			{
				this._waypointNavigationController.RemoveHabModuleController(componentInParent2);
			}
		}

		// Token: 0x06005ECF RID: 24271 RVA: 0x002C6A40 File Offset: 0x002C4C40
		private void OnCollisionEnter(Collision other)
		{
			CombatShipController componentInParent = other.gameObject.GetComponentInParent<CombatShipController>();
			if (componentInParent != null && componentInParent == this.primaryTarget)
			{
				if (this.ShipState.currentMass_tons <= componentInParent.ShipState.currentMass_tons)
				{
					componentInParent.faction.UnlockAchievement("ramming");
					if (!componentInParent.destructionTriggered && !componentInParent.isDestroyed)
					{
						CollisionImpact collisionImpact = new CollisionImpact(other.GetContact(0).point, this, componentInParent);
						componentInParent.ApplyDamage(collisionImpact);
					}
					if (!base.destructionTriggered)
					{
						float num;
						this.ShipState.ApplyDamageToSystem(ShipSystem.NoseStructure, 10000f, out num);
						float num2;
						this.ShipState.ApplyDamageToSystem(ShipSystem.CentralStructure, 10000f, out num2);
						float num3;
						this.ShipState.ApplyDamageToSystem(ShipSystem.TailStructure, 10000f, out num3);
						this.TriggerShipDestruction(componentInParent.ShipState, null);
						return;
					}
				}
				else
				{
					this.ShipState.faction.UnlockAchievement("ramming");
					if (!base.isDestroyed && !base.destructionTriggered)
					{
						CollisionImpact collisionImpact2 = new CollisionImpact(other.contacts[0].point, componentInParent, this);
						this.ApplyDamage(collisionImpact2);
					}
					if (!componentInParent.destructionTriggered)
					{
						float num4;
						componentInParent.ShipState.ApplyDamageToSystem(ShipSystem.NoseStructure, 10000f, out num4);
						float num5;
						componentInParent.ShipState.ApplyDamageToSystem(ShipSystem.CentralStructure, 10000f, out num5);
						float num6;
						componentInParent.ShipState.ApplyDamageToSystem(ShipSystem.TailStructure, 10000f, out num6);
						componentInParent.TriggerShipDestruction(this.ShipState, null);
					}
				}
			}
		}

		// Token: 0x04004305 RID: 17157
		private bool initialized;

		// Token: 0x04004306 RID: 17158
		private GameTimeManager gameTime;

		// Token: 0x04004307 RID: 17159
		private Transform StrategyShipControllerTransform;

		// Token: 0x04004308 RID: 17160
		private Transform shipVisualizerTransform;

		// Token: 0x04004309 RID: 17161
		private Vector3 localScaleToRestore;

		// Token: 0x0400430A RID: 17162
		private Vector3 localPositionToRestore;

		// Token: 0x04004310 RID: 17168
		private AxisState horizontalAccelerationState;

		// Token: 0x04004311 RID: 17169
		private AxisState verticalAccelerationState;

		// Token: 0x04004312 RID: 17170
		private AxisState rollAccelerationState;

		// Token: 0x04004313 RID: 17171
		private bool acceleratingRight;

		// Token: 0x04004314 RID: 17172
		private bool acceleratingLeft;

		// Token: 0x04004315 RID: 17173
		private bool acceleratingUp;

		// Token: 0x04004316 RID: 17174
		private bool acceleratingDown;

		// Token: 0x04004317 RID: 17175
		private bool acceleratingRollRight;

		// Token: 0x04004318 RID: 17176
		private bool acceleratingRollLeft;

		// Token: 0x04004319 RID: 17177
		private bool visualizationOff;

		// Token: 0x0400431A RID: 17178
		public bool departed;

		// Token: 0x0400431B RID: 17179
		private TIDateTime timeOfDeath;

		// Token: 0x0400431C RID: 17180
		private Vector3 positionOfDeath;

		// Token: 0x0400431D RID: 17181
		private Vector3 initialVelocity;

		// Token: 0x0400431E RID: 17182
		private Quaternion _spinPortRotation;

		// Token: 0x0400431F RID: 17183
		private Quaternion _spinStarboardRotation;

		// Token: 0x04004320 RID: 17184
		private Quaternion _spinVentralRotation;

		// Token: 0x04004321 RID: 17185
		private Quaternion _spinDorsalRotation;

		// Token: 0x04004322 RID: 17186
		private Collider rootCollider;

		// Token: 0x04004323 RID: 17187
		private List<CombatManeuver> _handledManeuvers = new List<CombatManeuver>();

		// Token: 0x04004324 RID: 17188
		public WaypointNavigationController _waypointNavigationController;

		// Token: 0x0400432C RID: 17196
		public List<int> controlGroups = new List<int>();

		// Token: 0x0400432D RID: 17197
		private bool inDefensiveManuever;

		// Token: 0x0400432E RID: 17198
		private TIDateTime nextDefensiveManueverUpdateTime;

		// Token: 0x0400432F RID: 17199
		private TIFactionState cachedFaction;

		// Token: 0x04004330 RID: 17200
		public bool AI_IsMissileBoat;

		// Token: 0x04004331 RID: 17201
		private Vector3 _cachedAccelerationVector;

		// Token: 0x04004332 RID: 17202
		private Vector3? _boundingBoxSize;

		// Token: 0x04004333 RID: 17203
		private TIDateTime lastTimeChecked = new TIDateTime();

		// Token: 0x04004334 RID: 17204
		private TIGameState killer;

		// Token: 0x04004335 RID: 17205
		private TIFactionState killerFaction;

		// Token: 0x04004336 RID: 17206
		private TIShipWeaponTemplate killerWeapon;

		// Token: 0x04004337 RID: 17207
		private bool onDestructionCompleteAlreadyCalled;
	}
}
