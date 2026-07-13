using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Resources
{
	// Token: 0x020002AC RID: 684
	[ComVisible(true)]
	[Serializable]
	public class ResourceSet : IDisposable, IEnumerable
	{
		// Token: 0x06001F7A RID: 8058 RVA: 0x0007B985 File Offset: 0x00079B85
		protected ResourceSet()
		{
			this.CommonInit();
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x00002111 File Offset: 0x00000311
		internal ResourceSet(bool junk)
		{
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0007B993 File Offset: 0x00079B93
		public ResourceSet(string fileName)
		{
			this.Reader = new ResourceReader(fileName);
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0007B9B3 File Offset: 0x00079BB3
		[SecurityCritical]
		public ResourceSet(Stream stream)
		{
			this.Reader = new ResourceReader(stream);
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0007B9D3 File Offset: 0x00079BD3
		public ResourceSet(IResourceReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.Reader = reader;
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0007B9FC File Offset: 0x00079BFC
		private void CommonInit()
		{
			this.Table = new Hashtable();
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x0007BA09 File Offset: 0x00079C09
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x0007BA14 File Offset: 0x00079C14
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				IResourceReader reader = this.Reader;
				this.Reader = null;
				if (reader != null)
				{
					reader.Close();
				}
			}
			this.Reader = null;
			this._caseInsensitiveTable = null;
			this.Table = null;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x0007BA09 File Offset: 0x00079C09
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x0007BA50 File Offset: 0x00079C50
		public virtual Type GetDefaultReader()
		{
			return typeof(ResourceReader);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x0007BA5C File Offset: 0x00079C5C
		public virtual Type GetDefaultWriter()
		{
			return typeof(ResourceWriter);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0007BA68 File Offset: 0x00079C68
		[ComVisible(false)]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return this.GetEnumeratorHelper();
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x0007BA68 File Offset: 0x00079C68
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumeratorHelper();
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x0007BA70 File Offset: 0x00079C70
		private IDictionaryEnumerator GetEnumeratorHelper()
		{
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed resource set."));
			}
			return table.GetEnumerator();
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x0007BA94 File Offset: 0x00079C94
		public virtual string GetString(string name)
		{
			object objectInternal = this.GetObjectInternal(name);
			string text;
			try
			{
				text = (string)objectInternal;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Resource '{0}' was not a String - call GetObject instead.", new object[] { name }));
			}
			return text;
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x0007BAE0 File Offset: 0x00079CE0
		public virtual string GetString(string name, bool ignoreCase)
		{
			object obj = this.GetObjectInternal(name);
			string text;
			try
			{
				text = (string)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Resource '{0}' was not a String - call GetObject instead.", new object[] { name }));
			}
			if (text != null || !ignoreCase)
			{
				return text;
			}
			obj = this.GetCaseInsensitiveObjectInternal(name);
			string text2;
			try
			{
				text2 = (string)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Resource '{0}' was not a String - call GetObject instead.", new object[] { name }));
			}
			return text2;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0007BB6C File Offset: 0x00079D6C
		public virtual object GetObject(string name)
		{
			return this.GetObjectInternal(name);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0007BB78 File Offset: 0x00079D78
		public virtual object GetObject(string name, bool ignoreCase)
		{
			object objectInternal = this.GetObjectInternal(name);
			if (objectInternal != null || !ignoreCase)
			{
				return objectInternal;
			}
			return this.GetCaseInsensitiveObjectInternal(name);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0007BB9C File Offset: 0x00079D9C
		protected virtual void ReadResources()
		{
			IDictionaryEnumerator enumerator = this.Reader.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object value = enumerator.Value;
				this.Table.Add(enumerator.Key, value);
			}
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0007BBD8 File Offset: 0x00079DD8
		private object GetObjectInternal(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed resource set."));
			}
			return table[name];
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0007BC08 File Offset: 0x00079E08
		private object GetCaseInsensitiveObjectInternal(string name)
		{
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed resource set."));
			}
			Hashtable hashtable = this._caseInsensitiveTable;
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
				IDictionaryEnumerator enumerator = table.GetEnumerator();
				while (enumerator.MoveNext())
				{
					hashtable.Add(enumerator.Key, enumerator.Value);
				}
				this._caseInsensitiveTable = hashtable;
			}
			return hashtable[name];
		}

		// Token: 0x040010FE RID: 4350
		[NonSerialized]
		protected IResourceReader Reader;

		// Token: 0x040010FF RID: 4351
		protected Hashtable Table;

		// Token: 0x04001100 RID: 4352
		private Hashtable _caseInsensitiveTable;
	}
}
