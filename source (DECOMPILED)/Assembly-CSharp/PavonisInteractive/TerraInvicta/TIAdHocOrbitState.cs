using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000798 RID: 1944
	internal class TIAdHocOrbitState : TIOrbitState
	{
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06003E52 RID: 15954 RVA: 0x0019247D File Offset: 0x0019067D
		public override TIOrbitTemplate template
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06003E53 RID: 15955 RVA: 0x00192480 File Offset: 0x00190680
		public override double eccentricity
		{
			get
			{
				return this._eccentricity;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x00192488 File Offset: 0x00190688
		public override double inclination_Rad
		{
			get
			{
				return this._inclination_rad;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06003E55 RID: 15957 RVA: 0x00192490 File Offset: 0x00190690
		public override double longitudeAscendingNode_Rad
		{
			get
			{
				return this._longitudeAscendingNode_rad;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06003E56 RID: 15958 RVA: 0x00192498 File Offset: 0x00190698
		public override double argPeriapsis_Rad
		{
			get
			{
				return this._argumentPeriapsis_rad;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06003E57 RID: 15959 RVA: 0x001924A0 File Offset: 0x001906A0
		public override int stationCapacity
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06003E58 RID: 15960 RVA: 0x001924A3 File Offset: 0x001906A3
		public override bool isAdHocOrbit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x001924A6 File Offset: 0x001906A6
		public override bool irradiated
		{
			get
			{
				return this._irradiated;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06003E5A RID: 15962 RVA: 0x001924AE File Offset: 0x001906AE
		public override float amat_ugpy
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x001924B8 File Offset: 0x001906B8
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this._semimajorAxis_m < 0.0 || this._eccentricity < 0.0 || this._eccentricity >= 1.0)
			{
				Log.Error("Hyperbolic TIAdHocOrbitState.  Circularizing to prevent crashes.", Array.Empty<object>());
				this._eccentricity = 0.0;
				this._semimajorAxis_m = this.barycenter.meanRadius_m * 10.0;
			}
			if (double.IsNaN(this._argumentPeriapsis_rad))
			{
				Log.Error("TIAdHocOrbitState has a NaN argument of periapsis.  Setting to zero to avoid crashes.", Array.Empty<object>());
				this._argumentPeriapsis_rad = 0.0;
			}
			this.semiMajorAxis_km = this._semimajorAxis_m / 1000.0;
			this.semiMajorAxis_m = this._semimajorAxis_m;
			this.semiMajorAxis_AU = this._semimajorAxis_m / 149597870700.0;
			if (this.barycenter == null)
			{
				Log.Error(this.displayName + " has no barycenter", Array.Empty<object>());
			}
			this.assetsInOrbit.RemoveAll((TISpaceAssetState x) => x.isSpaceFleetState);
			this.assetsInOrbit.AddRange(from x in GameStateManager.IterateByClass<TISpaceFleetState>(false)
				where x.faction != null && x.ref_orbit == this
				select x);
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x0019260C File Offset: 0x0019080C
		public override void PostAllStartUpInit_5()
		{
			bool flag;
			if (!this.barycenter.ref_spaceBody.alienTerritory)
			{
				TINaturalSpaceObjectState barycenter = this.barycenter.barycenter;
				flag = barycenter != null && barycenter.ref_spaceBody.alienTerritory;
			}
			else
			{
				flag = true;
			}
			this.alienTerritory = flag;
			bool flag2;
			if (this.barycenter.isEarth)
			{
				flag2 = this._semimajorAxis_m <= this.barycenter.orbits.Where<TIOrbitState>((TIOrbitState x) => !x.isAdHocOrbit && x.isEarthLEO).Max<TIOrbitState>((TIOrbitState x) => x.semiMajorAxis_m);
			}
			else
			{
				flag2 = false;
			}
			this.isEarthLEO = flag2;
			double num = 0.0;
			foreach (TIOrbitState tiorbitState in this.barycenter.orbits.Where<TIOrbitState>((TIOrbitState x) => x.irradiated))
			{
				num = Mathd.Max(num, tiorbitState.semiMajorAxis_m);
			}
			this._irradiated = num >= this._semimajorAxis_m;
		}

		// Token: 0x06003E5D RID: 15965 RVA: 0x00192750 File Offset: 0x00190950
		private void SetRunTimeData()
		{
			this.PostGlobalGameStateCreateInit_2();
			this.PostAllStartUpInit_5();
		}

		// Token: 0x06003E5E RID: 15966 RVA: 0x00192760 File Offset: 0x00190960
		public static TIAdHocOrbitState CreateAdHocOrbitState(TINaturalSpaceObjectState barycenter, double semimajorAxis_m, double eccentricity, double inclination_Rad, double longitudeAscendingNode_Rad, double argumentPeriapsis_Rad, TISpaceFleetState foundingFleet)
		{
			TIAdHocOrbitState tiadHocOrbitState = GameStateManager.CreateNewGameState<TIAdHocOrbitState>();
			tiadHocOrbitState.barycenter = barycenter;
			tiadHocOrbitState.AssignToBarycenter();
			tiadHocOrbitState._semimajorAxis_m = semimajorAxis_m;
			tiadHocOrbitState._eccentricity = eccentricity;
			if (tiadHocOrbitState._eccentricity >= 1.0 || tiadHocOrbitState._semimajorAxis_m <= 0.0)
			{
				Debug.LogError("Creating hyperbolic ad-hoc 'orbit'.  This should have been a trajectory.");
				tiadHocOrbitState._eccentricity = 0.0;
				tiadHocOrbitState._semimajorAxis_m = barycenter.meanRadius_m * 10.0;
			}
			tiadHocOrbitState._inclination_rad = inclination_Rad;
			tiadHocOrbitState._longitudeAscendingNode_rad = longitudeAscendingNode_Rad;
			tiadHocOrbitState._argumentPeriapsis_rad = argumentPeriapsis_Rad;
			tiadHocOrbitState.interfaceOrbit = false;
			tiadHocOrbitState.assetsInOrbit = new List<TISpaceAssetState>();
			tiadHocOrbitState.SetDisplayName(Loc.T("TIOrbitTemplate.tempOrbit", new object[] { foundingFleet.GetDisplayName(GameControl.control.activePlayer) }));
			tiadHocOrbitState.SetRunTimeData();
			return tiadHocOrbitState;
		}

		// Token: 0x06003E5F RID: 15967 RVA: 0x0019283C File Offset: 0x00190A3C
		public static TIAdHocOrbitState CreateAdHocOrbitState(TINaturalSpaceObjectState barycenter, OrbitalElementsState orbitalElements, TISpaceFleetState foundingFleet)
		{
			double num = orbitalElements.semiMajorAxis_m;
			double num2 = orbitalElements.eccentricity;
			if (num2 >= 1.0 || num <= 0.0)
			{
				Debug.LogError("Creating hyperbolic ad-hoc 'orbit'.  This should have been a trajectory.");
				num2 = 0.0;
				num = barycenter.meanRadius_m * 10.0;
			}
			if (num2 < 0.0)
			{
				Debug.LogError("Creating impossible ad-hoc orbit with negative eccentricity.  Something has gone very wrong.");
				if (num > barycenter.hillRadius_m || num > 50000000000000.0 || num <= 0.0)
				{
					num = barycenter.meanRadius_m * 10.0;
				}
			}
			return TIAdHocOrbitState.CreateAdHocOrbitState(barycenter, orbitalElements.semiMajorAxis_m, orbitalElements.eccentricity, orbitalElements.inclination_Rad, orbitalElements.longAscendingNode_Rad, orbitalElements.argPeriapsis_Rad, foundingFleet);
		}

		// Token: 0x0400268F RID: 9871
		[SerializeField]
		private double _semimajorAxis_m;

		// Token: 0x04002690 RID: 9872
		[SerializeField]
		private double _eccentricity;

		// Token: 0x04002691 RID: 9873
		[SerializeField]
		private double _inclination_rad;

		// Token: 0x04002692 RID: 9874
		[SerializeField]
		private double _longitudeAscendingNode_rad;

		// Token: 0x04002693 RID: 9875
		[SerializeField]
		private double _argumentPeriapsis_rad;

		// Token: 0x04002694 RID: 9876
		[SerializeField]
		private bool _irradiated;
	}
}
