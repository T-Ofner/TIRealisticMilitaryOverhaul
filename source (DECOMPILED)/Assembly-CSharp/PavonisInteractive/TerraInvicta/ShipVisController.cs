using System;
using System.Collections;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000584 RID: 1412
	public class ShipVisController : MonoBehaviour
	{
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x000CB7F0 File Offset: 0x000C99F0
		// (set) Token: 0x06002583 RID: 9603 RVA: 0x000CB7F8 File Offset: 0x000C99F8
		public ShipUIController UIController { get; private set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x000CB801 File Offset: 0x000C9A01
		// (set) Token: 0x06002585 RID: 9605 RVA: 0x000CB809 File Offset: 0x000C9A09
		public bool UIVisualizationOnly { get; private set; }

		// Token: 0x06002586 RID: 9606 RVA: 0x000CB814 File Offset: 0x000C9A14
		public void InitializeModelOnly(TISpaceShipTemplate shipTemplate)
		{
			this.shipState = null;
			this.fleetVisController = null;
			this.modelLink = GameControl.assetLoader.InstantiatePrefab(shipTemplate.hullTemplate.modelResource[shipTemplate.hullAppearanceIndex], base.transform);
			this.ModelController = this.modelLink.GetComponent<ShipModelController>();
			this.ModelController.BuildShip(this, shipTemplate, null, false);
			if (this.ModelController != null && this.ModelController.selectionAnimObject != null)
			{
				this.ModelController.selectionAnimObject.SetActive(false);
			}
			if (this.ModelController != null && this.ModelController.groupSelectionAnimObject != null)
			{
				this.ModelController.groupSelectionAnimObject.SetActive(false);
			}
			if (this.ModelController != null && this.ModelController.padlockIconObject != null)
			{
				this.ModelController.padlockIconObject.SetActive(false);
			}
			BoxCollider[] componentsInChildren = base.GetComponentsInChildren<BoxCollider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			CapsuleCollider[] componentsInChildren2 = base.GetComponentsInChildren<CapsuleCollider>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].enabled = false;
			}
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x000CB94C File Offset: 0x000C9B4C
		public void InitializeShipVisualizer(TISpaceShipTemplate shipTemplate, TISpaceShipState ship, FleetVisController fleetVisController, StrategyShipController strategyShipController, bool fullVersion)
		{
			this.shipState = ship;
			this.fleetVisController = fleetVisController;
			this.strategyShipController = strategyShipController;
			base.name = this.shipState.ID.ToString();
			this.modelLink = GameControl.assetLoader.InstantiatePrefab(shipTemplate.hullTemplate.modelResource[shipTemplate.hullAppearanceIndex], base.transform);
			this.modelLink.SetActive(false);
			this.ModelController = this.modelLink.GetComponent<ShipModelController>();
			this.ModelController.BuildShip(this, shipTemplate, this.shipState, false);
			if (this.shipState.radiators != null)
			{
				this.ModelController.SetRadiatorEmissiveKelvinRange(295.0, (double)this.shipState.radiators.operatingTemp_K);
			}
			if (fullVersion)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>("ui_spaceCombat/Ship UI Object"), base.transform);
				gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
				this.UIController = gameObject.GetComponent<ShipUIController>();
				this.UIController.Initialize(this);
				this.UIVisualizationOnly = false;
				GameControl.eventManager.AddListener<ShipEntersCombat>(new EventManager.EventDelegate<ShipEntersCombat>(this.EnterCombat), this.shipState.ID.ToString(), this.shipState, true, false);
				GameControl.eventManager.AddListener<ShipLeavesCombat>(new EventManager.EventDelegate<ShipLeavesCombat>(this.PostCombat), this.shipState.ID.ToString(), this.shipState, false, false);
			}
			else
			{
				this.SetAsUIVisualization(this.shipState, false);
			}
			if (fleetVisController != null)
			{
				base.transform.localPosition = ((this.shipState.fleet.formation.pattern == null) ? ((Vector3)this.shipState.defaultPositionOnCreation) : ((Vector3)this.shipState.fleetFormationOffset));
			}
			if (this.ModelController != null && this.ModelController.selectionAnimObject != null)
			{
				this.ModelController.selectionAnimObject.SetActive(false);
			}
			if (this.ModelController != null && this.ModelController.groupSelectionAnimObject != null)
			{
				this.ModelController.groupSelectionAnimObject.SetActive(false);
			}
			if (this.ModelController != null && this.ModelController.padlockIconObject != null)
			{
				this.ModelController.padlockIconObject.SetActive(false);
			}
			this.modelLink.SetActive(true);
			if (this.shipState.thrustersActive)
			{
				this.ModelController.ActivateThrusters(false);
			}
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000CBC04 File Offset: 0x000C9E04
		public void SetAsUIVisualization(TISpaceShipState shipState, bool copiedFleet)
		{
			this.UIVisualizationOnly = true;
			if (shipState != null)
			{
				if (copiedFleet)
				{
					this.shipState = shipState;
					base.name += " UI Clone";
					this.ModelController.SetShipCopy(shipState);
					this.ModelController.name = this.ModelController.name + " UI Clone";
					this.ModelController.SetRadiators(shipState.template);
					this.modelLink = this.ModelController.gameObject;
					this.UIController = base.GetComponentInChildren<ShipUIController>();
					foreach (ShipWeaponVisController shipWeaponVisController in this.ModelController.allWeaponControllers)
					{
						if (shipWeaponVisController.weaponExplosionInstance != null)
						{
							global::UnityEngine.Object.Destroy(shipWeaponVisController.weaponExplosionInstance);
						}
					}
					this.UIController.gameObject.SetActive(false);
				}
				Collider[] componentsInChildren = base.transform.GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
				this.ModelController.allWeaponControllers.ForEach(delegate(ShipWeaponVisController x)
				{
					x.enabled = false;
				});
			}
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000CBD64 File Offset: 0x000C9F64
		public void DisableAllThrusterFX()
		{
			this.ModelController.DeactivateAllVectorThrusters();
			this.ModelController.DeactivateThrusters();
			this.ModelController.DisableRadiatorEmissives();
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x000CBD87 File Offset: 0x000C9F87
		private void EnterCombat(ShipEntersCombat e)
		{
			this.DisableAllThrusterFX();
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000CBD90 File Offset: 0x000C9F90
		private void PostCombat(ShipLeavesCombat e)
		{
			this.shipState.DeactivateThrusters();
			this.ModelController.ResetRadiatorEmissives();
			this.ModelController.StopSelectionAnimation();
			this.ModelController.StopGroupSelectionAnimation();
			if (this.UIController != null)
			{
				this.UIController.TurnOffRangeVisuals();
			}
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000CBDE2 File Offset: 0x000C9FE2
		public IEnumerator FireRandomRCSFX()
		{
			WaitForSeconds waitForSeconds = new WaitForSeconds(0.05f + TIUtilities.RandomFloatValue() / 10f);
			ParticleSystem FX = this.ModelController.ActivateRandomThruster();
			yield return waitForSeconds;
			FX.Stop();
			yield break;
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000CBDF4 File Offset: 0x000C9FF4
		private void Update()
		{
			if (this.ModelController != null && this.shipState != null)
			{
				if (this.shipState.cooling && this.ModelController.RadiatorsExtended && (this.shipState.accumulatedHeat_GJ > 0f || (this.shipState.thrustersActive && !this.shipState.drive.openCycleCooling) || this.shipState.generatorWorking))
				{
					this.ModelController.EnableRadiatorEmissives();
				}
				else
				{
					this.ModelController.DisableRadiatorEmissives();
				}
				if (!this.UIVisualizationOnly && !this.shipState.thrustersActive && this.shipState.fleet != null && !this.shipState.fleet.dockedOrLanded && !World.Active.GetExistingManager<GameTimeManager>().Paused && !TIGlobalValuesState.isSpaceCombatEnabled && !this.shipState.inManeuver && !this.shipState.IsAlien() && TIUtilities.RandomFloatValue() < 0.01f)
				{
					base.StartCoroutine(this.FireRandomRCSFX());
				}
			}
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000CBF18 File Offset: 0x000CA118
		private void OnDestroy()
		{
			if (!this.UIVisualizationOnly)
			{
				GameControl.eventManager.RemoveListener<ShipEntersCombat>(new EventManager.EventDelegate<ShipEntersCombat>(this.EnterCombat), null);
				GameControl.eventManager.RemoveListener<ShipLeavesCombat>(new EventManager.EventDelegate<ShipLeavesCombat>(this.PostCombat), null);
			}
		}

		// Token: 0x04001BBD RID: 7101
		[HideInInspector]
		public ShipModelController ModelController;

		// Token: 0x04001BBE RID: 7102
		public TISpaceShipState shipState;

		// Token: 0x04001BBF RID: 7103
		public FleetVisController fleetVisController;

		// Token: 0x04001BC0 RID: 7104
		public StrategyShipController strategyShipController;

		// Token: 0x04001BC1 RID: 7105
		private GameObject modelLink;
	}
}
