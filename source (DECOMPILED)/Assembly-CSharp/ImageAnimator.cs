using System;
using System.Collections;
using PavonisInteractive.TerraInvicta;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000438 RID: 1080
public class ImageAnimator : MonoBehaviour
{
	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06001664 RID: 5732 RVA: 0x0007291D File Offset: 0x00070B1D
	// (set) Token: 0x06001665 RID: 5733 RVA: 0x00072925 File Offset: 0x00070B25
	public bool isPlaying { get; private set; }

	// Token: 0x06001666 RID: 5734 RVA: 0x0007292E File Offset: 0x00070B2E
	public void SetSpriteSheet(string path, float animationSpeed = 0.1f)
	{
		this.sprites = Resources.LoadAll<Sprite>(path);
		this.animationSpeed = animationSpeed;
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00072943 File Offset: 0x00070B43
	private IEnumerator LoopAnimation()
	{
		if (this.sprites.Length == 0)
		{
			this.stopFlag = true;
			this.isPlaying = false;
			base.StopCoroutine(this.LoopAnimation());
			Log.Debug("Animation missing sprite sheet", Array.Empty<object>());
			yield return null;
		}
		while (!this.stopFlag)
		{
			int num;
			for (int i = 0; i < this.sprites.Length; i = num + 1)
			{
				this.image.sprite = this.sprites[i];
				yield return new WaitForSecondsRealtime(this.animationSpeed);
				num = i;
			}
		}
		yield break;
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x00072952 File Offset: 0x00070B52
	public int SpriteCount()
	{
		return this.sprites.Length;
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x0007295C File Offset: 0x00070B5C
	public void Play()
	{
		this.stopFlag = false;
		this.isPlaying = true;
		base.StartCoroutine(this.LoopAnimation());
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00072979 File Offset: 0x00070B79
	public void Stop()
	{
		this.stopFlag = true;
		base.StopCoroutine(this.LoopAnimation());
		this.isPlaying = false;
	}

	// Token: 0x04001470 RID: 5232
	public Image image;

	// Token: 0x04001471 RID: 5233
	private Sprite[] sprites;

	// Token: 0x04001472 RID: 5234
	public float animationSpeed = 0.1f;

	// Token: 0x04001473 RID: 5235
	private bool stopFlag;
}
