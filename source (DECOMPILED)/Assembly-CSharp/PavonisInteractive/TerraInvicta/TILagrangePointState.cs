using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200079F RID: 1951
	public class TILagrangePointState : TINaturalSpaceObjectState
	{
		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x0600405D RID: 16477 RVA: 0x0019F2BD File Offset: 0x0019D4BD
		public new TINavigableTemplate template
		{
			get
			{
				return this.GetMyTemplate<TINavigableTemplate>();
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600405E RID: 16478 RVA: 0x0019F2C5 File Offset: 0x0019D4C5
		public override SpaceObjectType objectType
		{
			get
			{
				return SpaceObjectType.LagrangePoint;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x0600405F RID: 16479 RVA: 0x0019F2C9 File Offset: 0x0019D4C9
		public override double mass_kg
		{
			get
			{
				return this.secondaryObject.mass_kg / 10000000.0;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06004060 RID: 16480 RVA: 0x0019F2E0 File Offset: 0x0019D4E0
		// (set) Token: 0x06004061 RID: 16481 RVA: 0x0019F2E8 File Offset: 0x0019D4E8
		public TISpaceBodyState secondaryObject { get; private set; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06004062 RID: 16482 RVA: 0x0019F2F1 File Offset: 0x0019D4F1
		public override bool isLagrangePointState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06004063 RID: 16483 RVA: 0x0019F2F4 File Offset: 0x0019D4F4
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this.secondaryObject;
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06004064 RID: 16484 RVA: 0x0019F2FC File Offset: 0x0019D4FC
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06004065 RID: 16485 RVA: 0x0019F2FF File Offset: 0x0019D4FF
		public override TILagrangePointState ref_lagrangePoint
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06004066 RID: 16486 RVA: 0x0019F302 File Offset: 0x0019D502
		public LagrangeValue lagrangeValue
		{
			get
			{
				return this.template.lagrangeValue;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06004067 RID: 16487 RVA: 0x0019F310 File Offset: 0x0019D510
		public override ulong population
		{
			get
			{
				List<TIOrbitState> orbits = this.orbits;
				int? num;
				if (orbits == null)
				{
					num = null;
				}
				else
				{
					num = new int?((from x in orbits.SelectMany<TIOrbitState, TIHabState>((TIOrbitState x) => x.stationsInOrbit)
						where !x.IsAlien()
						select x).Sum<TIHabState>((TIHabState y) => y.crew));
				}
				int? num2 = num;
				return ((num2 != null) ? new ulong?((ulong)((long)num2.GetValueOrDefault())) : null).GetValueOrDefault();
			}
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x0019F3CD File Offset: 0x0019D5CD
		public override bool Colonized()
		{
			return this.GetSunOrbitingRelatedObject.isEarth || base.Colonized();
		}

		// Token: 0x06004069 RID: 16489 RVA: 0x0019F3E4 File Offset: 0x0019D5E4
		public override bool Populous()
		{
			return this.GetSunOrbitingRelatedObject.isEarth || base.Populous();
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x0019F3FC File Offset: 0x0019D5FC
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (this.template != null)
			{
				TISpaceBodyState tispaceBodyState = GameStateManager.FindByTemplate<TISpaceBodyState>(this.template.relatedObject, true);
				if (!Error.IsNull<TISpaceBodyState>(tispaceBodyState))
				{
					base.epoch_DateTime.SetTime(tispaceBodyState.epoch_JYears);
					this.secondaryObject = tispaceBodyState;
					this.barycenter = tispaceBodyState.barycenter;
				}
			}
			base.CreateOrbitStates();
			if (this.orbits.Count == 0)
			{
				Log.Warn(this.displayName + " has no orbits around it.", Array.Empty<object>());
			}
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x0019F480 File Offset: 0x0019D680
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this._sunOrbitingRelatedObject = (TINaturalSpaceObjectState)TISpaceObjectState.GetSunOrbitingRelatedObject_static(this);
			this._orbitalPeriod_s = ((this.barycenter != null) ? (6.283185307179586 * Mathd.Sqrt(this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / (6.67384E-11 * this.barycenter.mass_kg))) : 1.0);
			if (this.orbits.Count > 0)
			{
				base.sphereOfInfluence_m = this.orbits.Where<TIOrbitState>((TIOrbitState x) => !x.isAdHocOrbit).Max<TIOrbitState>((TIOrbitState x) => x.template.SemiMajorAxis_m) * 2.0;
			}
			else
			{
				base.sphereOfInfluence_m = 500000.0;
			}
			base.localBarycenterGravity_kps2 = (float)(6.67384E-11 * this.barycenter.mass_kg / (this.semiMajorAxis_m * this.semiMajorAxis_m) / 1000.0);
			base.SetHillRadius_m();
			base.hillRadius_m = Mathd.Max(base.sphereOfInfluence_m, base.hillRadius_m / 3.0);
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x0019F5E0 File Offset: 0x0019D7E0
		public override Vector3d GetGlobalPositionAtTime(TIDateTime time)
		{
			return this.template.positionCalculator.GetPosition(this.secondaryObject, time, true).xzy;
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x0019F60D File Offset: 0x0019D80D
		public override CartesianState ToGlobalCartesianStateAtTime(TIDateTime time)
		{
			return (this.template.positionCalculator as LagrangePosition).GetCartesianState(this.secondaryObject, time);
		}
	}
}
