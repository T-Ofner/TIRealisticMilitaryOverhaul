using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Poly2Tri;
using Unity.Entities;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000559 RID: 1369
	public class RegionController : MonoBehaviour
	{
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x000C01E9 File Offset: 0x000BE3E9
		// (set) Token: 0x06002430 RID: 9264 RVA: 0x000C01F1 File Offset: 0x000BE3F1
		public TIRegionState region { get; protected set; }

		// Token: 0x06002431 RID: 9265 RVA: 0x000C01FC File Offset: 0x000BE3FC
		public void Initialize(TIRegionState gamestate, NationController nationVis)
		{
			if (SceneManager.GetActiveScene().name == "RegionVisualizerTestScene")
			{
				if (!this.is3D)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject);
					gameObject.GetComponent<RegionController>().is3D = true;
					gameObject.GetComponent<RegionController>().Initialize(gamestate, nationVis);
				}
			}
			else
			{
				this.is3D = true;
			}
			this.region = gamestate;
			base.gameObject.name = this.region.mapRegionTemplate.dataName;
			this.mapVisualizer = nationVis.mapVisualizer;
			this.nationVisualizer = nationVis;
			string text = this.region.mapRegionTemplate.dataName.Remove(0, 4);
			this.outline = this.mapVisualizer.GetOutlineData(text);
			GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.OnRegionSelected), null, this.region, true, false);
			GameControl.eventManager.AddListener<RegionControlChanged>(new EventManager.EventDelegate<RegionControlChanged>(this.ChangeRegionOwner), null, this.region, false, false);
			GameControl.eventManager.AddListener<RegionFlashEvent>(new EventManager.EventDelegate<RegionFlashEvent>(this.FlashRegion), null, this.region, true, false);
			GameControl.eventManager.AddListener<OccupationStatusChange>(new EventManager.EventDelegate<OccupationStatusChange>(this.OnOccupationStatusChange), null, this.region, true, false);
			GameControl.eventManager.AddListener<CurrentOtherStateDeselected>(new EventManager.EventDelegate<CurrentOtherStateDeselected>(this.OnRegionDeselected), null, this.region, true, false);
			this.CreateVisualizers();
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x000C0356 File Offset: 0x000BE556
		private static MapColorationStyle mapColorationStyle
		{
			get
			{
				return GeneralControlsController.mapColorationStyle;
			}
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000C0360 File Offset: 0x000BE560
		protected Color GetRegionFillColor()
		{
			TINationState nation = this.nationVisualizer.nationState;
			switch (RegionController.mapColorationStyle)
			{
			default:
				return nation.template.color;
			case MapColorationStyle.byTerrain:
				return Colors.TransparentWhite;
			case MapColorationStyle.byExecutiveFaction:
				if (nation.executiveFaction != null)
				{
					Color color = nation.executiveFaction.template.color;
					return new Color(color.r, color.g, color.b, 0.5f);
				}
				return Colors.TransparentWhite;
			case MapColorationStyle.byFactionPopularity:
			{
				TIFactionIdeologyTemplate mostPopularIdeology = nation.GetMostPopularIdeology(true);
				float mostPopularFactionValue = nation.GetMostPopularFactionValue(true);
				if (!mostPopularIdeology.human || mostPopularIdeology.undecided)
				{
					return Colors.TransparentWhite;
				}
				Color color2 = TIFactionIdeologyTemplate.GetFactionByIdeologyTemplate(mostPopularIdeology).template.color;
				if (mostPopularFactionValue >= 0.5f)
				{
					return new Color(color2.r, color2.g, color2.b, 0.6f);
				}
				return new Color(color2.r, color2.g, color2.b, 0.5f);
			}
			case MapColorationStyle.byPopulation:
				if (RegionController.cachedFrame != TIFrameCounter.FrameCount)
				{
					RegionController.cachedMaxPopulation = Mathf.Log10(GameStateManager.AllRegions().Max<TIRegionState>((TIRegionState region) => region.population));
					RegionController.cachedMinPopulation = Mathf.Log10(GameStateManager.AllRegions().TopPercentage<TIRegionState, float>((TIRegionState x) => x.population, 0.9f).Min<TIRegionState>((TIRegionState region) => region.population));
					RegionController.cachedFrame = TIFrameCounter.FrameCount;
				}
				return Color.Lerp(Color.red, Color.green, (Mathf.Log10(this.region.population) - RegionController.cachedMinPopulation) / (RegionController.cachedMaxPopulation - RegionController.cachedMinPopulation));
			case MapColorationStyle.byInvestmentPoints:
				if (RegionController.cachedFrame != TIFrameCounter.FrameCount)
				{
					RegionController.cachedMaxIPs = GameStateManager.AllNations().Max<TINationState>((TINationState nation) => nation.BaseInvestmentPoints_month());
					RegionController.cachedFrame = TIFrameCounter.FrameCount;
				}
				return Color.Lerp(Color.red, Color.green, nation.BaseInvestmentPoints_month() / RegionController.cachedMaxIPs);
			case MapColorationStyle.byPerCapitaGDP:
				if (RegionController.cachedFrame != TIFrameCounter.FrameCount)
				{
					RegionController.cachedMinPerCapitaGDP = Mathf.Log10(GameStateManager.AllRegions().Min<TIRegionState>((TIRegionState region) => (float)region.regionalPerCapitaGDP));
					RegionController.cachedMaxPerCapitaGDP = Mathf.Log10(GameStateManager.AllRegions().Max<TIRegionState>((TIRegionState region) => (float)region.regionalPerCapitaGDP));
					RegionController.cachedFrame = TIFrameCounter.FrameCount;
				}
				return Color.Lerp(Color.red, Color.green, (Mathf.Log10((float)this.region.regionalPerCapitaGDP) - RegionController.cachedMinPerCapitaGDP) / (RegionController.cachedMaxPerCapitaGDP - RegionController.cachedMinPerCapitaGDP));
			case MapColorationStyle.byControlPoints:
				return Color.Lerp(Color.red, Color.green, (float)nation.controlPoints.Count / 6f);
			case MapColorationStyle.byMilitaryTechLevel:
				if (RegionController.cachedFrame != TIFrameCounter.FrameCount)
				{
					RegionController.cachedMaxMilitaryTechLevel = GameStateManager.AllNations().Max<TINationState>((TINationState nation) => nation.militaryTechLevel);
					RegionController.cachedFrame = TIFrameCounter.FrameCount;
				}
				return Color.Lerp(Color.red, Color.green, (nation.militaryTechLevel - 2.8f) / (RegionController.cachedMaxMilitaryTechLevel - 2.8f));
			case MapColorationStyle.byBoostIncome:
				if (RegionController.cachedFrame != TIFrameCounter.FrameCount)
				{
					RegionController.cachedMaxBoostIncome = GameStateManager.AllNations().Max<TINationState>((TINationState nation) => nation.boostIncome_year_dekatons);
					RegionController.cachedFrame = TIFrameCounter.FrameCount;
				}
				return Color.Lerp(Color.red, Color.green, nation.boostIncome_year_dekatons / RegionController.cachedMaxBoostIncome);
			case MapColorationStyle.byUnrest:
				return Color.Lerp(Color.green, Color.red, nation.unrest / 9f);
			case MapColorationStyle.byDemocracy:
				return Color.Lerp(Color.red, Color.green, nation.democracy / 10f);
			case MapColorationStyle.bySustainability:
			{
				float sustainability = this.region.nation.sustainability;
				if (sustainability <= 0f)
				{
					return Color.green;
				}
				if (sustainability < 0.33333334f)
				{
					return Color.blue;
				}
				if (sustainability < 0.6666667f)
				{
					return Color.yellow;
				}
				if (sustainability <= 1f)
				{
					return Colors.Orange;
				}
				return Color.red;
			}
			case MapColorationStyle.byXenoformingLevel:
				if (this.region.xenoforming.VisibleToFaction(GameControl.control.activePlayer))
				{
					return Color.Lerp(Colors.Blue, Color.red, this.region.xenoforming.xenoformingLevel / TIRegionXenoformingState.stage3Xenoforming);
				}
				return Colors.TransparentWhite;
			case MapColorationStyle.byIsFederatedNation:
				if (nation.inFederation)
				{
					return nation.federation.leadNation.template.color + new Color(0f, 0f, 0f, 1f);
				}
				return Colors.TransparentWhite;
			case MapColorationStyle.bySelectedNationAlliances:
				if (GeneralControlsController.UIOtherSelectedState == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == nation)
				{
					return nation.template.color;
				}
				if (nation.allies.Contains(GeneralControlsController.UIOtherSelectedState.ref_nation))
				{
					return Color.green;
				}
				if (nation.rivals.Contains(GeneralControlsController.UIOtherSelectedState.ref_nation))
				{
					return Colors.Orange;
				}
				if (nation.enemies.Contains(GeneralControlsController.UIOtherSelectedState.ref_nation))
				{
					return Color.red;
				}
				return Colors.TransparentWhite;
			case MapColorationStyle.bySelectedNationClaims:
				if (GeneralControlsController.UIOtherSelectedState == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == nation)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation.hostileClaims.Contains(this.region))
				{
					return Color.red;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation.claims.Contains(this.region) && GeneralControlsController.UIOtherSelectedState.ref_nation.HostileClaimDueToDemocracy(this.region))
				{
					return Colors.Orange;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation.claims.Contains(this.region))
				{
					return Color.green;
				}
				return Colors.TransparentWhite;
			case MapColorationStyle.bySelectedNationFederation:
				if (GeneralControlsController.UIOtherSelectedState == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == nation && !nation.inFederation)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation.inFederation)
				{
					if (nation.inFederation && nation.federation == GeneralControlsController.UIOtherSelectedState.ref_nation.federation)
					{
						return GeneralControlsController.UIOtherSelectedState.ref_nation.federation.leadNation.template.color + new Color(0f, 0f, 0f, 1f);
					}
					if (GeneralControlsController.UIOtherSelectedState.ref_nation.federation.CanAddNation(nation))
					{
						return Color.green;
					}
					if (!GeneralControlsController.UIOtherSelectedState.ref_nation.federation.MemberClaims(false).Any<TIRegionState>((TIRegionState x) => x.nation == nation))
					{
						if (!nation.nonHostileClaims.Any<TIRegionState>((TIRegionState x) => GeneralControlsController.UIOtherSelectedState.ref_nation.federation.members.Contains(x.nation)))
						{
							goto IL_08AC;
						}
					}
					return Color.yellow;
				}
				IL_08AC:
				return Colors.TransparentWhite;
			case MapColorationStyle.bySelectedNationCanJoinFederation:
				if (GeneralControlsController.UIOtherSelectedState == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == null)
				{
					return nation.template.color;
				}
				if (GeneralControlsController.UIOtherSelectedState.ref_nation == nation)
				{
					return nation.template.color;
				}
				if (!GeneralControlsController.UIOtherSelectedState.ref_nation.inFederation && nation.inFederation && nation.federation.CanAddNation(GeneralControlsController.UIOtherSelectedState.ref_nation))
				{
					return nation.federation.leadNation.template.color + new Color(0f, 0f, 0f, 1f);
				}
				return Colors.TransparentWhite;
			}
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000C0D00 File Offset: 0x000BEF00
		private void CreateVisualizers()
		{
			if (this.outline != null && this.defaultMaterial != null)
			{
				if (this.is3D)
				{
					this.Update3DShapeWithQuality(null);
				}
				else
				{
					this.regionOutlines = RegionUtility.CreateSegmentedPolysAsVectorLine(this.outline, 1f, 1f, null, null);
					List<Polygon> list = RegionUtility.VectorLineListToPolygonList(this.regionOutlines);
					foreach (Polygon polygon in list)
					{
						RegionUtility.TriangulatePolygon(polygon, null);
					}
					RegionUtility.Draw2DRegionPolyOutlines(this.regionOutlines, -0.0035f, base.transform);
					this.regionSurfacePoints = RegionUtility.MeshFromPolygon(list, false, -0.025f);
					int num = 0;
					foreach (Vector3[] array in this.regionSurfacePoints)
					{
						GameObject gameObject = RegionUtility.CreateSurface(this.region.templateName + num++.ToString() + "_surf", array, this.defaultMaterial);
						gameObject.transform.SetParent(base.transform, false);
						gameObject.transform.localPosition = new Vector3(0f, 0f, -0.0025f);
						gameObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
						this.regionSurfaces.Add(gameObject);
						this.surfaceRenderers.Add(gameObject.GetComponent<Renderer>());
						this.surfaceColliders.Add(gameObject.GetComponent<MeshCollider>());
					}
				}
				Color regionFillColor = this.GetRegionFillColor();
				if (regionFillColor.a > 0f)
				{
					this.SetBaselineTexture(regionFillColor);
				}
				this.RestoreRegionTexture();
			}
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000C0EF8 File Offset: 0x000BF0F8
		public void ChangeRegionOwner(RegionControlChanged e)
		{
			NationController nation = this.mapVisualizer.GetNation(e.oldNation.templateName);
			NationController nation2 = this.mapVisualizer.GetNation(e.newNation.templateName);
			nation.regionVisualizers.Remove(this);
			nation2.regionVisualizers.Add(this);
			this.nationVisualizer = nation2;
			base.transform.SetParent(this.nationVisualizer.transform);
			this.SetBaselineTexture(this.GetRegionFillColor());
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000C0F73 File Offset: 0x000BF173
		public bool GetCouncilorLocation(out Vector3 location)
		{
			if (this.tokenPositions.TryGetValue("Council", out location))
			{
				return true;
			}
			location = Vector3.zero;
			return false;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000C0F96 File Offset: 0x000BF196
		public bool GetArmyLocation(out Vector3 location)
		{
			if (this.tokenPositions.TryGetValue("Army", out location))
			{
				return true;
			}
			location = Vector3.zero;
			return false;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000C0FB9 File Offset: 0x000BF1B9
		public bool GetSeaLocation(out Vector3 location)
		{
			if (this.tokenPositions.TryGetValue("Sea", out location))
			{
				return true;
			}
			location = Vector3.zero;
			return false;
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000C0FDC File Offset: 0x000BF1DC
		public List<MarkerController> GetMarkers(List<MarkerType> filterForTypes)
		{
			List<MarkerController> list = new List<MarkerController>();
			Func<MarkerController, bool> <>9__0;
			foreach (MarkerContainerController markerContainerController in this.markerContainers)
			{
				if (filterForTypes == null || filterForTypes.Count == 0)
				{
					list.AddRange(markerContainerController.GetMarkers());
				}
				else
				{
					List<MarkerController> list2 = list;
					IEnumerable<MarkerController> markers = markerContainerController.GetMarkers();
					Func<MarkerController, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (MarkerController x) => filterForTypes.Contains(x.markerType));
					}
					list2.AddRange(markers.Where<MarkerController>(func));
				}
			}
			return list;
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x000C1094 File Offset: 0x000BF294
		public List<IMarkerControl> GetIMarkerControllers()
		{
			return this.iMarkerControllers;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000C109C File Offset: 0x000BF29C
		public T GetIMarkerController<T>() where T : IMarkerControl
		{
			IMarkerControl markerControl = this.iMarkerControllers.FirstOrDefault<IMarkerControl>((IMarkerControl x) => x is T);
			if (markerControl == null)
			{
				return default(T);
			}
			return (T)((object)markerControl);
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x000C10E7 File Offset: 0x000BF2E7
		public ArmyMarkerController ArmyMarkerController
		{
			get
			{
				return this.GetIMarkerController<ArmyMarkerController>();
			}
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000C10F0 File Offset: 0x000BF2F0
		private string RegionTooltip(TooltipTrigger tip)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Global.2IC", new object[]
			{
				this.region.displayName,
				this.region.nation.displayName
			})).Append(" ").AppendLine(this.region.IconString(GameControl.control.activePlayer));
			switch (GeneralControlsController.mapColorationStyle)
			{
			case MapColorationStyle.byNation:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.populationInlineSpritePath,
					this.region.population.ToString("N0")
				}));
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					Loc.T("UI.Nation.GDP"),
					this.region.GDPstring
				}));
				goto IL_096F;
			case MapColorationStyle.byTerrain:
			case MapColorationStyle.bySelectedNationAlliances:
				goto IL_096F;
			case MapColorationStyle.byExecutiveFaction:
			case MapColorationStyle.byControlPoints:
			{
				using (IEnumerator<TIControlPoint> enumerator = this.region.nation.controlPoints.OrderByDescending<TIControlPoint, int>((TIControlPoint x) => x.positionInNation).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIControlPoint ticontrolPoint = enumerator.Current;
						StringBuilder stringBuilder2 = stringBuilder;
						string text = "UI.Region.2C";
						object[] array = new object[2];
						array[0] = ticontrolPoint.controlPointTypeDisplayName;
						int num = 1;
						TIFactionState faction = ticontrolPoint.faction;
						array[num] = ((faction != null) ? faction.displayNameCapitalizedWithColor : null) ?? "";
						stringBuilder2.AppendLine(Loc.T(text, array));
					}
					goto IL_096F;
				}
				break;
			}
			case MapColorationStyle.byFactionPopularity:
				break;
			case MapColorationStyle.byPopulation:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.populationInlineSpritePath,
					this.region.population.ToString("N0")
				}));
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					Loc.T("UI.Region.PopGrowth"),
					this.region.annualPopulationGrowth.ToPercent("P2")
				}));
				goto IL_096F;
			case MapColorationStyle.byInvestmentPoints:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.investmentInlineSpritePath,
					this.region.nation.BaseInvestmentPoints_month().ToString("N2")
				}));
				goto IL_096F;
			case MapColorationStyle.byPerCapitaGDP:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.perCapitaGDPInlineSpritePath,
					this.region.perCapitaGDPstr
				}));
				goto IL_096F;
			case MapColorationStyle.byMilitaryTechLevel:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.militaryTechInlineSpritePath,
					TIUtilities.FormatSmallNumber(this.region.nation.militaryTechLevel, 7, 0, true, false)
				}));
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					Loc.T("UI.Region.BasicDefenses"),
					TIUtilities.FormatSmallNumber(this.region.GenericLocalForcesDefenseLevel(true), 7, 0, true, false)
				}));
				goto IL_096F;
			case MapColorationStyle.byBoostIncome:
				if (this.region.boostPerYear_dekatons > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
					{
						TemplateManager.global.boostInlineSpritePath,
						TIUtilities.FormatSmallNumber(this.region.boostPerYear_dekatons, 7, 0, true, false)
					}));
				}
				if (this.region.missionControl > 0)
				{
					stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
					{
						TemplateManager.global.missionControlInlineSpritePath,
						this.region.missionControl.ToString("N0")
					}));
				}
				if (this.region.numSTOFighters > 0)
				{
					stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
					{
						TemplateManager.global.STO_InlineSpritePath,
						Loc.T("UI.Region.Slash", new object[]
						{
							this.region.availableSTOFighters.ToString("N0"),
							this.region.numSTOFighters.ToString("N0")
						})
					}));
					goto IL_096F;
				}
				goto IL_096F;
			case MapColorationStyle.byUnrest:
			{
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.unrestInlineSpritePath,
					this.region.nation.GetUnrestDescriptiveStringAndValue(1)
				}));
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.cohesionInlineSpritePath,
					this.region.nation.GetCohesionDescriptiveStringAndValue(1)
				}));
				List<TINationState> list = this.region.SecessionCandidates();
				if (list.Count > 0)
				{
					StringBuilder stringBuilder3 = stringBuilder;
					string text2 = "UI.Region.SecessionCandidates";
					object[] array2 = new object[1];
					array2[0] = TIUtilities.ConstructTextList(list.ConvertAll<TIGameState>((TINationState x) => x.ref_gameState), true, false);
					stringBuilder3.AppendLine(Loc.T(text2, array2));
					goto IL_096F;
				}
				goto IL_096F;
			}
			case MapColorationStyle.byDemocracy:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.democracyInlineSpritePath,
					this.region.nation.GetDemocracyDescriptiveStringAndValue(1)
				}));
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					TemplateManager.global.educationInlineSpritePath,
					this.region.nation.GetEducationDescriptiveStringAndValue(1)
				}));
				goto IL_096F;
			case MapColorationStyle.bySustainability:
				stringBuilder.AppendLine(Loc.T("UI.Region.2C", new object[]
				{
					this.region.nation.SustainabilityIconInlinePath(),
					TINationState.SustainabilityValueForDisplay(this.region.nation.sustainability)
				}));
				goto IL_096F;
			case MapColorationStyle.byXenoformingLevel:
				if (this.region.xenoforming.VisibleToFaction(GameControl.control.activePlayer))
				{
					stringBuilder.AppendLine(Loc.T(this.region.xenoforming.severityDescription));
					goto IL_096F;
				}
				goto IL_096F;
			case MapColorationStyle.byIsFederatedNation:
			case MapColorationStyle.bySelectedNationFederation:
			case MapColorationStyle.bySelectedNationCanJoinFederation:
			{
				if (this.region.nation.inFederation)
				{
					stringBuilder.AppendLine(Loc.T((this.region.nation.federation.leadNation == this.region.nation) ? "UI.Nation.FederationTooltipLeader" : "UI.Nation.FederationTooltipMember", new object[]
					{
						this.region.nation.displayNameWithArticleCapitalized,
						this.region.nation.federation.displayNameWithArticle,
						this.region.nation.federation.leadNation.displayNameWithArticle
					}));
					goto IL_096F;
				}
				List<TINationState> list2 = new List<TINationState>();
				foreach (TINationState tinationState in GameStateManager.AllExtantNations())
				{
					if (this.region.nation.CanFormFederation(tinationState))
					{
						list2.Add(tinationState);
					}
				}
				if (list2.Count > 0)
				{
					StringBuilder stringBuilder4 = stringBuilder;
					string text3 = "UI.Region.FormFederationCandidates";
					object[] array3 = new object[1];
					array3[0] = TIUtilities.ConstructTextList(list2.ConvertAll<TIGameState>((TINationState x) => x.ref_gameState), true, false);
					stringBuilder4.AppendLine(Loc.T(text3, array3));
					goto IL_096F;
				}
				List<TIFederationState> list3 = new List<TIFederationState>();
				foreach (TIFederationState tifederationState in from x in GameStateManager.IterateByClass<TIFederationState>(false)
					where x.members.Count > 0
					select x)
				{
					if (tifederationState.CanAddNation(this.region.nation))
					{
						list3.Add(tifederationState);
					}
				}
				if (list3.Count > 0)
				{
					StringBuilder stringBuilder5 = stringBuilder;
					string text4 = "UI.Region.JoinFederationCandidates";
					object[] array4 = new object[1];
					array4[0] = TIUtilities.ConstructTextList(list3.ConvertAll<TIGameState>((TIFederationState x) => x.ref_gameState), true, false);
					stringBuilder5.AppendLine(Loc.T(text4, array4));
					goto IL_096F;
				}
				goto IL_096F;
			}
			case MapColorationStyle.bySelectedNationClaims:
			{
				List<TINationState> breakawayCapitals2 = this.region.SecessionCandidates();
				stringBuilder.AppendLine(Loc.T("UI.Region.ClaimedBy", new object[] { TIUtilities.ConstructTextList(this.region.NationsWithClaim(false, true, true, false).Select<TINationState, string>(delegate(TINationState x)
				{
					if (breakawayCapitals2.Contains(x))
					{
						return new StringBuilder(x.displayName).Append(TIGlobalConfig.globalConfig.capitalRegionInlineSpritePath).ToString();
					}
					if (!x.ClaimWillBeHostile(this.region))
					{
						return x.displayName;
					}
					return new StringBuilder(TIUtilities.RedLine(x.displayName)).Append(TIGlobalConfig.globalConfig.unrestInlineSpritePath).ToString();
				}).ToList<string>(), true, false) }));
				goto IL_096F;
			}
			default:
				goto IL_096F;
			}
			stringBuilder.AppendLine(Loc.T("UI.Nation.PublicOpinionHeader"));
			foreach (TIFactionState tifactionState in from x in GameStateManager.AllHumanFactions()
				orderby x.isActivePlayer descending, this.region.nation.publicOpinion[x.ideology.ideology] descending
				select x)
			{
				stringBuilder.AppendLine(NationInfoController.BuildPublicOpinionLine(this.region.nation, tifactionState.ideology.ideology, true));
			}
			stringBuilder.AppendLine(NationInfoController.BuildPublicOpinionLine(this.region.nation, FactionIdeology.Undecided, true));
			IL_096F:
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TIRegionState)) && !GeneralControlsController.CurrentValidTarget(this.region))
				{
					TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
					if (uiselectedAssetState != null && uiselectedAssetState.isCouncilorState)
					{
						TIMissionTargeting timissionTargeting = GeneralControlsController.UITargetingMode as TIMissionTargeting;
						if (timissionTargeting != null)
						{
							stringBuilder.AppendLine();
							TIMissionTemplate missionTemplate = timissionTargeting.missionTemplate;
							stringBuilder.AppendLine(MarkerController.BuildInvalidTargetTooltip(missionTemplate.target.ValidateSingleTarget(missionTemplate, uiselectedAssetState.ref_councilor, this.region)));
						}
					}
				}
				else if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TINationState)) && !GeneralControlsController.CurrentValidTarget(this.region.nation))
				{
					TIGameState uiselectedAssetState2 = GeneralControlsController.UISelectedAssetState;
					if (uiselectedAssetState2 != null && uiselectedAssetState2.isCouncilorState)
					{
						TIMissionTargeting timissionTargeting2 = GeneralControlsController.UITargetingMode as TIMissionTargeting;
						if (timissionTargeting2 != null)
						{
							stringBuilder.AppendLine();
							TIMissionTemplate missionTemplate2 = timissionTargeting2.missionTemplate;
							stringBuilder.AppendLine(MarkerController.BuildInvalidTargetTooltip(missionTemplate2.target.ValidateSingleTarget(missionTemplate2, uiselectedAssetState2.ref_councilor, this.region.nation)));
						}
					}
				}
			}
			else
			{
				TIGameState uiselectedAssetState3 = GeneralControlsController.UISelectedAssetState;
				if (uiselectedAssetState3 != null && uiselectedAssetState3.isArmyState)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.Army.RightClickBehavior"));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000C1BF0 File Offset: 0x000BFDF0
		public void Update3DShapeWithQuality(float? quality = null)
		{
			if (quality != null)
			{
				RegionUtility.segmentationQuality = quality.Value;
			}
			float num = Time.realtimeSinceStartup;
			if (this.outline.regionShapes != null)
			{
				this.regionShapes = RegionUtility.ConvertVector3List(this.outline.regionShapes);
			}
			else
			{
				this.regionShapes = RegionUtility.CreateSegmentedPolysAsVector3(this.outline, null, null);
			}
			RegionController.timeSegmentingCurves += Time.realtimeSinceStartup - num;
			num = Time.realtimeSinceStartup;
			this.polyLatLons = RegionUtility.VectorListToPolygonList(this.regionShapes, this.region.templateName);
			RegionController.timePolyConvert += Time.realtimeSinceStartup - num;
			num = Time.realtimeSinceStartup;
			if (this.outline.regionSurfacePoints != null)
			{
				this.regionSurfacePoints = RegionUtility.ConvertVector3Array(this.outline.regionSurfacePoints);
			}
			else
			{
				foreach (Polygon polygon in this.polyLatLons)
				{
					RegionUtility.TriangulatePolygon(polygon, null);
				}
				this.regionSurfacePoints = RegionUtility.MeshFromPolygon(this.polyLatLons, true, -0.0025f);
			}
			RegionController.timeTriangulate += Time.realtimeSinceStartup - num;
			RegionController.timeDisplayOutline += Time.realtimeSinceStartup - num;
			num = Time.realtimeSinceStartup;
			if (this.polyLatLons.Count > 1)
			{
				this.surfaceContainer = this.NewContainer("Surface Container");
			}
			int num2 = 0;
			foreach (Vector3[] array in this.regionSurfacePoints)
			{
				GameObject gameObject = RegionUtility.CreateSurface(this.region.templateName + num2++.ToString() + "_surf", array, this.defaultMaterial);
				gameObject.transform.SetParent((this.polyLatLons.Count > 1) ? this.surfaceContainer : base.transform, false);
				gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
				gameObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
				gameObject.AddComponent<MeshCollider>();
				RegionClickHandler regionClickHandler = gameObject.AddComponent<RegionClickHandler>();
				this.regionTooltip = gameObject.AddComponent<TooltipTrigger>();
				this.regionTooltip.worldSpace = true;
				TooltipStyle tooltipStyle = Resources.Load<TooltipStyle>("TITooltipStyleSimple");
				this.regionTooltip.tooltipStyle = tooltipStyle;
				this.regionTooltip.neverRotate = false;
				this.regionTooltip.tipPosition = TipPosition.MouseTopLeftCorner;
				this.regionTooltip.minTextWidth = 100;
				this.regionTooltip.maxTextWidth = 400;
				this.mapVisualizer.regionTooltips.Add(this.regionTooltip);
				this.regionTooltip.SetDelegate("BodyText", () => this.RegionTooltip(this.regionTooltip));
				gameObject.transform.SetLayer(LayerMask.NameToLayer("Earth Regions"), true);
				regionClickHandler.owner = this;
				gameObject.AddComponent<RegionMeshBorderEffect>();
				this.regionSurfaces.Add(gameObject);
				this.surfaceRenderers.Add(gameObject.GetComponent<Renderer>());
				this.surfaceColliders.Add(gameObject.GetComponent<MeshCollider>());
			}
			RegionController.timeDisplayMesh += Time.realtimeSinceStartup - num;
			this.CreateLabelPositions();
			this.scalingVector = this.ComputeScalingVector();
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x000C1F88 File Offset: 0x000C0188
		private Transform NewContainer(string name)
		{
			Transform transform = new GameObject(name).transform;
			transform.position = Vector3.zero;
			transform.SetParent(base.transform, false);
			return transform;
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x000C1FB0 File Offset: 0x000C01B0
		private void CreateLabelPositions()
		{
			IEnumerable<TIMapGroupVisualizerTemplate> enumerable = TemplateManager.IterateByClass<TIMapGroupVisualizerTemplate>(true);
			if (this.outline.labelPositions.Count > 0)
			{
				this.tokenContainer = this.NewContainer("Token Container");
			}
			foreach (LabelPosition labelPosition in this.outline.labelPositions)
			{
				Transform transform = new GameObject(labelPosition.labelName).transform;
				transform.SetParent(this.tokenContainer, false);
				CurvedPolyPoint curvedPolyPoint = labelPosition.labelPosition;
				double num = (double)curvedPolyPoint.x;
				curvedPolyPoint = labelPosition.labelPosition;
				Vector3 vector = RegionUtility.ThreeDimFromTwoDimCartesian(num, (double)(-(double)curvedPolyPoint.y), 20.005f);
				this.tokenPositions[labelPosition.labelName] = vector;
				transform.localPosition = vector;
				transform.localRotation = Quaternion.LookRotation(-vector);
				if (this.mapVisualizer.markerContainerPrefab != null)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.mapVisualizer.markerContainerPrefab, transform, false);
					MarkerContainerController component = gameObject.GetComponent<MarkerContainerController>();
					TIMapGroupVisualizerTemplate timapGroupVisualizerTemplate = null;
					foreach (TIMapGroupVisualizerTemplate timapGroupVisualizerTemplate2 in enumerable)
					{
						if (timapGroupVisualizerTemplate2.mapGroupLabel == labelPosition.labelName)
						{
							timapGroupVisualizerTemplate = timapGroupVisualizerTemplate2;
							break;
						}
					}
					if (timapGroupVisualizerTemplate != null)
					{
						gameObject.name = timapGroupVisualizerTemplate.dataName;
						Component component2 = gameObject.AddComponent(timapGroupVisualizerTemplate.mapGroupControlType);
						component.transform.localScale = Vector3.one * timapGroupVisualizerTemplate.groupScale;
						component.InitializeWithRegionInfo(this, timapGroupVisualizerTemplate);
						IMarkerControl markerControl = component2 as IMarkerControl;
						if (markerControl != null)
						{
							markerControl.InitializeWithRegion(this, component);
							this.iMarkerControllers.Add(markerControl);
						}
						this.markerContainers.Add(component);
					}
				}
			}
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x000C21C0 File Offset: 0x000C03C0
		public void MouseUp()
		{
			World.Active.GetExistingManager<SpaceObjectSelection>().BlockThisFrame = true;
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
			if (World.Active.GetExistingManager<GameTimeManager>().currentSpeedIndex > 0)
			{
				TIUtilities.GotoGameState(this.region, false, true, true, true, false, -1f);
				return;
			}
			TIUtilities.GotoGameState(this.region, false, true, true, true, false, -1f);
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x000C2228 File Offset: 0x000C0428
		public void MouseOver()
		{
			if (!this.mouseOver)
			{
				this.mouseOver = true;
				this.SetHighlightTexture(this.nationVisualizer.nationState.template.color);
				if (GeneralControlsController.UITargetingMode != null)
				{
					IList<TIGameState> getPossibleTargets = GeneralControlsController.UITargetingMode.GetPossibleTargets;
					if (getPossibleTargets == null || !getPossibleTargets.Contains(this.region.nation.ref_gameState))
					{
						IList<TIGameState> getPossibleTargets2 = GeneralControlsController.UITargetingMode.GetPossibleTargets;
						if (getPossibleTargets2 == null || !getPossibleTargets2.Contains(this.region.ref_gameState))
						{
							TIInputManager.SetCursor(TIInputManager.targetCursor, true);
							return;
						}
					}
					TIInputManager.SetCursor(TIInputManager.targetCursorValid, true);
					return;
				}
			}
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x000C22CB File Offset: 0x000C04CB
		public void MouseExit()
		{
			if (this.mouseOver)
			{
				this.mouseOver = false;
				this.RestoreRegionTexture();
				if (GeneralControlsController.UITargetingMode != null)
				{
					TIInputManager.SetCursor(TIInputManager.targetCursor, true);
				}
			}
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x000C22F4 File Offset: 0x000C04F4
		private bool RegionContainsPoint(PolygonPoint point)
		{
			using (List<Polygon>.Enumerator enumerator = this.polyLatLons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Contains(point))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x000C2350 File Offset: 0x000C0550
		private Vector3 ComputeScalingVector()
		{
			this.boundRect = new Rect2D
			{
				MinX = double.PositiveInfinity,
				MaxX = double.NegativeInfinity,
				MinY = double.PositiveInfinity,
				MaxY = double.NegativeInfinity
			};
			foreach (Polygon polygon in this.polyLatLons)
			{
				Rect2D bounds = polygon.Bounds;
				if (bounds.MinX < this.boundRect.MinX)
				{
					this.boundRect.MinX = bounds.MinX;
				}
				if (bounds.MaxX > this.boundRect.MaxX)
				{
					this.boundRect.MaxX = bounds.MaxX;
				}
				if (bounds.MinY < this.boundRect.MinY)
				{
					this.boundRect.MinY = bounds.MinY;
				}
				if (bounds.MaxY > this.boundRect.MaxY)
				{
					this.boundRect.MaxY = bounds.MaxY;
				}
			}
			Point2D center = this.boundRect.GetCenter();
			return RegionUtility.ThreeDimFromTwoDimCartesian((double)center.Xf, (double)center.Yf, 20.005f);
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x000C24A4 File Offset: 0x000C06A4
		private void OnRegionSelected(RegionStateSelected e)
		{
			this.RestoreRegionTexture();
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000C24AC File Offset: 0x000C06AC
		public void OnRegionDeselected(CurrentOtherStateDeselected e)
		{
			this.RestoreRegionTexture();
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000C24B4 File Offset: 0x000C06B4
		public void RestoreRegionTexture()
		{
			this.mouseOver = false;
			if (!(GeneralControlsController.UIOtherSelectedState == this.region) && !(GeneralControlsController.UIOtherSelectedState == this.region.nation))
			{
				TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
				if (uiotherSelectedState == null || !uiotherSelectedState.isRegionState || !(GeneralControlsController.UIOtherSelectedState.ref_nation == this.region.nation))
				{
					if (GeneralControlsController.UIPlayerInTargetingMode && (GeneralControlsController.CurrentValidTarget(this.region) || GeneralControlsController.CurrentValidTarget(this.region.nation)))
					{
						this.SetAllowedTargetTexture(this.GetRegionFillColor());
						return;
					}
					if (this.region.IsFullyOccupied())
					{
						this.SetOccupiedTexture(this.GetRegionFillColor());
						return;
					}
					this.SetBaselineTexture(this.GetRegionFillColor());
					return;
				}
			}
			this.SetSelectedTexture(this.GetRegionFillColor());
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000C2586 File Offset: 0x000C0786
		public void OnOccupationStatusChange(OccupationStatusChange e)
		{
			this.RestoreRegionTexture();
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x000C2590 File Offset: 0x000C0790
		public void SetBaselineTexture(Color color)
		{
			this.SetTextureProperties(color, new int?(0), new float?(0.05f), new float?(0.05f), new float?(0.15f), true, new Vector2(250f, 250f), false, default(Vector2), new float?(color.a), 0.1f);
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x000C25F4 File Offset: 0x000C07F4
		public void SetHighlightTexture(Color color)
		{
			this.SetTextureProperties(color, new int?(2), new float?(0.15f), new float?(0.15f), new float?(0.5f), true, new Vector2(250f, 250f), false, default(Vector2), new float?(0.75f), 0.5f);
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x000C2658 File Offset: 0x000C0858
		public void SetSelectedTexture(Color color)
		{
			if (color.a == 0f)
			{
				color.a = 0.1f;
			}
			this.SetTextureProperties(color, new int?(2), new float?(0.05f), new float?(0.05f), new float?(0.5f), true, new Vector2(250f, 250f), false, default(Vector2), null, 0.3f);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000C26D4 File Offset: 0x000C08D4
		public void SetAllowedTargetTexture(Color color)
		{
			this.SetTextureProperties(color, new int?(0), new float?(0.05f), new float?(0.05f), new float?(0.5f), true, new Vector2(250f, 250f), false, default(Vector2), new float?(0.4f), 0.5f);
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000C2738 File Offset: 0x000C0938
		public void SetOccupiedTexture(Color color)
		{
			this.SetTextureProperties(color, new int?(3), new float?(0.05f), new float?(0.05f), new float?(0.3f), true, new Vector2(250f, 250f), false, default(Vector2), new float?(color.a), 0.1f);
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x000C279C File Offset: 0x000C099C
		private void SetTextureProperties(Color difColor, int? textureValue, float? xAnimSpeed, float? yAnimSpeed, float? patternOpacity, bool setTiling = false, Vector2 tiling = default(Vector2), bool setTilingOffset = false, Vector2 tilingOffset = default(Vector2), float? alpha = null, float emissionStrength = 0.1f)
		{
			if (this.customMaterial == null)
			{
				this.customMaterial = global::UnityEngine.Object.Instantiate<Material>(this.defaultMaterial);
				this.customMaterial.name = this.defaultMaterial.name + this.region.templateName;
				this.customMaterial.hideFlags = HideFlags.DontSave;
			}
			if (alpha != null)
			{
				difColor.a = alpha.Value;
			}
			this.customMaterial.color = difColor;
			Color color = difColor * Mathf.LinearToGammaSpace(emissionStrength);
			this.customMaterial.SetColor("_EmissionColor", color);
			if (xAnimSpeed != null)
			{
				this.customMaterial.SetFloat("_SpeedX", xAnimSpeed.Value);
			}
			if (yAnimSpeed != null)
			{
				this.customMaterial.SetFloat("_SpeedY", yAnimSpeed.Value);
			}
			if (patternOpacity != null)
			{
				this.customMaterial.SetFloat("_PatternOpacity", patternOpacity.Value);
			}
			if (textureValue != null)
			{
				if (textureValue != null)
				{
					switch (textureValue.GetValueOrDefault())
					{
					case 1:
						this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_diamond"));
						goto IL_01DC;
					case 2:
						this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_dot"));
						goto IL_01DC;
					case 3:
						this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_thickstripe"));
						goto IL_01DC;
					case 4:
						this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_thinstripe"));
						goto IL_01DC;
					case 5:
						this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_solid_alpha25"));
						goto IL_01DC;
					}
				}
				this.customMaterial.SetTexture("_MainTex", Resources.Load<Texture>("pattern_solid"));
			}
			IL_01DC:
			if (setTiling)
			{
				this.customMaterial.SetTextureScale("_MainTex", tiling);
			}
			if (setTilingOffset)
			{
				this.customMaterial.SetTextureOffset("_MainTex", tilingOffset);
			}
			Color color2 = new Color(this.region.nation.template.color.r * 1.2f, this.region.nation.template.color.g * 1.2f, this.region.nation.template.color.b * 1.2f, 0.6f);
			this.customMaterial.SetColor("_BorderColor", color2);
			for (int i = 0; i < this.regionSurfaces.Count; i++)
			{
				this.surfaceRenderers[i].sharedMaterial = this.customMaterial;
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x000C2A5C File Offset: 0x000C0C5C
		public void SetWidth(float newWidth)
		{
			foreach (VectorLine vectorLine in this.regionOutlines)
			{
				vectorLine.SetWidth(newWidth);
				vectorLine.Draw3D();
			}
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x000C2AB4 File Offset: 0x000C0CB4
		public void SetLiftValue(float newLift)
		{
			base.transform.localPosition = newLift * this.scalingVector;
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x000C2AD0 File Offset: 0x000C0CD0
		public void EnableRegionVisualizers(bool enable = true)
		{
			for (int i = 0; i < this.regionSurfaces.Count; i++)
			{
				this.surfaceRenderers[i].enabled = enable;
				this.surfaceColliders[i].enabled = enable;
			}
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x000C2B17 File Offset: 0x000C0D17
		public void EnableMarkerVisualizers(bool enable = true)
		{
			this.tokenContainer.gameObject.SetActive(enable);
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x000C2B2A File Offset: 0x000C0D2A
		public void FlashRegion(RegionFlashEvent e)
		{
			base.StartCoroutine(this.FlashRegion());
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000C2B39 File Offset: 0x000C0D39
		public IEnumerator FlashRegion()
		{
			this.SetBaselineTexture(Color.white);
			yield return RegionController.delay1;
			this.RestoreRegionTexture();
			yield break;
		}

		// Token: 0x04001AED RID: 6893
		public Material defaultMaterial;

		// Token: 0x04001AEE RID: 6894
		public MapController mapVisualizer;

		// Token: 0x04001AEF RID: 6895
		[SerializeField]
		private NationController nationVisualizer;

		// Token: 0x04001AF0 RID: 6896
		[SerializeField]
		private TIRegionOutline outline;

		// Token: 0x04001AF1 RID: 6897
		private List<List<Vector3>> regionShapes;

		// Token: 0x04001AF2 RID: 6898
		private List<Vector3[]> regionSurfacePoints;

		// Token: 0x04001AF3 RID: 6899
		private List<Polygon> polyLatLons;

		// Token: 0x04001AF4 RID: 6900
		[SerializeField]
		private List<VectorLine> regionOutlines;

		// Token: 0x04001AF5 RID: 6901
		[SerializeField]
		private List<GameObject> regionSurfaces;

		// Token: 0x04001AF6 RID: 6902
		private List<Renderer> surfaceRenderers = new List<Renderer>();

		// Token: 0x04001AF7 RID: 6903
		private List<MeshCollider> surfaceColliders = new List<MeshCollider>();

		// Token: 0x04001AF8 RID: 6904
		[SerializeField]
		private Material customMaterial;

		// Token: 0x04001AF9 RID: 6905
		[SerializeField]
		private bool is3D;

		// Token: 0x04001AFA RID: 6906
		[SerializeField]
		private Transform tokenContainer;

		// Token: 0x04001AFB RID: 6907
		private Dictionary<string, Vector3> tokenPositions = new Dictionary<string, Vector3>();

		// Token: 0x04001AFC RID: 6908
		public List<MarkerContainerController> markerContainers = new List<MarkerContainerController>();

		// Token: 0x04001AFD RID: 6909
		private List<IMarkerControl> iMarkerControllers = new List<IMarkerControl>();

		// Token: 0x04001AFE RID: 6910
		[SerializeField]
		private Transform surfaceContainer;

		// Token: 0x04001AFF RID: 6911
		[SerializeField]
		private bool mouseOver;

		// Token: 0x04001B00 RID: 6912
		public TooltipTrigger regionTooltip;

		// Token: 0x04001B01 RID: 6913
		private bool heldValidTarget;

		// Token: 0x04001B02 RID: 6914
		public Vector3 scalingVector;

		// Token: 0x04001B03 RID: 6915
		[SerializeField]
		private Rect2D boundRect;

		// Token: 0x04001B04 RID: 6916
		public static float timeSegmentingCurves;

		// Token: 0x04001B05 RID: 6917
		public static float timePolyConvert;

		// Token: 0x04001B06 RID: 6918
		public static float timeAddInteriorPoints;

		// Token: 0x04001B07 RID: 6919
		public static float timeTriangulate;

		// Token: 0x04001B08 RID: 6920
		public static float timeDisplayOutline;

		// Token: 0x04001B09 RID: 6921
		public static float timeDisplayMesh;

		// Token: 0x04001B0A RID: 6922
		private static float cachedMaxPopulation;

		// Token: 0x04001B0B RID: 6923
		private static float cachedMinPopulation;

		// Token: 0x04001B0C RID: 6924
		private static float cachedMinPerCapitaGDP;

		// Token: 0x04001B0D RID: 6925
		private static float cachedMaxPerCapitaGDP;

		// Token: 0x04001B0E RID: 6926
		private static float cachedMaxMilitaryTechLevel;

		// Token: 0x04001B0F RID: 6927
		private static float cachedMaxBoostIncome;

		// Token: 0x04001B10 RID: 6928
		private static float cachedMaxIPs;

		// Token: 0x04001B11 RID: 6929
		private static int cachedFrame = -1;

		// Token: 0x04001B12 RID: 6930
		private static WaitForSeconds delay1 = new WaitForSeconds(1f);
	}
}
