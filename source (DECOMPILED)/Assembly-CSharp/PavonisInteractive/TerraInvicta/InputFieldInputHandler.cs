using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F6 RID: 2294
	[RequireComponent(typeof(TMP_InputField))]
	public class InputFieldInputHandler : MonoBehaviour
	{
		// Token: 0x060057BA RID: 22458 RVA: 0x00282528 File Offset: 0x00280728
		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
			{
				UnityEvent unityEvent = this.onSubmitEvent;
				if (unityEvent != null)
				{
					unityEvent.Invoke();
				}
				EventSystem.current.SetSelectedGameObject(null);
				TIInputManager.RestoreKeybindings();
				return;
			}
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				UnityEvent unityEvent2 = this.onCancelEvent;
				if (unityEvent2 != null)
				{
					unityEvent2.Invoke();
				}
				EventSystem.current.SetSelectedGameObject(null);
				TIInputManager.RestoreKeybindings();
			}
		}

		// Token: 0x04003F33 RID: 16179
		public UnityEvent onSubmitEvent;

		// Token: 0x04003F34 RID: 16180
		public UnityEvent onCancelEvent;
	}
}
