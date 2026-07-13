using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000703 RID: 1795
	public class WaypointGizmoVisual : MonoBehaviour
	{
		// Token: 0x06002AA5 RID: 10917 RVA: 0x000E72ED File Offset: 0x000E54ED
		public void SetGizmoHighlight(bool value)
		{
			this._isHighlighted = value;
			if (this._isHighlighted)
			{
				this.gizmoMesh.material = this.hoverMaterial;
				return;
			}
			this.gizmoMesh.material = this.baseMaterial;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000E7321 File Offset: 0x000E5521
		public void SetGizmoInvalid(bool value)
		{
			if (value)
			{
				this.gizmoMesh.material = this.invalidMaterial;
				return;
			}
			this.gizmoMesh.material = this.baseMaterial;
		}

		// Token: 0x04002055 RID: 8277
		public MeshRenderer gizmoMesh;

		// Token: 0x04002056 RID: 8278
		public Material baseMaterial;

		// Token: 0x04002057 RID: 8279
		public Material hoverMaterial;

		// Token: 0x04002058 RID: 8280
		public Material invalidMaterial;

		// Token: 0x04002059 RID: 8281
		private bool _isHighlighted;
	}
}
