using System;
using System.Text;
using FMOD.Studio;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;

// Token: 0x0200017A RID: 378
public class TICouncilorVoiceTemplate : TIDataTemplate
{
	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x0600058D RID: 1421 RVA: 0x00019E14 File Offset: 0x00018014
	public CouncilorGender eGender
	{
		get
		{
			string text = this.gender;
			if (text != null)
			{
				if (text == "M")
				{
					return CouncilorGender.Male;
				}
				if (text == "F")
				{
					return CouncilorGender.Female;
				}
			}
			return CouncilorGender.Nonbinary;
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x0600058E RID: 1422 RVA: 0x00019E4C File Offset: 0x0001804C
	public new string displayName
	{
		get
		{
			return Loc.T("UI.Councilor.VoiceCat", new object[]
			{
				Loc.T(new StringBuilder("TICouncilorVoiceTemplate.").Append(this.language).ToString()),
				Loc.T(new StringBuilder("TICouncilorVoiceTemplate.").Append(this.accent).ToString())
			});
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x0600058F RID: 1423 RVA: 0x00019EB0 File Offset: 0x000180B0
	public string displayIdx
	{
		get
		{
			return Loc.T("UI.Councilor.VoiceIdx", new object[]
			{
				Loc.T(new StringBuilder("UI.Councilor.").Append(this.gender).ToString()),
				(this.index + 1).ToString().ToString()
			});
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x06000590 RID: 1424 RVA: 0x00019F07 File Offset: 0x00018107
	public string category
	{
		get
		{
			return new StringBuilder(this.language).Append("_").Append(this.accent).ToString();
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06000591 RID: 1425 RVA: 0x00019F2E File Offset: 0x0001812E
	public string categoryGender
	{
		get
		{
			return new StringBuilder(this.language).Append("_").Append(this.accent).Append("_")
				.Append(this.gender)
				.ToString();
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00019F6C File Offset: 0x0001816C
	public void PlayMissionVoice(TIMissionTemplate missionTemplate, TICouncilorVoiceTemplate.VoiceMissionSituation voiceMissionSituation, bool onEarth, bool queueVoice = true)
	{
		if (this.councilorEventInstance.isValid() && (this.councilorEventInstance.IsPlaying() || missionTemplate == null))
		{
			return;
		}
		string text = string.Concat(new string[]
		{
			"event:/VO/",
			base.dataName.Replace('_', '/'),
			"/",
			missionTemplate.dataName,
			"/",
			voiceMissionSituation.ToString()
		});
		if (!AudioManager.VerifyPath(text, false))
		{
			if (voiceMissionSituation == TICouncilorVoiceTemplate.VoiceMissionSituation.Success)
			{
				text = string.Concat(new string[]
				{
					"event:/VO/",
					base.dataName.Replace('_', '/'),
					"/",
					missionTemplate.dataName,
					"/",
					TICouncilorVoiceTemplate.VoiceMissionSituation.Assigned.ToString()
				});
			}
			if (voiceMissionSituation == TICouncilorVoiceTemplate.VoiceMissionSituation.Aborted)
			{
				text = "event:/VO/" + base.dataName.Replace('_', '/') + "/Generic/" + TICouncilorVoiceTemplate.VoiceMissionSituation.MissionAbort.ToString();
			}
			if (voiceMissionSituation == TICouncilorVoiceTemplate.VoiceMissionSituation.Assigned)
			{
				text = "event:/VO/" + base.dataName.Replace('_', '/') + "/Selection/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionAssigned.ToString();
			}
			if (!AudioManager.VerifyPath(text, true))
			{
				return;
			}
		}
		if (!queueVoice)
		{
			this.councilorEventInstance.Stop(STOP_MODE.IMMEDIATE);
		}
		AudioManager.CreateFMODObjects(text, out this.councilorEventDescription, out this.councilorEventInstance);
		if (queueVoice)
		{
			VOController.Instance.AddVOToQueue(this.councilorEventInstance, onEarth);
			return;
		}
		if (this.councilorEventInstance.isValid())
		{
			this.councilorEventInstance.Play();
		}
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x0001A106 File Offset: 0x00018306
	public void PlayMissionVoice(TIMissionTemplate missionTemplate, TIMissionOutcome voiceMissionOutcome, bool onEarth)
	{
		if (voiceMissionOutcome == TIMissionOutcome.Failure || voiceMissionOutcome == TIMissionOutcome.CriticalFailure)
		{
			this.PlayMissionVoice(missionTemplate, TICouncilorVoiceTemplate.VoiceMissionSituation.Failure, onEarth, true);
			return;
		}
		if (voiceMissionOutcome == TIMissionOutcome.Success || voiceMissionOutcome == TIMissionOutcome.CriticalSuccess)
		{
			this.PlayMissionVoice(missionTemplate, TICouncilorVoiceTemplate.VoiceMissionSituation.Success, onEarth, true);
			return;
		}
		this.PlayMissionVoice(missionTemplate, TICouncilorVoiceTemplate.VoiceMissionSituation.Aborted, onEarth, true);
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x0001A138 File Offset: 0x00018338
	public void PlaySelectionVoice(TICouncilorState councilorState, bool onEarth)
	{
		bool flag = councilorState.turned && councilorState.faction != GameControl.control.activePlayer && councilorState.agentForFaction == GameControl.control.activePlayer;
		bool flag2 = true;
		if (this.councilorEventInstance.isValid() && (this.councilorEventInstance.IsPlaying() || councilorState == null))
		{
			return;
		}
		string text = "event:/VO/" + base.dataName.Replace('_', '/') + "/Selection";
		if (flag)
		{
			text += "Turncoat";
		}
		if (TIMissionPhaseState.InMissionPhase())
		{
			if (flag)
			{
				text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionGeneric.ToString();
			}
			else
			{
				text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionAssignmentPhase.ToString();
			}
		}
		else if (councilorState.HasMission)
		{
			text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionAssigned.ToString();
		}
		else if (councilorState.completedMission != null)
		{
			if (flag)
			{
				text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionGeneric.ToString();
			}
			else
			{
				text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionCompleted.ToString();
			}
		}
		else
		{
			text = text + "/" + TICouncilorVoiceTemplate.VoiceCouncilorSituation.MissionGeneric.ToString();
			flag2 = false;
		}
		if (!AudioManager.VerifyPath(text, flag2))
		{
			return;
		}
		AudioManager.CreateFMODObjects(text, out this.councilorEventDescription, out this.councilorEventInstance);
		VOController.Instance.AddVOToQueue(this.councilorEventInstance, onEarth);
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x0001A2D8 File Offset: 0x000184D8
	public bool ValidForCharacter(TICouncilorState councilorState, CouncilorGender gender, string language, string accent)
	{
		return this.enable && !councilorState.isAlien && (gender == CouncilorGender.Nonbinary || gender == this.eGender) && !(language != this.language) && !(accent != this.accent);
	}

	// Token: 0x04000581 RID: 1409
	public bool enable;

	// Token: 0x04000582 RID: 1410
	public bool specific_person;

	// Token: 0x04000583 RID: 1411
	public string language;

	// Token: 0x04000584 RID: 1412
	public string accent;

	// Token: 0x04000585 RID: 1413
	public int index;

	// Token: 0x04000586 RID: 1414
	public string gender;

	// Token: 0x04000587 RID: 1415
	private EventInstance councilorEventInstance;

	// Token: 0x04000588 RID: 1416
	private EventDescription councilorEventDescription;

	// Token: 0x02000AF9 RID: 2809
	public enum VoiceMissionSituation
	{
		// Token: 0x040048C3 RID: 18627
		Assigned,
		// Token: 0x040048C4 RID: 18628
		Success,
		// Token: 0x040048C5 RID: 18629
		Failure,
		// Token: 0x040048C6 RID: 18630
		Aborted,
		// Token: 0x040048C7 RID: 18631
		MissionAbort,
		// Token: 0x040048C8 RID: 18632
		MissionFailure
	}

	// Token: 0x02000AFA RID: 2810
	public enum VoiceCouncilorSituation
	{
		// Token: 0x040048CA RID: 18634
		MissionAssignmentPhase,
		// Token: 0x040048CB RID: 18635
		MissionAssigned,
		// Token: 0x040048CC RID: 18636
		MissionCompleted,
		// Token: 0x040048CD RID: 18637
		MissionGeneric
	}
}
