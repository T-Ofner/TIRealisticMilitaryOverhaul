using System;
using System.Threading;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003EA RID: 1002
public class TISpaceObjectTemplate : TIDataTemplate
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060013CB RID: 5067 RVA: 0x0005CDC1 File Offset: 0x0005AFC1
	public virtual string ModelResource
	{
		get
		{
			if (!string.IsNullOrEmpty(this.modelResource))
			{
				return this.modelResource;
			}
			return "placeholders/PlaceholderSpaceObject";
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x060013CC RID: 5068 RVA: 0x0005CDDC File Offset: 0x0005AFDC
	public virtual float ModelScale
	{
		get
		{
			return this.modelScale;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x060013CD RID: 5069 RVA: 0x0005CDE4 File Offset: 0x0005AFE4
	public virtual double Eccentricity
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

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060013CE RID: 5070 RVA: 0x0005CE12 File Offset: 0x0005B012
	public virtual double Inclination_Rad
	{
		get
		{
			return this.inclination_Deg.GetValueOrDefault() * 0.017453292519943295;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060013CF RID: 5071 RVA: 0x0005CE2C File Offset: 0x0005B02C
	public virtual double LongitudeAscendingNode_Rad
	{
		get
		{
			double? num = 0.017453292519943295 * this.longAscendingNode_Deg;
			if (num == null)
			{
				return this.genLongitudeAscendingNode_deg;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0005CE84 File Offset: 0x0005B084
	public virtual double Epoch_floatJYears
	{
		get
		{
			double? num = this.epoch_floatJYears;
			if (num == null)
			{
				return 2000.0;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0005CEB4 File Offset: 0x0005B0B4
	public double LongitudePeriapsis_Deg
	{
		get
		{
			double? num = this.longPeriapsis_Deg;
			if (num == null)
			{
				return double.Epsilon;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0005CEE4 File Offset: 0x0005B0E4
	public double Mass
	{
		get
		{
			double? num = this.mass_kg;
			if (num == null)
			{
				return double.Epsilon;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0005CF12 File Offset: 0x0005B112
	public TINaturalSpaceObjectTemplate barycenterTemplate
	{
		get
		{
			return TemplateManager.Find<TINaturalSpaceObjectTemplate>(this.barycenterName, true);
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0005CF20 File Offset: 0x0005B120
	public virtual double SemiMajorAxis_m
	{
		get
		{
			if (this.semiMajorAxis_km != null)
			{
				return this.semiMajorAxis_km.Value * 1000.0;
			}
			if (this.semiMajorAxis_AU != null)
			{
				return this.semiMajorAxis_AU.Value * 149597870700.0;
			}
			Debug.Log("Space object " + this.displayName + " has no semiMajorAxis value defined");
			return 0.0;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0005CF98 File Offset: 0x0005B198
	public virtual double ArgumentPeriapsis_Rad
	{
		get
		{
			if (this.argPeriapsis_Deg != null)
			{
				return 0.017453292519943295 * this.argPeriapsis_Deg.Value;
			}
			if (this.longPeriapsis_Deg != null && this.longAscendingNode_Deg != null)
			{
				return 0.017453292519943295 * (this.longPeriapsis_Deg.Value - this.longAscendingNode_Deg.Value);
			}
			return this.genArgumentPeriapsis_deg * 0.017453292519943295;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0005D014 File Offset: 0x0005B214
	public virtual double MeanAnomalyAtEpoch_Rad
	{
		get
		{
			if (this.meanAnomalyAtEpoch_Deg != null)
			{
				return 0.017453292519943295 * this.meanAnomalyAtEpoch_Deg.Value;
			}
			if (this.meanLongitude_Deg != null && this.longPeriapsis_Deg != null)
			{
				return 0.017453292519943295 * (this.meanLongitude_Deg.Value - this.longPeriapsis_Deg.Value);
			}
			return this.genMeanAnomalyEpoch_deg * 0.017453292519943295;
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0005D090 File Offset: 0x0005B290
	public double MeanLongitude_Rad
	{
		get
		{
			if (this.meanLongitude_Deg == null)
			{
				return this.LongitudeAscendingNode_Rad + this.ArgumentPeriapsis_Rad + this.MeanAnomalyAtEpoch_Rad;
			}
			return 0.017453292519943295 * this.meanLongitude_Deg.Value;
		}
	}

	// Token: 0x040011A2 RID: 4514
	public SpaceObjectType objectType;

	// Token: 0x040011A3 RID: 4515
	public string barycenterName;

	// Token: 0x040011A4 RID: 4516
	public double? semiMajorAxis_AU;

	// Token: 0x040011A5 RID: 4517
	public double? semiMajorAxis_km;

	// Token: 0x040011A6 RID: 4518
	public double? eccentricity;

	// Token: 0x040011A7 RID: 4519
	public double? inclination_Deg;

	// Token: 0x040011A8 RID: 4520
	public double? longAscendingNode_Deg;

	// Token: 0x040011A9 RID: 4521
	public double? argPeriapsis_Deg;

	// Token: 0x040011AA RID: 4522
	public double? meanAnomalyAtEpoch_Deg;

	// Token: 0x040011AB RID: 4523
	public double? longPeriapsis_Deg;

	// Token: 0x040011AC RID: 4524
	public double? meanLongitude_Deg;

	// Token: 0x040011AD RID: 4525
	public double? apsidalPrecession_Years;

	// Token: 0x040011AE RID: 4526
	public double? nodalPrecession_Years;

	// Token: 0x040011AF RID: 4527
	public double? epoch_floatJYears = new double?((double)2000);

	// Token: 0x040011B0 RID: 4528
	public double? mass_kg;

	// Token: 0x040011B1 RID: 4529
	public string modelResource;

	// Token: 0x040011B2 RID: 4530
	public float modelScale = 0.5f;

	// Token: 0x040011B3 RID: 4531
	public string symbolTexture;

	// Token: 0x040011B4 RID: 4532
	private readonly double genLongitudeAscendingNode_deg = (TIUtilities.IsMainThread(Thread.CurrentThread) ? ((double)TIUtilities.RandomRange(0f, 360f)) : TIUtilities.RandomDouble(0.0, 360.0));

	// Token: 0x040011B5 RID: 4533
	private readonly double genArgumentPeriapsis_deg = (TIUtilities.IsMainThread(Thread.CurrentThread) ? ((double)TIUtilities.RandomRange(0f, 360f)) : TIUtilities.RandomDouble(0.0, 360.0));

	// Token: 0x040011B6 RID: 4534
	private readonly double genMeanAnomalyEpoch_deg = (TIUtilities.IsMainThread(Thread.CurrentThread) ? ((double)TIUtilities.RandomRange(0f, 360f)) : TIUtilities.RandomDouble(0.0, 360.0));
}
