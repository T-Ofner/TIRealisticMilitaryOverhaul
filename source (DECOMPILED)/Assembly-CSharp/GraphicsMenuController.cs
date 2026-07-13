using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

// Token: 0x0200043B RID: 1083
public class GraphicsMenuController : MonoBehaviour
{
	// Token: 0x06001681 RID: 5761 RVA: 0x000732EC File Offset: 0x000714EC
	private void Start()
	{
		this.isInitializing = true;
		this.mainCameraPostProcessingLayer = Camera.main.GetComponent<PostProcessLayer>();
		this.LoadLocalizedText();
		this.DisplayDefaults();
		this.LoadValidResolutions();
		Debug.Log("QualityLevel" + QualitySettings.GetQualityLevel().ToString());
		Debug.Log("Master Texture Limit" + QualitySettings.masterTextureLimit.ToString());
		Debug.Log("AA Mode: " + TIPlayerProfileManager.antiAliasingMode.ToString());
		Debug.Log("AntiAliasing:" + QualitySettings.antiAliasing.ToString());
		Debug.Log("VSYNC: " + QualitySettings.vSyncCount.ToString());
		Debug.Log("TextureStreaming: " + QualitySettings.streamingMipmapsActive.ToString());
		this.isInitializing = false;
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x000733D0 File Offset: 0x000715D0
	private void DisplayDefaults()
	{
		if (TIPlayerProfileManager.fatalError)
		{
			return;
		}
		this.qualitySettingsDropdown.value = int.Parse(TIPlayerProfileManager.GetValue("QualitySetting"));
		this.textureSettingsDropdown.value = int.Parse(TIPlayerProfileManager.GetValue("TextureQuality"));
		this.skyboxVariantDropdown.value = int.Parse(TIPlayerProfileManager.GetValue("SkyboxVariant"));
		this.skyboxVariantDropdown.captionText.text = this.skyboxVariantDropdown.options[this.skyboxVariantDropdown.value].text;
		this.antiAliasingSettingsDropdownLabel.text = TIPlayerProfileManager.GetValue("AntiAliasing");
		this.UpdateAntiAliasingMode(int.Parse(TIPlayerProfileManager.GetValue("AntiAliasingMode")));
		this.fullscreenSettingToggle.isOn = bool.Parse(TIPlayerProfileManager.GetValue("Fullscreen"));
		this.enableVSyncToggle.isOn = bool.Parse(TIPlayerProfileManager.GetValue("VSync"));
		this.textureStreamingToggle.isOn = bool.Parse(TIPlayerProfileManager.GetValue("TextureStreaming"));
		this.uiScaleSlider.SetValueWithoutNotify((float)int.Parse(TIPlayerProfileManager.GetValue("UIScaleSetting")));
		this.UIScaleValue.SetText((1080f / (float)TemplateManager.global.uiScaleValues[(int)this.uiScaleSlider.value]).ToPercent("P0"));
		this.accessibilityMagnifierToggle.isOn = bool.Parse(TIPlayerProfileManager.GetValue("EnableAccessibilityMagnifier"));
		this.confineCursorToggle.isOn = TIPlayerProfileManager.confineCursor;
		this.useCouncilorVideoToggle.isOn = TIPlayerProfileManager.useCouncilorVideo;
		if (TIUtilities.IsSteamDeck())
		{
			this.useCouncilorVideoToggle.gameObject.SetActive(false);
		}
		this.qualityDirty = false;
		this.textureDirty = false;
		this.antiAliasingDirty = false;
		this.antiAliasingModeDirty = false;
		this.resolutionDirty = false;
		this.fullscreenDirty = false;
		this.confineCursorDirty = false;
		this.textureStreamingDirty = false;
		this.useLargeUIScaleDirty = false;
		this.useAccessibilityMagnifierDirty = false;
		this.skyboxVariantDirty = false;
		this.useCouncilorVideoDirty = false;
		if (int.Parse(TIPlayerProfileManager.GetValue("QualitySetting")) == 99)
		{
			TIPlayerProfileManager.isCustomQuality = true;
			this.qualityLevelLabel.text = Loc.T("UI.Options.GraphicsCustom");
			return;
		}
		TIPlayerProfileManager.isCustomQuality = false;
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00073604 File Offset: 0x00071804
	private void LoadValidResolutions()
	{
		this.resolutionSettingsDropdown.ClearOptions();
		List<string> list = new List<string>();
		for (int i = Screen.resolutions.Length - 1; i > -1; i--)
		{
			list.Add(Screen.resolutions[i].ToString());
		}
		this.resolutionSettingsDropdown.AddOptions(list);
		for (int j = Screen.resolutions.Length - 1; j > -1; j--)
		{
			if (TIPlayerProfileManager.storedResolution.x == (float)Screen.resolutions[j].width && TIPlayerProfileManager.storedResolution.y == (float)Screen.resolutions[j].height && TIPlayerProfileManager.storedRefreshRate == Screen.resolutions[j].refreshRate)
			{
				this.resolutionSettingsDropdown.SetValueWithoutNotify(this.resolutionSettingsDropdown.options.Count - 1 - j);
			}
		}
		this.resolutionSettingsDropdownLabel.text = new StringBuilder(TIPlayerProfileManager.storedResolution.x.ToString()).Append(" x ").Append(TIPlayerProfileManager.storedResolution.y).Append(" @ ")
			.Append(TIPlayerProfileManager.storedRefreshRate)
			.Append("Hz")
			.ToString();
		this.UpdateCanIncreaseUIScale();
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00073744 File Offset: 0x00071944
	public void ChangeQualitySettings()
	{
		if (this.qualitySettingsDropdown.value == 0 && SystemInfo.graphicsMemorySize < 5000 && SystemInfo.graphicsMemorySize > 3000)
		{
			StartMenuController componentInParent = base.GetComponentInParent<StartMenuController>();
			if (componentInParent != null)
			{
				componentInParent.ToggleHardwareWarning(true);
			}
		}
		else if (this.qualitySettingsDropdown.value == 1 && SystemInfo.graphicsMemorySize < 3000)
		{
			StartMenuController componentInParent2 = base.GetComponentInParent<StartMenuController>();
			if (componentInParent2 != null)
			{
				componentInParent2.ToggleHardwareWarning(true);
			}
		}
		this.qualityDirty = true;
		TIPlayerProfileManager.isCustomQuality = false;
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x000737C4 File Offset: 0x000719C4
	public void ChangeTextureSettings()
	{
		if (this.textureSettingsDropdown.value == 0 && SystemInfo.graphicsMemorySize < 5000 && SystemInfo.graphicsMemorySize > 3000)
		{
			StartMenuController componentInParent = base.GetComponentInParent<StartMenuController>();
			if (componentInParent != null)
			{
				componentInParent.ToggleHardwareWarning(true);
			}
		}
		else if (this.textureSettingsDropdown.value == 1 && SystemInfo.graphicsMemorySize < 3000)
		{
			StartMenuController componentInParent2 = base.GetComponentInParent<StartMenuController>();
			if (componentInParent2 != null)
			{
				componentInParent2.ToggleHardwareWarning(true);
			}
		}
		this.textureDirty = true;
		TIPlayerProfileManager.isCustomQuality = true;
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x00073843 File Offset: 0x00071A43
	public void ChangeAntiAliasingSettings()
	{
		this.antiAliasingDirty = true;
		TIPlayerProfileManager.isCustomQuality = true;
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x00073854 File Offset: 0x00071A54
	public void ChangeAntiAliasingMode()
	{
		if (this.antiAliasingModeDropdown.value == 0)
		{
			this.antiAliasingTitle.gameObject.SetActive(true);
			this.RadeonAAWarningObject.SetActive(TIUtilities.HasRadeonGPU());
		}
		else
		{
			this.antiAliasingTitle.gameObject.SetActive(false);
			this.RadeonAAWarningObject.SetActive(false);
		}
		this.antiAliasingModeDirty = true;
		TIPlayerProfileManager.isCustomQuality = true;
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x000738BC File Offset: 0x00071ABC
	public void ChangeSkyboxVariant()
	{
		this.skyboxVariantDirty = true;
		RenderSettings.skybox = TIUtilities.assetLoader.LoadAsset<Material>(TemplateManager.global.skyboxes[this.skyboxVariantDropdown.value]);
		if (GameControl.loadcycle100)
		{
			CameraManager.Singleton.SetSkybox(this.skyboxVariantDropdown.value);
		}
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00073915 File Offset: 0x00071B15
	public void ChangeCouncilorVideoToggle()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.useCouncilorVideoDirty = true;
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x00073932 File Offset: 0x00071B32
	public void ChangeResolutionSettings()
	{
		this.resolutionDirty = true;
		this.UpdateCanIncreaseUIScale();
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x00073941 File Offset: 0x00071B41
	public void ToggleFullscreenMode()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.fullscreenModeSetting = this.fullscreenSettingToggle.isOn;
		this.fullscreenDirty = true;
		this.resolutionDirty = true;
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x00073976 File Offset: 0x00071B76
	public void ToggleCursorConfineMode()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.confineCursorDirty = true;
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x00073993 File Offset: 0x00071B93
	public void ToggleVSyncMode()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.vsyncDirty = true;
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x000739B0 File Offset: 0x00071BB0
	public void ToggleTextureStreaming()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.textureStreamingDirty = true;
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x000739D0 File Offset: 0x00071BD0
	public void ChangedLargeUIScale()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.UIScaleValue.SetText((1080f / (float)TemplateManager.global.uiScaleValues[(int)this.uiScaleSlider.value]).ToPercent("P0"));
		this.useLargeUIScaleDirty = true;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x00073A2B File Offset: 0x00071C2B
	public void ToggleAccessibilityMagnifier()
	{
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}
		this.useAccessibilityMagnifierDirty = true;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x00073A48 File Offset: 0x00071C48
	public void UpdateAntiAliasingText()
	{
		if (this.antiAliasingModeDropdown.value == 0)
		{
			if (QualitySettings.antiAliasing == 0)
			{
				this.antiAliasingSettingsDropdown.value = 0;
			}
			if (QualitySettings.antiAliasing == 2)
			{
				this.antiAliasingSettingsDropdown.value = 1;
			}
			if (QualitySettings.antiAliasing == 4)
			{
				this.antiAliasingSettingsDropdown.value = 2;
			}
			if (QualitySettings.antiAliasing == 8)
			{
				this.antiAliasingSettingsDropdown.value = 3;
				return;
			}
		}
		else
		{
			this.antiAliasingSettingsDropdown.value = 0;
		}
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x00073AC0 File Offset: 0x00071CC0
	public void UpdateAntiAliasingMode(int mode)
	{
		if (this.antiAliasingModeDropdown.value != mode)
		{
			this.antiAliasingModeDropdown.value = mode;
		}
		TIPlayerProfileManager.antiAliasingMode = this.antiAliasingModeDropdown.value;
		if (TIPlayerProfileManager.antiAliasingMode != 0)
		{
			this.antiAliasingSettingsDropdown.value = 0;
			if (this.antiAliasingModeDropdown.value == 1)
			{
				this.mainCameraPostProcessingLayer.antialiasingMode = PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing;
			}
			QualitySettings.antiAliasing = 0;
			this.antiAliasingTitle.gameObject.SetActive(false);
			this.RadeonAAWarningObject.SetActive(false);
			return;
		}
		this.mainCameraPostProcessingLayer.antialiasingMode = PostProcessLayer.Antialiasing.None;
		this.antiAliasingTitle.gameObject.SetActive(true);
		this.RadeonAAWarningObject.SetActive(TIUtilities.HasRadeonGPU());
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x00073B78 File Offset: 0x00071D78
	public void LoadLocalizedText()
	{
		this.qualitySettingsDropdown.options[0].text = Loc.T("UI.Options.GraphicsQuality0");
		this.qualitySettingsDropdown.options[1].text = Loc.T("UI.Options.GraphicsQuality1");
		this.qualitySettingsDropdown.options[2].text = Loc.T("UI.Options.GraphicsQuality2");
		this.textureSettingsDropdown.options[0].text = Loc.T("UI.Options.TextureQuality0");
		this.textureSettingsDropdown.options[1].text = Loc.T("UI.Options.TextureQuality1");
		this.textureSettingsDropdown.options[2].text = Loc.T("UI.Options.TextureQuality2");
		this.textureSettingsDropdown.options[3].text = Loc.T("UI.Options.TextureQuality3");
		this.antiAliasingModeDropdown.options[0].text = Loc.T("UI.Options.AntiAliasingMode0");
		this.antiAliasingModeDropdown.options[1].text = Loc.T("UI.Options.AntiAliasingMode1");
		this.antiAliasingModeDropdown.options[2].text = Loc.T("UI.Options.AntiAliasingMode2");
		this.skyboxVariantDropdown.options.Clear();
		foreach (string text in TemplateManager.global.skyboxes)
		{
			this.skyboxVariantDropdown.options.Add(new TMP_Dropdown.OptionData(text.Split(new char[] { '/' })[1]));
		}
		this.qualityTitle.text = Loc.T("UI.Options.GraphicsQuality");
		this.textureTitle.text = Loc.T("UI.Options.TextureQuality");
		this.antiAliasingTitle.text = Loc.T("UI.Options.AntiAliasingQuality");
		this.antiAliasingModeTitle.text = Loc.T("UI.Options.AntiAliasingMode");
		this.resolutionTitle.text = Loc.T("UI.Options.Resolution");
		this.fullscreenTitle.text = Loc.T("UI.Options.Fullscreen");
		this.confineCursorTitle.text = Loc.T("UI.Options.CursorConfine");
		this.enableVSyncTitle.text = Loc.T("UI.Options.VSync");
		this.textureStreamingTitle.text = Loc.T("UI.Options.TextureStreaming");
		this.UIScaleTitle.text = Loc.T("UI.Options.LargeUIScale");
		this.accessibilityMagnifierTitle.text = Loc.T("UI.Options.EnableAccessibilityMagnifier");
		this.skyboxVariantTitle.text = Loc.T("UI.Options.Skybox");
		this.applyChangesTitle.text = Loc.T("UI.Options.ApplyChanges");
		this.useCouncilorVideoTitle.text = Loc.T("UI.Options.UseCouncilorVideo");
		this.textureStreamingTT.SetDelegate("BodyText", () => Loc.T("UI.Options.TextureStreamingDescription"));
		this.uiScaleTT.SetDelegate("BodyText", () => Loc.T("UI.Options.UIScaleDescription"));
		this.accessibilityMagnifierTT.SetDelegate("BodyText", () => Loc.T("UI.Options.AccessibilityMagnifierDescription"));
		this.councilorVideoTT.SetDelegate("BodyText", () => Loc.T("UI.Options.UseCouncilorVideoTooltip"));
		this.RadeonAAWarningTT.SetDelegate("BodyText", () => Loc.T("UI.Options.RadeonAAWarning"));
		this.qualitySettingsDropdownLabel.text = (TIPlayerProfileManager.isCustomQuality ? Loc.T("UI.Options.GraphicsCustom") : this.qualitySettingsDropdown.options[this.qualitySettingsDropdown.value].text);
		this.textureSettingsDropdownLabel.text = this.textureSettingsDropdown.options[this.textureSettingsDropdown.value].text;
		this.antiAliasingModeDropdownLabel.text = Loc.T("UI.Options.AntiAliasingMode" + this.antiAliasingModeDropdown.value.ToString());
		this.antiAliasingSettingsDropdownLabel.text = this.antiAliasingSettingsDropdown.options[this.antiAliasingSettingsDropdown.value].text;
		this.UpdateAntiAliasingText();
		this.resolutionSettingsDropdownLabel.text = this.resolutionSettingsDropdown.options[this.resolutionSettingsDropdown.value].text;
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x00074044 File Offset: 0x00072244
	public void UpdateQualitySettings()
	{
		bool flag = true;
		if (!TIPlayerProfileManager.isCustomQuality && this.qualityDirty)
		{
			QualitySettings.SetQualityLevel(this.qualitySettingsDropdown.value, true);
			TIPlayerProfileManager.SetMipmapMemoryBudget();
			this.textureSettingsDropdown.value = QualitySettings.GetQualityLevel();
			this.UpdateAntiAliasingText();
			this.textureDirty = false;
			this.antiAliasingDirty = false;
			this.qualitySettingsDropdownLabel.text = this.qualitySettingsDropdown.options[this.qualitySettingsDropdown.value].text;
			TIPlayerProfileManager.isCustomQuality = false;
			this.qualityDirty = false;
			this.vsyncDirty = true;
		}
		if (TIPlayerProfileManager.isCustomQuality)
		{
			if (this.textureDirty)
			{
				QualitySettings.masterTextureLimit = this.textureSettingsDropdown.value;
				this.textureDirty = false;
			}
			if (this.antiAliasingDirty)
			{
				int num = 0;
				if (this.antiAliasingSettingsDropdown.value == 1)
				{
					num = 2;
				}
				if (this.antiAliasingSettingsDropdown.value == 2)
				{
					num = 4;
				}
				if (this.antiAliasingSettingsDropdown.value == 3)
				{
					num = 8;
				}
				if (this.antiAliasingModeDropdown.value == 0)
				{
					QualitySettings.antiAliasing = num;
					this.RadeonAAWarningObject.SetActive(TIUtilities.HasRadeonGPU());
				}
				else
				{
					this.RadeonAAWarningObject.SetActive(false);
				}
				this.antiAliasingDirty = false;
			}
			this.qualityLevelLabel.text = Loc.T("UI.Options.GraphicsCustom");
		}
		if (this.resolutionDirty)
		{
			int num2 = int.Parse(this.resolutionSettingsDropdown.options[this.resolutionSettingsDropdown.value].text.Split(new char[] { 'x' })[0]);
			int num3 = int.Parse(this.resolutionSettingsDropdown.options[this.resolutionSettingsDropdown.value].text.Split(new char[] { 'x' })[1].Split(new char[] { '@' })[0]);
			int num4 = int.Parse(Regex.Replace(this.resolutionSettingsDropdown.options[this.resolutionSettingsDropdown.value].text.Split(new char[] { '@' })[1], "[^0-9]", ""));
			if (!this.fullscreenModeSetting)
			{
				flag = false;
				base.StartCoroutine(this.HandleWindowedFixedResolutionChange(num2, num3, num4));
			}
			else
			{
				Screen.SetResolution(num2, num3, this.fullscreenModeSetting, num4);
			}
			TIPlayerProfileManager.SetCursorConfineMode(TIPlayerProfileManager.confineCursor);
			TIPlayerProfileManager.storedResolution = new Vector2((float)num2, (float)num3);
			TIPlayerProfileManager.storedRefreshRate = num4;
			this.resolutionDirty = false;
			if (GameControl.canvasStack != null)
			{
				GameControl.canvasStack.RefreshUltraWideScaling();
			}
		}
		if (this.fullscreenDirty)
		{
			this.fullscreenDirty = false;
			TIPlayerProfileManager.storedFullscreenMode = this.fullscreenSettingToggle.isOn;
		}
		if (this.confineCursorDirty)
		{
			this.confineCursorDirty = false;
			TIPlayerProfileManager.SetCursorConfineMode(this.confineCursorToggle.isOn);
		}
		if (this.vsyncDirty)
		{
			this.vsyncDirty = false;
			TIPlayerProfileManager.vsyncEnabled = this.enableVSyncToggle.isOn;
			QualitySettings.vSyncCount = (this.enableVSyncToggle.isOn ? 1 : 0);
		}
		if (this.antiAliasingModeDirty)
		{
			this.UpdateAntiAliasingMode(this.antiAliasingModeDropdown.value);
			this.antiAliasingModeDirty = false;
		}
		if (this.textureStreamingDirty)
		{
			this.textureStreamingDirty = false;
			TIPlayerProfileManager.useTextureStreaming = this.textureStreamingToggle.isOn;
		}
		if (this.useLargeUIScaleDirty)
		{
			this.useLargeUIScaleDirty = false;
			this.UpdateUIScaleSetting();
		}
		if (this.useAccessibilityMagnifierDirty)
		{
			this.useAccessibilityMagnifierDirty = false;
			this.UpdateAccessibilityMagnifierSetting();
		}
		if (this.skyboxVariantDirty)
		{
			this.skyboxVariantDirty = false;
			TIPlayerProfileManager.skyboxVariant = this.skyboxVariantDropdown.value;
			RenderSettings.skybox = TIUtilities.assetLoader.LoadAsset<Material>(TemplateManager.global.skyboxes[TIPlayerProfileManager.skyboxVariant]);
			if (GameControl.loadcycle100)
			{
				CameraManager.Singleton.SetSkybox(this.skyboxVariantDropdown.value);
			}
		}
		if (this.useCouncilorVideoDirty)
		{
			this.useCouncilorVideoDirty = false;
			TIPlayerProfileManager.useCouncilorVideo = this.useCouncilorVideoToggle.isOn;
		}
		if (!this.isInitializing)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}
		if (flag)
		{
			TIPlayerProfileManager.SavePlayerConfig();
		}
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x0007443C File Offset: 0x0007263C
	private void UpdateUIScaleSetting()
	{
		TIPlayerProfileManager.uiScaleSetting = (int)this.uiScaleSlider.value;
		if (GameControl.control.viewMgr.currentView == ViewType.MainMenu)
		{
			global::UnityEngine.Object.FindAnyObjectByType<StartMenuController>().UpdateUIScaling();
			return;
		}
		GameControl.canvasStack.RefreshUIScaling();
		if (GameControl.control.activePlayer != null)
		{
			GameControl.eventManager.TriggerEvent(new UIScaleSettingChange(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x000744A8 File Offset: 0x000726A8
	private void UpdateAccessibilityMagnifierSetting()
	{
		TIPlayerProfileManager.enableAccessibilityMagnifier = this.accessibilityMagnifierToggle.isOn;
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x000744BA File Offset: 0x000726BA
	private void UpdateCanIncreaseUIScale()
	{
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x000744BC File Offset: 0x000726BC
	private IEnumerator HandleWindowedFixedResolutionChange(int x, int y, int refreshRate)
	{
		Screen.SetResolution(x, y, true, refreshRate);
		yield return null;
		Screen.SetResolution(x, y, false, refreshRate);
		TIPlayerProfileManager.SavePlayerConfig();
		yield break;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x000744D9 File Offset: 0x000726D9
	private void OnLanguageChangedEvent()
	{
		this.LoadLocalizedText();
		Loc.SwapFonts(base.gameObject);
	}

	// Token: 0x0400149A RID: 5274
	public TMP_Dropdown qualitySettingsDropdown;

	// Token: 0x0400149B RID: 5275
	public TMP_Dropdown textureSettingsDropdown;

	// Token: 0x0400149C RID: 5276
	public TMP_Dropdown antiAliasingSettingsDropdown;

	// Token: 0x0400149D RID: 5277
	public TMP_Dropdown antiAliasingModeDropdown;

	// Token: 0x0400149E RID: 5278
	public TMP_Dropdown resolutionSettingsDropdown;

	// Token: 0x0400149F RID: 5279
	public TMP_Dropdown skyboxVariantDropdown;

	// Token: 0x040014A0 RID: 5280
	public TextMeshProUGUI qualitySettingsDropdownLabel;

	// Token: 0x040014A1 RID: 5281
	public TextMeshProUGUI textureSettingsDropdownLabel;

	// Token: 0x040014A2 RID: 5282
	public TextMeshProUGUI antiAliasingSettingsDropdownLabel;

	// Token: 0x040014A3 RID: 5283
	public TextMeshProUGUI antiAliasingModeDropdownLabel;

	// Token: 0x040014A4 RID: 5284
	public TextMeshProUGUI resolutionSettingsDropdownLabel;

	// Token: 0x040014A5 RID: 5285
	public TextMeshProUGUI qualityTitle;

	// Token: 0x040014A6 RID: 5286
	public TextMeshProUGUI textureTitle;

	// Token: 0x040014A7 RID: 5287
	public TextMeshProUGUI antiAliasingTitle;

	// Token: 0x040014A8 RID: 5288
	public TextMeshProUGUI antiAliasingModeTitle;

	// Token: 0x040014A9 RID: 5289
	public TextMeshProUGUI resolutionTitle;

	// Token: 0x040014AA RID: 5290
	public TextMeshProUGUI fullscreenTitle;

	// Token: 0x040014AB RID: 5291
	public TextMeshProUGUI confineCursorTitle;

	// Token: 0x040014AC RID: 5292
	public TextMeshProUGUI applyChangesTitle;

	// Token: 0x040014AD RID: 5293
	public TextMeshProUGUI enableVSyncTitle;

	// Token: 0x040014AE RID: 5294
	public TextMeshProUGUI textureStreamingTitle;

	// Token: 0x040014AF RID: 5295
	public TextMeshProUGUI accessibilityMagnifierTitle;

	// Token: 0x040014B0 RID: 5296
	public TextMeshProUGUI skyboxVariantTitle;

	// Token: 0x040014B1 RID: 5297
	public TextMeshProUGUI useCouncilorVideoTitle;

	// Token: 0x040014B2 RID: 5298
	public TextMeshProUGUI UIScaleTitle;

	// Token: 0x040014B3 RID: 5299
	public TextMeshProUGUI UIScaleValue;

	// Token: 0x040014B4 RID: 5300
	public TextMeshProUGUI qualityLevelLabel;

	// Token: 0x040014B5 RID: 5301
	public Toggle enableVSyncToggle;

	// Token: 0x040014B6 RID: 5302
	public Toggle fullscreenSettingToggle;

	// Token: 0x040014B7 RID: 5303
	public Toggle confineCursorToggle;

	// Token: 0x040014B8 RID: 5304
	public Toggle textureStreamingToggle;

	// Token: 0x040014B9 RID: 5305
	public Toggle accessibilityMagnifierToggle;

	// Token: 0x040014BA RID: 5306
	public Toggle useCouncilorVideoToggle;

	// Token: 0x040014BB RID: 5307
	public Slider uiScaleSlider;

	// Token: 0x040014BC RID: 5308
	public TooltipTrigger textureStreamingTT;

	// Token: 0x040014BD RID: 5309
	public TooltipTrigger uiScaleTT;

	// Token: 0x040014BE RID: 5310
	public TooltipTrigger accessibilityMagnifierTT;

	// Token: 0x040014BF RID: 5311
	public TooltipTrigger councilorVideoTT;

	// Token: 0x040014C0 RID: 5312
	public TooltipTrigger RadeonAAWarningTT;

	// Token: 0x040014C1 RID: 5313
	public GameObject RadeonAAWarningObject;

	// Token: 0x040014C2 RID: 5314
	private PostProcessLayer mainCameraPostProcessingLayer;

	// Token: 0x040014C3 RID: 5315
	private bool fullscreenModeSetting = true;

	// Token: 0x040014C4 RID: 5316
	private bool qualityDirty;

	// Token: 0x040014C5 RID: 5317
	private bool textureDirty;

	// Token: 0x040014C6 RID: 5318
	private bool antiAliasingDirty;

	// Token: 0x040014C7 RID: 5319
	private bool antiAliasingModeDirty;

	// Token: 0x040014C8 RID: 5320
	private bool resolutionDirty;

	// Token: 0x040014C9 RID: 5321
	private bool fullscreenDirty;

	// Token: 0x040014CA RID: 5322
	private bool confineCursorDirty;

	// Token: 0x040014CB RID: 5323
	private bool vsyncDirty;

	// Token: 0x040014CC RID: 5324
	private bool textureStreamingDirty;

	// Token: 0x040014CD RID: 5325
	private bool useLargeUIScaleDirty;

	// Token: 0x040014CE RID: 5326
	private bool useAccessibilityMagnifierDirty;

	// Token: 0x040014CF RID: 5327
	private bool skyboxVariantDirty;

	// Token: 0x040014D0 RID: 5328
	private bool useCouncilorVideoDirty;

	// Token: 0x040014D1 RID: 5329
	private bool isInitializing = true;
}
