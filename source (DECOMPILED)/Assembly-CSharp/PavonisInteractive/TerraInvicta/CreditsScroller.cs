using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FB RID: 2043
	public class CreditsScroller : MonoBehaviour
	{
		// Token: 0x060049E7 RID: 18919 RVA: 0x001EEC35 File Offset: 0x001ECE35
		private void Start()
		{
			this.layoutGroup = base.GetComponent<VerticalLayoutGroup>();
			this.layoutGroup.enabled = true;
		}

		// Token: 0x060049E8 RID: 18920 RVA: 0x001EEC50 File Offset: 0x001ECE50
		private void Update()
		{
			if (!this.init)
			{
				this.init = true;
				return;
			}
			if (!this.associatedMenu.IsOpen)
			{
				base.transform.localPosition = new Vector3(0f, 0f, 0f);
				this.layoutGroup.enabled = false;
				return;
			}
			base.StartCoroutine(this.ResetLayoutGroup());
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y - Time.deltaTime * this.scrollSpeed, base.transform.localPosition.z);
		}

		// Token: 0x060049E9 RID: 18921 RVA: 0x001EED03 File Offset: 0x001ECF03
		public IEnumerator EnableLayoutGroup()
		{
			yield return null;
			this.layoutGroup.enabled = true;
			yield break;
		}

		// Token: 0x060049EA RID: 18922 RVA: 0x001EED12 File Offset: 0x001ECF12
		public IEnumerator ResetLayoutGroup()
		{
			yield return null;
			this.layoutGroup.enabled = false;
			yield return null;
			base.StartCoroutine(this.EnableLayoutGroup());
			yield break;
		}

		// Token: 0x04002ABA RID: 10938
		public float scrollSpeed = 10f;

		// Token: 0x04002ABB RID: 10939
		public Menu associatedMenu;

		// Token: 0x04002ABC RID: 10940
		private VerticalLayoutGroup layoutGroup;

		// Token: 0x04002ABD RID: 10941
		private float scrollPos;

		// Token: 0x04002ABE RID: 10942
		private bool init;
	}
}
