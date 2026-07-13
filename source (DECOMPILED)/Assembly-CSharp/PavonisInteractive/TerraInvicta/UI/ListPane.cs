using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x0200091D RID: 2333
	public abstract class ListPane<U> : MonoBehaviour
	{
		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060058FC RID: 22780 RVA: 0x0028C1E4 File Offset: 0x0028A3E4
		public IEnumerable<U> Items
		{
			get
			{
				return this.itemControllers.Keys;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060058FD RID: 22781 RVA: 0x0028C1F1 File Offset: 0x0028A3F1
		public IEnumerable<IListPaneItem<U>> ItemControllers
		{
			get
			{
				return this.itemControllers.Values;
			}
		}

		// Token: 0x060058FE RID: 22782 RVA: 0x0028C1FE File Offset: 0x0028A3FE
		public void Initialize()
		{
			base.transform.DestroyChildren();
			this.InitializeItems(this.ItemsToDisplay());
		}

		// Token: 0x060058FF RID: 22783 RVA: 0x0028C218 File Offset: 0x0028A418
		public void Refresh()
		{
			IEnumerable<U> enumerable = this.ItemsToDisplay();
			this.newItemSet.Clear();
			this.newItemSet.UnionWith(enumerable);
			if (!this.cachedItemSet.SetEquals(this.newItemSet))
			{
				HashSet<U> hashSet = new HashSet<U>(this.newItemSet);
				HashSet<U> hashSet2 = new HashSet<U>(this.cachedItemSet);
				hashSet.ExceptWith(this.cachedItemSet);
				hashSet2.ExceptWith(this.newItemSet);
				if (hashSet.Any<U>())
				{
					this.InitializeItems(hashSet);
				}
				if (hashSet2.Any<U>())
				{
					foreach (U u in hashSet2)
					{
						global::UnityEngine.Object.Destroy(this.itemGOs[u]);
						this.itemGOs.Remove(u);
						this.itemControllers.Remove(u);
						this.cachedItemSet.Remove(u);
					}
				}
			}
			foreach (IListPaneItem<U> listPaneItem in this.itemControllers.Values)
			{
				listPaneItem.Refresh();
			}
		}

		// Token: 0x06005900 RID: 22784
		protected abstract IEnumerable<U> ItemsToDisplay();

		// Token: 0x06005901 RID: 22785 RVA: 0x0028C35C File Offset: 0x0028A55C
		protected virtual void BeforeInitialize(IListPaneItem<U> listItem)
		{
		}

		// Token: 0x06005902 RID: 22786 RVA: 0x0028C360 File Offset: 0x0028A560
		private void InitializeItems(IEnumerable<U> items)
		{
			foreach (U u in items)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.prefab, base.transform);
				Loc.SwapFonts(gameObject);
				IListPaneItem<U> component = gameObject.GetComponent<IListPaneItem<U>>();
				if (component == null)
				{
					Debug.LogError(string.Format("Missing IListPaneItem for {0}", base.GetType()));
					break;
				}
				this.BeforeInitialize(component);
				component.Initialize(u);
				gameObject.SetActive(true);
				this.itemGOs.Add(u, gameObject);
				this.itemControllers.Add(u, component);
				this.cachedItemSet.Add(u);
			}
		}

		// Token: 0x0400400C RID: 16396
		public GameObject prefab;

		// Token: 0x0400400D RID: 16397
		private Dictionary<U, IListPaneItem<U>> itemControllers = new Dictionary<U, IListPaneItem<U>>();

		// Token: 0x0400400E RID: 16398
		private Dictionary<U, GameObject> itemGOs = new Dictionary<U, GameObject>();

		// Token: 0x0400400F RID: 16399
		private HashSet<U> cachedItemSet = new HashSet<U>();

		// Token: 0x04004010 RID: 16400
		private HashSet<U> newItemSet = new HashSet<U>();
	}
}
