using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using UnityEngine;

// Token: 0x02000031 RID: 49
public class BeamWeaponController : MonoBehaviour
{
	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060001DD RID: 477 RVA: 0x0000F4A2 File Offset: 0x0000D6A2
	private float maxLength
	{
		get
		{
			return 100f;
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001DE RID: 478 RVA: 0x0000F4A9 File Offset: 0x0000D6A9
	private bool hasTarget
	{
		get
		{
			return this.targetCombatant != null || this.targetProjectile != null || this.strategyLayerTarget != null;
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
	public void Initialize(IDamageable target)
	{
		this._collisionMask = LayerMask.NameToLayer("HurtBox");
		this.beamEffectController = base.GetComponent<BeamEffectController>();
		this.target = target;
		this.targetCombatant = target as CombatantController;
		this.targetProjectile = target as ProjectileController;
		this.initialized = true;
		this.beamEffectController.SetBeamPoints(base.transform.position, base.transform.position);
		this.UpdateVisualization();
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000F554 File Offset: 0x0000D754
	public void Initialize(TIGameState shooter, TIGameState stratLayerTarget, TIDateTime time, int mask)
	{
		this._collisionMask = mask;
		this.beamEffectController = base.GetComponent<BeamEffectController>();
		this.targetCombatant = null;
		this.targetProjectile = null;
		this.strategyLayerTarget = stratLayerTarget;
		this.initialized = true;
		base.transform.localScale /= 20f;
		this.shooter = shooter;
		this.beamEffectController.SetBeamPoints(base.transform.position, base.transform.position);
		this.shotTime = time;
		this.UpdateVisualization();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000F5E6 File Offset: 0x0000D7E6
	public void OnEnable()
	{
		if (this.beamEffectController != null)
		{
			this.beamEffectController.enabled = true;
		}
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000F602 File Offset: 0x0000D802
	public void OnDisable()
	{
		if (this.beamEffectController != null)
		{
			this.beamEffectController.enabled = false;
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000F61E File Offset: 0x0000D81E
	private void LateUpdate()
	{
		this.UpdateVisualization();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000F628 File Offset: 0x0000D828
	private void UpdateVisualization()
	{
		if (!this.hasTarget || this.beamEffectController == null)
		{
			return;
		}
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = base.transform.position;
		Vector3 vector3 = this.beamEffectController.EndPoint;
		if (!TIGlobalValuesState.isSpaceCombatEnabled)
		{
			if (!TIGameState.Valid(this.strategyLayerTarget) || !TIGameState.Valid(this.shooter))
			{
				this.DisableLaser();
				return;
			}
			TIDateTime tidateTime = TITimeState.Now();
			if (this.strategyLayerTarget.ref_habSite != null && !this.strategyLayerTarget.isSpaceShipState)
			{
				vector2 = this.shooter.ref_fleet.controller.transform.position;
				vector3 = this.strategyLayerTarget.ref_habSite.GetController().transform.position;
			}
			else if (this.strategyLayerTarget.ref_region != null && !this.strategyLayerTarget.isSpaceShipState)
			{
				vector2 = this.shooter.ref_fleet.controller.transform.position;
				vector3 = CameraManager.Singleton.ScaledPosition_DoNotTouchCache(this.strategyLayerTarget.ref_region.GetGlobalPosition(tidateTime));
			}
			else if (this.strategyLayerTarget.isSpaceShipState)
			{
				if (!TIGameState.Valid(this.strategyLayerTarget.ref_fleet))
				{
					this.DisableLaser();
					return;
				}
				if (this.shooter.ref_region != null)
				{
					vector2 = CameraManager.Singleton.ScaledPosition_DoNotTouchCache(this.shooter.ref_region.GetGlobalPosition(tidateTime));
				}
				else
				{
					vector2 = this.shooter.ref_habSite.GetController().transform.position;
				}
				vector3 = this.strategyLayerTarget.ref_fleet.controller.transform.position;
			}
			else if (this.strategyLayerTarget.ref_spaceObject != null)
			{
				vector3 = this.strategyLayerTarget.ref_spaceObject.controller.transform.position;
			}
		}
		else
		{
			if (this.targetCombatant != null)
			{
				vector3 = this.target.position;
			}
			if (this.target != null)
			{
				RaycastHit[] array = (from x in Physics.RaycastAll(base.transform.position, this.target.position - base.transform.position, this.maxLength, ~this._collisionMask)
					where x.collider.gameObject.layer == this._collisionMask
					select x).ToArray<RaycastHit>();
				if (this.targetCombatant != null)
				{
					array = array.Where<RaycastHit>((RaycastHit x) => x.collider.GetComponentInParent<CombatantController>() == this.targetCombatant).ToArray<RaycastHit>();
				}
				else if (this.targetProjectile != null)
				{
					array = array.Where<RaycastHit>((RaycastHit x) => x.collider.GetComponentInParent<ProjectileController>() == this.targetProjectile).ToArray<RaycastHit>();
				}
				else
				{
					array = array.Where<RaycastHit>((RaycastHit x) => x.collider.GetComponentInParent<SpaceBodyController>()).ToArray<RaycastHit>();
				}
				if (array.Length != 0)
				{
					RaycastHit raycastHit = array[0];
					vector3 = raycastHit.point;
					vector = this.target.position - raycastHit.point;
				}
				else if (this.targetProjectile != null)
				{
					IDamageable damageable = this.target;
					vector3 = ((damageable != null) ? damageable.position : this.target.position);
				}
				else
				{
					IDamageable damageable2 = this.target;
					vector3 = ((damageable2 != null) ? damageable2.position : this.target.position) + vector;
				}
			}
		}
		this.beamEffectController.enabled = true;
		this.beamEffectController.SetBeamPoints(vector2, vector3);
		if (this.strategyLayerTarget != null && !this.strategyLayerTarget.deleted && this.strategyLayerTarget.ref_spaceBody != null)
		{
			this.beamEffectController.hitParticleMaxScale = 4.5f * (float)this.strategyLayerTarget.ref_spaceBody.GetAngularDiameter() / CameraManager.Singleton.unityCamera.fieldOfView / vector3.magnitude;
			if (this.strategyLayerTarget.isSpaceShipState)
			{
				this.beamEffectController.hitParticleMaxScale *= 40f;
			}
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000FA4E File Offset: 0x0000DC4E
	public void DisableLaser()
	{
		if (this != null)
		{
			base.enabled = false;
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000FA60 File Offset: 0x0000DC60
	public void EnableLaser()
	{
		base.enabled = true;
	}

	// Token: 0x040001F6 RID: 502
	public static float beamScaling = 0.015f;

	// Token: 0x040001F7 RID: 503
	private BeamEffectController beamEffectController;

	// Token: 0x040001F8 RID: 504
	private bool initialized;

	// Token: 0x040001F9 RID: 505
	private LayerMask _collisionMask;

	// Token: 0x040001FA RID: 506
	private TIGameState shooter;

	// Token: 0x040001FB RID: 507
	public IDamageable target;

	// Token: 0x040001FC RID: 508
	private CombatantController targetCombatant;

	// Token: 0x040001FD RID: 509
	private ProjectileController targetProjectile;

	// Token: 0x040001FE RID: 510
	private TIGameState strategyLayerTarget;

	// Token: 0x040001FF RID: 511
	private TIDateTime shotTime;
}
