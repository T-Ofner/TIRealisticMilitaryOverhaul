using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AC RID: 1452
	[CreateAssetMenu(menuName = "TerraInvicta/Sounds/VariableSFXGroup")]
	[Serializable]
	public class VariableSFXGroup : ScriptableObject
	{
		// Token: 0x04001CF9 RID: 7417
		public VariableAudioFX.VariableSFX[] variableSFX;
	}
}
