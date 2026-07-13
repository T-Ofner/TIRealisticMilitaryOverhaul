using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Assets.GamePlayScript.Core.GameControl
{
	// Token: 0x020009BA RID: 2490
	[RequireComponent(typeof(TMP_InputField))]
	public class KeyBlockingInputField : MonoBehaviour
	{
		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06005DA5 RID: 23973 RVA: 0x002C08EB File Offset: 0x002BEAEB
		public TMP_InputField InputField
		{
			get
			{
				return base.GetComponent<TMP_InputField>();
			}
		}

		// Token: 0x06005DA6 RID: 23974 RVA: 0x002C08F4 File Offset: 0x002BEAF4
		private void Awake()
		{
			this.InputField.onSelect.AddListener(delegate(string eventString)
			{
				TIInputManager.BlockKeybindings();
			});
			this.InputField.onDeselect.AddListener(delegate(string eventString)
			{
				TIInputManager.RestoreKeybindings();
			});
		}
	}
}
