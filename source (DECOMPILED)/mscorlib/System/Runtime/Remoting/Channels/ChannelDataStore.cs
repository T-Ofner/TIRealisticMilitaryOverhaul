using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000796 RID: 1942
	[ComVisible(true)]
	[Serializable]
	public class ChannelDataStore : IChannelDataStore
	{
		// Token: 0x06004F84 RID: 20356 RVA: 0x0011E01A File Offset: 0x0011C21A
		public ChannelDataStore(string[] channelURIs)
		{
			this._channelURIs = channelURIs;
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06004F85 RID: 20357 RVA: 0x0011E029 File Offset: 0x0011C229
		// (set) Token: 0x06004F86 RID: 20358 RVA: 0x0011E031 File Offset: 0x0011C231
		public string[] ChannelUris
		{
			[SecurityCritical]
			get
			{
				return this._channelURIs;
			}
			set
			{
				this._channelURIs = value;
			}
		}

		// Token: 0x17000D53 RID: 3411
		public object this[object key]
		{
			[SecurityCritical]
			get
			{
				if (this._extraData == null)
				{
					return null;
				}
				foreach (DictionaryEntry dictionaryEntry in this._extraData)
				{
					if (dictionaryEntry.Key.Equals(key))
					{
						return dictionaryEntry.Value;
					}
				}
				return null;
			}
			[SecurityCritical]
			set
			{
				if (this._extraData == null)
				{
					this._extraData = new DictionaryEntry[]
					{
						new DictionaryEntry(key, value)
					};
					return;
				}
				DictionaryEntry[] array = new DictionaryEntry[this._extraData.Length + 1];
				this._extraData.CopyTo(array, 0);
				array[this._extraData.Length] = new DictionaryEntry(key, value);
				this._extraData = array;
			}
		}

		// Token: 0x04002A48 RID: 10824
		private string[] _channelURIs;

		// Token: 0x04002A49 RID: 10825
		private DictionaryEntry[] _extraData;
	}
}
