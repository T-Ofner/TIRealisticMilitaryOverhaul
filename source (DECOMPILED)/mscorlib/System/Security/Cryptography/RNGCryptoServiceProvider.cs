using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Security.Cryptography
{
	// Token: 0x020006A1 RID: 1697
	[ComVisible(true)]
	public sealed class RNGCryptoServiceProvider : RandomNumberGenerator
	{
		// Token: 0x060048A0 RID: 18592 RVA: 0x001059DF File Offset: 0x00103BDF
		static RNGCryptoServiceProvider()
		{
			if (RNGCryptoServiceProvider.RngOpen())
			{
				RNGCryptoServiceProvider._lock = new object();
			}
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x001059F2 File Offset: 0x00103BF2
		public RNGCryptoServiceProvider()
		{
			this._handle = RNGCryptoServiceProvider.RngInitialize(null);
			this.Check();
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x00105A0C File Offset: 0x00103C0C
		public RNGCryptoServiceProvider(byte[] rgb)
		{
			this._handle = RNGCryptoServiceProvider.RngInitialize(rgb);
			this.Check();
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x001059F2 File Offset: 0x00103BF2
		public RNGCryptoServiceProvider(CspParameters cspParams)
		{
			this._handle = RNGCryptoServiceProvider.RngInitialize(null);
			this.Check();
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00105A26 File Offset: 0x00103C26
		public RNGCryptoServiceProvider(string str)
		{
			if (str == null)
			{
				this._handle = RNGCryptoServiceProvider.RngInitialize(null);
			}
			else
			{
				this._handle = RNGCryptoServiceProvider.RngInitialize(Encoding.UTF8.GetBytes(str));
			}
			this.Check();
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00105A5B File Offset: 0x00103C5B
		private void Check()
		{
			if (this._handle == IntPtr.Zero)
			{
				throw new CryptographicException(Locale.GetText("Couldn't access random source."));
			}
		}

		// Token: 0x060048A6 RID: 18598
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool RngOpen();

		// Token: 0x060048A7 RID: 18599
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr RngInitialize(byte[] seed);

		// Token: 0x060048A8 RID: 18600
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr RngGetBytes(IntPtr handle, byte[] data);

		// Token: 0x060048A9 RID: 18601
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RngClose(IntPtr handle);

		// Token: 0x060048AA RID: 18602 RVA: 0x00105A80 File Offset: 0x00103C80
		public override void GetBytes(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (RNGCryptoServiceProvider._lock == null)
			{
				this._handle = RNGCryptoServiceProvider.RngGetBytes(this._handle, data);
			}
			else
			{
				object @lock = RNGCryptoServiceProvider._lock;
				lock (@lock)
				{
					this._handle = RNGCryptoServiceProvider.RngGetBytes(this._handle, data);
				}
			}
			this.Check();
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x00105AFC File Offset: 0x00103CFC
		public override void GetNonZeroBytes(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			byte[] array = new byte[data.Length * 2];
			int i = 0;
			while (i < data.Length)
			{
				this._handle = RNGCryptoServiceProvider.RngGetBytes(this._handle, array);
				this.Check();
				int num = 0;
				while (num < array.Length && i != data.Length)
				{
					if (array[num] != 0)
					{
						data[i++] = array[num];
					}
					num++;
				}
			}
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x00105B68 File Offset: 0x00103D68
		~RNGCryptoServiceProvider()
		{
			if (this._handle != IntPtr.Zero)
			{
				RNGCryptoServiceProvider.RngClose(this._handle);
				this._handle = IntPtr.Zero;
			}
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x00105BB8 File Offset: 0x00103DB8
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x04002605 RID: 9733
		private static object _lock;

		// Token: 0x04002606 RID: 9734
		private IntPtr _handle;
	}
}
