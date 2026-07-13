using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003E3 RID: 995
public class TISpaceBodyTemplate : TINaturalSpaceObjectTemplate
{
	// Token: 0x060013B8 RID: 5048 RVA: 0x0005CB34 File Offset: 0x0005AD34
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TISpaceBodyState>();
		}
		return tigameState;
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0005CB58 File Offset: 0x0005AD58
	public string bodyAltName
	{
		get
		{
			return Loc.T(new StringBuilder().Append(base.GetType().Name).Append(".bodyAltName.").Append(base.dataName)
				.ToString());
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x060013BA RID: 5050 RVA: 0x0005CB8E File Offset: 0x0005AD8E
	public string classification
	{
		get
		{
			return Loc.T(new StringBuilder().Append(base.GetType().Name).Append(".classification.").Append(base.dataName)
				.ToString());
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x060013BB RID: 5051 RVA: 0x0005CBC4 File Offset: 0x0005ADC4
	public string descriptor1
	{
		get
		{
			return Loc.T(new StringBuilder().Append(base.GetType().Name).Append(".descriptor1.").Append(base.dataName)
				.ToString());
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x060013BC RID: 5052 RVA: 0x0005CBFA File Offset: 0x0005ADFA
	public string descriptor2
	{
		get
		{
			return Loc.T(new StringBuilder().Append(base.GetType().Name).Append(".descriptor2.").Append(base.dataName)
				.ToString());
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x060013BD RID: 5053 RVA: 0x0005CC30 File Offset: 0x0005AE30
	public string discovery_Year
	{
		get
		{
			return Loc.T(new StringBuilder().Append(base.GetType().Name).Append(".discovery_Year.").Append(base.dataName)
				.ToString());
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x060013BE RID: 5054 RVA: 0x0005CC66 File Offset: 0x0005AE66
	public string MapResource
	{
		get
		{
			return this.mapResource;
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x060013BF RID: 5055 RVA: 0x0005CC70 File Offset: 0x0005AE70
	public float MapScale
	{
		get
		{
			float? num = this.mapScale;
			if (num == null)
			{
				return 1f;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0005CC9A File Offset: 0x0005AE9A
	public bool irradiated
	{
		get
		{
			return this.irradiatedMultiplier > 1f;
		}
	}

	// Token: 0x0400116F RID: 4463
	public double? equatorialRadius_km;

	// Token: 0x04001170 RID: 4464
	public double? meanRadius_km;

	// Token: 0x04001171 RID: 4465
	public double? dimensionX_km;

	// Token: 0x04001172 RID: 4466
	public double? dimensionY_km;

	// Token: 0x04001173 RID: 4467
	public double? dimensionZ_km;

	// Token: 0x04001174 RID: 4468
	public float? oblateness;

	// Token: 0x04001175 RID: 4469
	public float? tilt_Deg;

	// Token: 0x04001176 RID: 4470
	public float? tiltSkew_Deg;

	// Token: 0x04001177 RID: 4471
	public double? density_gcm3;

	// Token: 0x04001178 RID: 4472
	public string rotationPeriod_strHours;

	// Token: 0x04001179 RID: 4473
	public float? rotationOffset_Deg;

	// Token: 0x0400117A RID: 4474
	public string fabricatedData;

	// Token: 0x0400117B RID: 4475
	public double? min_periapsis_altitude_km;

	// Token: 0x0400117C RID: 4476
	public float irradiatedMultiplier;

	// Token: 0x0400117D RID: 4477
	public Atmosphere atmosphere;

	// Token: 0x0400117E RID: 4478
	public string mapResource;

	// Token: 0x0400117F RID: 4479
	public float? mapScale;

	// Token: 0x04001180 RID: 4480
	public int numAltModels;

	// Token: 0x04001181 RID: 4481
	public List<AltSpaceBodyModel> altModels;

	// Token: 0x04001182 RID: 4482
	public float angularDiameterMultiplier;

	// Token: 0x04001183 RID: 4483
	public double atmosphereScaleHeight_km;

	// Token: 0x04001184 RID: 4484
	public double atmosphereSurfaceDensity_kgpm3;

	// Token: 0x04001185 RID: 4485
	public List<string> habSites = new List<string>();
}
