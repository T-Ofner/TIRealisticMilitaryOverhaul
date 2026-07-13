using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200079B RID: 1947
	public class TIHabSiteState : TISpaceGameState
	{
		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x0019527C File Offset: 0x0019347C
		// (set) Token: 0x06003F0B RID: 16139 RVA: 0x00195284 File Offset: 0x00193484
		[fsIgnore]
		public TIMiningProfileTemplate miningProfile { get; private set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x0019528D File Offset: 0x0019348D
		public override bool isHabSiteState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x00195290 File Offset: 0x00193490
		public override Searchable searchable
		{
			get
			{
				return Searchable.withIntel;
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x00195293 File Offset: 0x00193493
		public override TIFactionState ref_faction
		{
			get
			{
				TIHabState tihabState = this.hab;
				return ((tihabState != null) ? tihabState.ref_faction : null) ?? null;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x001952AC File Offset: 0x001934AC
		public override List<TIFactionState> ref_factions
		{
			get
			{
				TIHabState tihabState = this.hab;
				return ((tihabState != null) ? tihabState.ref_factions : null) ?? new List<TIFactionState>();
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06003F10 RID: 16144 RVA: 0x001952C9 File Offset: 0x001934C9
		public override TIHabState ref_hab
		{
			get
			{
				return this.hab;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x001952D1 File Offset: 0x001934D1
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				return this.parentBody;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x001952D9 File Offset: 0x001934D9
		public override TIHabSiteState ref_habSite
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06003F13 RID: 16147 RVA: 0x001952DC File Offset: 0x001934DC
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				return this.ref_naturalSpaceObject;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x001952E4 File Offset: 0x001934E4
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return this.ref_spaceBody;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06003F15 RID: 16149 RVA: 0x001952EC File Offset: 0x001934EC
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x001952EF File Offset: 0x001934EF
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x001952F2 File Offset: 0x001934F2
		public string detailDisplayName
		{
			get
			{
				return Loc.T("UI.Habs.BaseLocationName", new object[]
				{
					this.displayName,
					this.parentBody.displayName
				});
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x0019531B File Offset: 0x0019351B
		public bool hasOperatingBase
		{
			get
			{
				return this.hab != null && this.hab.anyCoreCompleted;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06003F19 RID: 16153 RVA: 0x00195338 File Offset: 0x00193538
		public bool hasPlannedOrOperatingBase
		{
			get
			{
				return this.hab != null && this.hab.PresentModules().Count > 0;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x0019535D File Offset: 0x0019355D
		public double surfaceGravity_g
		{
			get
			{
				return this.parentBody.surfaceGravity_g;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x0019536A File Offset: 0x0019356A
		public double surfaceGravity_mps2
		{
			get
			{
				return this.parentBody.surfaceGravity_mps2;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003F1C RID: 16156 RVA: 0x00195377 File Offset: 0x00193577
		public TIHabSiteTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIHabSiteTemplate>();
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06003F1D RID: 16157 RVA: 0x0019537F File Offset: 0x0019357F
		public bool irradiated
		{
			get
			{
				return this.parentBody.irradiated;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06003F1E RID: 16158 RVA: 0x0019538C File Offset: 0x0019358C
		public float irradiatedValue
		{
			get
			{
				return this.parentBody.irradiatedMultiplier;
			}
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x0019539C File Offset: 0x0019359C
		public double MinDeltaVToLaunch_kps(float acceleration_mps2)
		{
			return this.parentBody.orbits.Min<TIOrbitState>((TIOrbitState x) => x.DeltaVToReachFromSurface_kps(this.latitude, (double)acceleration_mps2));
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x001953D9 File Offset: 0x001935D9
		public double rotationalVelocity_kps
		{
			get
			{
				return Mathd.Cos((double)this.latitude * 0.017453292519943295) * this.parentBody.circumfrence_km / this.parentBody.rotationperiod_s;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x00195409 File Offset: 0x00193609
		public int maxTier
		{
			get
			{
				return this.ref_naturalSpaceObject.maxHabTier;
			}
		}

		// Token: 0x06003F22 RID: 16162 RVA: 0x00195416 File Offset: 0x00193616
		public HabSiteController GetController()
		{
			return this.controller;
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06003F23 RID: 16163 RVA: 0x0019541E File Offset: 0x0019361E
		public float radius_gameUnits
		{
			get
			{
				return this.controller.radius_gameUnits;
			}
		}

		// Token: 0x06003F24 RID: 16164 RVA: 0x0019542C File Offset: 0x0019362C
		public override void InitWithTemplate(TIDataTemplate rawTemplate)
		{
			base.InitWithTemplate(rawTemplate);
			TIHabSiteTemplate tihabSiteTemplate = rawTemplate as TIHabSiteTemplate;
			this.templateName = tihabSiteTemplate.dataName;
			this.displayName = tihabSiteTemplate.displayName;
			this.parentBody = tihabSiteTemplate.parentBody;
			this.miningProfile = tihabSiteTemplate.miningProfile;
			this.landedFleets = new List<TISpaceFleetState>();
			this.parentBody = tihabSiteTemplate.parentBody;
			this.RandomizeSiteMiningData();
			this.gameStateSubjectCreated = true;
			this.latitude = ((tihabSiteTemplate.latitude != null) ? tihabSiteTemplate.latitude.Value : ((float)TIUtilities.RandomRange(-60, 60)));
			this.longitude = ((tihabSiteTemplate.longitude != null) ? tihabSiteTemplate.longitude.Value : TIUtilities.RandomRange(-180f, 179.99f));
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x001954F6 File Offset: 0x001936F6
		public void SetController(HabSiteController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06003F26 RID: 16166 RVA: 0x00195500 File Offset: 0x00193700
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.miningProfile = this.template.miningProfile;
			if (this.parentBody == null)
			{
				this.parentBody = this.template.parentBody;
				if (this.parentBody == null)
				{
					Log.Error(this.displayName + " has no parent body assigned", Array.Empty<object>());
				}
			}
			this.localized_coordinates_offset = Quaternion.AngleAxis(this.longitude, -Vector3.up) * Quaternion.AngleAxis(this.latitude, -Vector3.right) * Vector3.forward * (float)this.parentBody.meanRadius_m;
			foreach (TISpaceFleetState tispaceFleetState in new List<TISpaceFleetState>(this.landedFleets))
			{
				if (tispaceFleetState.deleted || tispaceFleetState.location.ref_habSite != this)
				{
					Log.Error("Bad fleet " + tispaceFleetState.ID.ToString() + " was included in landedFleets in this savegame, at hab site " + this.displayName, Array.Empty<object>());
					this.landedFleets.Remove(tispaceFleetState);
				}
			}
			this.solarMultiplier = TIHabModuleState.SetLocationSolarPowerMultiplier(this);
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x00195660 File Offset: 0x00193860
		public Vector3d GlobalPosition(TIDateTime time)
		{
			Quaterniond spatialRotation = this.parentBody.SpatialRotation;
			Quaternion quaternion = Quaternion.AngleAxis((float)this.parentBody.GetSurfaceRotation_Rad(time) * 57.29578f, Vector3.up);
			Vector3 vector = (Quaternion)spatialRotation * quaternion * this.localized_coordinates_offset;
			return this.parentBody.GetGlobalPositionAtTime(time) + new Vector3d(vector.x, vector.z, vector.y);
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x001956D8 File Offset: 0x001938D8
		public double DeltaVToLandFromInterface_kps(TIOrbitState orbit, double fleetAcceleration_mps2, bool generic, bool aerodynamic)
		{
			double num = 0.0;
			if (orbit == null)
			{
				orbit = this.parentBody.interfaceOrbits.MinBy<TIOrbitState, double>((TIOrbitState x) => x.altitude_km);
			}
			double num2;
			double num4;
			double num5;
			if (generic && orbit.altitude_km > 200.0)
			{
				num2 = 200000.0;
				double num3 = num2 + this.parentBody.meanRadius_m;
				num4 = Mathd.Sqrt(this.parentBody.mu / num3);
				num5 = this.parentBody.mu / (num3 * num3);
			}
			else if (orbit.altitude_km > 200.0)
			{
				double num6 = Mathd.Sqrt(this.parentBody.mu / (orbit.altitude_m + this.parentBody.meanRadius_m));
				num2 = 200000.0;
				double num7 = num2 + this.parentBody.meanRadius_m;
				num4 = Mathd.Sqrt(this.parentBody.mu / num7);
				num = Mathd.Abs(num4 - num6);
				num5 = this.parentBody.mu / (num7 * num7);
			}
			else
			{
				num4 = orbit.averageOrbitalVelocity_kps * 1000.0;
				num5 = orbit.localGravity_mps2;
				num2 = orbit.altitude_m;
			}
			double num8 = this.rotationalVelocity_kps * 1000.0;
			double num9 = num4 - num8;
			if (num9 < 0.0)
			{
				num9 = num4 + num8;
			}
			double num10 = (num5 + this.parentBody.surfaceGravity_mps2) / 2.0;
			double num11 = Mathd.Sqrt(2.0 * num2 / num10) * num10;
			if (generic)
			{
				return (num11 + num9) * (1.0 - this.parentBody.DragDeltaVSavingsToLand_Frac(aerodynamic)) / 1000.0;
			}
			double num12 = Mathd.Max(num9 / fleetAcceleration_mps2 * num10, num11);
			return (num + (num12 + num9) * (1.0 - this.parentBody.DragDeltaVSavingsToLand_Frac(aerodynamic))) / 1000.0;
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x001958E1 File Offset: 0x00193AE1
		public void MarkPendingHab()
		{
			this.pendingHab = true;
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x001958EA File Offset: 0x00193AEA
		public void FoundHab()
		{
			this.pendingHab = false;
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06003F2B RID: 16171 RVA: 0x001958F3 File Offset: 0x00193AF3
		public int numIncomes
		{
			get
			{
				return TIResourcesCost.basicSpaceResources.Count<FactionResource>((FactionResource x) => this.GetDailyProduction(x) > 0f);
			}
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x0019590C File Offset: 0x00193B0C
		public float GetDailyProduction(FactionResource resource)
		{
			switch (resource)
			{
			case FactionResource.Water:
				return this.water_day;
			case FactionResource.Volatiles:
				return this.volatiles_day;
			case FactionResource.Metals:
				return this.metals_day;
			case FactionResource.NobleMetals:
				return this.nobles_day;
			case FactionResource.Fissiles:
				return this.fissiles_day;
			default:
				return 0f;
			}
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x00195960 File Offset: 0x00193B60
		public IEnumerable<FactionResource> PrimaryResources()
		{
			float highestOutput = TIResourcesCost.basicSpaceResources.Max<FactionResource>((FactionResource x) => this.GetDailyProduction(x));
			return TIResourcesCost.basicSpaceResources.Where<FactionResource>((FactionResource x) => this.GetDailyProduction(x) > 0.8f * highestOutput);
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x001959AC File Offset: 0x00193BAC
		public float GetMonthlyProduction(FactionResource resource)
		{
			return this.GetDailyProduction(resource) * 30.436874f;
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x001959BC File Offset: 0x00193BBC
		public string ProductivityString(bool probed)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(TemplateManager.global.pathInlineSolarIcon).Append(TIUtilities.FormatSmallNumber(this.solarMultiplier, 7, 3, true, false));
			if (probed)
			{
				if (this.water_day > 0f)
				{
					stringBuilder.Append(TemplateManager.global.waterInlineSpritePath);
					float monthlyProduction = this.GetMonthlyProduction(FactionResource.Water);
					stringBuilder.Append(monthlyProduction.ToString(TIUtilities.DecimalPlaces((double)monthlyProduction, 7, 0)));
				}
				if (this.volatiles_day > 0f)
				{
					stringBuilder.Append(TemplateManager.global.volatilesInlineSpritePath);
					float monthlyProduction2 = this.GetMonthlyProduction(FactionResource.Volatiles);
					stringBuilder.Append(monthlyProduction2.ToString(TIUtilities.DecimalPlaces((double)monthlyProduction2, 7, 0)));
				}
				if (this.metals_day > 0f)
				{
					stringBuilder.Append(TemplateManager.global.metalsInlineSpritePath);
					float monthlyProduction3 = this.GetMonthlyProduction(FactionResource.Metals);
					stringBuilder.Append(monthlyProduction3.ToString(TIUtilities.DecimalPlaces((double)monthlyProduction3, 7, 0)));
				}
				if (this.nobles_day > 0f)
				{
					stringBuilder.Append(TemplateManager.global.noblesInlineSpritePath);
					float monthlyProduction4 = this.GetMonthlyProduction(FactionResource.NobleMetals);
					stringBuilder.Append(monthlyProduction4.ToString(TIUtilities.DecimalPlaces((double)monthlyProduction4, 7, 0)));
				}
				if (this.fissiles_day > 0f)
				{
					stringBuilder.Append(TemplateManager.global.fissilesInlineSpritePath);
					float monthlyProduction5 = this.GetMonthlyProduction(FactionResource.Fissiles);
					stringBuilder.Append(monthlyProduction5.ToString(TIUtilities.DecimalPlaces((double)monthlyProduction5, 7, 0)));
				}
			}
			else
			{
				stringBuilder.Append(TemplateManager.global.waterInlineSpritePath);
				stringBuilder.Append(TemplateManager.global.volatilesInlineSpritePath);
				stringBuilder.Append(TemplateManager.global.metalsInlineSpritePath);
				stringBuilder.Append(TemplateManager.global.noblesInlineSpritePath);
				stringBuilder.Append(TemplateManager.global.fissilesInlineSpritePath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x00195B93 File Offset: 0x00193D93
		public float GetHabSiteMinProductivity_day(FactionResource resource)
		{
			return this.GetHabSiteMinProductivity_month(resource) / 30.436874f;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x00195BA4 File Offset: 0x00193DA4
		public float GetHabSiteMinProductivity_month(FactionResource resource)
		{
			switch (resource)
			{
			case FactionResource.Water:
				return Mathf.Max(this.miningProfile.water_min, this.GetHabSiteExpectedProductivity_month(resource) - this.ModifyBaseValueForConditions(this.miningProfile.water_width, false) / 2f);
			case FactionResource.Volatiles:
				return Mathf.Max(this.miningProfile.volatiles_min, this.GetHabSiteExpectedProductivity_month(resource) - this.ModifyBaseValueForConditions(this.miningProfile.volatiles_width, false) / 2f);
			case FactionResource.Metals:
				return Mathf.Max(this.miningProfile.metals_min, this.GetHabSiteExpectedProductivity_month(resource) - this.ModifyBaseValueForConditions(this.miningProfile.metals_width, false) / 2f);
			case FactionResource.NobleMetals:
				return Mathf.Max(this.miningProfile.nobles_min, this.GetHabSiteExpectedProductivity_month(resource) - this.ModifyBaseValueForConditions(this.miningProfile.nobles_width, false) / 2f);
			case FactionResource.Fissiles:
				return Mathf.Max(this.miningProfile.fissiles_min, this.GetHabSiteExpectedProductivity_month(resource) - this.ModifyBaseValueForConditions(this.miningProfile.fissiles_width, false) / 2f);
			default:
				return 0f;
			}
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x00195CCC File Offset: 0x00193ECC
		public float GetHabSiteMaxProductivity_day(FactionResource resource)
		{
			return this.GetHabSiteMaxProductivity_month(resource) / 30.436874f;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x00195CDC File Offset: 0x00193EDC
		public float GetHabSiteMaxProductivity_month(FactionResource resource)
		{
			switch (resource)
			{
			case FactionResource.Water:
				return this.GetHabSiteExpectedProductivity_month(resource) + this.ModifyBaseValueForConditions(this.miningProfile.water_width, false) / 2f;
			case FactionResource.Volatiles:
				return this.GetHabSiteExpectedProductivity_month(resource) + this.ModifyBaseValueForConditions(this.miningProfile.volatiles_width, false) / 2f;
			case FactionResource.Metals:
				return this.GetHabSiteExpectedProductivity_month(resource) + this.ModifyBaseValueForConditions(this.miningProfile.metals_width, false) / 2f;
			case FactionResource.NobleMetals:
				return this.GetHabSiteExpectedProductivity_month(resource) + this.ModifyBaseValueForConditions(this.miningProfile.nobles_width, false) / 2f;
			case FactionResource.Fissiles:
				return this.GetHabSiteExpectedProductivity_month(resource) + this.ModifyBaseValueForConditions(this.miningProfile.fissiles_width, false) / 2f;
			default:
				return 0f;
			}
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x00195DB4 File Offset: 0x00193FB4
		public float GetHabSiteExpectedProductivity_day(FactionResource resource)
		{
			return this.GetHabSiteExpectedProductivity_month(resource) / 30.436874f;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00195DC4 File Offset: 0x00193FC4
		public float GetHabSiteExpectedProductivity_month(FactionResource resource)
		{
			switch (resource)
			{
			case FactionResource.Water:
				return this.ModifyBaseValueForConditions(this.miningProfile.water_mean, false);
			case FactionResource.Volatiles:
				return this.ModifyBaseValueForConditions(this.miningProfile.volatiles_mean, false);
			case FactionResource.Metals:
				return this.ModifyBaseValueForConditions(this.miningProfile.metals_mean, true);
			case FactionResource.NobleMetals:
				return Mathf.Min(this.GetHabSiteExpectedProductivity_month(FactionResource.Metals) / 2f, this.ModifyBaseValueForConditions(this.miningProfile.nobles_mean, true));
			case FactionResource.Fissiles:
				return this.ModifyBaseValueForConditions(this.miningProfile.fissiles_mean, true);
			default:
				return 0f;
			}
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x00195E66 File Offset: 0x00194066
		public TIHabSiteState.Statistics.SpaceResourceGrade GetExpectedResourceGrade(FactionResource resource)
		{
			return TIHabSiteState.Statistics.GetResourceGrade(resource, TIHabSiteState.Statistics.ExpectedSpaceResourcesPerMonth[this][resource]);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00195E7F File Offset: 0x0019407F
		public TIHabSiteState.Statistics.SpaceResourceGrade GetActualResourceGrade(FactionResource resource)
		{
			return TIHabSiteState.Statistics.GetResourceGrade(resource, this.GetMonthlyProduction(resource));
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x00195E8E File Offset: 0x0019408E
		private bool Nothing(float mean, float width, float min, float jump)
		{
			return mean <= 0f && min <= 0f && width <= 0f;
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x00195EAC File Offset: 0x001940AC
		private float ModifyBaseValueForConditions(float baseValue, bool densitySensitive)
		{
			float num = baseValue;
			if (this.miningProfile.modifyBySize && num > 0f)
			{
				float num2 = 1f;
				if (this.parentBody.mass_kg <= TemplateManager.global.maxMassforMiningResourceMalus)
				{
					num2 *= (float)(this.parentBody.mass_kg / TemplateManager.global.maxMassforMiningResourceMalus);
				}
				if (densitySensitive)
				{
					if (this.parentBody.density_gcm3 <= (double)TemplateManager.global.metalsMalusDensityCutPoint)
					{
						num2 *= (float)(this.parentBody.density_gcm3 / (double)TemplateManager.global.metalsMalusDensityCutPoint);
					}
					else if (this.parentBody.density_gcm3 >= (double)TemplateManager.global.metalsBonusDensityCutPoint)
					{
						num2 *= (float)(this.parentBody.density_gcm3 / (double)TemplateManager.global.metalsBonusDensityCutPoint);
					}
				}
				num *= Mathf.Clamp(num2, 0.75f, 1.25f);
			}
			return num * TIGlobalValuesState.GetGlobalMineProductivityModifier();
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x00195F94 File Offset: 0x00194194
		private float ModifyWidthValueFromSettings(float baseValue, float jump)
		{
			if (TIGlobalValuesState.GetGlobalMineProductivityModifier() > 2f)
			{
				return baseValue *= 2f + Mathf.Pow(TIGlobalValuesState.GetGlobalMineProductivityModifier(), 1f - jump);
			}
			return baseValue *= TIGlobalValuesState.GetGlobalMineProductivityModifier();
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x00195FCC File Offset: 0x001941CC
		private float SetDailyOutputValue(float mean, float width, float min, float jump, bool densistySensitive)
		{
			int num = 0;
			bool flag = false;
			mean = this.ModifyBaseValueForConditions(mean, densistySensitive);
			min = this.ModifyBaseValueForConditions(min, densistySensitive);
			width = this.ModifyWidthValueFromSettings(width, jump);
			while (!flag)
			{
				if (TIUtilities.RandomFloatValue() < jump)
				{
					num++;
				}
				else
				{
					flag = true;
				}
			}
			if (num > 0 && (double)TIUtilities.RandomFloatValue() < 0.5)
			{
				num *= -1;
			}
			mean += (float)num * width;
			float num2 = mean - width / 2f + TIUtilities.RandomRange(0f, width);
			if (min <= 0f)
			{
				num2 = Mathf.Max(num2, 0f);
			}
			else
			{
				num2 = Mathf.Max(num2, min * (0.8f + TIUtilities.RandomRange(0f, 0.4f)));
			}
			if (num2 < 0.01f)
			{
				num2 = 0f;
			}
			return num2 / 30.436874f;
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x00196094 File Offset: 0x00194294
		public Dictionary<FactionResource, float> SampleProductivityPerDay()
		{
			Dictionary<FactionResource, float> dictionary = TIResourcesCost.basicSpaceResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource x) => x, (FactionResource x) => 0f);
			bool flag = this.Nothing(this.miningProfile.water_mean, this.miningProfile.water_width, this.miningProfile.water_min, this.miningProfile.water_jump);
			bool flag2 = this.Nothing(this.miningProfile.volatiles_mean, this.miningProfile.volatiles_width, this.miningProfile.volatiles_min, this.miningProfile.volatiles_jump);
			bool flag3 = this.Nothing(this.miningProfile.metals_mean, this.miningProfile.metals_width, this.miningProfile.metals_min, this.miningProfile.metals_jump);
			bool flag4 = flag3 || this.Nothing(this.miningProfile.nobles_mean, this.miningProfile.nobles_width, this.miningProfile.nobles_min, this.miningProfile.nobles_jump);
			bool flag5 = this.Nothing(this.miningProfile.fissiles_mean, this.miningProfile.fissiles_width, this.miningProfile.fissiles_min, this.miningProfile.fissiles_jump);
			if (!flag || !flag2 || !flag3 || !flag4 || !flag5)
			{
				int num = 0;
				while (dictionary.Values.Sum() == 0f && num < 1000)
				{
					if (!flag)
					{
						dictionary[FactionResource.Water] = this.SetDailyOutputValue(this.miningProfile.water_mean, this.miningProfile.water_width, this.miningProfile.water_min, this.miningProfile.water_jump, false);
					}
					if (!flag2)
					{
						dictionary[FactionResource.Volatiles] = this.SetDailyOutputValue(this.miningProfile.volatiles_mean, this.miningProfile.volatiles_width, this.miningProfile.volatiles_min, this.miningProfile.volatiles_jump, false);
					}
					if (!flag3)
					{
						dictionary[FactionResource.Metals] = this.SetDailyOutputValue(this.miningProfile.metals_mean, this.miningProfile.metals_width, this.miningProfile.metals_min, this.miningProfile.metals_jump, true);
					}
					if (!flag4)
					{
						dictionary[FactionResource.NobleMetals] = Mathf.Min(dictionary[FactionResource.Metals] / (float)(2 + TIUtilities.RandomRange(0, 2)), this.SetDailyOutputValue(this.miningProfile.nobles_mean, this.miningProfile.nobles_width, this.miningProfile.nobles_min, this.miningProfile.nobles_jump, true));
					}
					if (!flag5)
					{
						dictionary[FactionResource.Fissiles] = this.SetDailyOutputValue(this.miningProfile.fissiles_mean, this.miningProfile.fissiles_width, this.miningProfile.fissiles_min, this.miningProfile.fissiles_jump, true);
					}
					num++;
				}
			}
			return dictionary;
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x00196380 File Offset: 0x00194580
		private void RandomizeSiteMiningData()
		{
			Dictionary<FactionResource, float> dictionary = this.SampleProductivityPerDay();
			foreach (FactionResource factionResource in dictionary.Keys)
			{
				switch (factionResource)
				{
				case FactionResource.Water:
					this.water_day = dictionary[factionResource];
					break;
				case FactionResource.Volatiles:
					this.volatiles_day = dictionary[factionResource];
					break;
				case FactionResource.Metals:
					this.metals_day = dictionary[factionResource];
					break;
				case FactionResource.NobleMetals:
					this.nobles_day = dictionary[factionResource];
					break;
				case FactionResource.Fissiles:
					this.fissiles_day = dictionary[factionResource];
					break;
				}
			}
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x0019643C File Offset: 0x0019463C
		public void ModifySiteMiningData(float modifier)
		{
			float num = 1f + modifier;
			if (this.water_day > 0f)
			{
				this.water_day *= num;
			}
			if (this.volatiles_day > 0f)
			{
				this.volatiles_day *= num;
			}
			if (this.metals_day > 0f)
			{
				this.metals_day *= num;
			}
			if (this.nobles_day > 0f)
			{
				this.nobles_day *= num;
			}
			if (this.fissiles_day > 0f)
			{
				this.fissiles_day *= num;
			}
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x001964D8 File Offset: 0x001946D8
		public void LandFleet(TISpaceFleetState fleet)
		{
			if (!this.landedFleets.Contains(fleet))
			{
				this.landedFleets.Add(fleet);
			}
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x001964F4 File Offset: 0x001946F4
		public void LaunchFleet(TISpaceFleetState fleet)
		{
			this.landedFleets.Remove(fleet);
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00196503 File Offset: 0x00194703
		public List<TIHabSiteState> AdjacentSites()
		{
			List<TIHabSiteState> list = new List<TIHabSiteState>(this.parentBody.habSites);
			list.Remove(this);
			return list;
		}

		// Token: 0x040026C4 RID: 9924
		public TISpaceBodyState parentBody;

		// Token: 0x040026C5 RID: 9925
		public TIHabState hab;

		// Token: 0x040026C6 RID: 9926
		public List<TISpaceFleetState> landedFleets;

		// Token: 0x040026C7 RID: 9927
		public float water_day;

		// Token: 0x040026C8 RID: 9928
		public float volatiles_day;

		// Token: 0x040026C9 RID: 9929
		public float metals_day;

		// Token: 0x040026CA RID: 9930
		public float nobles_day;

		// Token: 0x040026CB RID: 9931
		public float fissiles_day;

		// Token: 0x040026CC RID: 9932
		public float latitude = -1f;

		// Token: 0x040026CD RID: 9933
		public float longitude = -1f;

		// Token: 0x040026CE RID: 9934
		public bool pendingHab;

		// Token: 0x040026CF RID: 9935
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x040026D0 RID: 9936
		[fsIgnore]
		private HabSiteController controller;

		// Token: 0x040026D1 RID: 9937
		[fsIgnore]
		public float solarMultiplier;

		// Token: 0x040026D3 RID: 9939
		private Vector3 localized_coordinates_offset;

		// Token: 0x040026D4 RID: 9940
		public Vector3d positionOffsetDueToIrregularBody = Vector3d.zero;

		// Token: 0x02000ED7 RID: 3799
		public static class Statistics
		{
			// Token: 0x06007A3F RID: 31295 RVA: 0x003150A4 File Offset: 0x003132A4
			public static TIHabSiteState.Statistics.SpaceResourceGrade GetResourceGrade(FactionResource resource, float incomePerMonth)
			{
				if (incomePerMonth == 0f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.None;
				}
				float num = TIHabSiteState.Statistics.SpaceResourcesPerMonth_Mean[resource];
				float num2 = TIHabSiteState.Statistics.SpaceResourcesPerMonth_StandardDeviation[resource];
				if (incomePerMonth < num - num2 * 1.3f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.Awful;
				}
				if (incomePerMonth < num - num2 * 0.8f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.Poor;
				}
				if (incomePerMonth < num + num2 * 0f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.BelowAverage;
				}
				if (incomePerMonth < num + num2 * 0.8f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.AboveAverage;
				}
				if (incomePerMonth < num + num2 * 1.8f)
				{
					return TIHabSiteState.Statistics.SpaceResourceGrade.Good;
				}
				return TIHabSiteState.Statistics.SpaceResourceGrade.Great;
			}

			// Token: 0x06007A40 RID: 31296 RVA: 0x0031511C File Offset: 0x0031331C
			public static void Recalculate()
			{
				IEnumerable<TIHabSiteState> enumerable = GameStateManager.IterateByClass<TIHabSiteState>(false);
				TIHabSiteState.Statistics.ExpectedSpaceResourcesPerMonth = enumerable.ToDictionary<TIHabSiteState, TIHabSiteState, Dictionary<FactionResource, float>>((TIHabSiteState x) => x, delegate(TIHabSiteState habSite)
				{
					Dictionary<FactionResource, float> dictionary = habSite.SampleProductivityPerDay();
					int sampleCount = 100;
					for (int i = 0; i < sampleCount - 1; i++)
					{
						Dictionary<FactionResource, float> dictionary2 = habSite.SampleProductivityPerDay();
						foreach (FactionResource factionResource in dictionary2.Keys)
						{
							Dictionary<FactionResource, float> dictionary3 = dictionary;
							FactionResource factionResource2 = factionResource;
							dictionary3[factionResource2] += dictionary2[factionResource];
						}
					}
					return dictionary.ToDictionary<KeyValuePair<FactionResource, float>, FactionResource, float>((KeyValuePair<FactionResource, float> x) => x.Key, (KeyValuePair<FactionResource, float> x) => x.Value * 30.436874f / (float)sampleCount);
				});
				List<TIHabSiteState> sampleHabSites = (from x in enumerable
					group x by x.ref_spaceBody).SelectMany<IGrouping<TISpaceBodyState, TIHabSiteState>, TIHabSiteState>((IGrouping<TISpaceBodyState, TIHabSiteState> x) => x.Take_Random<TIHabSiteState>(1)).ToList<TIHabSiteState>();
				HashSet<FactionResource> basicSpaceResources = TIResourcesCost.basicSpaceResources;
				Dictionary<FactionResource, List<float>> incomes = basicSpaceResources.ToDictionary<FactionResource, FactionResource, List<float>>((FactionResource x) => x, (FactionResource resource) => sampleHabSites.Select<TIHabSiteState, float>((TIHabSiteState habSite) => TIHabSiteState.Statistics.ExpectedSpaceResourcesPerMonth[habSite][resource]).ToList<float>());
				incomes = incomes.Keys.ToDictionary<FactionResource, FactionResource, List<float>>((FactionResource x) => x, (FactionResource x) => incomes[x].Where<float>((float income) => income > ((x == FactionResource.Fissiles) ? 0.2f : 2f)).ToList<float>());
				TIHabSiteState.Statistics.SpaceResourcesPerMonth_Mean = basicSpaceResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource x) => x, (FactionResource x) => incomes[x].Sum() / (float)incomes[x].Count);
				Func<FactionResource, float> GetStandardDeviation = (FactionResource resource) => Mathf.Sqrt(incomes[resource].Sum<float>((float x) => Mathf.Pow(x - TIHabSiteState.Statistics.SpaceResourcesPerMonth_Mean[resource], 2f)) / (float)(incomes[resource].Count - 1));
				TIHabSiteState.Statistics.SpaceResourcesPerMonth_StandardDeviation = basicSpaceResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource x) => x, (FactionResource x) => GetStandardDeviation(x));
			}

			// Token: 0x04005A72 RID: 23154
			public static Dictionary<TIHabSiteState, Dictionary<FactionResource, float>> ExpectedSpaceResourcesPerMonth = new Dictionary<TIHabSiteState, Dictionary<FactionResource, float>>();

			// Token: 0x04005A73 RID: 23155
			public static Dictionary<FactionResource, float> SpaceResourcesPerMonth_Mean;

			// Token: 0x04005A74 RID: 23156
			public static Dictionary<FactionResource, float> SpaceResourcesPerMonth_StandardDeviation;

			// Token: 0x020013C4 RID: 5060
			public enum SpaceResourceGrade
			{
				// Token: 0x040071F2 RID: 29170
				None,
				// Token: 0x040071F3 RID: 29171
				Awful,
				// Token: 0x040071F4 RID: 29172
				Poor,
				// Token: 0x040071F5 RID: 29173
				BelowAverage,
				// Token: 0x040071F6 RID: 29174
				AboveAverage,
				// Token: 0x040071F7 RID: 29175
				Good,
				// Token: 0x040071F8 RID: 29176
				Great
			}
		}
	}
}
