using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D6 RID: 2006
	public static class AchievementEvents
	{
		// Token: 0x04002978 RID: 10616
		public const string resistWin = "resistWin";

		// Token: 0x04002979 RID: 10617
		public const string destroyWin = "destroyWin";

		// Token: 0x0400297A RID: 10618
		public const string escapeWin = "escapeWin";

		// Token: 0x0400297B RID: 10619
		public const string exploitWin = "exploitWin";

		// Token: 0x0400297C RID: 10620
		public const string cooperateWin = "cooperateWin";

		// Token: 0x0400297D RID: 10621
		public const string appeaseWin = "appeaseWin";

		// Token: 0x0400297E RID: 10622
		public const string submitWin = "submitWin";

		// Token: 0x0400297F RID: 10623
		public const string normalWin = "normalWin";

		// Token: 0x04002980 RID: 10624
		public const string veteranWin = "veteranWin";

		// Token: 0x04002981 RID: 10625
		public const string brutalWin = "brutalWin";

		// Token: 0x04002982 RID: 10626
		public const string allFactionWin = "allFactionWin";

		// Token: 0x04002983 RID: 10627
		public const string winPheonix = "winPheonix";

		// Token: 0x04002984 RID: 10628
		public const string buildTitan = "buildTitan";

		// Token: 0x04002985 RID: 10629
		public const string buildFirstShip = "buildFirstShip";

		// Token: 0x04002986 RID: 10630
		public const string buildShipHighDV = "buildShipHighDV";

		// Token: 0x04002987 RID: 10631
		public const string buildShipHighAccel = "buildShipHighAccel";

		// Token: 0x04002988 RID: 10632
		public const string startCampaign = "startCampaign";

		// Token: 0x04002989 RID: 10633
		public const string winCombatNoLosses = "winCombatNoLosses";

		// Token: 0x0400298A RID: 10634
		public const string loseCombatNoSurvivors = "loseCombatNoSurvivors";

		// Token: 0x0400298B RID: 10635
		public const string destroyMothership = "destroyMothership";

		// Token: 0x0400298C RID: 10636
		public const string recruitFullCouncil = "recruitFullCouncil";

		// Token: 0x0400298D RID: 10637
		public const string turnCouncilor = "turnCouncilor";

		// Token: 0x0400298E RID: 10638
		public const string upgradeShipClass = "upgradeShipClass";

		// Token: 0x0400298F RID: 10639
		public const string refitShip = "refitShip";

		// Token: 0x04002990 RID: 10640
		public const string stationStolen = "stationStolen";

		// Token: 0x04002991 RID: 10641
		public const string shipStolen = "shipStolen";

		// Token: 0x04002992 RID: 10642
		public const string stealStation = "stealStation";

		// Token: 0x04002993 RID: 10643
		public const string stealShip = "stealShip";

		// Token: 0x04002994 RID: 10644
		public const string controlStrongFleet = "controlStrongFleet";

		// Token: 0x04002995 RID: 10645
		public const string controlBigFleet = "controlBigFleet";

		// Token: 0x04002996 RID: 10646
		public const string controlFullCouncilTurned = "controlFullCouncilTurned";

		// Token: 0x04002997 RID: 10647
		public const string investigateCrash = "investigateCrash";

		// Token: 0x04002998 RID: 10648
		public const string buildHabSpace = "buildHabSpace";

		// Token: 0x04002999 RID: 10649
		public const string buildHabBase = "buildHabBase";

		// Token: 0x0400299A RID: 10650
		public const string winCombat = "winCombat";

		// Token: 0x0400299B RID: 10651
		public const string colonizeLuna = "colonizeLuna";

		// Token: 0x0400299C RID: 10652
		public const string colonizeMercury = "colonizeMercury";

		// Token: 0x0400299D RID: 10653
		public const string colonizeVenus = "colonizeVenus";

		// Token: 0x0400299E RID: 10654
		public const string colonizeLPoint = "colonizeLPoint";

		// Token: 0x0400299F RID: 10655
		public const string colonizeMars = "colonizeMars";

		// Token: 0x040029A0 RID: 10656
		public const string colonizeCeres = "colonizeCeres";

		// Token: 0x040029A1 RID: 10657
		public const string colonizeJupiter = "colonizeJupiter";

		// Token: 0x040029A2 RID: 10658
		public const string colonizeIo = "colonizeIo";

		// Token: 0x040029A3 RID: 10659
		public const string colonizeEuropa = "colonizeEuropa";

		// Token: 0x040029A4 RID: 10660
		public const string colonizeSaturn = "colonizeSaturn";

		// Token: 0x040029A5 RID: 10661
		public const string colonizeMimas = "colonizeMimas";

		// Token: 0x040029A6 RID: 10662
		public const string colonizeUranus = "colonizeUranus";

		// Token: 0x040029A7 RID: 10663
		public const string colonizeMiranda = "colonizeMiranda";

		// Token: 0x040029A8 RID: 10664
		public const string colonizeNeptune = "colonizeNeptune";

		// Token: 0x040029A9 RID: 10665
		public const string colonizePluto = "colonizePluto";

		// Token: 0x040029AA RID: 10666
		public const string colonizeHaumea = "colonizeHaumea";

		// Token: 0x040029AB RID: 10667
		public const string controlManyHabs = "controlManyHabs";

		// Token: 0x040029AC RID: 10668
		public const string colonizeAllMajorPlanets = "colonizeAllMajorPlanets";

		// Token: 0x040029AD RID: 10669
		public const string controlLaunchFacility = "controlLaunchFacility";

		// Token: 0x040029AE RID: 10670
		public const string controlNation = "controlNation";

		// Token: 0x040029AF RID: 10671
		public const string controlManyNations = "controlManyNations";

		// Token: 0x040029B0 RID: 10672
		public const string councilorIntoGround = "councilorIntoGround";

		// Token: 0x040029B1 RID: 10673
		public const string declareWar = "declareWar";

		// Token: 0x040029B2 RID: 10674
		public const string researchAllTechs = "researchAllTechs";

		// Token: 0x040029B3 RID: 10675
		public const string destroyMegafauna = "destroyMegafauna";

		// Token: 0x040029B4 RID: 10676
		public const string killCouncilor = "killCouncilor";

		// Token: 0x040029B5 RID: 10677
		public const string destroyAlienArmy = "destroyAlienArmy";

		// Token: 0x040029B6 RID: 10678
		public const string controlMegafauna = "controlMegafauna";

		// Token: 0x040029B7 RID: 10679
		public const string coup = "coup";

		// Token: 0x040029B8 RID: 10680
		public const string regimeChange = "regimeChange";

		// Token: 0x040029B9 RID: 10681
		public const string failEasyMission = "failEasyMission";

		// Token: 0x040029BA RID: 10682
		public const string captureCouncilor = "captureCouncilor";

		// Token: 0x040029BB RID: 10683
		public const string captureAlien = "captureAlien";

		// Token: 0x040029BC RID: 10684
		public const string researchAlienMovements = "researchAlienMovements";

		// Token: 0x040029BD RID: 10685
		public const string killAlien = "killAlien";

		// Token: 0x040029BE RID: 10686
		public const string investigateCouncilor = "investigateCouncilor";

		// Token: 0x040029BF RID: 10687
		public const string assaultHabMarines = "assaultHabMarines";

		// Token: 0x040029C0 RID: 10688
		public const string stackedCouncilor = "stackedCouncilor";

		// Token: 0x040029C1 RID: 10689
		public const string escapeAlienFleet = "escapeAlienFleet";

		// Token: 0x040029C2 RID: 10690
		public const string sabotageResearch = "sabotageResearch";

		// Token: 0x040029C3 RID: 10691
		public const string stealTechnology = "stealTechnology";

		// Token: 0x040029C4 RID: 10692
		public const string firstTransfer = "firstTransfer";

		// Token: 0x040029C5 RID: 10693
		public const string bombardment = "bombardment";

		// Token: 0x040029C6 RID: 10694
		public const string fireNukeBarrage = "fireNukeBarrage";

		// Token: 0x040029C7 RID: 10695
		public const string seaLevelRise = "seaLevelRise";

		// Token: 0x040029C8 RID: 10696
		public const string nuclearWinter = "nuclearWinter";

		// Token: 0x040029C9 RID: 10697
		public const string completeNukeProgram = "completeNukeProgram";

		// Token: 0x040029CA RID: 10698
		public const string councilorDeathNatural = "councilorDeathNatural";

		// Token: 0x040029CB RID: 10699
		public const string discoverVictory = "discoverVictory";

		// Token: 0x040029CC RID: 10700
		public const string researchPherocytes = "researchPherocytes";

		// Token: 0x040029CD RID: 10701
		public const string researchExotics = "researchExotics";

		// Token: 0x040029CE RID: 10702
		public const string killCouncilorSpace = "killCouncilorSpace";

		// Token: 0x040029CF RID: 10703
		public const string completeTrade = "completeTrade";

		// Token: 0x040029D0 RID: 10704
		public const string purgeExecutive = "purgeExecutive";

		// Token: 0x040029D1 RID: 10705
		public const string augment = "augment";

		// Token: 0x040029D2 RID: 10706
		public const string lowAtrocityWin = "lowAtrocityWin";

		// Token: 0x040029D3 RID: 10707
		public const string cometBase = "cometBase";

		// Token: 0x040029D4 RID: 10708
		public const string temperatureAnomaly = "temperatureAnomaly";

		// Token: 0x040029D5 RID: 10709
		public const string exofighterWin = "exofighterWin";

		// Token: 0x040029D6 RID: 10710
		public const string winBattleOutmatched = "winBattleOutmatched";

		// Token: 0x040029D7 RID: 10711
		public const string spacebodyPopulation = "spacebodyPopulation";

		// Token: 0x040029D8 RID: 10712
		public const string officersOnShip = "officersOnShip";

		// Token: 0x040029D9 RID: 10713
		public const string admiral = "admiral";

		// Token: 0x040029DA RID: 10714
		public const string unrestBreakaway = "unrestBreakaway";

		// Token: 0x040029DB RID: 10715
		public const string ramming = "ramming";

		// Token: 0x040029DC RID: 10716
		public static bool retrievedMicrosoftAchievements = false;

		// Token: 0x040029DD RID: 10717
		public static List<string> passedXBLAchievements = new List<string>();

		// Token: 0x02000F81 RID: 3969
		public enum Achievements
		{
			// Token: 0x04005DF6 RID: 24054
			resistWin = 1,
			// Token: 0x04005DF7 RID: 24055
			destroyWin,
			// Token: 0x04005DF8 RID: 24056
			escapeWin,
			// Token: 0x04005DF9 RID: 24057
			exploitWin,
			// Token: 0x04005DFA RID: 24058
			cooperateWin,
			// Token: 0x04005DFB RID: 24059
			appeaseWin,
			// Token: 0x04005DFC RID: 24060
			submitWin,
			// Token: 0x04005DFD RID: 24061
			normalWin,
			// Token: 0x04005DFE RID: 24062
			veteranWin,
			// Token: 0x04005DFF RID: 24063
			brutalWin,
			// Token: 0x04005E00 RID: 24064
			allFactionWin,
			// Token: 0x04005E01 RID: 24065
			winPheonix,
			// Token: 0x04005E02 RID: 24066
			buildTitan,
			// Token: 0x04005E03 RID: 24067
			buildFirstShip,
			// Token: 0x04005E04 RID: 24068
			buildShipHighDV,
			// Token: 0x04005E05 RID: 24069
			buildShipHighAccel,
			// Token: 0x04005E06 RID: 24070
			startCampaign,
			// Token: 0x04005E07 RID: 24071
			winCombatNoLosses,
			// Token: 0x04005E08 RID: 24072
			loseCombatNoSurvivors,
			// Token: 0x04005E09 RID: 24073
			destroyMothership,
			// Token: 0x04005E0A RID: 24074
			recruitFullCouncil,
			// Token: 0x04005E0B RID: 24075
			turnCouncilor,
			// Token: 0x04005E0C RID: 24076
			upgradeShipClass,
			// Token: 0x04005E0D RID: 24077
			refitShip,
			// Token: 0x04005E0E RID: 24078
			stationStolen,
			// Token: 0x04005E0F RID: 24079
			shipStolen,
			// Token: 0x04005E10 RID: 24080
			stealStation,
			// Token: 0x04005E11 RID: 24081
			stealShip,
			// Token: 0x04005E12 RID: 24082
			controlStrongFleet,
			// Token: 0x04005E13 RID: 24083
			controlBigFleet,
			// Token: 0x04005E14 RID: 24084
			controlFullCouncilTurned,
			// Token: 0x04005E15 RID: 24085
			investigateCrash,
			// Token: 0x04005E16 RID: 24086
			buildHabSpace,
			// Token: 0x04005E17 RID: 24087
			buildHabBase,
			// Token: 0x04005E18 RID: 24088
			winCombat,
			// Token: 0x04005E19 RID: 24089
			colonizeLuna,
			// Token: 0x04005E1A RID: 24090
			colonizeMercury,
			// Token: 0x04005E1B RID: 24091
			colonizeVenus,
			// Token: 0x04005E1C RID: 24092
			colonizeLPoint,
			// Token: 0x04005E1D RID: 24093
			colonizeMars,
			// Token: 0x04005E1E RID: 24094
			colonizeCeres,
			// Token: 0x04005E1F RID: 24095
			colonizeJupiter,
			// Token: 0x04005E20 RID: 24096
			colonizeIo,
			// Token: 0x04005E21 RID: 24097
			colonizeEuropa,
			// Token: 0x04005E22 RID: 24098
			colonizeSaturn,
			// Token: 0x04005E23 RID: 24099
			colonizeMimas,
			// Token: 0x04005E24 RID: 24100
			colonizeUranus,
			// Token: 0x04005E25 RID: 24101
			colonizeMiranda,
			// Token: 0x04005E26 RID: 24102
			colonizeNeptune,
			// Token: 0x04005E27 RID: 24103
			colonizePluto,
			// Token: 0x04005E28 RID: 24104
			colonizeHaumea,
			// Token: 0x04005E29 RID: 24105
			controlManyHabs,
			// Token: 0x04005E2A RID: 24106
			colonizeAllMajorPlanets,
			// Token: 0x04005E2B RID: 24107
			controlLaunchFacility,
			// Token: 0x04005E2C RID: 24108
			controlNation,
			// Token: 0x04005E2D RID: 24109
			controlManyNations,
			// Token: 0x04005E2E RID: 24110
			councilorIntoGround,
			// Token: 0x04005E2F RID: 24111
			declareWar,
			// Token: 0x04005E30 RID: 24112
			researchAllTechs,
			// Token: 0x04005E31 RID: 24113
			destroyMegafauna,
			// Token: 0x04005E32 RID: 24114
			killCouncilor,
			// Token: 0x04005E33 RID: 24115
			destroyAlienArmy,
			// Token: 0x04005E34 RID: 24116
			controlMegafauna,
			// Token: 0x04005E35 RID: 24117
			coup,
			// Token: 0x04005E36 RID: 24118
			regimeChange,
			// Token: 0x04005E37 RID: 24119
			failEasyMission,
			// Token: 0x04005E38 RID: 24120
			captureCouncilor,
			// Token: 0x04005E39 RID: 24121
			captureAlien,
			// Token: 0x04005E3A RID: 24122
			researchAlienMovements,
			// Token: 0x04005E3B RID: 24123
			killAlien,
			// Token: 0x04005E3C RID: 24124
			investigateCouncilor,
			// Token: 0x04005E3D RID: 24125
			assaultHabMarines,
			// Token: 0x04005E3E RID: 24126
			stackedCouncilor,
			// Token: 0x04005E3F RID: 24127
			escapeAlienFleet,
			// Token: 0x04005E40 RID: 24128
			sabotageResearch,
			// Token: 0x04005E41 RID: 24129
			stealTechnology,
			// Token: 0x04005E42 RID: 24130
			firstTransfer,
			// Token: 0x04005E43 RID: 24131
			bombardment,
			// Token: 0x04005E44 RID: 24132
			fireNukeBarrage,
			// Token: 0x04005E45 RID: 24133
			seaLevelRise,
			// Token: 0x04005E46 RID: 24134
			nuclearWinter,
			// Token: 0x04005E47 RID: 24135
			completeNukeProgram,
			// Token: 0x04005E48 RID: 24136
			councilorDeathNatural,
			// Token: 0x04005E49 RID: 24137
			discoverVictory,
			// Token: 0x04005E4A RID: 24138
			researchPherocytes,
			// Token: 0x04005E4B RID: 24139
			researchExotics,
			// Token: 0x04005E4C RID: 24140
			killCouncilorSpace,
			// Token: 0x04005E4D RID: 24141
			completeTrade,
			// Token: 0x04005E4E RID: 24142
			purgeExecutive,
			// Token: 0x04005E4F RID: 24143
			augment,
			// Token: 0x04005E50 RID: 24144
			lowAtrocityWin,
			// Token: 0x04005E51 RID: 24145
			cometBase,
			// Token: 0x04005E52 RID: 24146
			temperatureAnomaly,
			// Token: 0x04005E53 RID: 24147
			exofighterWin,
			// Token: 0x04005E54 RID: 24148
			winBattleOutmatched,
			// Token: 0x04005E55 RID: 24149
			spacebodyPopulation,
			// Token: 0x04005E56 RID: 24150
			officersOnShip,
			// Token: 0x04005E57 RID: 24151
			admiral,
			// Token: 0x04005E58 RID: 24152
			unrestBreakaway,
			// Token: 0x04005E59 RID: 24153
			ramming
		}
	}
}
