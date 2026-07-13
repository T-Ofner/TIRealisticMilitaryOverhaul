using System;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B4 RID: 1972
	public abstract class TISpaceObjectState : TISpaceGameState, IGameStateVisualizer
	{
		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x001BD174 File Offset: 0x001BB374
		// (set) Token: 0x0600442D RID: 17453 RVA: 0x001BD17C File Offset: 0x001BB37C
		[SerializeField]
		public TIDateTime epoch_DateTime { get; protected set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x001BD185 File Offset: 0x001BB385
		// (set) Token: 0x0600442F RID: 17455 RVA: 0x001BD18D File Offset: 0x001BB38D
		[fsIgnore]
		public SpaceObjectController controller { get; protected set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x001BD196 File Offset: 0x001BB396
		public override bool isSpaceObjectState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06004431 RID: 17457 RVA: 0x001BD199 File Offset: 0x001BB399
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x001BD19C File Offset: 0x001BB39C
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06004433 RID: 17459 RVA: 0x001BD19F File Offset: 0x001BB39F
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x001BD1A2 File Offset: 0x001BB3A2
		public TISpaceObjectTemplate template
		{
			get
			{
				return this.GetMyTemplate<TISpaceObjectTemplate>();
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06004435 RID: 17461 RVA: 0x001BD1AA File Offset: 0x001BB3AA
		public string activePlayerDisplayName
		{
			get
			{
				return this.GetDisplayName(GameControl.control.activePlayer);
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x001BD1BC File Offset: 0x001BB3BC
		public virtual string modelResource
		{
			get
			{
				return this.template.ModelResource;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06004437 RID: 17463 RVA: 0x001BD1C9 File Offset: 0x001BB3C9
		public virtual float modelScale
		{
			get
			{
				return this.template.ModelScale;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x001BD1D6 File Offset: 0x001BB3D6
		public virtual double mass_kg
		{
			get
			{
				return this.template.Mass;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06004439 RID: 17465 RVA: 0x001BD1E3 File Offset: 0x001BB3E3
		public double mass_EarthMasses
		{
			get
			{
				return this.mass_kg / 5.97219E+24;
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x001BD1F5 File Offset: 0x001BB3F5
		public double mu
		{
			get
			{
				return 6.67384E-11 * this.mass_kg;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x0600443B RID: 17467 RVA: 0x001BD207 File Offset: 0x001BB407
		public virtual SpaceObjectType objectType
		{
			get
			{
				return this.template.objectType;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x0600443C RID: 17468 RVA: 0x001BD214 File Offset: 0x001BB414
		public virtual string iconResource
		{
			get
			{
				return this.template.symbolTexture;
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x0600443D RID: 17469 RVA: 0x001BD221 File Offset: 0x001BB421
		public virtual double meanRadius_km
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x0600443E RID: 17470 RVA: 0x001BD22C File Offset: 0x001BB42C
		public virtual double meanRadius_m
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x0600443F RID: 17471 RVA: 0x001BD237 File Offset: 0x001BB437
		public virtual double semiMajorAxis_m
		{
			get
			{
				return this.template.SemiMajorAxis_m;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06004440 RID: 17472 RVA: 0x001BD244 File Offset: 0x001BB444
		public double semiMajorAxis_km
		{
			get
			{
				return this.semiMajorAxis_m / 1000.0;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06004441 RID: 17473 RVA: 0x001BD256 File Offset: 0x001BB456
		public double semiMajorAxis_AU
		{
			get
			{
				return this.semiMajorAxis_m / 149597870700.0;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06004442 RID: 17474 RVA: 0x001BD268 File Offset: 0x001BB468
		public virtual double ecc
		{
			get
			{
				return this.template.Eccentricity;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06004443 RID: 17475 RVA: 0x001BD275 File Offset: 0x001BB475
		public virtual double inclination_Rad
		{
			get
			{
				return this.template.Inclination_Rad;
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x001BD282 File Offset: 0x001BB482
		public virtual double longAscendingNode_Rad
		{
			get
			{
				return this.template.LongitudeAscendingNode_Rad;
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06004445 RID: 17477 RVA: 0x001BD28F File Offset: 0x001BB48F
		public virtual double argPeriapsis_Rad
		{
			get
			{
				return this.template.ArgumentPeriapsis_Rad;
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06004446 RID: 17478 RVA: 0x001BD29C File Offset: 0x001BB49C
		public virtual double meanAnomalyAtEpoch_Rad
		{
			get
			{
				return this.template.MeanAnomalyAtEpoch_Rad;
			}
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x001BD2A9 File Offset: 0x001BB4A9
		public double meanAnomaly_Rad(TIDateTime time)
		{
			return this.meanAnomalyAtEpoch_Rad + Mathd.Sqrt(this.barycenter.mu / (this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m)) * time.DifferenceInSeconds(this.epoch_DateTime);
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x001BD2E4 File Offset: 0x001BB4E4
		public double meanLongitudeAtTime_Rad(TIDateTime time)
		{
			return this.meanAnomaly_Rad(time) + this.longAscendingNode_Rad + this.argPeriapsis_Rad;
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06004449 RID: 17481 RVA: 0x001BD2FB File Offset: 0x001BB4FB
		public virtual double meanLongitude_Rad
		{
			get
			{
				return this.template.MeanLongitude_Rad;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x0600444A RID: 17482 RVA: 0x001BD308 File Offset: 0x001BB508
		public virtual double orbitalPeriod_s
		{
			get
			{
				if (!(this.barycenter != null))
				{
					return 1.0;
				}
				return 6.283185307179586 * Mathd.Sqrt(this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / (6.67384E-11 * this.barycenter.mass_kg));
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600444B RID: 17483 RVA: 0x001BD366 File Offset: 0x001BB566
		public double orbitalPeriod_Hours
		{
			get
			{
				return this.orbitalPeriod_s / 3600.0;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x0600444C RID: 17484 RVA: 0x001BD378 File Offset: 0x001BB578
		public double orbitalPeriod_Days
		{
			get
			{
				return this.orbitalPeriod_s / 86400.0;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x0600444D RID: 17485 RVA: 0x001BD38A File Offset: 0x001BB58A
		public double orbitalPeriod_Years
		{
			get
			{
				return this.orbitalPeriod_s / 31556924.0;
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x0600444E RID: 17486 RVA: 0x001BD39C File Offset: 0x001BB59C
		public double meanVelocity_mps
		{
			get
			{
				return 6.283185307179586 * this.semiMajorAxis_m / this.orbitalPeriod_s;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x001BD3B5 File Offset: 0x001BB5B5
		public double velocity_mps
		{
			get
			{
				return this.GetVelocityAtTime(TITimeState.Now());
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06004450 RID: 17488 RVA: 0x001BD3C2 File Offset: 0x001BB5C2
		public double apsidalPrecession_Years
		{
			get
			{
				return this.template.apsidalPrecession_Years.GetValueOrDefault();
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06004451 RID: 17489 RVA: 0x001BD3D4 File Offset: 0x001BB5D4
		public double nodalPrecession_Years
		{
			get
			{
				return this.template.nodalPrecession_Years.GetValueOrDefault();
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06004452 RID: 17490 RVA: 0x001BD3E6 File Offset: 0x001BB5E6
		public virtual double epoch_JYears
		{
			get
			{
				return this.template.Epoch_floatJYears;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x001BD3F3 File Offset: 0x001BB5F3
		public virtual Quaterniond SpatialRotation
		{
			get
			{
				return Quaterniond.identity;
			}
		}

		// Token: 0x06004454 RID: 17492 RVA: 0x001BD3FA File Offset: 0x001BB5FA
		public virtual double GetSurfaceRotation_Rad(TIDateTime time)
		{
			return 0.0;
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x001BD408 File Offset: 0x001BB608
		public float longitude
		{
			get
			{
				if (this.barycenter == null || !(this.barycenter is TISpaceBodyState))
				{
					return 0f;
				}
				TISpaceBodyState tispaceBodyState = this.barycenter as TISpaceBodyState;
				ValueTuple<Vector3, Vector3> forwardAndUp = tispaceBodyState.GetForwardAndUp(TITimeState.Now());
				Vector3 item = forwardAndUp.Item1;
				Vector3 item2 = forwardAndUp.Item2;
				return -Vector3.SignedAngle((Vector3)(this.GetGlobalPosition() - tispaceBodyState.GetGlobalPosition()).normalized, item, item2);
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06004456 RID: 17494 RVA: 0x001BD480 File Offset: 0x001BB680
		public GameObject gameObjectLink
		{
			get
			{
				if (!(this.controller != null))
				{
					return null;
				}
				return this.controller.gameObject;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06004457 RID: 17495 RVA: 0x001BD49D File Offset: 0x001BB69D
		public Vector3 DisplayPositionNow
		{
			get
			{
				return this.controller.transform.position;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06004458 RID: 17496 RVA: 0x001BD4AF File Offset: 0x001BB6AF
		public float radius_gameUnits
		{
			get
			{
				return this.controller.radius_gameUnits;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06004459 RID: 17497 RVA: 0x001BD4BC File Offset: 0x001BB6BC
		public virtual bool inEarthSystem
		{
			get
			{
				TISpaceObjectState getSunOrbitingRelatedObject = this.GetSunOrbitingRelatedObject;
				return getSunOrbitingRelatedObject != null && getSunOrbitingRelatedObject.isEarth;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x0600445A RID: 17498 RVA: 0x001BD4CF File Offset: 0x001BB6CF
		public Sprite icon
		{
			get
			{
				if (this._icon == null)
				{
					this._icon = GameControl.assetLoader.LoadAsset<Sprite>(this.iconResource);
				}
				return this._icon;
			}
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x001BD4FB File Offset: 0x001BB6FB
		public virtual Color GetSymbolColor()
		{
			return Color.clear;
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600445C RID: 17500 RVA: 0x001BD502 File Offset: 0x001BB702
		public bool isEarth
		{
			get
			{
				return GameStateManager.Earth() == this;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600445D RID: 17501 RVA: 0x001BD50F File Offset: 0x001BB70F
		public bool isLuna
		{
			get
			{
				return GameStateManager.Luna() == this;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600445E RID: 17502 RVA: 0x001BD51C File Offset: 0x001BB71C
		public bool isSun
		{
			get
			{
				return this.objectType == SpaceObjectType.Star;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x0600445F RID: 17503 RVA: 0x001BD527 File Offset: 0x001BB727
		public bool isaMoon
		{
			get
			{
				return this.objectType == SpaceObjectType.AsteroidalMoon || this.objectType == SpaceObjectType.PlanetaryMoon;
			}
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x001BD540 File Offset: 0x001BB740
		public override void InitWithTemplate(TIDataTemplate template)
		{
			base.InitWithTemplate(template);
			TISpaceObjectTemplate tispaceObjectTemplate = template as TISpaceObjectTemplate;
			if (tispaceObjectTemplate == null)
			{
				return;
			}
			this.templateName = tispaceObjectTemplate.dataName;
			this.epoch_DateTime = new TIDateTime();
			this.epoch_DateTime.SetTime(this.epoch_JYears);
			this.displayName = template.displayName;
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x001BD594 File Offset: 0x001BB794
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			foreach (TINaturalSpaceObjectState tinaturalSpaceObjectState in GameStateManager.IterateByClass<TINaturalSpaceObjectState>(true))
			{
				if (tinaturalSpaceObjectState.template != null && this.template != null && tinaturalSpaceObjectState.template.dataName == this.template.barycenterName)
				{
					this.barycenter = tinaturalSpaceObjectState;
					break;
				}
			}
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x001BD610 File Offset: 0x001BB810
		public virtual void CreateVisualizer(TIDataTemplate myTemplate)
		{
			string path = "Prefabs/SpaceObject";
			switch (this.objectType)
			{
			case SpaceObjectType.Star:
				path = "Prefabs/Star";
				break;
			case SpaceObjectType.Planet:
			case SpaceObjectType.DwarfPlanet:
			case SpaceObjectType.Asteroid:
			case SpaceObjectType.Comet:
			case SpaceObjectType.PlanetaryMoon:
			case SpaceObjectType.AsteroidalMoon:
				path = "Prefabs/SpaceBody";
				break;
			case SpaceObjectType.Fleet:
				path = "Prefabs/Fleet";
				break;
			case SpaceObjectType.LagrangePoint:
				path = "Prefabs/NavigablePoint";
				break;
			}
			Log.Time("<color=#00cc00>LoadTime:</color> TISpaceObjectState Create Visualizer " + this.templateName, delegate
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(path));
				gameObject.SetActive(false);
				this.controller = gameObject.GetComponent<SpaceObjectController>();
				gameObject.name = this.ID.ToString();
				gameObject.layer = LayerMask.NameToLayer("Solar System");
				GameControl.solarSystem.AddObject(gameObject, true);
				gameObject.SetActive(true);
				this.controller.Initialize(this);
			}, false, this.objectType == SpaceObjectType.Fleet || (this.objectType == SpaceObjectType.Planet && this.templateName == "Earth"));
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x001BD6EC File Offset: 0x001BB8EC
		public virtual CartesianState ToLocalCartesianStateAtTime(TIDateTime time)
		{
			if (this.barycenter == null)
			{
				return CartesianState.zero;
			}
			OrbitalElementsState orbitalElementsState = new OrbitalElementsState(this.longAscendingNode_Rad, this.argPeriapsis_Rad, this.inclination_Rad, this.semiMajorAxis_m, this.ecc, this.meanAnomalyAtEpoch_Rad, this.epoch_DateTime.ExportTime());
			return orbitalElementsState.ToCartesianStateAtTime(time.ExportTime(), this.barycenter.mass_kg);
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x001BD75C File Offset: 0x001BB95C
		public virtual CartesianState ToGlobalCartesianStateAtTime(TIDateTime time)
		{
			CartesianState cartesianState = this.ToLocalCartesianStateAtTime(time);
			if (this.barycenter != null)
			{
				cartesianState = cartesianState.ToGlobal(this.barycenter, time);
			}
			return cartesianState;
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x001BD78F File Offset: 0x001BB98F
		public virtual Vector3d GetGlobalPosition()
		{
			if (this.gameTime.Now != this.globalPositionTime)
			{
				return this.GetGlobalPositionAtTime(this.gameTime.currentTime);
			}
			return this.globalPosition;
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x001BD7C4 File Offset: 0x001BB9C4
		public virtual Vector3d GetGlobalPositionAtTime(TIDateTime time)
		{
			DateTime dateTime = time.ExportTime();
			if (this.globalPositionTime == dateTime)
			{
				return this.globalPosition;
			}
			this.globalPositionTime = dateTime;
			this.globalPosition = this.ToGlobalCartesianStateAtTime(time).position;
			return this.globalPosition;
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x001BD80C File Offset: 0x001BBA0C
		public Vector3d GetVelocityVectorAtTime(TIDateTime time)
		{
			return this.ToGlobalCartesianStateAtTime(time).velocity;
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x001BD81C File Offset: 0x001BBA1C
		public double GetVelocityAtTime(TIDateTime time)
		{
			return this.GetVelocityVectorAtTime(time).magnitude;
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x001BD838 File Offset: 0x001BBA38
		public virtual double GetAngularDiameter(double distanceInMeters)
		{
			return Mathd.AngularDiameterOfSphere(this.meanRadius_m, distanceInMeters);
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x001BD848 File Offset: 0x001BBA48
		public double GetAngularDiameter(Vector3d viewingPosition)
		{
			Vector3d vector3d = this.GetGlobalPosition();
			return this.GetAngularDiameter(Vector3d.Distance(in viewingPosition, in vector3d));
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x001BD86B File Offset: 0x001BBA6B
		public double GetAngularDiameter()
		{
			return this.GetAngularDiameter(CameraManager.Singleton.Position);
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x001BD880 File Offset: 0x001BBA80
		protected virtual OrbitalElementsState ToOrbitalElementsState(TIDateTime time = null)
		{
			if (time == null)
			{
				time = this.gameTime.currentTime;
			}
			double num = this.meanAnomalyAtEpoch_Rad + 6.283185307179586 * (time.DifferenceInSeconds(this.epoch_DateTime) / this.orbitalPeriod_s);
			return new OrbitalElementsState(this.longAscendingNode_Rad, this.argPeriapsis_Rad, this.inclination_Rad, this.semiMajorAxis_m, this.ecc, num, time.ExportTime());
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600446D RID: 17517 RVA: 0x001BD8F2 File Offset: 0x001BBAF2
		public double periapsis_AU
		{
			get
			{
				return this.semiMajorAxis_AU * (1.0 - this.ecc);
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x001BD90B File Offset: 0x001BBB0B
		public double apoapsis_AU
		{
			get
			{
				return this.semiMajorAxis_AU * (1.0 + this.ecc);
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x001BD924 File Offset: 0x001BBB24
		public double periapsis_km
		{
			get
			{
				return this.semiMajorAxis_km * (1.0 - this.ecc);
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06004470 RID: 17520 RVA: 0x001BD93D File Offset: 0x001BBB3D
		public double apoapsis_km
		{
			get
			{
				return this.semiMajorAxis_km * (1.0 + this.ecc);
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06004471 RID: 17521 RVA: 0x001BD956 File Offset: 0x001BBB56
		public double meanMotion_s
		{
			get
			{
				return 6.283185307179586 / this.orbitalPeriod_s;
			}
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x001BD968 File Offset: 0x001BBB68
		private DateTime TimeAtMeanAnomaly(double meanAnomaly, DateTime time)
		{
			double num = this.MeanAnomalyAtTime(time);
			double num2 = meanAnomaly - num;
			if (this.ecc < 1.0)
			{
				num2 = Mathd.ClampRadiansTwoPI(num2);
			}
			return time.AddSeconds(num2 / this.meanMotion_s);
		}

		// Token: 0x06004473 RID: 17523 RVA: 0x001BD9A8 File Offset: 0x001BBBA8
		private double MeanAnomalyAtTime(DateTime time)
		{
			double num = (time - this.epoch_DateTime.ExportTime()).TotalSeconds * this.meanMotion_s;
			double num2 = this.meanAnomalyAtEpoch_Rad + num;
			if (this.ecc < 1.0)
			{
				num2 = Mathd.ClampRadiansTwoPI(num2);
			}
			return num2;
		}

		// Token: 0x06004474 RID: 17524 RVA: 0x001BD9F8 File Offset: 0x001BBBF8
		public DateTime NextPeriapsisTime(DateTime time)
		{
			if (this.ecc < 1.0)
			{
				return this.TimeAtMeanAnomaly(0.0, time);
			}
			return time - TimeSpan.FromSeconds(this.MeanAnomalyAtTime(time) / this.meanMotion_s);
		}

		// Token: 0x06004475 RID: 17525 RVA: 0x001BDA38 File Offset: 0x001BBC38
		private double TrueToEccentric(double trueAnomaly)
		{
			double num = Mathd.Cos(trueAnomaly);
			if (this.ecc < 1.0)
			{
				double num2 = (this.ecc + num) / (1.0 + this.ecc * num);
				double num3 = Mathd.Sqrt(1.0 - num2 * num2);
				if (trueAnomaly > 3.141592653589793)
				{
					num3 *= -1.0;
				}
				return Mathd.ClampRadiansTwoPI(Mathd.Atan2(num3, num2));
			}
			double num4 = (this.ecc + num) / (1.0 + this.ecc * num);
			if (num4 < 1.0)
			{
				throw new ArgumentException("GetEccentricAnomalyAtTrueAnomaly: True anomaly of " + trueAnomaly.ToString() + " radians is not attained by orbit with eccentricity " + this.ecc.ToString());
			}
			double num5 = Mathd.ACosh(num4);
			if (trueAnomaly > 3.141592653589793)
			{
				num5 *= -1.0;
			}
			return num5;
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x001BDB24 File Offset: 0x001BBD24
		private double EccentricToMean(double E)
		{
			double ecc = this.ecc;
			if (ecc < 1.0)
			{
				return Mathd.ClampRadiansTwoPI(E - ecc * Mathd.Sin(E));
			}
			return ecc * Mathd.Sinh(E) - E;
		}

		// Token: 0x06004477 RID: 17527 RVA: 0x001BDB60 File Offset: 0x001BBD60
		public DateTime TimeOfTrueAnomaly(double trueAnomaly, DateTime time)
		{
			double num = this.TrueToEccentric(trueAnomaly);
			double num2 = this.EccentricToMean(num);
			return this.TimeAtMeanAnomaly(num2, time);
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x001BDB88 File Offset: 0x001BBD88
		public double TrueAnomalyFromVector(Vector3d v)
		{
			double num = Mathd.Sin(this.inclination_Rad);
			Vector3d vector3d = Vector3d.Normalize(new Vector3d(num * Mathd.Sin(this.longAscendingNode_Rad), -num * Mathd.Cos(this.longAscendingNode_Rad), Mathd.Cos(this.inclination_Rad)));
			Vector3d vector3d2 = Vector3d.Exclude(vector3d, v);
			OrbitalElementsState orbitalElementsState = this.ToOrbitalElementsState(this.epoch_DateTime);
			DateTime dateTime = this.NextPeriapsisTime(this.epoch_DateTime.ExportTime());
			Vector3d position = orbitalElementsState.ToCartesianStateAtTime(dateTime, this.barycenter.mass_kg).position;
			double num2 = 0.017453292519943295 * Vector3d.Angle(in position, in vector3d2);
			double num3 = 0.017453292519943295;
			Vector3d vector3d3 = Vector3d.Cross(vector3d, position);
			if (Mathd.Abs(num3 * Vector3d.Angle(in vector3d2, in vector3d3)) < 1.5707963267948966)
			{
				return num2;
			}
			return 6.283185307179586 - num2;
		}

		// Token: 0x06004479 RID: 17529 RVA: 0x001BDC68 File Offset: 0x001BBE68
		public static double TransferDistance(IMobileAsset fleet, TIGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, bool generic)
		{
			if (fleet.ref_orbit == destination.ref_orbit)
			{
				return TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(fleet, destination.ref_spaceObject);
			}
			if (destination.isOrbitState && originValue.barycenter() == destinationValue.barycenter())
			{
				return Mathd.Abs(originValue.a_m() - destinationValue.a_m());
			}
			if (generic)
			{
				return TISpaceObjectState.AverageDistanceBetweenTwoSpaceObjects_m(originValue.selfState().ref_spaceObject, destinationValue.selfState().ref_spaceObject);
			}
			return TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(fleet, destination.ref_spaceObject);
		}

		// Token: 0x0600447A RID: 17530 RVA: 0x001BDCF0 File Offset: 0x001BBEF0
		public static double MaxDistanceBetweenTwoSpaceObjects_m(TISpaceObjectState object1, TISpaceObjectState object2)
		{
			if (object2.barycenter == object1)
			{
				return object2.semiMajorAxis_m;
			}
			if (object1.barycenter == object2)
			{
				return object1.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter = object2.barycenter;
			if (((barycenter != null) ? barycenter.barycenter : null) == object1)
			{
				return object2.barycenter.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter2 = object1.barycenter;
			if (((barycenter2 != null) ? barycenter2.barycenter : null) == object2)
			{
				return object1.barycenter.semiMajorAxis_m;
			}
			TISpaceObjectState getSunOrbitingRelatedObject = object1.GetSunOrbitingRelatedObject;
			TISpaceObjectState getSunOrbitingRelatedObject2 = object2.GetSunOrbitingRelatedObject;
			if (getSunOrbitingRelatedObject == getSunOrbitingRelatedObject2)
			{
				return Mathd.Abs(object1.semiMajorAxis_m + object2.semiMajorAxis_m);
			}
			return Mathd.Abs(getSunOrbitingRelatedObject.semiMajorAxis_m + getSunOrbitingRelatedObject2.semiMajorAxis_m);
		}

		// Token: 0x0600447B RID: 17531 RVA: 0x001BDDB0 File Offset: 0x001BBFB0
		public static double MinDistanceBetweenTwoSpaceObjects_m(TISpaceObjectState object1, TISpaceObjectState object2)
		{
			if (object2.barycenter == object1)
			{
				return object2.semiMajorAxis_m;
			}
			if (object1.barycenter == object2)
			{
				return object1.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter = object2.barycenter;
			if (((barycenter != null) ? barycenter.barycenter : null) == object1)
			{
				return object2.barycenter.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter2 = object1.barycenter;
			if (((barycenter2 != null) ? barycenter2.barycenter : null) == object2)
			{
				return object1.barycenter.semiMajorAxis_m;
			}
			if (object1 == object2)
			{
				return 0.0;
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState = object1.FindCommonBarycenter(object2);
			double num = ((object1.barycenter == tinaturalSpaceObjectState) ? object1.semiMajorAxis_m : ((object1.barycenter.barycenter == tinaturalSpaceObjectState) ? object1.barycenter.semiMajorAxis_m : object1.barycenter.barycenter.semiMajorAxis_m));
			double num2 = ((object2.barycenter == tinaturalSpaceObjectState) ? object2.semiMajorAxis_m : ((object2.barycenter.barycenter == tinaturalSpaceObjectState) ? object2.barycenter.semiMajorAxis_m : object2.barycenter.barycenter.semiMajorAxis_m));
			return Mathd.Abs(num - num2);
		}

		// Token: 0x0600447C RID: 17532 RVA: 0x001BDEE2 File Offset: 0x001BC0E2
		public static double MinDistanceBetweenTwoSpaceObjects_m(TISpaceFleetState object1, TISpaceObjectState object2)
		{
			return TISpaceObjectState.MinDistanceBetweenTwoSpaceObjects_m(object1, object2);
		}

		// Token: 0x0600447D RID: 17533 RVA: 0x001BDEEC File Offset: 0x001BC0EC
		public static double MinDistanceBetweenTwoSpaceObjects_m(IMobileAsset object1, TISpaceObjectState object2)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = object1.barycenter();
			if (object1.transferAssigned)
			{
				TISpaceFleetState tispaceFleetState = object1 as TISpaceFleetState;
				if (tispaceFleetState != null && TITimeState.Now() >= tispaceFleetState.trajectory.launchTime)
				{
					tinaturalSpaceObjectState = tispaceFleetState.trajectory.commonBarycenter;
				}
			}
			if (tinaturalSpaceObjectState == object2)
			{
				return object1.a_m();
			}
			if (tinaturalSpaceObjectState.barycenter == object2)
			{
				return object1.barycenter().semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter = tinaturalSpaceObjectState.barycenter;
			if (((barycenter != null) ? barycenter.barycenter : null) == object2)
			{
				return object1.barycenterBarycenter().semiMajorAxis_m;
			}
			TINaturalSpaceObjectState tinaturalSpaceObjectState2 = tinaturalSpaceObjectState.FindCommonBarycenter(object2);
			double num = ((object2 == tinaturalSpaceObjectState2) ? 0.0 : ((object2.barycenter == tinaturalSpaceObjectState2) ? object2.semiMajorAxis_m : ((object2.barycenter.barycenter == tinaturalSpaceObjectState2) ? object2.barycenter.semiMajorAxis_m : object2.barycenter.barycenter.semiMajorAxis_m)));
			return Mathd.Abs(object1.common_a_m(tinaturalSpaceObjectState2) - num);
		}

		// Token: 0x0600447E RID: 17534 RVA: 0x001BDFF8 File Offset: 0x001BC1F8
		public static double AverageDistanceBetweenTwoSpaceObjects_m(TISpaceObjectState object1, TISpaceObjectState object2)
		{
			if (object1.isHabState && object1.ref_hab.IsBase)
			{
				object1 = object1.ref_hab.habSite.parentBody;
			}
			if (object2.isHabState && object2.ref_hab.IsBase)
			{
				object2 = object2.ref_hab.habSite.parentBody;
			}
			if (object2.barycenter == object1)
			{
				return object2.semiMajorAxis_m;
			}
			if (object1.barycenter == object2)
			{
				return object1.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter = object2.barycenter;
			if (((barycenter != null) ? barycenter.barycenter : null) == object1)
			{
				return object2.barycenter.semiMajorAxis_m;
			}
			TINaturalSpaceObjectState barycenter2 = object1.barycenter;
			if (((barycenter2 != null) ? barycenter2.barycenter : null) == object2)
			{
				return object1.barycenter.semiMajorAxis_m;
			}
			TISpaceObjectState getSunOrbitingRelatedObject = object1.GetSunOrbitingRelatedObject;
			TISpaceObjectState getSunOrbitingRelatedObject2 = object2.GetSunOrbitingRelatedObject;
			if (getSunOrbitingRelatedObject == getSunOrbitingRelatedObject2)
			{
				return (object1.semiMajorAxis_m + object2.semiMajorAxis_m + Mathd.Abs(object1.semiMajorAxis_m - object2.semiMajorAxis_m)) / 2.0;
			}
			return (getSunOrbitingRelatedObject.semiMajorAxis_m + getSunOrbitingRelatedObject2.semiMajorAxis_m + Mathd.Abs(getSunOrbitingRelatedObject.semiMajorAxis_m - getSunOrbitingRelatedObject2.semiMajorAxis_m)) / 2.0;
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x001BE135 File Offset: 0x001BC335
		public static double ExactDistanceBetweenTwoSpaceObjects_m(TISpaceFleetState object1, TISpaceObjectState object2)
		{
			return TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(object1, object2);
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x001BE140 File Offset: 0x001BC340
		public static double ExactDistanceBetweenTwoSpaceObjects_m(TISpaceObjectState object1, TISpaceObjectState object2)
		{
			TIDateTime tidateTime = TITimeState.Now();
			if (object1.isHabState && object1.ref_hab.habType == HabType.Base)
			{
				object1 = object1.ref_habSite.parentBody;
			}
			Vector3d globalPositionAtTime = object1.GetGlobalPositionAtTime(tidateTime);
			if (object2.isHabState && object2.ref_hab.habType == HabType.Base)
			{
				object2 = object2.ref_habSite.parentBody;
			}
			Vector3d globalPositionAtTime2 = object2.GetGlobalPositionAtTime(tidateTime);
			return Vector3d.Distance(in globalPositionAtTime, in globalPositionAtTime2);
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x001BE1B4 File Offset: 0x001BC3B4
		public static double ExactDistanceBetweenTwoSpaceObjects_m(IMobileAsset object1, TISpaceObjectState object2)
		{
			TIDateTime tidateTime = TITimeState.Now();
			CartesianState? cartesianState = object1.tryToGetGlobalCartesianState(tidateTime);
			Vector3d vector3d = ((cartesianState != null) ? cartesianState.GetValueOrDefault().position : default(Vector3d));
			if (object2.isHabState && object2.ref_hab.habType == HabType.Base)
			{
				object2 = object2.ref_habSite.parentBody;
			}
			Vector3d globalPositionAtTime = object2.GetGlobalPositionAtTime(tidateTime);
			return Vector3d.Distance(in vector3d, in globalPositionAtTime);
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x001BE225 File Offset: 0x001BC425
		public static TINaturalSpaceObjectState FindCommonBarycenter(TISpaceObjectState firstObject, TIGameState secondObject)
		{
			return firstObject.FindCommonBarycenter(secondObject);
		}

		// Token: 0x06004483 RID: 17539 RVA: 0x001BE230 File Offset: 0x001BC430
		public static bool IsAroundBarycenter(TISpaceObjectState firstObject, TINaturalSpaceObjectState barycenter)
		{
			if (!(((firstObject != null) ? firstObject.barycenter : null) == barycenter))
			{
				TIGameState tigameState;
				if (firstObject == null)
				{
					tigameState = null;
				}
				else
				{
					TINaturalSpaceObjectState barycenter2 = firstObject.barycenter;
					tigameState = ((barycenter2 != null) ? barycenter2.barycenter : null);
				}
				if (!(tigameState == barycenter))
				{
					TIGameState tigameState2;
					if (firstObject == null)
					{
						tigameState2 = null;
					}
					else
					{
						TINaturalSpaceObjectState barycenter3 = firstObject.barycenter;
						if (barycenter3 == null)
						{
							tigameState2 = null;
						}
						else
						{
							TINaturalSpaceObjectState barycenter4 = barycenter3.barycenter;
							tigameState2 = ((barycenter4 != null) ? barycenter4.barycenter : null);
						}
					}
					return tigameState2 == barycenter;
				}
			}
			return true;
		}

		// Token: 0x06004484 RID: 17540 RVA: 0x001BE2A0 File Offset: 0x001BC4A0
		public TINaturalSpaceObjectState FindCommonBarycenter(TIGameState secondSpaceObject)
		{
			GenericSpaceObject genericSpaceObject = new GenericSpaceObject();
			genericSpaceObject.AssignData(this);
			GenericSpaceObject genericSpaceObject2 = new GenericSpaceObject();
			genericSpaceObject2.AssignData(secondSpaceObject);
			return genericSpaceObject.FindCommonBarycenter(genericSpaceObject2);
		}

		// Token: 0x06004485 RID: 17541 RVA: 0x001BE2CC File Offset: 0x001BC4CC
		public static void FindRelevantOrbitingObjectsForTransfer(TISpaceAssetState asset, TIGameState destination, out TINaturalSpaceObjectState commonBarycenter, out ITransferTarget itt_origin, out ITransferTarget itt_destination)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = null;
			TISpaceFleetState tispaceFleetState = destination as TISpaceFleetState;
			if (tispaceFleetState != null && tispaceFleetState.transferAssigned && tispaceFleetState.trajectory.launched)
			{
				tinaturalSpaceObjectState = tispaceFleetState.trajectory.GetBarycenterAtTime(TITimeState.Now());
			}
			TIHabState tihabState = asset as TIHabState;
			if (tihabState != null && tihabState.IsBase)
			{
				itt_origin = asset.ref_naturalSpaceObject.orbits[0];
				if (tinaturalSpaceObjectState == null)
				{
					commonBarycenter = asset.ref_naturalSpaceObject.FindCommonBarycenter(destination);
				}
				else
				{
					commonBarycenter = asset.ref_naturalSpaceObject.FindCommonBarycenter(tinaturalSpaceObjectState);
				}
			}
			else
			{
				itt_origin = asset;
				if (tinaturalSpaceObjectState == null)
				{
					commonBarycenter = asset.FindCommonBarycenter(destination);
				}
				else
				{
					commonBarycenter = asset.FindCommonBarycenter(tinaturalSpaceObjectState);
				}
			}
			ITransferTarget transferTarget2;
			if (!destination.isSpaceAssetState)
			{
				ITransferTarget transferTarget = destination.ref_orbit;
				transferTarget2 = transferTarget;
			}
			else
			{
				ITransferTarget transferTarget = destination.ref_spaceAsset;
				transferTarget2 = transferTarget;
			}
			itt_destination = transferTarget2;
		}

		// Token: 0x06004486 RID: 17542 RVA: 0x001BE398 File Offset: 0x001BC598
		public static TISpaceObjectState GetSunOrbitingRelatedObject_static(TISpaceObjectState testObject)
		{
			if (testObject.isHabState && testObject.ref_hab.IsBase)
			{
				return testObject.ref_hab.habSite.parentBody.GetSunOrbitingRelatedObject;
			}
			if (testObject.barycenter == null)
			{
				return null;
			}
			if (testObject.barycenter.isSun)
			{
				return testObject;
			}
			if (testObject.barycenter.barycenter != null && testObject.barycenter.barycenter.isSun)
			{
				return testObject.barycenter;
			}
			if (testObject.barycenter.barycenter != null && testObject.barycenter.barycenter.barycenter != null && testObject.barycenter.barycenter.barycenter.isSun)
			{
				return testObject.barycenter.barycenter;
			}
			if (testObject.barycenter.barycenter != null && testObject.barycenter.barycenter.barycenter != null && testObject.barycenter.barycenter.barycenter.barycenter != null && testObject.barycenter.barycenter.barycenter.barycenter.isSun)
			{
				return testObject.barycenter.barycenter.barycenter;
			}
			return null;
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06004487 RID: 17543 RVA: 0x001BE4E0 File Offset: 0x001BC6E0
		public virtual TISpaceObjectState GetSunOrbitingRelatedObject
		{
			get
			{
				if (this.isHabState && this.ref_hab.IsBase)
				{
					return this.ref_hab.habSite.parentBody.GetSunOrbitingRelatedObject;
				}
				if (this.isSun)
				{
					return this;
				}
				if (this.barycenter == null)
				{
					return null;
				}
				if (this.barycenter.isSun)
				{
					return this;
				}
				if (this.barycenter.barycenter != null && this.barycenter.barycenter.isSun)
				{
					return this.barycenter;
				}
				if (this.barycenter.barycenter != null && this.barycenter.barycenter.barycenter != null && this.barycenter.barycenter.barycenter.isSun)
				{
					return this.barycenter.barycenter;
				}
				if (this.barycenter.barycenter != null && this.barycenter.barycenter.barycenter != null && this.barycenter.barycenter.barycenter.barycenter != null && this.barycenter.barycenter.barycenter.barycenter.isSun)
				{
					return this.barycenter.barycenter.barycenter;
				}
				return null;
			}
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x001BE634 File Offset: 0x001BC834
		public static double genericSynodicPeriod_s(TIGameState origin, TIGameState destination, out bool isRetrograde)
		{
			if (origin.ref_habSite == origin)
			{
				origin = origin.ref_habSite.parentBody;
			}
			if (destination.ref_habSite == destination)
			{
				destination = destination.ref_habSite.parentBody;
			}
			if (origin.ref_orbit == origin)
			{
				origin = origin.ref_orbit.barycenter;
			}
			if (destination.ref_orbit == destination)
			{
				destination = destination.ref_orbit.barycenter;
			}
			TISpaceObjectState tispaceObjectState = origin.ref_spaceObject.GetSunOrbitingRelatedObject;
			TISpaceObjectState tispaceObjectState2 = destination.ref_spaceObject.GetSunOrbitingRelatedObject;
			if (tispaceObjectState == tispaceObjectState2)
			{
				tispaceObjectState = origin.ref_naturalSpaceObject;
				tispaceObjectState2 = destination.ref_naturalSpaceObject;
			}
			if (tispaceObjectState == tispaceObjectState2)
			{
				isRetrograde = false;
				return 0.0;
			}
			Vector3d vector3d = Vector3d.Normalize(new Vector3d(Mathd.Sin(tispaceObjectState.inclination_Rad) * Mathd.Sin(tispaceObjectState.longAscendingNode_Rad), -Mathd.Sin(tispaceObjectState.inclination_Rad) * Mathd.Cos(tispaceObjectState.longAscendingNode_Rad), Mathd.Cos(tispaceObjectState.inclination_Rad)));
			Vector3d vector3d2 = Vector3d.Normalize(new Vector3d(Mathd.Sin(tispaceObjectState2.inclination_Rad) * Mathd.Sin(tispaceObjectState2.longAscendingNode_Rad), -Mathd.Sin(tispaceObjectState2.inclination_Rad) * Mathd.Cos(tispaceObjectState2.longAscendingNode_Rad), Mathd.Cos(tispaceObjectState2.inclination_Rad)));
			int num = ((Vector3d.Dot(in vector3d, in vector3d2) > 0.0) ? 1 : (-1));
			isRetrograde = num == -1;
			return Mathd.Abs(1.0 / (1.0 / tispaceObjectState.orbitalPeriod_s - (double)num / tispaceObjectState2.orbitalPeriod_s));
		}

		// Token: 0x06004489 RID: 17545 RVA: 0x001BE7C8 File Offset: 0x001BC9C8
		protected static double MeanLongitudeBetweenTwoSpaceObjects_deg(TINaturalSpaceObjectState origin, TINaturalSpaceObjectState destination, TIDateTime time)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = origin.FindCommonBarycenter(destination);
			if (origin == tinaturalSpaceObjectState || destination == tinaturalSpaceObjectState)
			{
				return 0.0;
			}
			if (origin.barycenter != tinaturalSpaceObjectState)
			{
				origin = origin.barycenter;
			}
			if (destination.barycenter != tinaturalSpaceObjectState)
			{
				destination = destination.barycenter;
			}
			OrbitalElementsState orbitalElementsState = origin.ToOrbitalElementsState(time);
			OrbitalElementsState orbitalElementsState2 = destination.ToOrbitalElementsState(time);
			DateTime dateTime = time.ExportTime();
			double num = orbitalElementsState.MeanLongitudeAtTime_Rad(dateTime, tinaturalSpaceObjectState.mass_kg);
			return Mathd.ClampRadiansTwoPI(orbitalElementsState2.MeanLongitudeAtTime_Rad(dateTime, tinaturalSpaceObjectState.mass_kg) - num) * 57.29577951308232;
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x001BE86C File Offset: 0x001BCA6C
		protected static double AngleBetweenTwoSpaceObjects_deg(TINaturalSpaceObjectState origin, TINaturalSpaceObjectState destination, TIDateTime time)
		{
			Vector3d globalPositionAtTime = origin.FindCommonBarycenter(destination).GetGlobalPositionAtTime(time);
			Vector3d vector3d = origin.GetGlobalPositionAtTime(time) - globalPositionAtTime;
			Vector3d vector3d2 = destination.GetGlobalPositionAtTime(time) - globalPositionAtTime;
			Vector3d vector3d3 = new Vector3d(0f, 0f, 1f);
			double num = Vector3d.SignedAngle(in vector3d, in vector3d2, in vector3d3);
			if (num < 0.0)
			{
				num += 360.0;
			}
			return num;
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x001BE8E4 File Offset: 0x001BCAE4
		protected static double HohmannTransferTime_s(TIFactionState faction, GenericSpaceObject origin, GenericSpaceObject destination)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = origin.FindCommonBarycenter(destination);
			double relevantSemimajorAxis_m = origin.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			double relevantSemimajorAxis_m2 = destination.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			double num = Mathd.Pow(relevantSemimajorAxis_m + relevantSemimajorAxis_m2, 3.0);
			double num2 = 8.0 * tinaturalSpaceObjectState.mu;
			return 3.141592653589793 * Mathd.Sqrt(num / num2);
		}

		// Token: 0x0600448C RID: 17548 RVA: 0x001BE93C File Offset: 0x001BCB3C
		public static double GetHohmannTimePenaltyFraction(TIFactionState faction, TIDateTime nextHohmann, double synodicPeriod_s, out bool penaltyFromPrior)
		{
			if (synodicPeriod_s == double.PositiveInfinity)
			{
				penaltyFromPrior = false;
				return 0.0;
			}
			double totalDays = (nextHohmann - TITimeState.Now()).TotalDays;
			TIDateTime tidateTime = new TIDateTime(nextHohmann);
			tidateTime.AddSeconds(-synodicPeriod_s);
			double totalDays2 = (TITimeState.Now() - tidateTime).TotalDays;
			float num = (float)Mathd.Min(totalDays, totalDays2);
			penaltyFromPrior = totalDays2 < totalDays;
			float num2 = (float)((double)num / (synodicPeriod_s / 86400.0));
			return (double)(num2 + TIEffectsState.SumEffectsModifiers(Context.GenericTransfer_OffDate_PCT, faction, num2, null));
		}

		// Token: 0x0600448D RID: 17549 RVA: 0x001BE9C8 File Offset: 0x001BCBC8
		public static double GenericTransferTime_s(TIFactionState faction, TIGameState origin, TIGameState destination)
		{
			GenericSpaceObject genericSpaceObject = new GenericSpaceObject();
			genericSpaceObject.AssignData(origin);
			GenericSpaceObject genericSpaceObject2 = new GenericSpaceObject();
			genericSpaceObject2.AssignData(destination);
			TINaturalSpaceObjectState tinaturalSpaceObjectState = genericSpaceObject.FindCommonBarycenter(genericSpaceObject2);
			double relevantSemimajorAxis_m = genericSpaceObject.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			double relevantSemimajorAxis_m2 = genericSpaceObject2.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			if (Mathd.Approximately(relevantSemimajorAxis_m, relevantSemimajorAxis_m2))
			{
				double num = 360.0 - TISpaceObjectState.AngleBetweenTwoSpaceObjects_deg(origin.ref_naturalSpaceObject, destination.ref_naturalSpaceObject, TITimeState.Now());
				return TISpaceObjectState.LagrangeTransferDuration_s(tinaturalSpaceObjectState, relevantSemimajorAxis_m, num);
			}
			if (origin.ref_naturalSpaceObject == destination.ref_naturalSpaceObject || origin.ref_naturalSpaceObject == tinaturalSpaceObjectState || destination.ref_naturalSpaceObject == tinaturalSpaceObjectState)
			{
				return TISpaceObjectState.HohmannTransferTime_s(faction, genericSpaceObject, genericSpaceObject2);
			}
			if (destination.isLagrangePointState && destination.ref_lagrangePoint.secondaryObject == origin && (destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L3 || destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L4 || destination.ref_lagrangePoint.lagrangeValue == LagrangeValue.L5))
			{
				return TISpaceObjectState.HohmannTransferTime_s(faction, genericSpaceObject, genericSpaceObject2);
			}
			if (origin.ref_naturalSpaceObject.barycenter != tinaturalSpaceObjectState)
			{
				origin = origin.ref_naturalSpaceObject.barycenter;
				genericSpaceObject.AssignData(origin);
			}
			if (destination.ref_naturalSpaceObject.barycenter != tinaturalSpaceObjectState)
			{
				destination = destination.ref_naturalSpaceObject.barycenter;
				genericSpaceObject2.AssignData(destination);
			}
			double num2;
			TIDateTime nextHohmannLaunchWindowDate = TINaturalSpaceObjectState.GetNextHohmannLaunchWindowDate(faction, origin.ref_naturalSpaceObject, destination.ref_naturalSpaceObject, TITimeState.Now(), out num2);
			bool flag;
			return TISpaceObjectState.HohmannTransferTime_s(faction, genericSpaceObject, genericSpaceObject2) * (1.0 + TISpaceObjectState.GetHohmannTimePenaltyFraction(faction, nextHohmannLaunchWindowDate, num2, out flag));
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x001BEB4C File Offset: 0x001BCD4C
		private static double LagrangeTransferDuration_s(TINaturalSpaceObjectState transferBarycenter, double radius_m, double angle_Deg)
		{
			double num = 6.283185307179586 * Mathd.Sqrt(radius_m * radius_m * radius_m / transferBarycenter.mu);
			int num2 = ((angle_Deg < 90.0) ? 1 : 2);
			return num * ((double)num2 - angle_Deg / 360.0);
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x001BEB94 File Offset: 0x001BCD94
		private static double GenericTransferDeltaV_mps(GenericSpaceObject origin, GenericSpaceObject destination, bool ignoreInclinationChange = false)
		{
			TINaturalSpaceObjectState tinaturalSpaceObjectState = origin.FindCommonBarycenter(destination);
			double relevantSemimajorAxis_m = origin.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			double relevantSemimajorAxis_m2 = destination.GetRelevantSemimajorAxis_m(tinaturalSpaceObjectState);
			double num6;
			double num7;
			if (Mathd.Approximately(relevantSemimajorAxis_m, relevantSemimajorAxis_m2))
			{
				double num = 360.0 - TISpaceObjectState.AngleBetweenTwoSpaceObjects_deg(origin.trueState.ref_naturalSpaceObject, destination.trueState.ref_naturalSpaceObject, TITimeState.Now());
				double num2 = TISpaceObjectState.LagrangeTransferDuration_s(tinaturalSpaceObjectState, relevantSemimajorAxis_m, num);
				double num3 = Mathd.Pow(tinaturalSpaceObjectState.mu * (num2 * num2 / 39.47841760435743), 0.3333333333333333);
				double num4 = Mathd.Sqrt(tinaturalSpaceObjectState.mu * (2.0 / relevantSemimajorAxis_m - 1.0 / num3));
				double num5 = Mathd.Sqrt(tinaturalSpaceObjectState.mu / relevantSemimajorAxis_m);
				num6 = Mathd.Abs(num4 - num5);
				num7 = num6;
			}
			else
			{
				double num8 = relevantSemimajorAxis_m + relevantSemimajorAxis_m2;
				double num9 = Mathd.Sqrt(tinaturalSpaceObjectState.mu / relevantSemimajorAxis_m);
				double num10 = Mathd.Sqrt(2.0 * relevantSemimajorAxis_m2 / num8) - 1.0;
				num6 = num9 * num10;
				double num11 = Mathd.Sqrt(tinaturalSpaceObjectState.mu / relevantSemimajorAxis_m2);
				double num12 = Mathd.Sqrt(2.0 * relevantSemimajorAxis_m / num8);
				double num13 = 1.0 - num12;
				num7 = num11 * num13;
			}
			if (!ignoreInclinationChange)
			{
				double num14 = Mathd.Abs(origin.GetRelevantInclination_Rad(tinaturalSpaceObjectState) - destination.GetRelevantInclination_Rad(tinaturalSpaceObjectState));
				double num15 = 2.0 * Mathd.Sin(num14 / 2.0) * Mathd.Min(origin.GetRelevantOrbitalVelocity_mps(tinaturalSpaceObjectState), destination.GetRelevantOrbitalVelocity_mps(tinaturalSpaceObjectState));
				return Mathd.Abs(num6 + num7) + num15;
			}
			return Mathd.Abs(num6 + num7);
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x001BED30 File Offset: 0x001BCF30
		public static double GenericTransferDeltaV_mps(TIGameState origin, TIGameState destination, bool ignoreInclinationChange = false)
		{
			GenericSpaceObject genericSpaceObject = new GenericSpaceObject();
			genericSpaceObject.AssignData(origin);
			GenericSpaceObject genericSpaceObject2 = new GenericSpaceObject();
			genericSpaceObject2.AssignData(destination);
			return TISpaceObjectState.GenericTransferDeltaV_mps(genericSpaceObject, genericSpaceObject2, ignoreInclinationChange);
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x001BED5D File Offset: 0x001BCF5D
		public static float ModifiedGenericTransferEV_kps(TIFactionState faction)
		{
			return 2.11f + TIEffectsState.SumEffectsModifiers(Context.GenericTransferEV_kps, faction, 2.11f, null);
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x001BED78 File Offset: 0x001BCF78
		public static double GenericTransferBoostFromEarthSurface(TIFactionState faction, TIGameState destination, float mass_tons)
		{
			TIOrbitState ref_orbit = destination.ref_orbit;
			if (ref_orbit != null && ref_orbit.isEarthLEO)
			{
				return (double)(mass_tons * TemplateManager.global.spaceResourceToTons);
			}
			double num = TISpaceObjectState.GenericTransferDeltaVFromEarthLEO_kps(faction, destination, destination.ref_spaceBody != null && destination.ref_spaceBody.isEarth);
			if (destination.ref_habSite != null)
			{
				num += destination.ref_habSite.DeltaVToLandFromInterface_kps(null, 9.8, true, true);
			}
			else if (destination.isSpaceBodyState && destination.ref_spaceBody.habSites.Length != 0)
			{
				num += destination.ref_spaceBody.habSites[0].DeltaVToLandFromInterface_kps(null, 9.8, true, true);
			}
			float num2 = TISpaceObjectState.ModifiedGenericTransferEV_kps(faction);
			return (double)mass_tons * Mathd.Exp(num / (double)num2) * (double)TemplateManager.global.spaceResourceToTons;
		}

		// Token: 0x06004493 RID: 17555 RVA: 0x001BEE4B File Offset: 0x001BD04B
		private static double GenericTransferDeltaVFromEarthLEO_mps(TIFactionState faction, TIGameState destination, bool ignoreInclinationChange = false)
		{
			return TISpaceObjectState.GenericTransferDeltaV_mps(GameStateManager.LEOStates()[0], destination, ignoreInclinationChange);
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x001BEE5F File Offset: 0x001BD05F
		private static double GenericTransferDeltaVFromEarthLEO_kps(TIFactionState faction, TIGameState destination, bool ignoreInclinationChange = false)
		{
			return TISpaceObjectState.GenericTransferDeltaVFromEarthLEO_mps(faction, destination, ignoreInclinationChange) / 1000.0;
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x001BEE73 File Offset: 0x001BD073
		public static float GenericTransferTime_d(TIFactionState faction, TIGameState origin, TIGameState destination)
		{
			return (float)(TISpaceObjectState.GenericTransferTime_s(faction, origin, destination) / 86400.0);
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x001BEE88 File Offset: 0x001BD088
		public static float GenericTransferTimeFromEarthsSurface_d(TIFactionState faction, TIGameState destination)
		{
			return TISpaceObjectState.GenericTransferTime_d(faction, GameStateManager.Earth(), destination);
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x001BEE98 File Offset: 0x001BD098
		public static double GenericTransferTimeFromNearestHab_d(TIFactionState faction, TIGameState destination, TISpaceObjectState.HabClassification habClassification, out TIHabState nearestHab)
		{
			TIHabState tihabState = null;
			double num = double.PositiveInfinity;
			if (destination.isHabState && (habClassification == TISpaceObjectState.HabClassification.Any || (habClassification == TISpaceObjectState.HabClassification.Shipyard && destination.ref_hab.AllowsShipConstruction(faction, false, false)) || (habClassification == TISpaceObjectState.HabClassification.Resupply && destination.ref_hab.AllowsResupply(faction, false, false))))
			{
				nearestHab = destination.ref_hab;
				return 0.0;
			}
			TISpaceObjectState tispaceObjectState = null;
			if (destination.isSpaceObjectState && destination.ref_spaceObject.barycenter == null)
			{
				Log.Error(destination.templateName + " has no barycenter", Array.Empty<object>());
				nearestHab = null;
				return num;
			}
			if (destination.isSpaceObjectState && destination.ref_spaceObject.barycenter.isSun)
			{
				tispaceObjectState = destination.ref_spaceObject;
			}
			else if (destination.isSpaceObjectState)
			{
				tispaceObjectState = destination.ref_spaceObject.barycenter;
			}
			else if (destination.isHabSiteState)
			{
				tispaceObjectState = destination.ref_habSite.parentBody;
			}
			else if (destination.isOrbitState)
			{
				tispaceObjectState = destination.ref_orbit.barycenter;
			}
			foreach (TIHabState tihabState2 in faction.habs)
			{
				bool flag = false;
				switch (habClassification)
				{
				case TISpaceObjectState.HabClassification.Any:
					flag = true;
					break;
				case TISpaceObjectState.HabClassification.Resupply:
					flag = tihabState2.AllowsResupply(faction, false, false);
					break;
				case TISpaceObjectState.HabClassification.Shipyard:
					flag = tihabState2.AllowsShipConstruction(faction, false, false);
					break;
				}
				if (flag)
				{
					double num2 = TISpaceObjectState.GenericTransferTime_s(faction, tihabState2.barycenter, tispaceObjectState);
					if (num2 < num)
					{
						tihabState = tihabState2;
						num = num2;
					}
				}
			}
			nearestHab = tihabState;
			if (!(tihabState != null))
			{
				return -1.0;
			}
			return num / 86400.0;
		}

		// Token: 0x040027FC RID: 10236
		[SerializeField]
		protected double? _rnd_rotationOffset_Deg;

		// Token: 0x040027FE RID: 10238
		[SerializeField]
		protected Vector3d globalPosition;

		// Token: 0x040027FF RID: 10239
		protected DateTime globalPositionTime = new DateTime(2000, 1, 1, 0, 0, 0);

		// Token: 0x04002801 RID: 10241
		protected GameTimeManager gameTime;

		// Token: 0x04002802 RID: 10242
		[fsIgnore]
		protected Sprite _icon;

		// Token: 0x04002803 RID: 10243
		public const string symbolResource = "ui/SpaceObjectSymbol";

		// Token: 0x04002804 RID: 10244
		public const float GenericTransferEV_kps = 2.11f;

		// Token: 0x02000F4A RID: 3914
		public enum HabClassification
		{
			// Token: 0x04005D05 RID: 23813
			Any,
			// Token: 0x04005D06 RID: 23814
			Resupply,
			// Token: 0x04005D07 RID: 23815
			Shipyard
		}
	}
}
