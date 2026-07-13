using System;
using System.Collections;
using PavonisInteractive.TerraInvicta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000411 RID: 1041
public class LoadScreenWidget : MonoBehaviour
{
	// Token: 0x06001536 RID: 5430 RVA: 0x00068BBB File Offset: 0x00066DBB
	private void Awake()
	{
		this.InitLoadWidget();
		this.fillBarImage.fillAmount = 0.05f;
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x00068BD3 File Offset: 0x00066DD3
	private void Start()
	{
		Loc.SwapFonts(base.gameObject);
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x00068BE0 File Offset: 0x00066DE0
	public void InitLoadWidget()
	{
		Debug.Log("Init LoadWidget");
		this.LoadNextTip();
		this.imageShowTime = Time.time;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x00068C00 File Offset: 0x00066E00
	public void LoadIllustration()
	{
		int num = global::UnityEngine.Random.Range(0, TemplateManager.global.illus_loadingScreens.Count);
		GameControl.control._assetLoader.LoadAssetForImageAssignment(TemplateManager.global.illus_loadingScreens[num], this.loadingIllustration);
		this.imageShowTime = Time.time;
		this.firstImageLoaded = true;
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00068C5C File Offset: 0x00066E5C
	public void LoadNextTip()
	{
		this.randomPick = global::UnityEngine.Random.Range(0, TemplateManager.global.numberOfLoadingScreenTips);
		this.flavorText.text = Loc.T("UI.Options.Tip" + this.randomPick.ToString());
		this.textShowTime = Time.time;
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x00068CB0 File Offset: 0x00066EB0
	private void Update()
	{
		if (Time.time - this.textChangeInterval > this.textShowTime)
		{
			this.LoadNextTip();
		}
		if (Time.time - this.imageChangeInterval > this.imageShowTime && this.firstImageLoaded)
		{
			this.LoadIllustration();
			this.imageShowTime = Time.time;
		}
		if (Time.time - this.dotInterval > this.dotShowTime)
		{
			this.fillBarImage.fillAmount += global::UnityEngine.Random.Range(0.002f, 0.004f);
			this.dotShowTime = Time.time + global::UnityEngine.Random.Range(0.01f, 0.02f);
		}
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x00068D54 File Offset: 0x00066F54
	public void SetBar(float value, bool close = false)
	{
		this.fillBarImage.fillAmount = value;
		if (close)
		{
			base.StartCoroutine(this.CloseLoadScreen());
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x00068D72 File Offset: 0x00066F72
	public IEnumerator CloseLoadScreen()
	{
		yield return null;
		base.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x00068D81 File Offset: 0x00066F81
	public void HideWidget()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0400125E RID: 4702
	public TextMeshProUGUI flavorText;

	// Token: 0x0400125F RID: 4703
	public TextMeshProUGUI progressText;

	// Token: 0x04001260 RID: 4704
	public TextMeshProUGUI cycleText;

	// Token: 0x04001261 RID: 4705
	public Image fillBarImage;

	// Token: 0x04001262 RID: 4706
	public Image loadingIllustration;

	// Token: 0x04001263 RID: 4707
	private float textChangeInterval = 15f;

	// Token: 0x04001264 RID: 4708
	private float imageChangeInterval = 15f;

	// Token: 0x04001265 RID: 4709
	private float textShowTime;

	// Token: 0x04001266 RID: 4710
	private float imageShowTime;

	// Token: 0x04001267 RID: 4711
	private int randomPick;

	// Token: 0x04001268 RID: 4712
	private float dotInterval = 0.2f;

	// Token: 0x04001269 RID: 4713
	private float dotShowTime;

	// Token: 0x0400126A RID: 4714
	private bool firstImageLoaded;
}
