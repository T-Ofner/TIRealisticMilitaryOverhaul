using System;
using System.Collections;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000818 RID: 2072
	[Serializable]
	internal class MessageDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060052BB RID: 21179 RVA: 0x00123B6E File Offset: 0x00121D6E
		public MessageDictionary(IMethodMessage message)
		{
			this._message = message;
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x00123B7D File Offset: 0x00121D7D
		internal bool HasUserData()
		{
			if (this._internalProperties == null)
			{
				return false;
			}
			if (this._internalProperties is MessageDictionary)
			{
				return ((MessageDictionary)this._internalProperties).HasUserData();
			}
			return this._internalProperties.Count > 0;
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x060052BD RID: 21181 RVA: 0x00123BB5 File Offset: 0x00121DB5
		internal IDictionary InternalDictionary
		{
			get
			{
				if (this._internalProperties != null && this._internalProperties is MessageDictionary)
				{
					return ((MessageDictionary)this._internalProperties).InternalDictionary;
				}
				return this._internalProperties;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x060052BE RID: 21182 RVA: 0x00123BE3 File Offset: 0x00121DE3
		// (set) Token: 0x060052BF RID: 21183 RVA: 0x00123BEB File Offset: 0x00121DEB
		public string[] MethodKeys
		{
			get
			{
				return this._methodKeys;
			}
			set
			{
				this._methodKeys = value;
			}
		}

		// Token: 0x060052C0 RID: 21184 RVA: 0x00123BF4 File Offset: 0x00121DF4
		protected virtual IDictionary AllocInternalProperties()
		{
			this._ownProperties = true;
			return new Hashtable();
		}

		// Token: 0x060052C1 RID: 21185 RVA: 0x00123C02 File Offset: 0x00121E02
		public IDictionary GetInternalProperties()
		{
			if (this._internalProperties == null)
			{
				this._internalProperties = this.AllocInternalProperties();
			}
			return this._internalProperties;
		}

		// Token: 0x060052C2 RID: 21186 RVA: 0x00123C20 File Offset: 0x00121E20
		private bool IsOverridenKey(string key)
		{
			if (this._ownProperties)
			{
				return false;
			}
			foreach (string text in this._methodKeys)
			{
				if (key == text)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x00123C5C File Offset: 0x00121E5C
		public MessageDictionary(string[] keys)
		{
			this._methodKeys = keys;
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x060052C4 RID: 21188 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x060052C5 RID: 21189 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E47 RID: 3655
		public object this[object key]
		{
			get
			{
				string text = (string)key;
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					if (this._methodKeys[i] == text)
					{
						return this.GetMethodProperty(text);
					}
				}
				if (this._internalProperties != null)
				{
					return this._internalProperties[key];
				}
				return null;
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x00123CCC File Offset: 0x00121ECC
		protected virtual object GetMethodProperty(string key)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1637783905U)
			{
				if (num <= 1201911322U)
				{
					if (num != 990701179U)
					{
						if (num == 1201911322U)
						{
							if (key == "__CallContext")
							{
								return this._message.LogicalCallContext;
							}
						}
					}
					else if (key == "__Uri")
					{
						return this._message.Uri;
					}
				}
				else if (num != 1619225942U)
				{
					if (num == 1637783905U)
					{
						if (key == "__Return")
						{
							return ((IMethodReturnMessage)this._message).ReturnValue;
						}
					}
				}
				else if (key == "__Args")
				{
					return this._message.Args;
				}
			}
			else if (num <= 2010141056U)
			{
				if (num != 1960967436U)
				{
					if (num == 2010141056U)
					{
						if (key == "__TypeName")
						{
							return this._message.TypeName;
						}
					}
				}
				else if (key == "__OutArgs")
				{
					return ((IMethodReturnMessage)this._message).OutArgs;
				}
			}
			else if (num != 3166241401U)
			{
				if (num == 3679129400U)
				{
					if (key == "__MethodSignature")
					{
						return this._message.MethodSignature;
					}
				}
			}
			else if (key == "__MethodName")
			{
				return this._message.MethodName;
			}
			return null;
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x00123E50 File Offset: 0x00122050
		protected virtual void SetMethodProperty(string key, object value)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1637783905U)
			{
				if (num <= 1201911322U)
				{
					if (num != 990701179U)
					{
						if (num != 1201911322U)
						{
							return;
						}
						key == "__CallContext";
						return;
					}
					else
					{
						if (!(key == "__Uri"))
						{
							return;
						}
						((IInternalMessage)this._message).Uri = (string)value;
						return;
					}
				}
				else
				{
					if (num == 1619225942U)
					{
						key == "__Args";
						return;
					}
					if (num != 1637783905U)
					{
						return;
					}
					key == "__Return";
					return;
				}
			}
			else if (num <= 2010141056U)
			{
				if (num == 1960967436U)
				{
					key == "__OutArgs";
					return;
				}
				if (num != 2010141056U)
				{
					return;
				}
				key == "__TypeName";
				return;
			}
			else
			{
				if (num == 3166241401U)
				{
					key == "__MethodName";
					return;
				}
				if (num != 3679129400U)
				{
					return;
				}
				key == "__MethodSignature";
				return;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x060052CA RID: 21194 RVA: 0x00123F48 File Offset: 0x00122148
		public ICollection Keys
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					arrayList.Add(this._methodKeys[i]);
				}
				if (this._internalProperties != null)
				{
					foreach (object obj in this._internalProperties.Keys)
					{
						string text = (string)obj;
						if (!this.IsOverridenKey(text))
						{
							arrayList.Add(text);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x060052CB RID: 21195 RVA: 0x00123FE4 File Offset: 0x001221E4
		public ICollection Values
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					arrayList.Add(this.GetMethodProperty(this._methodKeys[i]));
				}
				if (this._internalProperties != null)
				{
					foreach (object obj in this._internalProperties)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						if (!this.IsOverridenKey((string)dictionaryEntry.Key))
						{
							arrayList.Add(dictionaryEntry.Value);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x00124094 File Offset: 0x00122294
		public void Add(object key, object value)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					this.SetMethodProperty(text, value);
					return;
				}
			}
			if (this._internalProperties == null)
			{
				this._internalProperties = this.AllocInternalProperties();
			}
			this._internalProperties[key] = value;
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x001240F5 File Offset: 0x001222F5
		public void Clear()
		{
			if (this._internalProperties != null)
			{
				this._internalProperties.Clear();
			}
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x0012410C File Offset: 0x0012230C
		public bool Contains(object key)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					return true;
				}
			}
			return this._internalProperties != null && this._internalProperties.Contains(key);
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x0012415C File Offset: 0x0012235C
		public void Remove(object key)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					throw new ArgumentException("key was invalid");
				}
			}
			if (this._internalProperties != null)
			{
				this._internalProperties.Remove(key);
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x060052D0 RID: 21200 RVA: 0x001241B2 File Offset: 0x001223B2
		public int Count
		{
			get
			{
				if (this._internalProperties != null)
				{
					return this._internalProperties.Count + this._methodKeys.Length;
				}
				return this._methodKeys.Length;
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x060052D1 RID: 21201 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x060052D2 RID: 21202 RVA: 0x00002119 File Offset: 0x00000319
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x001241D9 File Offset: 0x001223D9
		public void CopyTo(Array array, int index)
		{
			this.Values.CopyTo(array, index);
		}

		// Token: 0x060052D4 RID: 21204 RVA: 0x001241E8 File Offset: 0x001223E8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MessageDictionary.DictionaryEnumerator(this);
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x001241E8 File Offset: 0x001223E8
		public IDictionaryEnumerator GetEnumerator()
		{
			return new MessageDictionary.DictionaryEnumerator(this);
		}

		// Token: 0x04002B1F RID: 11039
		private IDictionary _internalProperties;

		// Token: 0x04002B20 RID: 11040
		protected IMethodMessage _message;

		// Token: 0x04002B21 RID: 11041
		private string[] _methodKeys;

		// Token: 0x04002B22 RID: 11042
		private bool _ownProperties;

		// Token: 0x02000819 RID: 2073
		private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060052D6 RID: 21206 RVA: 0x001241F0 File Offset: 0x001223F0
			public DictionaryEnumerator(MessageDictionary methodDictionary)
			{
				this._methodDictionary = methodDictionary;
				this._hashtableEnum = ((this._methodDictionary._internalProperties != null) ? this._methodDictionary._internalProperties.GetEnumerator() : null);
				this._posMethod = -1;
			}

			// Token: 0x17000E4D RID: 3661
			// (get) Token: 0x060052D7 RID: 21207 RVA: 0x0012422C File Offset: 0x0012242C
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x060052D8 RID: 21208 RVA: 0x0012423C File Offset: 0x0012243C
			public bool MoveNext()
			{
				if (this._posMethod != -2)
				{
					this._posMethod++;
					if (this._posMethod < this._methodDictionary._methodKeys.Length)
					{
						return true;
					}
					this._posMethod = -2;
				}
				if (this._hashtableEnum == null)
				{
					return false;
				}
				while (this._hashtableEnum.MoveNext())
				{
					if (!this._methodDictionary.IsOverridenKey((string)this._hashtableEnum.Key))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060052D9 RID: 21209 RVA: 0x001242B7 File Offset: 0x001224B7
			public void Reset()
			{
				this._posMethod = -1;
				this._hashtableEnum.Reset();
			}

			// Token: 0x17000E4E RID: 3662
			// (get) Token: 0x060052DA RID: 21210 RVA: 0x001242CC File Offset: 0x001224CC
			public DictionaryEntry Entry
			{
				get
				{
					if (this._posMethod >= 0)
					{
						return new DictionaryEntry(this._methodDictionary._methodKeys[this._posMethod], this._methodDictionary.GetMethodProperty(this._methodDictionary._methodKeys[this._posMethod]));
					}
					if (this._posMethod == -1 || this._hashtableEnum == null)
					{
						throw new InvalidOperationException("The enumerator is positioned before the first element of the collection or after the last element");
					}
					return this._hashtableEnum.Entry;
				}
			}

			// Token: 0x17000E4F RID: 3663
			// (get) Token: 0x060052DB RID: 21211 RVA: 0x00124340 File Offset: 0x00122540
			public object Key
			{
				get
				{
					return this.Entry.Key;
				}
			}

			// Token: 0x17000E50 RID: 3664
			// (get) Token: 0x060052DC RID: 21212 RVA: 0x0012435C File Offset: 0x0012255C
			public object Value
			{
				get
				{
					return this.Entry.Value;
				}
			}

			// Token: 0x04002B23 RID: 11043
			private MessageDictionary _methodDictionary;

			// Token: 0x04002B24 RID: 11044
			private IDictionaryEnumerator _hashtableEnum;

			// Token: 0x04002B25 RID: 11045
			private int _posMethod;
		}
	}
}
