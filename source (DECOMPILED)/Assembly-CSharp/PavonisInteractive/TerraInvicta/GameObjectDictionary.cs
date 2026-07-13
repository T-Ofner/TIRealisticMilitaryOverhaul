using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006DE RID: 1758
	public class GameObjectDictionary<TKey> : IEnumerable<GameObject>, IEnumerable
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000DA967 File Offset: 0x000D8B67
		public GameObject gameObject
		{
			get
			{
				if (this._gameObject == null)
				{
					this._gameObject = new GameObject(this.name);
				}
				return this._gameObject;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x000DA98E File Offset: 0x000D8B8E
		public Transform transform
		{
			get
			{
				return this.gameObject.transform;
			}
		}

		// Token: 0x1700059D RID: 1437
		public GameObject this[TKey key]
		{
			get
			{
				return this.lookup[key];
			}
			set
			{
				this.lookup[key] = value;
			}
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x000DA9B8 File Offset: 0x000D8BB8
		public GameObjectDictionary(string name)
		{
			this.name = name;
			this._gameObject = new GameObject(name);
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x000DA9E0 File Offset: 0x000D8BE0
		public bool Add(TKey key, GameObject value, bool worldPositionStays = false, bool overwrite = false)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!overwrite && this.lookup.ContainsKey(key))
			{
				Log.Warn("GameObjectDictionary<TKey>.Add(): Lookup table already contains key! game object not parented to transform.", Array.Empty<object>());
				return false;
			}
			this.lookup[key] = value;
			value.transform.SetParent(this.transform, worldPositionStays);
			return true;
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x000DAA44 File Offset: 0x000D8C44
		public bool ContainsKey(TKey key)
		{
			return this.lookup.ContainsKey(key);
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000DAA52 File Offset: 0x000D8C52
		public bool TryFind(TKey key, out GameObject value)
		{
			return this.lookup.TryGetValue(key, out value);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000DAA64 File Offset: 0x000D8C64
		public bool Remove(TKey key, bool destroy = true)
		{
			bool flag = false;
			GameObject gameObject;
			if (destroy && this.lookup.TryGetValue(key, out gameObject))
			{
				global::UnityEngine.Object.Destroy(gameObject);
				flag = true;
			}
			this.lookup.Remove(key);
			return destroy == flag;
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000DAAA0 File Offset: 0x000D8CA0
		public void Clear(bool destroy = true)
		{
			if (destroy)
			{
				foreach (TKey tkey in this.lookup.Keys)
				{
					global::UnityEngine.Object.Destroy(this.lookup[tkey]);
				}
			}
			this.lookup.Clear();
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000DAB0C File Offset: 0x000D8D0C
		public IEnumerator<GameObject> GetEnumerator()
		{
			return this.lookup.Values.GetEnumerator();
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000DAB1E File Offset: 0x000D8D1E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.lookup.Values.GetEnumerator();
		}

		// Token: 0x04001F14 RID: 7956
		private string name;

		// Token: 0x04001F15 RID: 7957
		private IDictionary<TKey, GameObject> lookup = new Dictionary<TKey, GameObject>();

		// Token: 0x04001F16 RID: 7958
		private GameObject _gameObject;
	}
}
