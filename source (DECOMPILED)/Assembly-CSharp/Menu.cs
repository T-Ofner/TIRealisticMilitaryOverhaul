using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000435 RID: 1077
public class Menu : MonoBehaviour
{
	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06001644 RID: 5700 RVA: 0x00071DEA File Offset: 0x0006FFEA
	// (set) Token: 0x06001645 RID: 5701 RVA: 0x00071E0C File Offset: 0x0007000C
	public bool IsOpen
	{
		get
		{
			return this._animator != null && this._animator.GetBool("IsOpen");
		}
		set
		{
			if (this._animator != null)
			{
				this._animator.SetBool("IsOpen", value);
			}
		}
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00071E30 File Offset: 0x00070030
	public void Awake()
	{
		this._animator = base.GetComponent<Animator>();
		this._canvasGroup = base.GetComponent<CanvasGroup>();
		if (this._animator == null)
		{
			Debug.Log("Error initializing animator: null _animator");
		}
		RectTransform component = base.GetComponent<RectTransform>();
		Vector2 vector = new Vector2(0f, 0f);
		component.offsetMin = vector;
		component.offsetMax = vector;
		this._canvasGroup.blocksRaycasts = false;
		this._canvasGroup.interactable = false;
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x00071EAC File Offset: 0x000700AC
	public void Open()
	{
		base.gameObject.SetActive(true);
		MenuController component = base.gameObject.GetComponent<MenuController>();
		if (component != null)
		{
			component.OnOpen();
		}
		base.StartCoroutine(this.SetInteractable());
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x00071EED File Offset: 0x000700ED
	public void Close()
	{
		MenuController component = base.gameObject.GetComponent<MenuController>();
		if (component != null)
		{
			component.OnClose();
		}
		base.StartCoroutine(this.SetNonInteractable());
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x00071F12 File Offset: 0x00070112
	private IEnumerator SetInteractable()
	{
		while (!this._animator.GetCurrentAnimatorStateInfo(0).IsName("Open"))
		{
			yield return new WaitForSeconds(0.1f);
		}
		this._canvasGroup.blocksRaycasts = true;
		this._canvasGroup.interactable = true;
		yield break;
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x00071F21 File Offset: 0x00070121
	private IEnumerator SetNonInteractable()
	{
		while (this._animator.GetCurrentAnimatorStateInfo(0).IsName("Open"))
		{
			yield return new WaitForSeconds(0.1f);
		}
		this._canvasGroup.blocksRaycasts = false;
		this._canvasGroup.interactable = false;
		yield break;
	}

	// Token: 0x04001464 RID: 5220
	public Animator _animator;

	// Token: 0x04001465 RID: 5221
	public CanvasGroup _canvasGroup;
}
