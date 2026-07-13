using System;
using System.Collections;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003ED RID: 1005
	internal class IsolatedStorageFileEnumerator : IEnumerator
	{
		// Token: 0x06002F5F RID: 12127 RVA: 0x000A9B9F File Offset: 0x000A7D9F
		public IsolatedStorageFileEnumerator(IsolatedStorageScope scope, string root)
		{
			this._scope = scope;
			if (Directory.Exists(root))
			{
				this._storages = Directory.GetDirectories(root, "d.*");
			}
			this._pos = -1;
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002F60 RID: 12128 RVA: 0x000A9BCE File Offset: 0x000A7DCE
		public object Current
		{
			get
			{
				if (this._pos < 0 || this._storages == null || this._pos >= this._storages.Length)
				{
					return null;
				}
				return new IsolatedStorageFile(this._scope, this._storages[this._pos]);
			}
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000A9C0C File Offset: 0x000A7E0C
		public bool MoveNext()
		{
			if (this._storages == null)
			{
				return false;
			}
			int num = this._pos + 1;
			this._pos = num;
			return num < this._storages.Length;
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000A9C3E File Offset: 0x000A7E3E
		public void Reset()
		{
			this._pos = -1;
		}

		// Token: 0x04001865 RID: 6245
		private IsolatedStorageScope _scope;

		// Token: 0x04001866 RID: 6246
		private string[] _storages;

		// Token: 0x04001867 RID: 6247
		private int _pos;
	}
}
