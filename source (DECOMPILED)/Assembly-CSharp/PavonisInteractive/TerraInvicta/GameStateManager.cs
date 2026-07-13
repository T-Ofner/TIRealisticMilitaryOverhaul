using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006EC RID: 1772
	public static class GameStateManager
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x000E28C2 File Offset: 0x000E0AC2
		public static bool CampaignHasAlienFaction()
		{
			return GameStateManager.AlienFaction() != null;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x000E28CF File Offset: 0x000E0ACF
		public static bool CampaignHasAlienProxy()
		{
			return GameStateManager.AlienProxy() != null;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000E28DC File Offset: 0x000E0ADC
		public static bool CampaignHasAlienAppeaser()
		{
			return GameStateManager.AlienAppeaser() != null;
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x000E28EC File Offset: 0x000E0AEC
		public static void ClearAllGameStates()
		{
			GameStateManager.nations = null;
			GameStateManager.regions = null;
			GameStateManager.factions = null;
			GameStateManager.humanFactions = null;
			GameStateManager.spaceBodies = null;
			GameStateManager.lagrangePoints = null;
			GameStateManager.naturalSpaceObjects = null;
			GameStateManager.orbits = null;
			GameStateManager.regionAlienEntities = null;
			GameStateManager.regionLookup = null;
			GameStateManager.nationLookup = null;
			GameStateManager.mapRegionLookup = null;
			GameStateManager.globalResearch = null;
			GameStateManager.globalValues = null;
			GameStateManager.notificationQueue = null;
			GameStateManager.promptQueue = null;
			GameStateManager.time = null;
			GameStateManager.effects = null;
			GameStateManager.missionPhase = null;
			GameStateManager.alienNation = null;
			GameStateManager.solState = null;
			GameStateManager.lowEarthOrbitStates = null;
			GameStateManager.nearEarthOrbitStates = null;
			GameStateManager.mercury = null;
			GameStateManager.venus = null;
			GameStateManager.earth = null;
			GameStateManager.luna = null;
			GameStateManager.mars = null;
			GameStateManager.ceres = null;
			GameStateManager.jupiter = null;
			GameStateManager.saturn = null;
			GameStateManager.uranus = null;
			GameStateManager.neptune = null;
			GameStateManager.innerSystemAsteroids = null;
			GameStateManager.innerAsteroidBelt = null;
			GameStateManager.midAsteroidBelt = null;
			GameStateManager.outerAsteroidBelt = null;
			GameStateManager.centaurs = null;
			GameStateManager.kuiperBeltObjects = null;
			GameStateManager.sunOrbitingLagrangePoints = null;
			GameStateManager.alienFaction = null;
			GameStateManager.alienProxyFaction = null;
			GameStateManager.alienAppeaserFaction = null;
			GameStateManager.activeIdeologies = null;
			GameStateManager.activeHumanIdeologies = null;
			GameStateManager.undecidedIdeology = null;
			GameStateManager.supraRegionMembers = null;
			GameStateManager.metaData = null;
			GameControl.SetActivePlayer(null);
			Dictionary<Type, Dictionary<GameStateID, TIGameState>> dictionary = GameStateManager.gamestates.ToDictionary<KeyValuePair<Type, Dictionary<GameStateID, TIGameState>>, Type, Dictionary<GameStateID, TIGameState>>((KeyValuePair<Type, Dictionary<GameStateID, TIGameState>> entry) => entry.Key, (KeyValuePair<Type, Dictionary<GameStateID, TIGameState>> entry) => new Dictionary<GameStateID, TIGameState>(entry.Value));
			foreach (Type type in dictionary.Keys)
			{
				foreach (GameStateID gameStateID in dictionary[type].Keys)
				{
					GameStateManager.RemoveGameState<TIGameState>(gameStateID, true);
				}
			}
			GameStateManager.templateCache.Clear();
			GameStateManager.gamestates.Clear();
			GameStateManager.currentID = new GameStateID(0);
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060029C0 RID: 10688 RVA: 0x000E2B10 File Offset: 0x000E0D10
		public static bool HasGamestates
		{
			get
			{
				return GameStateManager.gamestates.Count > 0;
			}
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x000E2B1F File Offset: 0x000E0D1F
		public static TISpaceBodyState Mercury()
		{
			if (GameStateManager.mercury == null)
			{
				GameStateManager.mercury = GameStateManager.FindByTemplate<TISpaceBodyState>("Mercury", false);
			}
			return GameStateManager.mercury;
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000E2B43 File Offset: 0x000E0D43
		public static TISpaceBodyState Venus()
		{
			if (GameStateManager.venus == null)
			{
				GameStateManager.venus = GameStateManager.FindByTemplate<TISpaceBodyState>("Venus", false);
			}
			return GameStateManager.venus;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x000E2B67 File Offset: 0x000E0D67
		public static TISpaceBodyState Earth()
		{
			if (GameStateManager.earth == null)
			{
				GameStateManager.earth = GameStateManager.FindByTemplate<TISpaceBodyState>("Earth", false);
			}
			return GameStateManager.earth;
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x000E2B8B File Offset: 0x000E0D8B
		public static TISpaceBodyState Luna()
		{
			if (GameStateManager.luna == null)
			{
				GameStateManager.luna = GameStateManager.FindByTemplate<TISpaceBodyState>("Luna", false);
			}
			return GameStateManager.luna;
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x000E2BAF File Offset: 0x000E0DAF
		public static TISpaceBodyState Mars()
		{
			if (GameStateManager.mars == null)
			{
				GameStateManager.mars = GameStateManager.FindByTemplate<TISpaceBodyState>("Mars", false);
			}
			return GameStateManager.mars;
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000E2BD3 File Offset: 0x000E0DD3
		public static TISpaceBodyState Ceres()
		{
			if (GameStateManager.ceres == null)
			{
				GameStateManager.ceres = GameStateManager.FindByTemplate<TISpaceBodyState>("Ceres", false);
			}
			return GameStateManager.ceres;
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x000E2BF7 File Offset: 0x000E0DF7
		public static TISpaceBodyState Jupiter()
		{
			if (GameStateManager.jupiter == null)
			{
				GameStateManager.jupiter = GameStateManager.FindByTemplate<TISpaceBodyState>("Jupiter", false);
			}
			return GameStateManager.jupiter;
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000E2C1B File Offset: 0x000E0E1B
		public static TISpaceBodyState Saturn()
		{
			if (GameStateManager.saturn == null)
			{
				GameStateManager.saturn = GameStateManager.FindByTemplate<TISpaceBodyState>("Saturn", false);
			}
			return GameStateManager.saturn;
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x000E2C3F File Offset: 0x000E0E3F
		public static TISpaceBodyState Uranus()
		{
			if (GameStateManager.uranus == null)
			{
				GameStateManager.uranus = GameStateManager.FindByTemplate<TISpaceBodyState>("Uranus", false);
			}
			return GameStateManager.uranus;
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x000E2C63 File Offset: 0x000E0E63
		public static TISpaceBodyState Neptune()
		{
			if (GameStateManager.neptune == null)
			{
				GameStateManager.neptune = GameStateManager.FindByTemplate<TISpaceBodyState>("Neptune", false);
			}
			return GameStateManager.neptune;
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x000E2C88 File Offset: 0x000E0E88
		public static List<TISpaceBodyState> Planets()
		{
			if (GameStateManager.planets == null)
			{
				GameStateManager.planets = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.objectType == SpaceObjectType.Planet
					select x).ToList<TISpaceBodyState>();
			}
			return GameStateManager.planets;
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000E2CD8 File Offset: 0x000E0ED8
		public static List<TILagrangePointState> SunOrbitingLangragePoints()
		{
			if (GameStateManager.sunOrbitingLagrangePoints == null)
			{
				GameStateManager.sunOrbitingLagrangePoints = (from x in GameStateManager.AllLagrangePoints()
					where x.barycenter.isSun
					select x).ToList<TILagrangePointState>();
			}
			return GameStateManager.sunOrbitingLagrangePoints;
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000E2D24 File Offset: 0x000E0F24
		public static List<TISpaceBodyState> InnerSystemAsteroids(bool includeSatellites)
		{
			if (GameStateManager.innerSystemAsteroids == null)
			{
				GameStateManager.innerSystemAsteroids = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.innerSystemAsteroid(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.innerSystemAsteroids.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.innerSystemAsteroids;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000E2DA4 File Offset: 0x000E0FA4
		public static List<TISpaceBodyState> InnerAsteroidBelt(bool includeSatellites)
		{
			if (GameStateManager.innerAsteroidBelt == null)
			{
				GameStateManager.innerAsteroidBelt = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.innerMainBeltAsteroid(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.innerAsteroidBelt.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.innerAsteroidBelt;
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000E2E24 File Offset: 0x000E1024
		public static List<TISpaceBodyState> MidAsteroidBelt(bool includeSatellites)
		{
			if (GameStateManager.midAsteroidBelt == null)
			{
				GameStateManager.midAsteroidBelt = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.midMainBeltAsteroid(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.midAsteroidBelt.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.midAsteroidBelt;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000E2EA4 File Offset: 0x000E10A4
		public static List<TISpaceBodyState> OuterAsteroidBelt(bool includeSatellites)
		{
			if (GameStateManager.outerAsteroidBelt == null)
			{
				GameStateManager.outerAsteroidBelt = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.outerMainBeltAsteroid(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.outerAsteroidBelt.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.outerAsteroidBelt;
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000E2F23 File Offset: 0x000E1123
		public static List<TISpaceBodyState> FullAsteroidBelt(bool includeSatellites)
		{
			List<TISpaceBodyState> list = new List<TISpaceBodyState>();
			list.AddRange(GameStateManager.InnerAsteroidBelt(includeSatellites));
			list.AddRange(GameStateManager.MidAsteroidBelt(includeSatellites));
			list.AddRange(GameStateManager.OuterAsteroidBelt(includeSatellites));
			return list;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000E2F50 File Offset: 0x000E1150
		public static List<TISpaceBodyState> Centaurs(bool includeSatellites)
		{
			if (GameStateManager.centaurs == null)
			{
				GameStateManager.centaurs = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.centaur(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.centaurs.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.centaurs;
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x000E2FD0 File Offset: 0x000E11D0
		public static List<TISpaceBodyState> KuiperBeltObjects(bool includeSatellites)
		{
			if (GameStateManager.kuiperBeltObjects == null)
			{
				GameStateManager.kuiperBeltObjects = (from x in GameStateManager.IterateByClass<TISpaceBodyState>(false)
					where x.kuiperBeltObject(true)
					select x).ToList<TISpaceBodyState>();
			}
			if (!includeSatellites)
			{
				return GameStateManager.kuiperBeltObjects.Where<TISpaceBodyState>((TISpaceBodyState x) => !x.isaMoon).ToList<TISpaceBodyState>();
			}
			return GameStateManager.kuiperBeltObjects;
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000E3050 File Offset: 0x000E1250
		public static List<List<TISpaceBodyState>> ColonizableSpaceBodiesByRegion()
		{
			return new List<List<TISpaceBodyState>>
			{
				new List<TISpaceBodyState> { GameStateManager.Mercury() },
				new List<TISpaceBodyState> { GameStateManager.Venus() },
				new List<TISpaceBodyState> { GameStateManager.Luna() },
				GameStateManager.InnerSystemAsteroids(true),
				new List<TISpaceBodyState>
				{
					GameStateManager.Mars(),
					GameStateManager.Mars().naturalSatellites[0],
					GameStateManager.Mars().naturalSatellites[1]
				},
				GameStateManager.InnerAsteroidBelt(true),
				GameStateManager.MidAsteroidBelt(true),
				GameStateManager.OuterAsteroidBelt(true),
				new List<TISpaceBodyState> { GameStateManager.Jupiter() },
				GameStateManager.Jupiter().AllNaturalSatellites.ToList<TISpaceBodyState>(),
				GameStateManager.Centaurs(true),
				new List<TISpaceBodyState> { GameStateManager.Saturn() },
				GameStateManager.Saturn().AllNaturalSatellites.ToList<TISpaceBodyState>(),
				new List<TISpaceBodyState> { GameStateManager.Uranus() },
				GameStateManager.Uranus().AllNaturalSatellites.ToList<TISpaceBodyState>(),
				new List<TISpaceBodyState> { GameStateManager.Neptune() },
				GameStateManager.Neptune().AllNaturalSatellites.ToList<TISpaceBodyState>(),
				GameStateManager.KuiperBeltObjects(true)
			};
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000E31DC File Offset: 0x000E13DC
		public static List<TIOrbitState> LEOStates()
		{
			if (GameStateManager.lowEarthOrbitStates == null)
			{
				GameStateManager.lowEarthOrbitStates = (from x in GameStateManager.IterateByClass<TIOrbitState>(false)
					where x.barycenter.isEarth && x.interfaceOrbit
					select x).ToList<TIOrbitState>();
			}
			return GameStateManager.lowEarthOrbitStates;
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000E322C File Offset: 0x000E142C
		public static List<TIOrbitState> NEOStates()
		{
			if (GameStateManager.nearEarthOrbitStates == null)
			{
				GameStateManager.nearEarthOrbitStates = GameStateManager.IterateByClass<TIOrbitState>(false).Where<TIOrbitState>(delegate(TIOrbitState x)
				{
					if (!x.barycenter.isEarth)
					{
						TINaturalSpaceObjectState barycenter = x.barycenter.barycenter;
						return barycenter != null && barycenter.isEarth;
					}
					return true;
				}).ToList<TIOrbitState>();
			}
			return GameStateManager.nearEarthOrbitStates;
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000E3279 File Offset: 0x000E1479
		public static TISpaceBodyState Sol()
		{
			if (GameStateManager.solState == null)
			{
				GameStateManager.solState = GameStateManager.FindByTemplate<TISpaceBodyState>("Sol", false);
			}
			return GameStateManager.solState;
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000E329D File Offset: 0x000E149D
		public static TIRegionState[] AllRegions()
		{
			if (GameStateManager.regions == null)
			{
				GameStateManager.regions = GameStateManager.GetAllGameStates<TIRegionState>(false);
			}
			return GameStateManager.regions;
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000E32B8 File Offset: 0x000E14B8
		public static List<TIRegionState> SupraRegionMembers(SupraRegion supraRegion)
		{
			if (GameStateManager.supraRegionMembers == null)
			{
				GameStateManager.supraRegionMembers = new Dictionary<SupraRegion, List<TIRegionState>>();
				foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
				{
					SupraRegion supraRegion2 = tiregionState.mapRegionTemplate.supraRegion;
					if (!GameStateManager.supraRegionMembers.ContainsKey(supraRegion2))
					{
						GameStateManager.supraRegionMembers.Add(supraRegion2, new List<TIRegionState>());
					}
					GameStateManager.supraRegionMembers[supraRegion2].Add(tiregionState);
				}
			}
			return GameStateManager.supraRegionMembers[supraRegion];
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000E3333 File Offset: 0x000E1533
		public static TINationState[] AllNations()
		{
			if (GameStateManager.nations == null)
			{
				GameStateManager.nations = GameStateManager.GetAllGameStates<TINationState>(false);
			}
			return GameStateManager.nations;
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000E334C File Offset: 0x000E154C
		public static Dictionary<string, TIRegionState> RegionLookup()
		{
			if (GameStateManager.regionLookup == null)
			{
				GameStateManager.regionLookup = new Dictionary<string, TIRegionState>();
				foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
				{
					GameStateManager.regionLookup[tiregionState.template.dataName] = tiregionState;
				}
			}
			return GameStateManager.regionLookup;
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000E33A0 File Offset: 0x000E15A0
		public static TIRegionState MapRegionLookup(string mapRegion)
		{
			if (mapRegion != null)
			{
				if (GameStateManager.mapRegionLookup == null)
				{
					GameStateManager.mapRegionLookup = new Dictionary<string, TIRegionState>();
					foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
					{
						GameStateManager.mapRegionLookup[tiregionState.mapRegionTemplateName] = tiregionState;
					}
				}
				if (GameStateManager.mapRegionLookup.ContainsKey(mapRegion))
				{
					return GameStateManager.mapRegionLookup[mapRegion];
				}
			}
			return null;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000E3404 File Offset: 0x000E1604
		public static Dictionary<string, TINationState> NationLookup()
		{
			if (GameStateManager.nationLookup == null)
			{
				GameStateManager.nationLookup = new Dictionary<string, TINationState>();
				foreach (TINationState tinationState in GameStateManager.AllNations())
				{
					GameStateManager.nationLookup[tinationState.template.dataName] = tinationState;
				}
			}
			return GameStateManager.nationLookup;
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x000E3455 File Offset: 0x000E1655
		public static IEnumerable<TINationState> AllExtantNations()
		{
			return from x in GameStateManager.AllNations()
				where x.extant
				select x;
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x000E3480 File Offset: 0x000E1680
		public static IEnumerable<TINationState> AllExtantHumanNations()
		{
			return from x in GameStateManager.AllNations()
				where x.extant && !x.alienNation
				select x;
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x000E34AB File Offset: 0x000E16AB
		public static IEnumerable<TINationState> AllNonExtantHumanNations()
		{
			return from x in GameStateManager.AllNations()
				where !x.extant && !x.alienNation
				select x;
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000E34D6 File Offset: 0x000E16D6
		public static IEnumerable<TINationState> AllHumanNations()
		{
			return from x in GameStateManager.AllNations()
				where !x.alienNation
				select x;
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000E3501 File Offset: 0x000E1701
		public static TIFactionState[] AllFactions()
		{
			if (GameStateManager.factions == null)
			{
				GameStateManager.factions = GameStateManager.GetAllGameStates<TIFactionState>(false);
			}
			return GameStateManager.factions;
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000E351A File Offset: 0x000E171A
		public static TIFactionIdeologyTemplate UndecidedIdeology()
		{
			if (GameStateManager.undecidedIdeology == null)
			{
				GameStateManager.undecidedIdeology = TemplateManager.IterateByClass<TIFactionIdeologyTemplate>(true).Single<TIFactionIdeologyTemplate>((TIFactionIdeologyTemplate x) => x.undecided);
			}
			return GameStateManager.undecidedIdeology;
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x000E3558 File Offset: 0x000E1758
		public static List<TIFactionIdeologyTemplate> ActiveIdeologies()
		{
			if (GameStateManager.activeIdeologies == null)
			{
				GameStateManager.activeIdeologies = (from x in GameStateManager.AllFactions()
					select x.ideology).ToList<TIFactionIdeologyTemplate>();
				GameStateManager.activeIdeologies.Add(GameStateManager.UndecidedIdeology());
				GameStateManager.activeIdeologies = GameStateManager.activeIdeologies.OrderBy<TIFactionIdeologyTemplate, int>((TIFactionIdeologyTemplate x) => x.sortOrder).ToList<TIFactionIdeologyTemplate>();
			}
			return GameStateManager.activeIdeologies;
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000E35E8 File Offset: 0x000E17E8
		public static List<TIFactionIdeologyTemplate> ActiveHumanIdeologies()
		{
			if (GameStateManager.activeHumanIdeologies == null)
			{
				GameStateManager.activeHumanIdeologies = (from x in GameStateManager.AllHumanFactions()
					select x.ideology).ToList<TIFactionIdeologyTemplate>();
				GameStateManager.activeHumanIdeologies.Add(GameStateManager.UndecidedIdeology());
				GameStateManager.activeHumanIdeologies = GameStateManager.activeHumanIdeologies.OrderBy<TIFactionIdeologyTemplate, int>((TIFactionIdeologyTemplate x) => x.sortOrder).ToList<TIFactionIdeologyTemplate>();
			}
			return GameStateManager.activeHumanIdeologies;
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000E3678 File Offset: 0x000E1878
		public static TIFactionState[] AllHumanFactions()
		{
			if (GameStateManager.humanFactions == null)
			{
				GameStateManager.humanFactions = (from x in GameStateManager.AllFactions()
					where !x.IsAlienFaction
					select x).ToArray<TIFactionState>();
			}
			return GameStateManager.humanFactions;
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000E36C4 File Offset: 0x000E18C4
		public static TISpaceBodyState[] AllSpaceBodies()
		{
			if (GameStateManager.spaceBodies == null)
			{
				GameStateManager.spaceBodies = GameStateManager.GetAllGameStates<TISpaceBodyState>(false);
			}
			return GameStateManager.spaceBodies;
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000E36DD File Offset: 0x000E18DD
		public static TILagrangePointState[] AllLagrangePoints()
		{
			if (GameStateManager.lagrangePoints == null)
			{
				GameStateManager.lagrangePoints = GameStateManager.GetAllGameStates<TILagrangePointState>(false);
			}
			return GameStateManager.lagrangePoints;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000E36F6 File Offset: 0x000E18F6
		public static TINaturalSpaceObjectState[] AllSpaceBodiesAndLPoints()
		{
			if (GameStateManager.naturalSpaceObjects == null)
			{
				List<TINaturalSpaceObjectState> list = new List<TINaturalSpaceObjectState>(GameStateManager.AllSpaceBodies());
				list.Remove(GameStateManager.Sol());
				list.AddRange(GameStateManager.AllLagrangePoints());
				GameStateManager.naturalSpaceObjects = list.ToArray();
			}
			return GameStateManager.naturalSpaceObjects;
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000E372F File Offset: 0x000E192F
		public static TIOrbitState[] AllOrbits()
		{
			if (GameStateManager.orbits == null)
			{
				GameStateManager.orbits = GameStateManager.GetAllGameStates<TIOrbitState>(false);
			}
			return GameStateManager.orbits;
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000E3748 File Offset: 0x000E1948
		public static TIRegionAlienEntityState[] AllAlienEntities()
		{
			if (GameStateManager.regionAlienEntities == null)
			{
				List<TIRegionAlienEntityState> list = new List<TIRegionAlienEntityState>();
				foreach (TIRegionAlienEntityState tiregionAlienEntityState in GameStateManager.IterateByClass<TIRegionAlienEntityState>(true))
				{
					list.Add(tiregionAlienEntityState);
				}
				GameStateManager.regionAlienEntities = list.ToArray();
			}
			return GameStateManager.regionAlienEntities;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000E37B4 File Offset: 0x000E19B4
		public static TINationState AlienNation()
		{
			if (GameStateManager.alienNation == null)
			{
				GameStateManager.alienNation = GameStateManager.FindByTemplate<TINationState>(TemplateManager.global.alienNationDataName, false);
			}
			return GameStateManager.alienNation;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000E37E0 File Offset: 0x000E19E0
		public static TIFactionState AlienFaction()
		{
			if (GameStateManager.alienFaction == null)
			{
				TIFactionState[] array = GameStateManager.AllFactions();
				TIFactionState tifactionState;
				if (array == null)
				{
					tifactionState = null;
				}
				else
				{
					tifactionState = array.FirstOrDefault<TIFactionState>((TIFactionState x) => x != null && x.IsAlienFaction);
				}
				GameStateManager.alienFaction = tifactionState;
				if (GameStateManager.alienFaction == null)
				{
					Log.Error("No Alien Faction Found.", Array.Empty<object>());
				}
			}
			return GameStateManager.alienFaction;
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000E3850 File Offset: 0x000E1A50
		public static TIFactionState AlienProxy()
		{
			if (GameStateManager.alienProxyFaction == null)
			{
				GameStateManager.alienProxyFaction = (from x in GameStateManager.AllHumanFactions()
					where x.ideology.willProxy > 0
					select x).MinBy<TIFactionState, int>((TIFactionState y) => y.ideology.willProxy);
				if (GameStateManager.alienProxyFaction == null)
				{
					Log.Error("No Alien Proxy Faction Selected.", Array.Empty<object>());
				}
				else
				{
					Log.Info("Set Alien Proxy Faction as " + GameStateManager.alienProxyFaction.displayName, Array.Empty<object>());
				}
			}
			return GameStateManager.alienProxyFaction;
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000E3900 File Offset: 0x000E1B00
		public static TIFactionState AlienAppeaser()
		{
			if (GameStateManager.alienAppeaserFaction == null)
			{
				GameStateManager.alienAppeaserFaction = (from x in GameStateManager.AllHumanFactions()
					where x.ideology.willAppease > 0
					select x).MinBy<TIFactionState, int>((TIFactionState y) => y.ideology.willAppease);
				if (GameStateManager.alienAppeaserFaction == null)
				{
					Log.Error("No Alien Appeaser Faction Selected.", Array.Empty<object>());
				}
				else
				{
					Log.Info("Set Alien Appeaser Faction as " + GameStateManager.alienAppeaserFaction.displayName, Array.Empty<object>());
				}
			}
			return GameStateManager.alienAppeaserFaction;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000E39B0 File Offset: 0x000E1BB0
		public static List<TIMissionState> AllActiveMissions()
		{
			return (from x in GameStateManager.AllFactions().SelectMany<TIFactionState, TICouncilorState>((TIFactionState x) => x.activeCouncilors)
				select x.activeMission into x
				where x != null
				select x).ToList<TIMissionState>();
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000E3A33 File Offset: 0x000E1C33
		public static List<TIControlPoint> AllActiveControlPoints()
		{
			return GameStateManager.AllExtantNations().SelectMany<TINationState, TIControlPoint>((TINationState x) => x.controlPoints).ToList<TIControlPoint>();
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x000E3A63 File Offset: 0x000E1C63
		public static TIGlobalResearchState GlobalResearch()
		{
			if (GameStateManager.globalResearch == null)
			{
				GameStateManager.globalResearch = GameStateManager.FindGameState<TIGlobalResearchState>();
			}
			return GameStateManager.globalResearch;
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000E3A81 File Offset: 0x000E1C81
		public static TIGlobalValuesState GlobalValues()
		{
			if (GameStateManager.globalValues == null)
			{
				GameStateManager.globalValues = GameStateManager.FindGameState<TIGlobalValuesState>();
			}
			return GameStateManager.globalValues;
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000E3A9F File Offset: 0x000E1C9F
		public static TINotificationQueueState NotificationQueue()
		{
			if (GameStateManager.notificationQueue == null)
			{
				GameStateManager.notificationQueue = GameStateManager.FindGameState<TINotificationQueueState>();
			}
			return GameStateManager.notificationQueue;
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000E3ABD File Offset: 0x000E1CBD
		public static TIPromptQueueState PromptQueue()
		{
			if (GameStateManager.promptQueue == null)
			{
				GameStateManager.promptQueue = GameStateManager.FindGameState<TIPromptQueueState>();
			}
			return GameStateManager.promptQueue;
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000E3ADB File Offset: 0x000E1CDB
		public static TIEffectsState Effects()
		{
			if (GameStateManager.effects == null)
			{
				GameStateManager.effects = GameStateManager.FindGameState<TIEffectsState>();
			}
			return GameStateManager.effects;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000E3AF9 File Offset: 0x000E1CF9
		public static TITimeState Time()
		{
			if (GameStateManager.time == null)
			{
				GameStateManager.time = GameStateManager.FindGameState<TITimeState>();
			}
			return GameStateManager.time;
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000E3B17 File Offset: 0x000E1D17
		public static TIMissionPhaseState MissionPhase()
		{
			if (GameStateManager.missionPhase == null)
			{
				GameStateManager.missionPhase = GameStateManager.FindGameState<TIMissionPhaseState>();
			}
			return GameStateManager.missionPhase;
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000E3B35 File Offset: 0x000E1D35
		public static TIMetadataState MetaData()
		{
			if (GameStateManager.metaData == null)
			{
				GameStateManager.metaData = GameStateManager.FindGameState<TIMetadataState>();
			}
			return GameStateManager.metaData;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000E3B53 File Offset: 0x000E1D53
		public static IEnumerable<T> IterateByClass<T>(bool allowChild = false) where T : TIGameState
		{
			Type type = typeof(T);
			Dictionary<GameStateID, TIGameState> dictionary;
			if (allowChild)
			{
				foreach (Type type2 in GameStateManager.gamestates.Keys)
				{
					if (type.IsAssignableFrom(type2))
					{
						dictionary = GameStateManager.gamestates[type2];
						foreach (TIGameState tigameState in dictionary.Values)
						{
							yield return tigameState as T;
						}
						Dictionary<GameStateID, TIGameState>.ValueCollection.Enumerator enumerator2 = default(Dictionary<GameStateID, TIGameState>.ValueCollection.Enumerator);
					}
				}
				Dictionary<Type, Dictionary<GameStateID, TIGameState>>.KeyCollection.Enumerator enumerator = default(Dictionary<Type, Dictionary<GameStateID, TIGameState>>.KeyCollection.Enumerator);
			}
			else if (GameStateManager.gamestates.TryGetValue(typeof(T), out dictionary))
			{
				foreach (TIGameState tigameState2 in dictionary.Values)
				{
					yield return tigameState2 as T;
				}
				Dictionary<GameStateID, TIGameState>.ValueCollection.Enumerator enumerator2 = default(Dictionary<GameStateID, TIGameState>.ValueCollection.Enumerator);
			}
			yield break;
			yield break;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000E3B64 File Offset: 0x000E1D64
		public static int GetCount<T>(bool allowChild = true) where T : TIGameState
		{
			int num = 0;
			Dictionary<GameStateID, TIGameState> dictionary;
			if (allowChild)
			{
				Type typeFromHandle = typeof(T);
				using (Dictionary<Type, Dictionary<GameStateID, TIGameState>>.Enumerator enumerator = GameStateManager.gamestates.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Type, Dictionary<GameStateID, TIGameState>> keyValuePair = enumerator.Current;
						if (typeFromHandle.IsAssignableFrom(keyValuePair.Key))
						{
							dictionary = GameStateManager.gamestates[keyValuePair.Key];
							num += dictionary.Count;
						}
					}
					return num;
				}
			}
			if (GameStateManager.gamestates.TryGetValue(typeof(T), out dictionary))
			{
				num = dictionary.Count;
			}
			return num;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000E3C0C File Offset: 0x000E1E0C
		public static T[] GetAllGameStates<T>(bool allowChild = true) where T : TIGameState
		{
			int num = 0;
			T[] array = new T[GameStateManager.GetCount<T>(allowChild)];
			foreach (T t in GameStateManager.IterateByClass<T>(allowChild))
			{
				array[num++] = t;
			}
			return array;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000E3C70 File Offset: 0x000E1E70
		public static bool RemoveGameState<T>(GameStateID ID, bool allowChild = false)
		{
			Dictionary<GameStateID, TIGameState> dictionary;
			if (GameStateManager.gamestates.TryGetValue(typeof(T), out dictionary) && dictionary.ContainsKey(ID))
			{
				dictionary[ID].exists = false;
				dictionary.Remove(ID);
				GameStateManager.gamestates[typeof(T)] = dictionary;
				return true;
			}
			if (allowChild)
			{
				Type typeFromHandle = typeof(T);
				foreach (KeyValuePair<Type, Dictionary<GameStateID, TIGameState>> keyValuePair in GameStateManager.gamestates)
				{
					if (typeFromHandle.IsAssignableFrom(keyValuePair.Key))
					{
						dictionary = GameStateManager.gamestates[keyValuePair.Key];
						if (dictionary.ContainsKey(ID))
						{
							dictionary[ID].exists = false;
							dictionary.Remove(ID);
							GameStateManager.gamestates[typeFromHandle] = dictionary;
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000E3D70 File Offset: 0x000E1F70
		public static T CreateNewGameState<T>() where T : TIGameState
		{
			return GameStateManager.CreateNewGameState(typeof(T)) as T;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000E3D8C File Offset: 0x000E1F8C
		private static TIGameState CreateNewGameState(Type T)
		{
			GameStateID gameStateID = (GameStateManager.currentID = GameStateID.op_Increment(GameStateManager.currentID));
			TIGameState tigameState = Activator.CreateInstance(T) as TIGameState;
			if (tigameState != null)
			{
				tigameState.ID = gameStateID;
				if (tigameState.Initialize())
				{
					GameStateManager.AddGameState(tigameState, T, false);
					tigameState.exists = true;
					return tigameState;
				}
			}
			return null;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000E3DE0 File Offset: 0x000E1FE0
		private static void AddGameState(TIGameState newGameState, Type type, bool replaceDuplicate = false)
		{
			Dictionary<GameStateID, TIGameState> dictionary;
			if (!GameStateManager.gamestates.TryGetValue(type, out dictionary))
			{
				GameStateManager.gamestates[type] = new Dictionary<GameStateID, TIGameState> { { newGameState.ID, newGameState } };
				return;
			}
			if (dictionary.ContainsKey(newGameState.ID) && !replaceDuplicate)
			{
				return;
			}
			dictionary.Add(newGameState.ID, newGameState);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000E3E3C File Offset: 0x000E203C
		public static T FindGameState<T>() where T : TIGameState
		{
			Dictionary<GameStateID, TIGameState> dictionary;
			if (GameStateManager.gamestates.TryGetValue(typeof(T), out dictionary))
			{
				int count = dictionary.Count;
				if (count == 0)
				{
					return default(T);
				}
				if (count != 1)
				{
					Debug.LogError(string.Format("More than one GameState of type {0}", typeof(T)));
				}
				using (Dictionary<GameStateID, TIGameState>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						return enumerator.Current as T;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000E3EEC File Offset: 0x000E20EC
		public static T FindGameState<T>(GameStateID ID, bool allowChild = false) where T : TIGameState
		{
			Dictionary<GameStateID, TIGameState> dictionary;
			TIGameState tigameState;
			if (GameStateManager.gamestates.TryGetValue(typeof(T), out dictionary) && dictionary.TryGetValue(ID, out tigameState))
			{
				return tigameState as T;
			}
			if (allowChild)
			{
				Type typeFromHandle = typeof(T);
				foreach (KeyValuePair<Type, Dictionary<GameStateID, TIGameState>> keyValuePair in GameStateManager.gamestates)
				{
					if (typeFromHandle.IsAssignableFrom(keyValuePair.Key))
					{
						dictionary = GameStateManager.gamestates[keyValuePair.Key];
						if (dictionary.TryGetValue(ID, out tigameState))
						{
							return tigameState as T;
						}
					}
				}
			}
			return default(T);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000E3FC0 File Offset: 0x000E21C0
		public static IEnumerable<T> FindGameStates<T>(IEnumerable<GameStateID> IDs, bool allowChild = false) where T : TIGameState
		{
			foreach (GameStateID gameStateID in IDs)
			{
				yield return GameStateManager.FindGameState<T>(gameStateID, allowChild);
			}
			IEnumerator<GameStateID> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000E3FD8 File Offset: 0x000E21D8
		public static TIGameState FindGameState(GameStateID ID)
		{
			foreach (Type type in GameStateManager.gamestates.Keys)
			{
				foreach (GameStateID gameStateID in GameStateManager.gamestates[type].Keys)
				{
					if (ID == gameStateID)
					{
						return GameStateManager.gamestates[type][gameStateID];
					}
				}
			}
			return null;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000E4090 File Offset: 0x000E2290
		public static Type FindType(GameStateID ID)
		{
			foreach (Type type in GameStateManager.gamestates.Keys)
			{
				foreach (GameStateID gameStateID in GameStateManager.gamestates[type].Keys)
				{
					if (ID == gameStateID)
					{
						return type;
					}
				}
			}
			return null;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000E4138 File Offset: 0x000E2338
		public static T FindByTemplate<T>(string template, bool allowChild = false) where T : TIGameState
		{
			if (string.IsNullOrEmpty(template))
			{
				return default(T);
			}
			Type typeFromHandle = typeof(T);
			if (!GameStateManager.templateCache.ContainsKey(typeFromHandle))
			{
				GameStateManager.templateCache[typeFromHandle] = new Dictionary<string, TIGameState>();
			}
			if (!GameStateManager.templateCache[typeFromHandle].ContainsKey(template))
			{
				TIGameState tigameState = (from gs in GameStateManager.IterateByClass<T>(allowChild)
					where gs.templateName == template
					select gs).FirstOrDefault<T>();
				if (!(tigameState != null))
				{
					return default(T);
				}
				GameStateManager.templateCache[typeFromHandle][template] = tigameState;
			}
			return GameStateManager.templateCache[typeFromHandle][template] as T;
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000E4217 File Offset: 0x000E2417
		public static IEnumerable<T> FindByTemplates<T>(IEnumerable<string> templates, bool allowChild = false) where T : TIGameState
		{
			foreach (string text in templates)
			{
				yield return GameStateManager.FindByTemplate<T>(text, allowChild);
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000E4230 File Offset: 0x000E2430
		public static bool SaveAllGameStates(string filepath, bool doNotOpenSaveMenu = false)
		{
			bool flag;
			try
			{
				if (!GameControl.control.skirmishMode)
				{
					GameStateManager.MetaData().SetValues();
					SaveStructure saveStructure = new SaveStructure
					{
						currentID = GameStateManager.currentID,
						gamestates = GameStateManager.gamestates
					};
					if (!TIPlayerProfileManager.compressSaves)
					{
						StreamWriter streamWriter = new StreamWriter(filepath);
						fsJsonPrinter.PrettyJson(StringSerializationAPI.Serialize(typeof(SaveStructure), saveStructure), streamWriter);
						streamWriter.Close();
					}
					else
					{
						using (FileStream fileStream = File.Create(filepath))
						{
							using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Compress))
							{
								using (StreamWriter streamWriter2 = new StreamWriter(gzipStream, Encoding.UTF8))
								{
									fsJsonPrinter.PrettyJson(StringSerializationAPI.Serialize(typeof(SaveStructure), saveStructure), streamWriter2);
								}
							}
						}
					}
					GameControl.eventManager.TriggerEvent(new SaveFilesChangedEvent(), null, Array.Empty<object>());
				}
				flag = true;
			}
			catch (Exception ex)
			{
				Log.Error("Failed to save file to path " + filepath + ex.Message, Array.Empty<object>());
				StringBuilder stringBuilder = new StringBuilder(ex.Message);
				if (ex.Message.Contains("Win32 IO returned 112"))
				{
					stringBuilder.AppendLine(Loc.T("UI.Options.SaveFailLowDiskSpace"));
				}
				if (!doNotOpenSaveMenu)
				{
					SaveMenuController.Singleton.DisplaySavingFailedDialog(stringBuilder.ToString());
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x000E43B4 File Offset: 0x000E25B4
		public static bool LoadAllGameStates(string filepath)
		{
			CoroutineDummy.Singleton.StopAll();
			SaveStructure saveStructure = SaveStructure.Load(filepath);
			if (saveStructure == null || saveStructure.gamestates == null)
			{
				Debug.LogError("Failed to load save, invalid data or incompatible game version");
				GameControl.control.viewMgr.GotoView(ViewType.MainMenu);
				GameControl.control.StartCoroutine(GameControl.PassErrorToStartScreen(Loc.T("UI.StartScreen.FailedToLoadSave"), Loc.T("UI.StartScreen.FailedToLoadSaveDescription")));
				return false;
			}
			GameStateManager.currentID = saveStructure.currentID;
			GameStateManager.gamestates = saveStructure.gamestates;
			return true;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000E4434 File Offset: 0x000E2634
		public static bool IsValid()
		{
			return GameStateManager.gamestates != null && GameStateManager.gamestates.Count > 0;
		}

		// Token: 0x04001FDD RID: 8157
		private static GameStateID currentID = new GameStateID(0);

		// Token: 0x04001FDE RID: 8158
		private static Dictionary<Type, Dictionary<GameStateID, TIGameState>> gamestates = new Dictionary<Type, Dictionary<GameStateID, TIGameState>>();

		// Token: 0x04001FDF RID: 8159
		private static readonly Dictionary<Type, Dictionary<string, TIGameState>> templateCache = new Dictionary<Type, Dictionary<string, TIGameState>>();

		// Token: 0x04001FE0 RID: 8160
		private static TINationState[] nations;

		// Token: 0x04001FE1 RID: 8161
		private static TIRegionState[] regions;

		// Token: 0x04001FE2 RID: 8162
		private static TIFactionState[] factions;

		// Token: 0x04001FE3 RID: 8163
		private static TIFactionState[] humanFactions;

		// Token: 0x04001FE4 RID: 8164
		private static TISpaceBodyState[] spaceBodies;

		// Token: 0x04001FE5 RID: 8165
		private static TILagrangePointState[] lagrangePoints;

		// Token: 0x04001FE6 RID: 8166
		private static TINaturalSpaceObjectState[] naturalSpaceObjects;

		// Token: 0x04001FE7 RID: 8167
		private static TIOrbitState[] orbits;

		// Token: 0x04001FE8 RID: 8168
		private static TIRegionAlienEntityState[] regionAlienEntities;

		// Token: 0x04001FE9 RID: 8169
		private static Dictionary<string, TIRegionState> regionLookup;

		// Token: 0x04001FEA RID: 8170
		private static Dictionary<string, TINationState> nationLookup;

		// Token: 0x04001FEB RID: 8171
		private static Dictionary<string, TIRegionState> mapRegionLookup;

		// Token: 0x04001FEC RID: 8172
		private static Dictionary<SupraRegion, List<TIRegionState>> supraRegionMembers;

		// Token: 0x04001FED RID: 8173
		private static TIGlobalResearchState globalResearch;

		// Token: 0x04001FEE RID: 8174
		private static TIGlobalValuesState globalValues;

		// Token: 0x04001FEF RID: 8175
		private static TINotificationQueueState notificationQueue;

		// Token: 0x04001FF0 RID: 8176
		private static TIPromptQueueState promptQueue;

		// Token: 0x04001FF1 RID: 8177
		private static TITimeState time;

		// Token: 0x04001FF2 RID: 8178
		private static TIEffectsState effects;

		// Token: 0x04001FF3 RID: 8179
		private static TIMissionPhaseState missionPhase;

		// Token: 0x04001FF4 RID: 8180
		private static TIMetadataState metaData;

		// Token: 0x04001FF5 RID: 8181
		private static TINationState alienNation;

		// Token: 0x04001FF6 RID: 8182
		private static TISpaceBodyState solState;

		// Token: 0x04001FF7 RID: 8183
		private static TISpaceBodyState mercury;

		// Token: 0x04001FF8 RID: 8184
		private static TISpaceBodyState venus;

		// Token: 0x04001FF9 RID: 8185
		private static TISpaceBodyState earth;

		// Token: 0x04001FFA RID: 8186
		private static TISpaceBodyState luna;

		// Token: 0x04001FFB RID: 8187
		private static TISpaceBodyState mars;

		// Token: 0x04001FFC RID: 8188
		private static TISpaceBodyState ceres;

		// Token: 0x04001FFD RID: 8189
		private static TISpaceBodyState jupiter;

		// Token: 0x04001FFE RID: 8190
		private static TISpaceBodyState saturn;

		// Token: 0x04001FFF RID: 8191
		private static TISpaceBodyState uranus;

		// Token: 0x04002000 RID: 8192
		private static TISpaceBodyState neptune;

		// Token: 0x04002001 RID: 8193
		private static List<TISpaceBodyState> planets;

		// Token: 0x04002002 RID: 8194
		private static List<TILagrangePointState> sunOrbitingLagrangePoints;

		// Token: 0x04002003 RID: 8195
		private static List<TISpaceBodyState> innerSystemAsteroids;

		// Token: 0x04002004 RID: 8196
		private static List<TISpaceBodyState> innerAsteroidBelt;

		// Token: 0x04002005 RID: 8197
		private static List<TISpaceBodyState> midAsteroidBelt;

		// Token: 0x04002006 RID: 8198
		private static List<TISpaceBodyState> outerAsteroidBelt;

		// Token: 0x04002007 RID: 8199
		private static List<TISpaceBodyState> centaurs;

		// Token: 0x04002008 RID: 8200
		private static List<TISpaceBodyState> kuiperBeltObjects;

		// Token: 0x04002009 RID: 8201
		private static List<TIOrbitState> lowEarthOrbitStates;

		// Token: 0x0400200A RID: 8202
		private static List<TIOrbitState> nearEarthOrbitStates;

		// Token: 0x0400200B RID: 8203
		private static List<TIFactionIdeologyTemplate> activeIdeologies;

		// Token: 0x0400200C RID: 8204
		private static List<TIFactionIdeologyTemplate> activeHumanIdeologies;

		// Token: 0x0400200D RID: 8205
		private static TIFactionIdeologyTemplate undecidedIdeology;

		// Token: 0x0400200E RID: 8206
		private static TIFactionState alienFaction;

		// Token: 0x0400200F RID: 8207
		private static TIFactionState alienProxyFaction;

		// Token: 0x04002010 RID: 8208
		private static TIFactionState alienAppeaserFaction;
	}
}
