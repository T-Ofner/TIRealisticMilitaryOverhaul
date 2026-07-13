using System;
using System.Text;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000903 RID: 2307
	public class Terminal : IInitializable, IDisposable
	{
		// Token: 0x06005819 RID: 22553 RVA: 0x00284AE6 File Offset: 0x00282CE6
		[global::Zenject.Inject]
		public Terminal(GameObject view, TerminalController controller)
		{
			this.view = view;
			this.controller = controller;
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x00284B03 File Offset: 0x00282D03
		public void Initialize()
		{
			this.CacheComponents();
			this.AddDelegates();
		}

		// Token: 0x0600581B RID: 22555 RVA: 0x00284B14 File Offset: 0x00282D14
		private void CacheComponents()
		{
			this.stringBuilder = new StringBuilder();
			this.inputField = this.view.GetComponentInChildren<TMP_InputField>();
			this.enterButton = this.view.GetComponentInChildren<Button>();
			this.historyLog = this.view.GetComponentOnChild<TextMeshProUGUI>("Column 1");
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x00284B74 File Offset: 0x00282D74
		private void AddDelegates()
		{
			this.enterButton.onClick.AddListener(new UnityAction(this.OnEnterClick));
			this.inputField.onSubmit.AddListener(new UnityAction<string>(this.SubmitInput));
			this.controller.OnOutput += this.AddToHistory;
			this.controller.OnOutputError += this.AddErrorToHistory;
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x00284BE7 File Offset: 0x00282DE7
		private void OnEnterClick()
		{
			this.SubmitInput(this.inputField.text);
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x00284BFA File Offset: 0x00282DFA
		private void SubmitInput(string txt)
		{
			this.AddToHistory(txt);
			this.controller.ParseCommand(txt);
			this.ClearInput();
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x00284C15 File Offset: 0x00282E15
		private void AddToHistory(string txt)
		{
			this.stringBuilder.AppendLine(txt);
			this.historyLog.text = this.stringBuilder.ToString();
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x00284C3C File Offset: 0x00282E3C
		private void AddErrorToHistory(string txt)
		{
			string text = "<color=\"red\">" + txt + "</color>";
			this.AddToHistory(text);
		}

		// Token: 0x06005821 RID: 22561 RVA: 0x00284C61 File Offset: 0x00282E61
		private void ClearInput()
		{
			this.inputField.text = "";
			this.inputField.caretPosition = 0;
			this.historyLineIndex = -1;
			this.historySplit = null;
			this.SetFocus();
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x00284C94 File Offset: 0x00282E94
		public void Show()
		{
			this.view.SetActive(true);
			this.enterButton.enabled = true;
			this.inputField.enabled = true;
			this.historyLineIndex = -1;
			this.SetFocus();
			this.gameTime.PauseAndBlock();
			TIInputManager.BlockKeybindings();
			this.historyLog.SetText(string.Empty);
		}

		// Token: 0x06005823 RID: 22563 RVA: 0x00284CF2 File Offset: 0x00282EF2
		private void SetFocus()
		{
			this.inputField.OnPointerClick(new PointerEventData(EventSystem.current));
		}

		// Token: 0x06005824 RID: 22564 RVA: 0x00284D09 File Offset: 0x00282F09
		public void Hide()
		{
			this.inputField.enabled = false;
			this.enterButton.enabled = false;
			TIInputManager.RestoreKeybindings();
			this.view.SetActive(false);
			this.gameTime.UnBlock();
		}

		// Token: 0x06005825 RID: 22565 RVA: 0x00284D3F File Offset: 0x00282F3F
		public void PreviousCommand()
		{
			this.PullCommandFromHistory(-1);
		}

		// Token: 0x06005826 RID: 22566 RVA: 0x00284D48 File Offset: 0x00282F48
		public void NextCommand()
		{
			this.PullCommandFromHistory(1);
		}

		// Token: 0x06005827 RID: 22567 RVA: 0x00284D54 File Offset: 0x00282F54
		private void PullCommandFromHistory(int dir = 1)
		{
			if (this.historySplit == null)
			{
				this.historySplit = this.stringBuilder.ToString().Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
			}
			if (this.historySplit.Length == 0)
			{
				return;
			}
			if (this.historyLineIndex == -1)
			{
				this.historyLineIndex = this.historySplit.Length - 2;
			}
			else
			{
				this.historyLineIndex += dir;
				this.historyLineIndex = ((this.historyLineIndex < 0) ? 0 : ((this.historyLineIndex > this.historySplit.Length - 1) ? (this.historySplit.Length - 1) : this.historyLineIndex));
			}
			if (this.historyLineIndex < 0)
			{
				return;
			}
			if (this.historySplit[this.historyLineIndex].IndexOf("error", StringComparison.InvariantCultureIgnoreCase) == -1 && this.historySplit[this.historyLineIndex].IndexOf("unknown", StringComparison.InvariantCultureIgnoreCase) == -1)
			{
				this.inputField.text = this.historySplit[this.historyLineIndex];
				this.inputField.caretPosition = this.inputField.text.Length;
				return;
			}
			if ((dir == 1 && this.historyLineIndex == this.historySplit.Length - 1) || (dir == -1 && this.historyLineIndex == 0))
			{
				return;
			}
			this.PullCommandFromHistory(dir);
		}

		// Token: 0x06005828 RID: 22568 RVA: 0x00284E95 File Offset: 0x00283095
		public void Dispose()
		{
			this.RemoveDelegates();
			this.controller.Destroy();
			this.controller = null;
			this.inputField = null;
			this.historyLog = null;
			this.enterButton = null;
			this.stringBuilder = null;
			this.view = null;
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x00284ED4 File Offset: 0x002830D4
		private void RemoveDelegates()
		{
			this.inputField.onSubmit.RemoveAllListeners();
			this.enterButton.onClick.RemoveAllListeners();
			this.controller.OnOutput -= this.AddToHistory;
			this.controller.OnOutputError -= this.AddErrorToHistory;
		}

		// Token: 0x04003FC7 RID: 16327
		private GameObject view;

		// Token: 0x04003FC8 RID: 16328
		private TMP_InputField inputField;

		// Token: 0x04003FC9 RID: 16329
		private Button enterButton;

		// Token: 0x04003FCA RID: 16330
		private TextMeshProUGUI historyLog;

		// Token: 0x04003FCB RID: 16331
		public TerminalController controller;

		// Token: 0x04003FCC RID: 16332
		private StringBuilder stringBuilder;

		// Token: 0x04003FCD RID: 16333
		private GameTimeManager gameTime;

		// Token: 0x04003FCE RID: 16334
		private string[] historySplit;

		// Token: 0x04003FCF RID: 16335
		private int historyLineIndex = -1;
	}
}
