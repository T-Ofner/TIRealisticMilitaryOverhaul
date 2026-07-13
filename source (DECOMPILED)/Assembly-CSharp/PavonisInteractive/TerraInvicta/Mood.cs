using System;
using PavonisInteractive.TerraInvicta.Plugins;
using PavonisInteractive.TerraInvicta.Systems.Camera;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000902 RID: 2306
	public static class Mood
	{
		// Token: 0x0600580F RID: 22543 RVA: 0x00284958 File Offset: 0x00282B58
		public static void SetState(Mood.State state)
		{
			if (iCueDllHooks.Instance == null)
			{
				return;
			}
			if (state == Mood.State.None)
			{
				return;
			}
			Mood.State state2 = Mood.State.None;
			if (state - Mood.State.TRIN_FactionBlue > 6)
			{
				if (state - Mood.State.TRIN_Earth <= 2)
				{
					state2 = Mood.visualizationState;
					Mood.visualizationState = state;
				}
			}
			else
			{
				Mood.ClearState(Mood.State.TRIN_Menu);
				state2 = Mood.playerState;
				Mood.playerState = state;
			}
			if (state2 != state)
			{
				if (state2 != Mood.State.None)
				{
					Mood.ClearState(state2);
				}
				iCueDllHooks.Instance.SetState(state.ToString());
			}
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x002849C5 File Offset: 0x00282BC5
		public static void ClearState(Mood.State state)
		{
			if (iCueDllHooks.Instance == null)
			{
				return;
			}
			iCueDllHooks.Instance.ClearState(state.ToString());
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x002849E6 File Offset: 0x00282BE6
		public static void TriggerEvent(Mood.Event event_)
		{
			if (iCueDllHooks.Instance == null)
			{
				return;
			}
			iCueDllHooks.Instance.TriggerEvent(event_.ToString());
		}

		// Token: 0x06005812 RID: 22546 RVA: 0x00284A07 File Offset: 0x00282C07
		public static void BeginFactionEncounter(TIFactionState encounteredFaction)
		{
			Mood.encounterState = (Mood.State)encounteredFaction.template.encMood;
			Mood.SetState(Mood.encounterState);
		}

		// Token: 0x06005813 RID: 22547 RVA: 0x00284A23 File Offset: 0x00282C23
		public static void EndFactionEncounter()
		{
			Mood.ClearState(Mood.encounterState);
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x00284A2F File Offset: 0x00282C2F
		public static void UpdateActivePlayerState()
		{
			if (GameControl.control.activePlayer == null)
			{
				return;
			}
			Mood.SetState((Mood.State)GameControl.control.activePlayer.template.playerMood);
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x00284A60 File Offset: 0x00282C60
		public static void UpdateVisualizationState(bool dontReplaceZoomState = false)
		{
			if (dontReplaceZoomState && Mood.visualizationState == Mood.State.SDKL_Zoom)
			{
				return;
			}
			if (CameraManager.Singleton == null || !(CameraManager.Singleton.SelectedState != null) || CameraManager.Singleton.LOD != CameraManagerLOD.Surface)
			{
				Mood.SetState(Mood.State.TRIN_Space);
				return;
			}
			TISpaceObjectState ref_spaceObject = CameraManager.Singleton.SelectedState.ref_spaceObject;
			if (ref_spaceObject != null && ref_spaceObject.isEarth)
			{
				Mood.SetState(Mood.State.TRIN_Earth);
				return;
			}
			Mood.SetState(Mood.State.TRIN_Space);
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x00284AD4 File Offset: 0x00282CD4
		public static void GoodNews()
		{
			Mood.TriggerEvent(Mood.Event.SDKL_PulseBarGreen);
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x00284ADC File Offset: 0x00282CDC
		public static void BadNews()
		{
			Mood.TriggerEvent(Mood.Event.SDKL_PulseBarRed);
		}

		// Token: 0x04003FC4 RID: 16324
		private static Mood.State encounterState;

		// Token: 0x04003FC5 RID: 16325
		private static Mood.State playerState;

		// Token: 0x04003FC6 RID: 16326
		private static Mood.State visualizationState;

		// Token: 0x020011D4 RID: 4564
		public enum State
		{
			// Token: 0x04006795 RID: 26517
			None,
			// Token: 0x04006796 RID: 26518
			TRIN_FactionBlue,
			// Token: 0x04006797 RID: 26519
			TRIN_FactionRed,
			// Token: 0x04006798 RID: 26520
			TRIN_FactionOrange,
			// Token: 0x04006799 RID: 26521
			TRIN_FactionPurple,
			// Token: 0x0400679A RID: 26522
			TRIN_FactionCyan,
			// Token: 0x0400679B RID: 26523
			TRIN_FactionGreen,
			// Token: 0x0400679C RID: 26524
			TRIN_FactionYellow,
			// Token: 0x0400679D RID: 26525
			TRIN_EncounterBlue,
			// Token: 0x0400679E RID: 26526
			TRIN_EncounterRed,
			// Token: 0x0400679F RID: 26527
			TRIN_EncounterOrange,
			// Token: 0x040067A0 RID: 26528
			TRIN_EncounterPurple,
			// Token: 0x040067A1 RID: 26529
			TRIN_EncounterCyan,
			// Token: 0x040067A2 RID: 26530
			TRIN_EncounterGreen,
			// Token: 0x040067A3 RID: 26531
			TRIN_EncounterYellow,
			// Token: 0x040067A4 RID: 26532
			TRIN_Menu,
			// Token: 0x040067A5 RID: 26533
			TRIN_EncounterAliens,
			// Token: 0x040067A6 RID: 26534
			TRIN_Earth,
			// Token: 0x040067A7 RID: 26535
			TRIN_Space,
			// Token: 0x040067A8 RID: 26536
			SDKL_Zoom
		}

		// Token: 0x020011D5 RID: 4565
		public enum Event
		{
			// Token: 0x040067AA RID: 26538
			SDKL_Explosion,
			// Token: 0x040067AB RID: 26539
			SDKL_AlertEdgesRed,
			// Token: 0x040067AC RID: 26540
			SDKL_MushroomCloud,
			// Token: 0x040067AD RID: 26541
			SDKL_Alarm,
			// Token: 0x040067AE RID: 26542
			SDKL_PulseBarGreen,
			// Token: 0x040067AF RID: 26543
			SDKL_PulseBarRed
		}
	}
}
