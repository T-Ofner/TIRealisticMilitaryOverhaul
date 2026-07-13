using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A6 RID: 1958
	public class TISpaceBodyState : TINaturalSpaceObjectState
	{
		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x001A8188 File Offset: 0x001A6388
		// (set) Token: 0x060041C6 RID: 16838 RVA: 0x001A8190 File Offset: 0x001A6390
		[fsIgnore]
		public Quaterniond currentTilt { get; private set; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x001A8199 File Offset: 0x001A6399
		public override bool isSpaceBodyState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060041C8 RID: 16840 RVA: 0x001A819C File Offset: 0x001A639C
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x001A81A0 File Offset: 0x001A63A0
		public override List<TIFactionState> ref_factions
		{
			get
			{
				if (!base.isEarth)
				{
					return this.habSites.SelectMany<TIHabSiteState, TIFactionState>((TIHabSiteState x) => x.ref_factions).Distinct<TIFactionState>().ToList<TIFactionState>();
				}
				return GameStateManager.AllFactions().ToList<TIFactionState>();
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x001A81F4 File Offset: 0x001A63F4
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x001A81F7 File Offset: 0x001A63F7
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x001A81FA File Offset: 0x001A63FA
		public override double semiMajorAxis_m
		{
			get
			{
				return this._semimajorAxis_m;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x001A8202 File Offset: 0x001A6402
		public override double ecc
		{
			get
			{
				return this._ecc;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x060041CE RID: 16846 RVA: 0x001A820A File Offset: 0x001A640A
		public override double inclination_Rad
		{
			get
			{
				return this._inclination_Rad;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x001A8212 File Offset: 0x001A6412
		public override double longAscendingNode_Rad
		{
			get
			{
				return this._longAscendingNode_Rad;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x060041D0 RID: 16848 RVA: 0x001A821A File Offset: 0x001A641A
		public override double argPeriapsis_Rad
		{
			get
			{
				return this._argPeriapsis_Rad;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x001A8222 File Offset: 0x001A6422
		public override double meanAnomalyAtEpoch_Rad
		{
			get
			{
				return this._meanAnomalyAtEpoch_Rad;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060041D2 RID: 16850 RVA: 0x001A822A File Offset: 0x001A642A
		public virtual string mapResource
		{
			get
			{
				return this.template.MapResource;
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x001A8237 File Offset: 0x001A6437
		public virtual double mapScale
		{
			get
			{
				return (double)this.template.MapScale;
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060041D4 RID: 16852 RVA: 0x001A8245 File Offset: 0x001A6445
		public new TISpaceBodyTemplate template
		{
			get
			{
				return this.GetMyTemplate<TISpaceBodyTemplate>();
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x001A824D File Offset: 0x001A644D
		public bool irradiated
		{
			get
			{
				return this.template.irradiated;
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060041D6 RID: 16854 RVA: 0x001A825A File Offset: 0x001A645A
		public float irradiatedMultiplier
		{
			get
			{
				return this.template.irradiatedMultiplier;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x060041D7 RID: 16855 RVA: 0x001A8267 File Offset: 0x001A6467
		public Atmosphere atmosphere
		{
			get
			{
				return this.template.atmosphere;
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x060041D8 RID: 16856 RVA: 0x001A8274 File Offset: 0x001A6474
		public override bool supportsAerocapture
		{
			get
			{
				return this.atmosphere >= Atmosphere.Thin;
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060041D9 RID: 16857 RVA: 0x001A8282 File Offset: 0x001A6482
		public bool restrictsOrbitalBombardment
		{
			get
			{
				return this.atmosphere >= Atmosphere.Standard;
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060041DA RID: 16858 RVA: 0x001A8290 File Offset: 0x001A6490
		public override ulong population
		{
			get
			{
				if (base.isEarth)
				{
					return (ulong)((double)GameStateManager.AllRegions().Sum<TIRegionState>((TIRegionState x) => x.populationInMillions) * 1000000.0);
				}
				TIHabSiteState[] array = this.habSites;
				int? num;
				if (array == null)
				{
					num = null;
				}
				else
				{
					num = new int?((from x in array
						select x.hab into x
						where x != null && !x.IsAlien()
						select x).Sum<TIHabState>((TIHabState y) => y.crew));
				}
				int? num2 = num;
				ulong? num3 = ((num2 != null) ? new ulong?((ulong)((long)num2.GetValueOrDefault())) : null);
				List<TIOrbitState> orbits = this.orbits;
				int? num4;
				if (orbits == null)
				{
					num4 = null;
				}
				else
				{
					num4 = new int?((from x in orbits.SelectMany<TIOrbitState, TIHabState>((TIOrbitState x) => x.stationsInOrbit)
						where !x.IsAlien()
						select x).Sum<TIHabState>((TIHabState y) => y.crew));
				}
				num2 = num4;
				ulong? num5 = num3 + ((num2 != null) ? new ulong?((ulong)((long)num2.GetValueOrDefault())) : null);
				if (num5 == null)
				{
					List<TIOrbitState> orbits2 = this.orbits;
					int? num6;
					if (orbits2 == null)
					{
						num6 = null;
					}
					else
					{
						num6 = new int?((from x in orbits2.SelectMany<TIOrbitState, TIHabState>((TIOrbitState x) => x.stationsInOrbit)
							where !x.IsAlien()
							select x).Sum<TIHabState>((TIHabState y) => y.crew));
					}
					num2 = num6;
					return ((num2 != null) ? new ulong?((ulong)((long)num2.GetValueOrDefault())) : null).GetValueOrDefault();
				}
				return num5.GetValueOrDefault();
			}
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x001A852C File Offset: 0x001A672C
		public bool innerSystemAsteroid(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.innerSystemAsteroid(false)) || (this.barycenter.isSun && base.periapsis_AU <= GameStateManager.Mars().apoapsis_AU && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x001A85A8 File Offset: 0x001A67A8
		public bool innerMainBeltAsteroid(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.innerMainBeltAsteroid(false)) || (this.barycenter.isSun && base.semiMajorAxis_AU > GameStateManager.Mars().apoapsis_AU && base.semiMajorAxis_AU < (double)TemplateManager.global.innerMiddleBeltLine && !GameStateManager.InnerSystemAsteroids(true).Contains(this) && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x001A8648 File Offset: 0x001A6848
		public bool midMainBeltAsteroid(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.midMainBeltAsteroid(false)) || (this.barycenter.isSun && base.semiMajorAxis_AU >= (double)TemplateManager.global.innerMiddleBeltLine && base.semiMajorAxis_AU < (double)TemplateManager.global.middleOuterBeltLine && !GameStateManager.InnerSystemAsteroids(true).Contains(this) && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x001A86EC File Offset: 0x001A68EC
		public bool outerMainBeltAsteroid(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.outerMainBeltAsteroid(false)) || (this.barycenter.isSun && base.semiMajorAxis_AU >= (double)TemplateManager.global.middleOuterBeltLine && base.semiMajorAxis_AU < GameStateManager.Jupiter().periapsis_AU && !GameStateManager.InnerSystemAsteroids(true).Contains(this) && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x001A878C File Offset: 0x001A698C
		public bool centaur(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.centaur(false)) || (this.barycenter.isSun && base.semiMajorAxis_AU > GameStateManager.Jupiter().periapsis_AU && base.semiMajorAxis_AU <= GameStateManager.Neptune().apoapsis_AU && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.PlanetaryMoon || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x001A8824 File Offset: 0x001A6A24
		public bool kuiperBeltObject(bool includeSatellites)
		{
			return this.barycenter != null && ((includeSatellites && this.barycenter.ref_spaceBody.kuiperBeltObject(false)) || (this.barycenter.isSun && base.semiMajorAxis_AU > GameStateManager.Neptune().apoapsis_AU && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.PlanetaryMoon || this.objectType == SpaceObjectType.Comet)));
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x001A88A9 File Offset: 0x001A6AA9
		public double circumfrence_km
		{
			get
			{
				return 6.283185307179586 * this.meanRadius_km;
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060041E2 RID: 16866 RVA: 0x001A88BB File Offset: 0x001A6ABB
		public override string modelResource
		{
			get
			{
				return this.currentModelResource;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x001A88C3 File Offset: 0x001A6AC3
		public double maxRadiusDimension_km
		{
			get
			{
				return Mathd.Max(new double[] { this.dimensionX_km, this.dimensionY_km, this.dimensionZ_km }) / 2.0;
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060041E4 RID: 16868 RVA: 0x001A88F5 File Offset: 0x001A6AF5
		public double maxRadiusDimension_m
		{
			get
			{
				return 1000.0 * this.maxRadiusDimension_km;
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x001A8907 File Offset: 0x001A6B07
		public override bool Colonized()
		{
			return this.GetSunOrbitingRelatedObject.isEarth || base.Colonized();
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x001A891E File Offset: 0x001A6B1E
		public override bool Populous()
		{
			return this.GetSunOrbitingRelatedObject.isEarth || base.Populous();
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x001A8938 File Offset: 0x001A6B38
		public override void InitWithTemplate(TIDataTemplate template)
		{
			base.InitWithTemplate(template);
			TISpaceBodyTemplate tispaceBodyTemplate = template as TISpaceBodyTemplate;
			if (tispaceBodyTemplate == null)
			{
				return;
			}
			this.templateName = tispaceBodyTemplate.dataName;
			this.currentTilt = Quaterniond.AngleAxis(this.tilt_Deg, new Vector3d(Mathd.Cos((double)this.tiltSkew_Deg * 0.017453292519943295), 0.0, Mathd.Sin((double)this.tiltSkew_Deg * 0.017453292519943295)));
			this.nations = new List<TINationState>();
			this.naturalSatellites = new List<TISpaceBodyState>();
			this.lagrangePoints = new List<TILagrangePointState>();
			this._polarRadius_m = this.GetPolarRadius_m();
			this._meanRadius_km = this.GetMeanRadius_km();
			this._meanRadius_m = this._meanRadius_km * 1000.0;
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x001A8A00 File Offset: 0x001A6C00
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			base.PostGameStateCreateInit_OnCreationOnly_1();
			base.CreateOrbitStates();
			if (this.orbits.Count == 0 && !base.isSun)
			{
				Log.Error(this.displayName + " has no orbits around it.", Array.Empty<object>());
			}
			List<TIHabSiteState> list = new List<TIHabSiteState>();
			bool flag = false;
			foreach (string text in this.template.habSites)
			{
				TIHabSiteTemplate tihabSiteTemplate = TemplateManager.Find<TIHabSiteTemplate>(text, false);
				if (tihabSiteTemplate != null)
				{
					TIHabSiteState tihabSiteState = GameStateManager.CreateNewGameState<TIHabSiteState>();
					tihabSiteState.InitWithTemplate(tihabSiteTemplate);
					if (tihabSiteTemplate.latitude == null)
					{
						flag = true;
					}
					list.Add(tihabSiteState);
				}
				else
				{
					Log.Error("Hab Site Template " + text + " not found while processing " + this.templateName, Array.Empty<object>());
				}
			}
			if (list.Count > 1 && flag)
			{
				foreach (TIHabSiteState tihabSiteState2 in list)
				{
					foreach (TIHabSiteState tihabSiteState3 in list)
					{
						if (tihabSiteState2 != tihabSiteState3 && TISpaceBodyState.<PostGameStateCreateInit_OnCreationOnly_1>g__SitesTooClose|81_0(tihabSiteState2, tihabSiteState3))
						{
							if (tihabSiteState2.latitude > tihabSiteState3.latitude)
							{
								tihabSiteState2.latitude += 10f;
							}
							else
							{
								tihabSiteState2.latitude -= 10f;
							}
						}
					}
				}
			}
			this.habSites = list.ToArray();
			if (this.habSites.Length == 0 && !base.isEarth && !base.isSun && this.atmosphere <= Atmosphere.Standard)
			{
				Log.Error(this.displayName + " has no habSites on it.", Array.Empty<object>());
			}
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x001A8C08 File Offset: 0x001A6E08
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.currentTilt = Quaterniond.AngleAxis(this.tilt_Deg, new Vector3d(Mathd.Cos((double)this.tiltSkew_Deg * 0.017453292519943295), 0.0, Mathd.Sin((double)this.tiltSkew_Deg * 0.017453292519943295)));
			this._semimajorAxis_m = this.template.SemiMajorAxis_m;
			this._orbitalPeriod_s = ((this.barycenter != null) ? (6.283185307179586 * Mathd.Sqrt(this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / (6.67384E-11 * this.barycenter.mass_kg))) : 1.0);
			this._ecc = this.template.Eccentricity;
			this._inclination_Rad = this.template.Inclination_Rad;
			this._longAscendingNode_Rad = this.template.LongitudeAscendingNode_Rad;
			this._argPeriapsis_Rad = this.template.ArgumentPeriapsis_Rad;
			this._meanAnomalyAtEpoch_Rad = this.template.MeanAnomalyAtEpoch_Rad;
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this._rotationPeriod_Hours = this.GetRotationPeriod_Hours();
			this._polarRadius_m = this.GetPolarRadius_m();
			this._meanRadius_km = this.GetMeanRadius_km();
			this._meanRadius_m = this._meanRadius_km * 1000.0;
			if (!base.isSun)
			{
				base.sphereOfInfluence_m = this.semiMajorAxis_m * Mathd.Pow(this.mass_kg / this.barycenter.mass_kg, 0.4);
				base.localBarycenterGravity_kps2 = (float)(6.67384E-11 * this.barycenter.mass_kg / (this.semiMajorAxis_m * this.semiMajorAxis_m) / 1000.0);
				base.SetHillRadius_m();
			}
			else
			{
				base.sphereOfInfluence_m = double.PositiveInfinity;
				base.hillRadius_m = double.PositiveInfinity;
			}
			this._sunOrbitingRelatedObject = (TINaturalSpaceObjectState)TISpaceObjectState.GetSunOrbitingRelatedObject_static(this);
			this.naturalSatellites = (from spaceBody in GameStateManager.IterateByClass<TISpaceBodyState>(false)
				where spaceBody.barycenter == this
				select spaceBody).ToList<TISpaceBodyState>();
			this.lagrangePoints = (from point in GameStateManager.IterateByClass<TILagrangePointState>(false)
				where point.barycenter == this
				select point).ToList<TILagrangePointState>();
			this.north_pole_localized_coordinates_offset = Quaternion.AngleAxis(0f, -Vector3.up) * Quaternion.AngleAxis(90f, -Vector3.right) * Vector3.forward * (float)this.polarRadius_m;
			if (this.solarMirrorBonus == null)
			{
				this.solarMirrorBonus = GameStateManager.AllFactions().ToDictionary<TIFactionState, TIFactionState, int>((TIFactionState x) => x, (TIFactionState x) => 0);
			}
			this.solarMultiplier = TIHabModuleState.SetLocationSolarPowerMultiplier(this);
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x001A8EF8 File Offset: 0x001A70F8
		public override void PostInitializationInit_4()
		{
			if (!base.isSun)
			{
				this.alienTerritory = this.surfaceBases.Contains(GameStateManager.AlienFaction().primaryHab) || this.barycenter.ref_spaceBody.surfaceBases.Contains(GameStateManager.AlienFaction().primaryHab);
				if (this.habSites.Length != 0)
				{
					if (this.orbits.Count<TIOrbitState>((TIOrbitState x) => x.interfaceOrbit) == 0)
					{
						Log.Error(this.displayName + "has sites but no interface orbit.", Array.Empty<object>());
					}
				}
			}
			else
			{
				this.alienTerritory = false;
			}
			this.SetModelResource();
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x001A8FB0 File Offset: 0x001A71B0
		public Vector3d NorthPolePosition(TIDateTime time)
		{
			Quaterniond spatialRotation = this.SpatialRotation;
			Quaternion quaternion = Quaternion.AngleAxis((float)this.GetSurfaceRotation_Rad(time) * 57.29578f, Vector3.up);
			Vector3 vector = (Quaternion)spatialRotation * quaternion * this.north_pole_localized_coordinates_offset;
			return this.GetGlobalPositionAtTime(time) + new Vector3d(vector.x, vector.z, vector.y);
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x001A9018 File Offset: 0x001A7218
		public ValueTuple<Vector3, Vector3> GetForwardAndUp(TIDateTime time)
		{
			Quaterniond spatialRotation = this.SpatialRotation;
			Quaternion quaternion = Quaternion.AngleAxis((float)this.GetSurfaceRotation_Rad(time) * 57.29578f, Vector3.up);
			Quaternion quaternion2 = (Quaternion)spatialRotation * quaternion;
			return new ValueTuple<Vector3, Vector3>((quaternion2 * Vector3.forward).XZY(), (quaternion2 * Vector3.up).XZY());
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060041ED RID: 16877 RVA: 0x001A9075 File Offset: 0x001A7275
		public override Quaterniond SpatialRotation
		{
			get
			{
				if (!(this.barycenter != null))
				{
					return this.currentTilt;
				}
				return this.currentTilt * this.barycenter.SpatialRotation;
			}
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x001A90A2 File Offset: 0x001A72A2
		private double GetRotationPeriod_Hours()
		{
			if (this.template.rotationPeriod_strHours == "Lock")
			{
				return base.orbitalPeriod_Hours;
			}
			return TIUtilities.GetDoubleValue(this.template.rotationPeriod_strHours);
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060041EF RID: 16879 RVA: 0x001A90D2 File Offset: 0x001A72D2
		public double rotationPeriod_Hours
		{
			get
			{
				return this._rotationPeriod_Hours;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060041F0 RID: 16880 RVA: 0x001A90DA File Offset: 0x001A72DA
		public double rotationperiod_s
		{
			get
			{
				return this._rotationPeriod_Hours * 3600.0;
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x001A90EC File Offset: 0x001A72EC
		public double oblateness
		{
			get
			{
				if (this.template.oblateness == null)
				{
					return (this.dimensionX_km - this.dimensionZ_km) / this.dimensionX_km;
				}
				return (double)this.template.oblateness.Value;
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x001A9126 File Offset: 0x001A7326
		public double polarRadius_m
		{
			get
			{
				return this._polarRadius_m;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x001A912E File Offset: 0x001A732E
		public double polarRadius_km
		{
			get
			{
				return this._polarRadius_m / 1000.0;
			}
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x001A9140 File Offset: 0x001A7340
		private double GetPolarRadius_m()
		{
			if (this.template.equatorialRadius_km != null)
			{
				return 1000.0 * (this.template.equatorialRadius_km * (1.0 - this.oblateness)).Value;
			}
			if (this.template.dimensionZ_km != null)
			{
				return 1000.0 * this.template.dimensionZ_km.Value;
			}
			return 1000.0 * this.meanRadius_km;
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x001A91F0 File Offset: 0x001A73F0
		public override double meanRadius_km
		{
			get
			{
				return this._meanRadius_km;
			}
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x001A91F8 File Offset: 0x001A73F8
		private double GetMeanRadius_km()
		{
			if (this.template.meanRadius_km != null)
			{
				return this.template.meanRadius_km.Value;
			}
			if (this.template.equatorialRadius_km != null)
			{
				double? num = 2.0 * this.template.equatorialRadius_km;
				double polarRadius_km = this.polarRadius_km;
				return ((num != null) ? new double?((num.GetValueOrDefault() + polarRadius_km) / 3.0) : null).Value;
			}
			return (this.dimensionX_km + this.dimensionY_km + this.dimensionZ_km) / 6.0;
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x001A92D0 File Offset: 0x001A74D0
		public override double meanRadius_m
		{
			get
			{
				return this._meanRadius_m;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x060041F8 RID: 16888 RVA: 0x001A92D8 File Offset: 0x001A74D8
		public double escapeVelocity_mps
		{
			get
			{
				return Mathd.Sqrt(1.334768E-10 * this.mass_kg / this.meanRadius_m);
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x001A92F6 File Offset: 0x001A74F6
		public double escapeVelocity_kps
		{
			get
			{
				return this.escapeVelocity_mps / 1000.0;
			}
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x001A9308 File Offset: 0x001A7508
		public double relativeEnergyForMining(TIFactionState faction)
		{
			double num = this.escapeVelocityforMining_kps(faction);
			double num2 = num * num / 2.0;
			double num3 = 0.0;
			TISpaceObjectState getSunOrbitingRelatedObject = this.GetSunOrbitingRelatedObject;
			if (faction != null && faction.IsAlienFaction && getSunOrbitingRelatedObject != faction.primaryHab.ref_spaceBody.GetSunOrbitingRelatedObject)
			{
				num3 = 40.0 - this.GetSunOrbitingRelatedObject.semiMajorAxis_AU;
			}
			else if (faction.IsActiveHumanFaction && !this.barycenter.isEarth)
			{
				num3 = this.GetSunOrbitingRelatedObject.semiMajorAxis_AU * 10.0;
			}
			return (num2 + num3) * 0.004999999888241291;
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x001A93AC File Offset: 0x001A75AC
		public double escapeVelocityforMining_kps(TIFactionState faction)
		{
			if (this._escapeVelocityForMining_kps == -1.0)
			{
				double num = this.escapeVelocity_mps + this.DragVelocityPenaltyToReachOrbit_kps() * 1000.0;
				if (base.isaMoon)
				{
					if ((this.barycenter.isEarth && faction.IsActiveHumanFaction) || (faction.IsAlienFaction && this.barycenter == faction.primaryHab.ref_spaceBody))
					{
						double num2 = this.barycenter.localEscapeVelocity_mps(this.semiMajorAxis_m) / 2.0;
						this._escapeVelocityForMining_kps = Mathd.Sqrt(num * num + num2 * num2) / 1000.0;
					}
					else
					{
						double num3 = this.barycenter.localEscapeVelocity_mps(this.semiMajorAxis_m);
						double num4 = this.barycenter.barycenter.localEscapeVelocity_mps(this.barycenter.semiMajorAxis_m) / 2.0;
						this._escapeVelocityForMining_kps = Mathd.Sqrt(num * num + num3 * num3 + num4 * num4) / 1000.0;
					}
				}
				else
				{
					double num5 = this.barycenter.localEscapeVelocity_mps(this.semiMajorAxis_m) / 2.0;
					this._escapeVelocityForMining_kps = Mathd.Sqrt(num * num + num5 * num5) / 1000.0;
				}
			}
			return this._escapeVelocityForMining_kps;
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x001A9500 File Offset: 0x001A7700
		public string AtmosphereIconPath()
		{
			return new StringBuilder("icons_2d/ICO_Atmo_").Append(((int)this.atmosphere).ToString()).ToString();
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x001A9530 File Offset: 0x001A7730
		public string AtmosphereDescription()
		{
			if (this.objectType == SpaceObjectType.Comet)
			{
				return Loc.T("UI.Space.Atmo_Comet", new object[] { 0.5f.ToPercent("P0") });
			}
			if (this.atmosphere == Atmosphere.Thick && this.habSites.Length == 0)
			{
				return Loc.T("UI.Space.Atmo_Thick_NoSites");
			}
			if (this.atmosphere == Atmosphere.Standard && this.habSites.Length == 0)
			{
				return Loc.T("UI.Space.Atmo_Standard_NoSites", new object[] { this.LaserEffectivenessFactorThroughAtmo().ToPercent("P0") });
			}
			return Loc.T(new StringBuilder("UI.Space.Atmo_").Append(this.atmosphere.ToString()).ToString(), new object[]
			{
				this.LaserEffectivenessFactorThroughAtmo().ToPercent("P0"),
				this.DragVelocityPenaltyToReachOrbit_kps().ToString("N2"),
				this.DragDeltaVSavingsToLand_Frac(false).ToPercent("P0"),
				this.DragDeltaVSavingsToLand_Frac(true).ToPercent("P0"),
				TIHabModuleState.AtmosphereSolarModifier(this).ToPercent("P0")
			});
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x001A9654 File Offset: 0x001A7854
		public double DragVelocityPenaltyToReachOrbit_kps()
		{
			switch (this.atmosphere)
			{
			case Atmosphere.Thin:
				return 0.05000000074505806;
			case Atmosphere.Standard:
				return 0.5;
			case Atmosphere.Thick:
				return 15.0;
			case Atmosphere.Massive:
				return 30.0;
			}
			return 0.0;
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x001A96BC File Offset: 0x001A78BC
		public double DragDeltaVSavingsToLand_Frac(bool aerodynamic)
		{
			switch (this.atmosphere)
			{
			case Atmosphere.Thin:
				return (double)(aerodynamic ? 0.325f : 0.5f);
			case Atmosphere.Standard:
				return (double)(aerodynamic ? 0.85f : 0.95f);
			case Atmosphere.Thick:
				return (double)(aerodynamic ? 0.9f : 0.95f);
			case Atmosphere.Massive:
				return (double)(aerodynamic ? 0.925f : 0.95f);
			}
			return 0.0;
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x001A9740 File Offset: 0x001A7940
		public float LaserEffectivenessFactorThroughAtmo()
		{
			switch (this.atmosphere)
			{
			case Atmosphere.Trace:
				return 0.99f;
			case Atmosphere.Thin:
				return 0.95f;
			case Atmosphere.Standard:
				return 0.8f;
			case Atmosphere.Thick:
				return 0.2f;
			case Atmosphere.Massive:
				return 0.01f;
			default:
				return 1f;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x001A9795 File Offset: 0x001A7995
		public double longestDimension_km
		{
			get
			{
				return Mathd.Max(new double[] { this.dimensionX_km, this.dimensionY_km, this.dimensionZ_km });
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06004202 RID: 16898 RVA: 0x001A97BD File Offset: 0x001A79BD
		public double longestDimension_m
		{
			get
			{
				return this.longestDimension_km * 1000.0;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x001A97D0 File Offset: 0x001A79D0
		public double dimensionX_km
		{
			get
			{
				if (this.template.dimensionX_km != null)
				{
					return this.template.dimensionX_km.Value;
				}
				if (this.template.equatorialRadius_km != null)
				{
					return this.template.equatorialRadius_km.Value * 2.0;
				}
				return this.meanRadius_km * 2.0;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x001A9840 File Offset: 0x001A7A40
		public double dimensionY_km
		{
			get
			{
				if (this.template.dimensionY_km != null)
				{
					return this.template.dimensionY_km.Value;
				}
				if (this.template.dimensionX_km != null)
				{
					return this.template.dimensionX_km.Value;
				}
				if (this.template.equatorialRadius_km != null)
				{
					return this.template.equatorialRadius_km.Value * 2.0;
				}
				return this.meanRadius_km * 2.0;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x001A98D4 File Offset: 0x001A7AD4
		public double dimensionZ_km
		{
			get
			{
				if (this.template.dimensionZ_km != null)
				{
					return this.template.dimensionZ_km.Value;
				}
				if (this.template.dimensionY_km != null)
				{
					return this.template.dimensionY_km.Value;
				}
				if (this.template.dimensionX_km != null)
				{
					return this.template.dimensionX_km.Value;
				}
				if (this.template.equatorialRadius_km != null)
				{
					return this.template.equatorialRadius_km.Value * 2.0;
				}
				return this.meanRadius_km * 2.0;
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x001A998C File Offset: 0x001A7B8C
		public double density_gcm3
		{
			get
			{
				double? density_gcm = this.template.density_gcm3;
				if (density_gcm == null)
				{
					return 2.0;
				}
				return density_gcm.GetValueOrDefault();
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x001A99BF File Offset: 0x001A7BBF
		public double surfaceGravity_mps2
		{
			get
			{
				return base.mu / (this.meanRadius_m * this.meanRadius_m);
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x001A99D5 File Offset: 0x001A7BD5
		public double surfaceGravity_g
		{
			get
			{
				return this.surfaceGravity_mps2 / 9.80665;
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x001A99E8 File Offset: 0x001A7BE8
		public double stationaryOrbitRadius_m
		{
			get
			{
				double num = Mathd.Abs(Mathd.Pow(6.67384E-11 * this.mass_kg * Mathd.Pow(this.rotationperiod_s, 2.0) / (4.0 * Mathd.Pow(3.141592653589793, 2.0)), 0.33333333333));
				if (num > this.meanRadius_m * 1.5 && num < base.hillRadius_m)
				{
					return num;
				}
				return -1.0;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x001A9A77 File Offset: 0x001A7C77
		public float tilt_Deg
		{
			get
			{
				return this.template.tilt_Deg.GetValueOrDefault();
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x001A9A89 File Offset: 0x001A7C89
		public float tiltSkew_Deg
		{
			get
			{
				return this.template.tiltSkew_Deg.GetValueOrDefault();
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x001A9A9C File Offset: 0x001A7C9C
		public float rotationOffset_Deg
		{
			get
			{
				if (this.template.rotationOffset_Deg != null)
				{
					return this.template.rotationOffset_Deg.Value;
				}
				if (this._rnd_rotationOffset_Deg != null)
				{
					return (float)this._rnd_rotationOffset_Deg.Value;
				}
				this._rnd_rotationOffset_Deg = new double?((double)TIUtilities.RandomRange(0f, 359.9999f));
				return (float)this._rnd_rotationOffset_Deg.Value;
			}
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x001A9B10 File Offset: 0x001A7D10
		public override double GetSurfaceRotation_Rad(TIDateTime time)
		{
			double num = (double)this.rotationOffset_Deg * 0.017453292519943295 / 6.283185307179586;
			return 6.283185307179586 - (num + (time - base.epoch_DateTime).TotalSeconds / this.rotationperiod_s) % 1.0 * 6.283185307179586;
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x001A9B74 File Offset: 0x001A7D74
		public override double GetAngularDiameter(double distanceInMeters)
		{
			return Mathd.AngularDiameterOfSphere(this.meanRadius_m, distanceInMeters);
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x001A9B84 File Offset: 0x001A7D84
		public void ChangeSolarMirrorBonus(int changeBy, TIFactionState faction)
		{
			if (changeBy != 0)
			{
				Dictionary<TIFactionState, int> dictionary = this.solarMirrorBonus;
				dictionary[faction] += changeBy;
				this.solarMirrorBonus[faction] = Mathf.Max(0, this.solarMirrorBonus[faction]);
				foreach (TIHabState tihabState in this.surfaceBases)
				{
					if (tihabState.faction == faction)
					{
						tihabState.UpdatePowerManagement(changeBy > 0, null, faction.player.isAI);
					}
				}
			}
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x001A9C34 File Offset: 0x001A7E34
		public void ChangePlayerTag(PlayerTag newTag)
		{
			if (newTag != this.playerTag)
			{
				this.playerTag = newTag;
				GameControl.eventManager.TriggerEvent(new SpaceBodyTagChanged(this), null, new object[] { this });
			}
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x001A9C64 File Offset: 0x001A7E64
		public string GetMiningPotentialString()
		{
			if (this.habSites.Length == 1)
			{
				return this.habSites[0].miningProfile.description;
			}
			if (base.isEarth)
			{
				return string.Empty;
			}
			if (this.habSites.Length == 0)
			{
				return Loc.T("UI.Space.NoHabs");
			}
			if (this.habSites.All<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.dataName == this.habSites[0].miningProfile.dataName))
			{
				return this.habSites[0].miningProfile.description;
			}
			return this.template.descriptor2;
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x001A9CE8 File Offset: 0x001A7EE8
		public float baseSortPosition
		{
			get
			{
				if (this.barycenter.objectType == SpaceObjectType.Star)
				{
					return (float)base.semiMajorAxis_AU;
				}
				return (float)this.barycenter.semiMajorAxis_AU + 0.001f;
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06004213 RID: 16915 RVA: 0x001A9D14 File Offset: 0x001A7F14
		public string getAsteroidResourceString
		{
			get
			{
				if (this.habSites.Length == 0)
				{
					Error.Log(this.template.displayName, Array.Empty<object>());
				}
				string text = this.habSites[0].miningProfile.modelValue.ToString("D2");
				if (text == "00")
				{
					Error.Log(this.template.displayName, Array.Empty<object>());
				}
				string text2;
				if (this.density_gcm3 <= 1.0)
				{
					text2 = "F";
				}
				else if (this.oblateness == 0.0)
				{
					text2 = "E";
				}
				else if (this.oblateness <= 0.1)
				{
					text2 = "A";
				}
				else if (this.oblateness <= 0.25)
				{
					text2 = "B";
				}
				else if (this.oblateness <= 0.4)
				{
					text2 = "D";
				}
				else
				{
					text2 = "C";
				}
				return string.Join("_", new string[] { "Asteroid", text2, text });
			}
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x001A9E24 File Offset: 0x001A8024
		public void SetModelResource()
		{
			string text = this.currentModelResource;
			if (string.IsNullOrEmpty(this.template.modelResource))
			{
				if (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.Comet)
				{
					this.currentModelResource = new StringBuilder("planets/").Append(this.getAsteroidResourceString).ToString();
				}
			}
			else
			{
				this.currentModelResource = this.template.ModelResource;
			}
			if (this.template.numAltModels > 0)
			{
				for (int i = 0; i < this.template.numAltModels; i++)
				{
					if (this.template.altModels[i].condition.PassesCondition(this))
					{
						this.currentModelResource = this.template.altModels[i].modelResource;
					}
				}
			}
			if (text != string.Empty && text != this.currentModelResource)
			{
				GameControl.eventManager.TriggerEvent(new ForceUpdateSpaceBodyModel(this), null, new object[] { this });
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06004215 RID: 16917 RVA: 0x001A9F2C File Offset: 0x001A812C
		public override string iconResource
		{
			get
			{
				if (string.IsNullOrEmpty(this.template.symbolTexture) && (this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.Comet))
				{
					return new StringBuilder("icons_2d/ICO_").Append(this.getAsteroidResourceString).ToString();
				}
				return base.iconResource;
			}
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x001A9F88 File Offset: 0x001A8188
		public SiteProfileRating GetSiteProfileRating(FactionResource resource, bool prospected)
		{
			SiteProfileRating siteProfileRating = SiteProfileRating.empty;
			if (prospected)
			{
				switch (resource)
				{
				case FactionResource.Water:
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.water_day), 0f, this.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.water_day), TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], true);
					break;
				case FactionResource.Volatiles:
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.volatiles_day), 0f, this.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.volatiles_day), TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], true);
					break;
				case FactionResource.Metals:
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.metals_day), 0f, this.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.metals_day), TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], true);
					break;
				case FactionResource.NobleMetals:
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.nobles_day), 0f, this.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.nobles_day), TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], true);
					break;
				case FactionResource.Fissiles:
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.fissiles_day), 0f, this.habSites.Min<TIHabSiteState>((TIHabSiteState x) => x.fissiles_day), TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], true);
					break;
				}
			}
			else
			{
				switch (resource)
				{
				case FactionResource.Water:
				{
					float num = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(FactionResource.Water));
					float num2 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.water_width);
					float num3 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteMinProductivity_day(resource));
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(num, num2, num3, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], false);
					break;
				}
				case FactionResource.Volatiles:
				{
					float num4 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(FactionResource.Volatiles));
					float num5 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.volatiles_width);
					float num6 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteMinProductivity_day(resource));
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(num4, num5, num6, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], false);
					break;
				}
				case FactionResource.Metals:
				{
					float num7 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(FactionResource.Metals));
					float num8 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.metals_width);
					float num9 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteMinProductivity_day(resource));
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(num7, num8, num9, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], false);
					break;
				}
				case FactionResource.NobleMetals:
				{
					float num10 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(FactionResource.NobleMetals));
					float num11 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.nobles_width);
					float num12 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteMinProductivity_day(resource));
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(num10, num11, num12, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], false);
					break;
				}
				case FactionResource.Fissiles:
				{
					float num13 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(FactionResource.Fissiles));
					float num14 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.miningProfile.fissiles_width);
					float num15 = this.habSites.Average<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteMinProductivity_day(resource));
					siteProfileRating = TIMiningProfileTemplate.GetSiteProfileRating(num13, num14, num15, TIGlobalValuesState.GlobalValues.maxGlobalExpectedHabSiteProduction_day[resource], false);
					break;
				}
				}
			}
			return siteProfileRating;
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x001AA53C File Offset: 0x001A873C
		public static string GetProfileRatingIconPath(SiteProfileRating rating, bool inline)
		{
			switch (rating)
			{
			case SiteProfileRating.empty:
				if (!inline)
				{
					return TemplateManager.global.pathResNoneIcon;
				}
				return TemplateManager.global.zeroResourcesInlineSpritePath;
			case SiteProfileRating.possible:
				if (!inline)
				{
					return TemplateManager.global.pathResPossibleIcon;
				}
				return TemplateManager.global.unknownResourcesInlineSpritePath;
			case SiteProfileRating.low:
				if (!inline)
				{
					return TemplateManager.global.pathResLowIcon;
				}
				return TemplateManager.global.level1ResourcesInlineSpritePath;
			case SiteProfileRating.medium:
				if (!inline)
				{
					return TemplateManager.global.pathResMedIcon;
				}
				return TemplateManager.global.level2ResourcesInlineSpritePath;
			case SiteProfileRating.high:
				if (!inline)
				{
					return TemplateManager.global.pathResHighIcon;
				}
				return TemplateManager.global.level3ResourcesInlineSpritePath;
			case SiteProfileRating.max:
				if (!inline)
				{
					return TemplateManager.global.pathResMaxIcon;
				}
				return TemplateManager.global.level4ResourcesInlineSpritePath;
			default:
				return string.Empty;
			}
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x001AA607 File Offset: 0x001A8807
		public string GetProfileRatingIconPath(FactionResource resource, bool inline, bool prospected)
		{
			return TISpaceBodyState.GetProfileRatingIconPath(this.GetSiteProfileRating(resource, prospected), inline);
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x001AA618 File Offset: 0x001A8818
		public string GetProfileRatingAllIconsString(bool prospected)
		{
			if (this.habSites.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(TemplateManager.global.waterInlineSpritePath).Append(this.GetProfileRatingIconPath(FactionResource.Water, true, prospected)).Append(TemplateManager.global.volatilesInlineSpritePath)
				.Append(this.GetProfileRatingIconPath(FactionResource.Volatiles, true, prospected))
				.Append(TemplateManager.global.metalsInlineSpritePath)
				.Append(this.GetProfileRatingIconPath(FactionResource.Metals, true, prospected))
				.Append(TemplateManager.global.noblesInlineSpritePath)
				.Append(this.GetProfileRatingIconPath(FactionResource.NobleMetals, true, prospected))
				.Append(TemplateManager.global.fissilesInlineSpritePath)
				.Append(this.GetProfileRatingIconPath(FactionResource.Fissiles, true, prospected));
			return stringBuilder.ToString();
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x001AA6D5 File Offset: 0x001A88D5
		public List<TIHabSiteState> occupiedHabSites
		{
			get
			{
				return this.habSites.Where<TIHabSiteState>((TIHabSiteState x) => x.hasPlannedOrOperatingBase).ToList<TIHabSiteState>();
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x0600421B RID: 16923 RVA: 0x001AA706 File Offset: 0x001A8906
		public List<TIHabSiteState> vacantHabSites
		{
			get
			{
				return this.habSites.Where<TIHabSiteState>((TIHabSiteState x) => !x.hasPlannedOrOperatingBase).ToList<TIHabSiteState>();
			}
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x001AA738 File Offset: 0x001A8938
		public TIHabSiteState GetHabSiteAtLocation(Vector2 coordinates)
		{
			for (int i = 0; i < this.habSites.Length; i++)
			{
				TIHabSiteState tihabSiteState = this.habSites[i];
				if ((float)tihabSiteState.template.x == coordinates.x && (float)tihabSiteState.template.y == coordinates.y)
				{
					return tihabSiteState;
				}
			}
			return null;
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x001AA78C File Offset: 0x001A898C
		public TIHabSiteState GetHabSiteByName(string habSiteName)
		{
			foreach (TIHabSiteState tihabSiteState in this.habSites)
			{
				if (tihabSiteState.templateName == habSiteName)
				{
					return tihabSiteState;
				}
			}
			return null;
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x001AA7C3 File Offset: 0x001A89C3
		public IEnumerable<TISpaceBodyState> AllNaturalSatellites
		{
			get
			{
				return this.naturalSatellites.SelectMany<TISpaceBodyState, TISpaceBodyState>((TISpaceBodyState x) => x.AllNaturalSatellites).Append(this);
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x0600421F RID: 16927 RVA: 0x001AA7F5 File Offset: 0x001A89F5
		public IEnumerable<TISpaceBodyState> SpaceBodiesInSystem
		{
			get
			{
				return base.ref_system.AllNaturalSatellites;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x001AA802 File Offset: 0x001A8A02
		public IEnumerable<TIOrbitState> OrbitsInSystem
		{
			get
			{
				return this.SpaceBodiesInSystem.SelectMany<TISpaceBodyState, TIOrbitState>((TISpaceBodyState x) => x.orbits);
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06004221 RID: 16929 RVA: 0x001AA82E File Offset: 0x001A8A2E
		public bool orbitsStar
		{
			get
			{
				return this.barycenter.objectType == SpaceObjectType.Star;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x001AA83E File Offset: 0x001A8A3E
		public bool canHaveMoons
		{
			get
			{
				return this.objectType == SpaceObjectType.Asteroid || this.objectType == SpaceObjectType.DwarfPlanet || this.objectType == SpaceObjectType.Planet;
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06004223 RID: 16931 RVA: 0x001AA860 File Offset: 0x001A8A60
		public List<TIHabState> surfaceBases
		{
			get
			{
				return (from x in this.habSites
					where x.hasPlannedOrOperatingBase
					select x.hab).ToList<TIHabState>();
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06004224 RID: 16932 RVA: 0x001AA8C0 File Offset: 0x001A8AC0
		public bool hasAvailableHabSites
		{
			get
			{
				return this.habSites.Any<TIHabSiteState>((TIHabSiteState x) => !x.hasPlannedOrOperatingBase);
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06004225 RID: 16933 RVA: 0x001AA8EC File Offset: 0x001A8AEC
		public List<TIOrbitState> interfaceOrbits
		{
			get
			{
				return this.orbits.Where<TIOrbitState>((TIOrbitState x) => x.interfaceOrbit).ToList<TIOrbitState>();
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06004226 RID: 16934 RVA: 0x001AA91D File Offset: 0x001A8B1D
		public override List<TIHabState> habs
		{
			get
			{
				return base.stationsInOrbit.Union<TIHabState>(this.surfaceBases).ToList<TIHabState>();
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06004227 RID: 16935 RVA: 0x001AA935 File Offset: 0x001A8B35
		public override List<TIHabState> habsInSystem
		{
			get
			{
				return this.habs.Union<TIHabState>(this.naturalSatellites.SelectMany<TISpaceBodyState, TIHabState>((TISpaceBodyState x) => x.habs)).ToList<TIHabState>();
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x001AA971 File Offset: 0x001A8B71
		public List<TIHabSiteState> habSitesInSystem
		{
			get
			{
				return this.habSites.Union<TIHabSiteState>(this.naturalSatellites.SelectMany<TISpaceBodyState, TIHabSiteState>((TISpaceBodyState x) => x.habSites)).ToList<TIHabSiteState>();
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06004229 RID: 16937 RVA: 0x001AA9AD File Offset: 0x001A8BAD
		public List<TISpaceFleetState> landedFleets
		{
			get
			{
				return this.habSites.SelectMany<TIHabSiteState, TISpaceFleetState>((TIHabSiteState x) => x.landedFleets).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600422A RID: 16938 RVA: 0x001AA9DE File Offset: 0x001A8BDE
		public List<TISpaceFleetState> landedFleetsInSystem
		{
			get
			{
				return this.landedFleets.Union<TISpaceFleetState>(this.naturalSatellites.SelectMany<TISpaceBodyState, TISpaceFleetState>((TISpaceBodyState x) => x.landedFleets)).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600422B RID: 16939 RVA: 0x001AAA1A File Offset: 0x001A8C1A
		public List<TISpaceFleetState> fleetsInOrbitInSystem
		{
			get
			{
				return base.fleetsInOrbit.Union<TISpaceFleetState>(this.naturalSatellites.SelectMany<TISpaceBodyState, TISpaceFleetState>((TISpaceBodyState x) => x.fleetsInOrbit)).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x0600422C RID: 16940 RVA: 0x001AAA56 File Offset: 0x001A8C56
		public override List<TISpaceFleetState> fleetsInSystem
		{
			get
			{
				return this.landedFleetsInSystem.Union<TISpaceFleetState>(this.fleetsInOrbitInSystem).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x0600422D RID: 16941 RVA: 0x001AAA70 File Offset: 0x001A8C70
		public List<TISpaceFleetState> fleetsInInterfaceOrbits
		{
			get
			{
				return (from x in this.interfaceOrbits.SelectMany<TIOrbitState, TISpaceFleetState>((TIOrbitState x) => x.fleetsInOrbit)
					where !x.archived && !x.inTransfer && x.barycenter == this
					select x).ToList<TISpaceFleetState>();
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x0600422E RID: 16942 RVA: 0x001AAAC0 File Offset: 0x001A8CC0
		public List<TISpaceAssetState> assetsInInterfaceOrbits
		{
			get
			{
				return this.interfaceOrbits.SelectMany<TIOrbitState, TISpaceAssetState>((TIOrbitState x) => x.assetsInOrbit).Where<TISpaceAssetState>(delegate(TISpaceAssetState x)
				{
					if (!x.archived)
					{
						TISpaceFleetState ref_fleet = x.ref_fleet;
						if (ref_fleet == null || !ref_fleet.inTransfer)
						{
							return x.barycenter == this;
						}
					}
					return false;
				}).ToList<TISpaceAssetState>();
			}
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x001AAB24 File Offset: 0x001A8D24
		[CompilerGenerated]
		internal static bool <PostGameStateCreateInit_OnCreationOnly_1>g__SitesTooClose|81_0(TIHabSiteState site1, TIHabSiteState site2)
		{
			return Mathf.Abs(site1.latitude - site2.latitude) < 10f && Mathf.Abs(site1.longitude - site2.longitude) < 10f;
		}

		// Token: 0x0400273D RID: 10045
		public List<TINationState> nations;

		// Token: 0x0400273F RID: 10047
		public TIHabSiteState[] habSites;

		// Token: 0x04002740 RID: 10048
		public string currentModelResource;

		// Token: 0x04002741 RID: 10049
		public PlayerTag playerTag;

		// Token: 0x04002742 RID: 10050
		[fsIgnore]
		public List<TISpaceBodyState> naturalSatellites;

		// Token: 0x04002743 RID: 10051
		[fsIgnore]
		public List<TILagrangePointState> lagrangePoints;

		// Token: 0x04002744 RID: 10052
		[fsIgnore]
		public bool alienTerritory;

		// Token: 0x04002745 RID: 10053
		private Vector3 north_pole_localized_coordinates_offset;

		// Token: 0x04002746 RID: 10054
		private double _semimajorAxis_m;

		// Token: 0x04002747 RID: 10055
		private double _ecc;

		// Token: 0x04002748 RID: 10056
		private double _inclination_Rad;

		// Token: 0x04002749 RID: 10057
		private double _longAscendingNode_Rad;

		// Token: 0x0400274A RID: 10058
		private double _argPeriapsis_Rad;

		// Token: 0x0400274B RID: 10059
		private double _meanAnomalyAtEpoch_Rad;

		// Token: 0x0400274C RID: 10060
		private double _rotationPeriod_Hours;

		// Token: 0x0400274D RID: 10061
		private double _meanRadius_m;

		// Token: 0x0400274E RID: 10062
		private double _meanRadius_km;

		// Token: 0x0400274F RID: 10063
		private double _polarRadius_m;

		// Token: 0x04002750 RID: 10064
		[fsIgnore]
		public float solarMultiplier;

		// Token: 0x04002751 RID: 10065
		public Dictionary<TIFactionState, int> solarMirrorBonus;

		// Token: 0x04002752 RID: 10066
		private double _escapeVelocityForMining_kps = -1.0;
	}
}
