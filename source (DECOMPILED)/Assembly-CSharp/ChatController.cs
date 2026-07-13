using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200041D RID: 1053
public class ChatController : MonoBehaviour
{
	// Token: 0x060015EF RID: 5615 RVA: 0x0006FA25 File Offset: 0x0006DC25
	private void OnEnable()
	{
		this.TMP_ChatInput.onSubmit.AddListener(new UnityAction<string>(this.AddToChatOutput));
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x0006FA43 File Offset: 0x0006DC43
	private void OnDisable()
	{
		this.TMP_ChatInput.onSubmit.RemoveListener(new UnityAction<string>(this.AddToChatOutput));
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x0006FA64 File Offset: 0x0006DC64
	private void AddToChatOutput(string newText)
	{
		this.TMP_ChatInput.text = string.Empty;
		DateTime now = DateTime.Now;
		TMP_Text tmp_ChatOutput = this.TMP_ChatOutput;
		tmp_ChatOutput.text = string.Concat(new string[]
		{
			tmp_ChatOutput.text,
			"[<#FFFF80>",
			now.Hour.ToString("d2"),
			":",
			now.Minute.ToString("d2"),
			":",
			now.Second.ToString("d2"),
			"</color>] ",
			newText,
			"\n"
		});
		this.TMP_ChatInput.ActivateInputField();
		this.ChatScrollbar.value = 0f;
	}

	// Token: 0x040013C3 RID: 5059
	public TMP_InputField TMP_ChatInput;

	// Token: 0x040013C4 RID: 5060
	public TMP_Text TMP_ChatOutput;

	// Token: 0x040013C5 RID: 5061
	public Scrollbar ChatScrollbar;
}
