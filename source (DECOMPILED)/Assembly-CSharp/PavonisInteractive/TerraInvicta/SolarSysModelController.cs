using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000598 RID: 1432
	public class SolarSysModelController : MonoBehaviour
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x000D1DA6 File Offset: 0x000CFFA6
		// (set) Token: 0x0600268C RID: 9868 RVA: 0x000D1DAE File Offset: 0x000CFFAE
		public SpaceObjectController container { get; protected set; }

		// Token: 0x0600268D RID: 9869 RVA: 0x000D1DB8 File Offset: 0x000CFFB8
		protected void SetShadowBehavior()
		{
			SpaceObjectType objectType = this.container.spaceObjectState.objectType;
			if (objectType - SpaceObjectType.Star <= 6 || objectType == SpaceObjectType.LagrangePoint)
			{
				foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
				{
					renderer.receiveShadows = false;
					renderer.shadowCastingMode = ShadowCastingMode.On;
				}
				return;
			}
			foreach (Renderer renderer2 in base.GetComponentsInChildren<Renderer>())
			{
				renderer2.receiveShadows = true;
				renderer2.shadowCastingMode = ShadowCastingMode.On;
			}
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000D1E2C File Offset: 0x000D002C
		public virtual void InitializeModel(SpaceObjectController container)
		{
			this.container = container;
			foreach (object obj in base.transform)
			{
				((Transform)obj).SetLayer(LayerMask.NameToLayer("Solar System"), true);
			}
			RotateCloudsSolarSystemScene componentInChildren = base.GetComponentInChildren<RotateCloudsSolarSystemScene>();
			if (componentInChildren != null)
			{
				componentInChildren.InitAlbedoControl();
			}
			this.SetShadowBehavior();
		}
	}
}
