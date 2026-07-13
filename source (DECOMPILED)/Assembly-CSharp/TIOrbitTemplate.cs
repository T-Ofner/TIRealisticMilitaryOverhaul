using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000378 RID: 888
public class TIOrbitTemplate : TIDataTemplate
{
	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00053308 File Offset: 0x00051508
	public double Eccentricity
	{
		get
		{
			double? num = this.eccentricity;
			if (num == null)
			{
				return double.Epsilon;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000FFD RID: 4093 RVA: 0x00053336 File Offset: 0x00051536
	public double Inclination_Rad
	{
		get
		{
			return this.inclination_Deg.GetValueOrDefault() * 0.017453292519943295;
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0005334D File Offset: 0x0005154D
	public double LongitudeAscendingNode_Rad
	{
		get
		{
			return this.longAscendingNode_Deg * 0.017453292519943295;
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0005335F File Offset: 0x0005155F
	public double ArgPeriapsis_Rad
	{
		get
		{
			return this.argPeriapsis_Deg * 0.017453292519943295;
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06001000 RID: 4096 RVA: 0x00053371 File Offset: 0x00051571
	public double LongitudePeriapsis
	{
		get
		{
			return this.ArgPeriapsis_Rad + this.LongitudeAscendingNode_Rad;
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06001001 RID: 4097 RVA: 0x00053380 File Offset: 0x00051580
	public bool irradiated
	{
		get
		{
			return this.irradiatedMultiplier > 1f;
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06001002 RID: 4098 RVA: 0x0005338F File Offset: 0x0005158F
	public TINaturalSpaceObjectTemplate barycenterTemplate
	{
		get
		{
			return TemplateManager.Find<TINaturalSpaceObjectTemplate>(this.barycenterName, true);
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06001003 RID: 4099 RVA: 0x0005339D File Offset: 0x0005159D
	public TINaturalSpaceObjectState barycenter
	{
		get
		{
			return GameStateManager.FindByTemplate<TINaturalSpaceObjectState>(this.barycenterName, true);
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06001004 RID: 4100 RVA: 0x000533AB File Offset: 0x000515AB
	public float randomSemiMajorAxisRangeValue_km
	{
		get
		{
			return TIUtilities.RandomRange(-this.semiMajorAxisRange_km, this.semiMajorAxisRange_km);
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06001005 RID: 4101 RVA: 0x000533BF File Offset: 0x000515BF
	public float randomInclinationRangeValue_Deg
	{
		get
		{
			return TIUtilities.RandomRange(0f, Mathf.Clamp(this.inclinationRange_Deg, 0f, 90f));
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06001006 RID: 4102 RVA: 0x000533E0 File Offset: 0x000515E0
	public double randomAnomaly_Rad
	{
		get
		{
			return (double)TIUtilities.RandomRange(0f, 360f) * 0.017453292519943295;
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x000533FC File Offset: 0x000515FC
	public override TIGameState CreateGameState()
	{
		base.CreateGameState();
		return GameStateManager.CreateNewGameState<TIOrbitState>();
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06001008 RID: 4104 RVA: 0x0005340C File Offset: 0x0005160C
	public double SemiMajorAxis_m
	{
		get
		{
			if (this._semimajorAxis_m > 0.0)
			{
				return this._semimajorAxis_m;
			}
			double num = 0.0;
			TISpaceBodyState tispaceBodyState = this.barycenter as TISpaceBodyState;
			double num2 = ((tispaceBodyState != null) ? (tispaceBodyState.maxRadiusDimension_m + 10000.0) : (this.barycenter.meanRadius_m + 1000000.0));
			if (this.semiMajorAxis_km != null)
			{
				num = this.semiMajorAxis_km.Value * 1000.0;
			}
			else if (this.altitude_km != null)
			{
				num = (this.barycenter.meanRadius_km + this.altitude_km.Value) * 1000.0;
			}
			else if (this.semiMajorAxis_AU != null)
			{
				num = this.semiMajorAxis_AU.Value * 149597870700.0;
			}
			else if (this.synch)
			{
				if (tispaceBodyState != null)
				{
					num = tispaceBodyState.stationaryOrbitRadius_m;
				}
				else
				{
					num = num2;
				}
			}
			else if (this.radialOrbit)
			{
				if (tispaceBodyState != null)
				{
					num = tispaceBodyState.maxRadiusDimension_m * 3.25;
				}
				else
				{
					num = this.barycenter.meanRadius_m + 1000000.0;
				}
			}
			if (tispaceBodyState != null)
			{
				num = Mathd.Min(num, tispaceBodyState.hillRadius_m);
			}
			bool flag = false;
			num = Mathd.Max(num, num2);
			string text = string.Empty;
			if (this.synch && tispaceBodyState != null && num != tispaceBodyState.stationaryOrbitRadius_m)
			{
				text = text + "Game calculated synchronous orbit that doesn't exist for " + tispaceBodyState.displayName + ". For realism, don't assign a synch orbit for this body.\n";
			}
			else if (tispaceBodyState != null && num > tispaceBodyState.hillRadius_m)
			{
				flag = true;
			}
			if (this.interfaceOrbit && !this.synch)
			{
				TISpaceBodyState tispaceBodyState2 = this.barycenter as TISpaceBodyState;
				if (tispaceBodyState2 != null)
				{
					double num3 = num;
					double rotationperiod_s = tispaceBodyState2.rotationperiod_s;
					double num4 = 6.283185307179586 * Mathd.Sqrt(num * num * num / this.barycenter.mu);
					if (num4 * 0.6699999570846558 < rotationperiod_s && num4 * 1.3300000429153442 > rotationperiod_s)
					{
						double num5 = ((num3 < tispaceBodyState2.hillRadius_m) ? tispaceBodyState2.hillRadius_m : (flag ? (num2 * 5.0) : num2));
						double num6 = num2;
						bool flag2 = false;
						for (int i = 1; i < 96; i++)
						{
							num *= 0.949999988079071;
							num4 = 6.283185307179586 * Mathd.Sqrt(num * num * num / this.barycenter.mu);
							if (num4 * 0.6699999570846558 >= rotationperiod_s || num4 * 1.3300000429153442 <= rotationperiod_s)
							{
								flag2 = true;
								break;
							}
							if (num < num6)
							{
								num = num6;
								break;
							}
						}
						if (!flag2)
						{
							num = num3;
							for (int j = 1; j < 301; j++)
							{
								num *= 1.0099999904632568;
								num4 = 6.283185307179586 * Mathd.Sqrt(num * num * num / this.barycenter.mu);
								if (num4 * 0.6699999570846558 >= rotationperiod_s || num4 * 1.3300000429153442 <= rotationperiod_s)
								{
									flag2 = true;
									break;
								}
								if (num > num5)
								{
									num = num5;
									break;
								}
							}
						}
						if (!flag2)
						{
							text = string.Concat(new string[]
							{
								text,
								"Could not create an interface orbit around ",
								this.barycenter.templateName,
								" that is not a nearly synchronous orbit. This will cause problems for bombardment: Barycenter rotation: ",
								(rotationperiod_s / 3600.0).ToString(),
								" hours. Orbital period: ",
								(num4 / 3600.0).ToString(),
								" hours.\n"
							});
						}
					}
				}
			}
			if ((this.barycenter.isSpaceBodyState && num > this.barycenter.meanRadius_m + 1000.0) || (this.barycenter.isLagrangePointState && num > 1000.0))
			{
				this._semimajorAxis_m = num;
			}
			else
			{
				this._semimajorAxis_m = (this.barycenter.meanRadius_km + 2000.0) * 1000.0;
			}
			if (text != string.Empty)
			{
				Log.Warn(text, Array.Empty<object>());
			}
			return this._semimajorAxis_m;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06001009 RID: 4105 RVA: 0x00053849 File Offset: 0x00051A49
	public double SemiMajorAxis_km
	{
		get
		{
			return this.SemiMajorAxis_m / 1000.0;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x0600100A RID: 4106 RVA: 0x0005385B File Offset: 0x00051A5B
	public double SemiMajorAxis_AU
	{
		get
		{
			return this.SemiMajorAxis_m / 149597870700.0;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x0600100B RID: 4107 RVA: 0x0005386D File Offset: 0x00051A6D
	public double Altitude_km
	{
		get
		{
			return this.SemiMajorAxis_km - this.barycenter.meanRadius_km;
		}
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x00053884 File Offset: 0x00051A84
	public OrbitalElementsState Generate(bool allowRandoms = true, bool assignRandomAnomaly = true)
	{
		OrbitalElementsState orbitalElementsState;
		orbitalElementsState.semiMajorAxis_m = this.SemiMajorAxis_m + (double)(allowRandoms ? (this.randomSemiMajorAxisRangeValue_km * 1000f) : 0f);
		orbitalElementsState.eccentricity = this.Eccentricity;
		orbitalElementsState.inclination_Rad = this.Inclination_Rad + (allowRandoms ? (0.017453292519943295 * (double)this.randomInclinationRangeValue_Deg) : 0.0);
		orbitalElementsState.longAscendingNode_Rad = this.LongitudeAscendingNode_Rad;
		orbitalElementsState.argPeriapsis_Rad = this.ArgPeriapsis_Rad;
		orbitalElementsState.epoch = TITimeState.SystemNow();
		if (assignRandomAnomaly)
		{
			orbitalElementsState.meanAnomalyAtEpoch_Rad = this.randomAnomaly_Rad;
		}
		else
		{
			orbitalElementsState.meanAnomalyAtEpoch_Rad = 0.0;
		}
		return orbitalElementsState;
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x0005393C File Offset: 0x00051B3C
	public OrbitalElementsState Generate(bool allowRandoms, double meanAnomalyAtEpoch_Rad, TIDateTime epoch)
	{
		OrbitalElementsState orbitalElementsState = this.Generate(allowRandoms, false);
		orbitalElementsState.meanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad;
		orbitalElementsState.epoch = epoch.ExportTime();
		return orbitalElementsState;
	}

	// Token: 0x04001040 RID: 4160
	public string abbreviation;

	// Token: 0x04001041 RID: 4161
	public string description;

	// Token: 0x04001042 RID: 4162
	public string barycenterName;

	// Token: 0x04001043 RID: 4163
	public double? semiMajorAxis_AU;

	// Token: 0x04001044 RID: 4164
	public double? semiMajorAxis_km;

	// Token: 0x04001045 RID: 4165
	public double? altitude_km;

	// Token: 0x04001046 RID: 4166
	public bool earthLEO;

	// Token: 0x04001047 RID: 4167
	public bool synch;

	// Token: 0x04001048 RID: 4168
	public float semiMajorAxisRange_km = 50f;

	// Token: 0x04001049 RID: 4169
	public double? eccentricity;

	// Token: 0x0400104A RID: 4170
	public double? inclination_Deg;

	// Token: 0x0400104B RID: 4171
	public float inclinationRange_Deg = 10f;

	// Token: 0x0400104C RID: 4172
	public double longAscendingNode_Deg;

	// Token: 0x0400104D RID: 4173
	public double argPeriapsis_Deg;

	// Token: 0x0400104E RID: 4174
	public float irradiatedMultiplier;

	// Token: 0x0400104F RID: 4175
	public bool interfaceOrbit;

	// Token: 0x04001050 RID: 4176
	public bool radialOrbit;

	// Token: 0x04001051 RID: 4177
	public int stationCapacity = 1;

	// Token: 0x04001052 RID: 4178
	public float amat_ugpy;

	// Token: 0x04001053 RID: 4179
	public string effectToExplore;

	// Token: 0x04001054 RID: 4180
	private double _semimajorAxis_m = -1.0;

	// Token: 0x04001055 RID: 4181
	private const float tooClose = 0.33f;
}
