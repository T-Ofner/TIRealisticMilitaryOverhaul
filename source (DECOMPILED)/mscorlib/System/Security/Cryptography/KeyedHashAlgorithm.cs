using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200066A RID: 1642
	[ComVisible(true)]
	public abstract class KeyedHashAlgorithm : HashAlgorithm
	{
		// Token: 0x06004694 RID: 18068 RVA: 0x000F8727 File Offset: 0x000F6927
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.KeyValue != null)
				{
					Array.Clear(this.KeyValue, 0, this.KeyValue.Length);
				}
				this.KeyValue = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06004695 RID: 18069 RVA: 0x000F7FF9 File Offset: 0x000F61F9
		// (set) Token: 0x06004696 RID: 18070 RVA: 0x000F8756 File Offset: 0x000F6956
		public virtual byte[] Key
		{
			get
			{
				return (byte[])this.KeyValue.Clone();
			}
			set
			{
				if (this.State != 0)
				{
					throw new CryptographicException(Environment.GetResourceString("Hash key cannot be changed after the first write to the stream."));
				}
				this.KeyValue = (byte[])value.Clone();
			}
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x000F8781 File Offset: 0x000F6981
		public new static KeyedHashAlgorithm Create()
		{
			return KeyedHashAlgorithm.Create("System.Security.Cryptography.KeyedHashAlgorithm");
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x000F878D File Offset: 0x000F698D
		public new static KeyedHashAlgorithm Create(string algName)
		{
			return (KeyedHashAlgorithm)CryptoConfig.CreateFromName(algName);
		}

		// Token: 0x04002452 RID: 9298
		protected byte[] KeyValue;
	}
}
