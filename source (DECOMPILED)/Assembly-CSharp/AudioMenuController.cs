using System;
using FMOD.Studio;
using FMODUnity;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000439 RID: 1081
public class AudioMenuController : MonoBehaviour
{
	// Token: 0x0600166C RID: 5740 RVA: 0x000729A8 File Offset: 0x00070BA8
	private void Start()
	{
		this.isInitializing = true;
		this.Init();
		this.LoadLocalizedText();
		this.isInitializing = false;
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000729C4 File Offset: 0x00070BC4
	public void Init()
	{
		this.volumeMasterSlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeMaster", (int)this.volumeMasterSlider.value);
		this.volumeMusicSlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeMusic", (int)this.volumeMusicSlider.value);
		this.volumeUISlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeUI", (int)this.volumeUISlider.value);
		this.volumeEffectsSlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeEffects", (int)this.volumeEffectsSlider.value);
		this.volumeVoiceSlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeVoice", (int)this.volumeVoiceSlider.value);
		this.volumeAmbienceSlider.value = (float)TIPlayerProfileManager.GetIntByKey("VolumeAmbience", (int)this.volumeAmbienceSlider.value);
		this.toggleMuteInBackgroundToggle.isOn = TIPlayerProfileManager.muteInBackground;
		this.volumeMasterValueText.text = this.volumeMasterSlider.value.ToString() + "%";
		this.volumeMusicValueText.text = this.volumeMusicSlider.value.ToString() + "%";
		this.volumeUIValueText.text = this.volumeUISlider.value.ToString() + "%";
		this.volumeEffectsValueText.text = this.volumeEffectsSlider.value.ToString() + "%";
		this.volumeVoiceValueText.text = this.volumeVoiceSlider.value.ToString() + "%";
		this.volumeAmbienceValueText.text = this.volumeAmbienceSlider.value.ToString() + "%";
		this.UpdateMasterVolume();
		this.UpdateMusicVolume();
		this.UpdateEffectsVolume();
		this.UpdateVoiceVolume();
		this.UpdateAmbienceVolume();
		this.UpdateUIVolume();
		this.initEventSFX = true;
		this.initEventVO = true;
		this.initEventAMB = true;
		this.initEventUI = true;
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00072BE0 File Offset: 0x00070DE0
	public void UpdateMasterVolume()
	{
		this.volumeMasterValueText.text = this.volumeMasterSlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedMasterVolume = this.volumeMasterSlider.value;
		BusManager.SetVolume(BusManager.Master, this.volumeMasterSlider.value / 100f);
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00072C40 File Offset: 0x00070E40
	public void UpdateMusicVolume()
	{
		this.volumeMusicValueText.text = this.volumeMusicSlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedMusicVolume = this.volumeMusicSlider.value;
		BusManager.SetVolume(BusManager.Music, this.volumeMusicSlider.value / 100f);
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x00072CA0 File Offset: 0x00070EA0
	public void UpdateEffectsVolume()
	{
		this.volumeEffectsValueText.text = this.volumeEffectsSlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedEffectsVolume = this.volumeEffectsSlider.value;
		BusManager.SetVolume(BusManager.SFX, this.volumeEffectsSlider.value / 100f);
		if (!this.eventInstanceSFX.isValid())
		{
			this.eventInstanceSFX = AudioManager.CreateFMODInstance("event:/SFX/Game_SFX/Ship_Fire/trig_SFX_BlasterMediumLoudHigh005MonoRR");
			this.eventInstanceSFX.set3DAttributes(base.transform.position.To3DAttributes());
		}
		if (this.initEventSFX && this.audioEffectDelay <= 0f)
		{
			this.PlaySFXEvent();
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x00072D54 File Offset: 0x00070F54
	public void UpdateVoiceVolume()
	{
		this.volumeVoiceValueText.text = this.volumeVoiceSlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedVoiceVolume = this.volumeVoiceSlider.value;
		BusManager.SetVolume(BusManager.Voice, this.volumeVoiceSlider.value / 100f);
		if (!this.eventInstanceVO.isValid())
		{
			this.eventInstanceVO = AudioManager.CreateFMODInstance("event:/VO/ENG/AMER/M/0/Selection/MissionAssigned");
		}
		if (this.initEventVO)
		{
			this.eventInstanceVO.Play(Camera.main.gameObject);
		}
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00072DF0 File Offset: 0x00070FF0
	public void UpdateAmbienceVolume()
	{
		this.volumeAmbienceValueText.text = this.volumeAmbienceSlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedAmbienceVolume = this.volumeAmbienceSlider.value;
		BusManager.SetVolume(BusManager.Ambient, this.volumeAmbienceSlider.value / 100f);
		if (!this.eventInstanceAMB.isValid())
		{
			this.eventInstanceAMB = AudioManager.CreateFMODInstance("event:/SFX/Environment/trig_SFX_AmbientPlanet");
		}
		this.ambientPlayTimer = 4f;
		if (this.initEventAMB)
		{
			this.eventInstanceAMB.Play(Camera.main.gameObject);
		}
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x00072E98 File Offset: 0x00071098
	public void UpdateUIVolume()
	{
		this.volumeUIValueText.text = this.volumeUISlider.value.ToString() + "%";
		TIPlayerProfileManager.requestedUIVolume = this.volumeUISlider.value;
		BusManager.SetVolume(BusManager.UI, this.volumeUISlider.value / 100f);
		BusManager.SetVolume(BusManager.UI_Special_UI_Reverb, this.volumeUISlider.value / 100f);
		if (this.initEventUI && this.audioEffectDelay <= 0f)
		{
			this.PlayUIEvent();
		}
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00072F2E File Offset: 0x0007112E
	public void UpdateOnToggleMuteInBackground()
	{
		TIPlayerProfileManager.muteInBackground = this.toggleMuteInBackgroundToggle.isOn;
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00072F54 File Offset: 0x00071154
	public void ApplyAudioSettings()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}
		TIPlayerProfileManager.SavePlayerConfig();
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x00072F70 File Offset: 0x00071170
	private void Update()
	{
		if (this.ambientPlayTimer > 0f)
		{
			this.ambientPlayTimer -= Time.deltaTime;
			if (this.ambientPlayTimer <= 0f)
			{
				this.eventInstanceAMB.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			}
		}
		if (this.audioEffectDelay > 0f)
		{
			this.audioEffectDelay -= Time.deltaTime;
		}
		if (Input.GetMouseButtonUp(0) && this.audioEffectDelay > 0f && this.playUIEffect)
		{
			this.PlayUIEvent();
		}
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x00072FF8 File Offset: 0x000711F8
	private void PlayUIEvent()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CombatWeaponCycle", false, false);
		}
		this.audioEffectDelay = 0.35f;
		this.playUIEffect = true;
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x00073020 File Offset: 0x00071220
	private void PlaySFXEvent()
	{
		this.eventInstanceSFX.Play(Camera.main.gameObject);
		this.audioEffectDelay = 0.5f;
		this.playUIEffect = false;
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x0007304C File Offset: 0x0007124C
	private void OnDisable()
	{
		if (this.eventInstanceAMB.isValid())
		{
			this.eventInstanceAMB.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		}
		if (this.eventInstanceVO.isValid())
		{
			this.eventInstanceVO.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		}
		if (this.eventInstanceSFX.isValid())
		{
			this.eventInstanceSFX.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		}
		this.playUIEffect = false;
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x000730B0 File Offset: 0x000712B0
	public void LoadLocalizedText()
	{
		this.volumeMasterTitle.text = Loc.T("UI.Options.AudioMaster");
		this.volumeMusicTitle.text = Loc.T("UI.Options.AudioMusic");
		this.volumeUITitle.text = Loc.T("UI.Options.AudioUI");
		this.volumeEffectsTitle.text = Loc.T("UI.Options.AudioEffects");
		this.volumeVoiceTitle.text = Loc.T("UI.Options.AudioVoice");
		this.volumeAmbienceTitle.text = Loc.T("UI.Options.AudioAmbience");
		this.toggleMuteInBackgroundTitle.text = Loc.T("UI.Options.MuteInBackground");
		this.applyChangesTitle.text = Loc.T("UI.Options.ApplyChanges");
	}

	// Token: 0x04001475 RID: 5237
	[Header("Option Titles")]
	public TextMeshProUGUI volumeMasterTitle;

	// Token: 0x04001476 RID: 5238
	public TextMeshProUGUI volumeMusicTitle;

	// Token: 0x04001477 RID: 5239
	public TextMeshProUGUI volumeUITitle;

	// Token: 0x04001478 RID: 5240
	public TextMeshProUGUI volumeEffectsTitle;

	// Token: 0x04001479 RID: 5241
	public TextMeshProUGUI volumeVoiceTitle;

	// Token: 0x0400147A RID: 5242
	public TextMeshProUGUI volumeAmbienceTitle;

	// Token: 0x0400147B RID: 5243
	public TextMeshProUGUI toggleMuteInBackgroundTitle;

	// Token: 0x0400147C RID: 5244
	public TextMeshProUGUI applyChangesTitle;

	// Token: 0x0400147D RID: 5245
	[Header("Volume Values")]
	public TextMeshProUGUI volumeMasterValueText;

	// Token: 0x0400147E RID: 5246
	public TextMeshProUGUI volumeMusicValueText;

	// Token: 0x0400147F RID: 5247
	public TextMeshProUGUI volumeUIValueText;

	// Token: 0x04001480 RID: 5248
	public TextMeshProUGUI volumeEffectsValueText;

	// Token: 0x04001481 RID: 5249
	public TextMeshProUGUI volumeVoiceValueText;

	// Token: 0x04001482 RID: 5250
	public TextMeshProUGUI volumeAmbienceValueText;

	// Token: 0x04001483 RID: 5251
	[Header("Sliders(Not the burgers)")]
	public Slider volumeMasterSlider;

	// Token: 0x04001484 RID: 5252
	public Slider volumeMusicSlider;

	// Token: 0x04001485 RID: 5253
	public Slider volumeUISlider;

	// Token: 0x04001486 RID: 5254
	public Slider volumeEffectsSlider;

	// Token: 0x04001487 RID: 5255
	public Slider volumeVoiceSlider;

	// Token: 0x04001488 RID: 5256
	public Slider volumeAmbienceSlider;

	// Token: 0x04001489 RID: 5257
	[Header("Toggles")]
	public Toggle toggleMuteInBackgroundToggle;

	// Token: 0x0400148A RID: 5258
	private EventInstance eventInstanceSFX;

	// Token: 0x0400148B RID: 5259
	private EventInstance eventInstanceVO;

	// Token: 0x0400148C RID: 5260
	private EventInstance eventInstanceAMB;

	// Token: 0x0400148D RID: 5261
	private bool initEventSFX;

	// Token: 0x0400148E RID: 5262
	private bool initEventVO;

	// Token: 0x0400148F RID: 5263
	private bool initEventAMB;

	// Token: 0x04001490 RID: 5264
	private bool initEventUI;

	// Token: 0x04001491 RID: 5265
	private bool playUIEffect;

	// Token: 0x04001492 RID: 5266
	private float audioEffectDelay;

	// Token: 0x04001493 RID: 5267
	private float ambientPlayTimer = 0.1f;

	// Token: 0x04001494 RID: 5268
	protected CanvasManager canvasManager;

	// Token: 0x04001495 RID: 5269
	private bool isInitializing = true;
}
