using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Security.Cryptography
{
	// Token: 0x02000674 RID: 1652
	[ComVisible(true)]
	public class Rfc2898DeriveBytes : DeriveBytes
	{
		// Token: 0x060046E9 RID: 18153 RVA: 0x000F9593 File Offset: 0x000F7793
		public Rfc2898DeriveBytes(string password, int saltSize)
			: this(password, saltSize, 1000)
		{
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x000F95A4 File Offset: 0x000F77A4
		[SecuritySafeCritical]
		public Rfc2898DeriveBytes(string password, int saltSize, int iterations)
		{
			if (saltSize < 0)
			{
				throw new ArgumentOutOfRangeException("saltSize", Environment.GetResourceString("Non-negative number required."));
			}
			byte[] array = new byte[saltSize];
			Utils.StaticRandomNumberGenerator.GetBytes(array);
			this.Salt = array;
			this.IterationCount = iterations;
			this.m_password = new UTF8Encoding(false).GetBytes(password);
			this.m_hmacsha1 = new HMACSHA1(this.m_password);
			this.Initialize();
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x000F9619 File Offset: 0x000F7819
		public Rfc2898DeriveBytes(string password, byte[] salt)
			: this(password, salt, 1000)
		{
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x000F9628 File Offset: 0x000F7828
		public Rfc2898DeriveBytes(string password, byte[] salt, int iterations)
			: this(new UTF8Encoding(false).GetBytes(password), salt, iterations)
		{
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x000F963E File Offset: 0x000F783E
		[SecuritySafeCritical]
		public Rfc2898DeriveBytes(byte[] password, byte[] salt, int iterations)
		{
			this.Salt = salt;
			this.IterationCount = iterations;
			this.m_password = password;
			this.m_hmacsha1 = new HMACSHA1(password);
			this.Initialize();
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060046EE RID: 18158 RVA: 0x000F966D File Offset: 0x000F786D
		// (set) Token: 0x060046EF RID: 18159 RVA: 0x000F9675 File Offset: 0x000F7875
		public int IterationCount
		{
			get
			{
				return (int)this.m_iterations;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Positive number required."));
				}
				this.m_iterations = (uint)value;
				this.Initialize();
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060046F0 RID: 18160 RVA: 0x000F969D File Offset: 0x000F789D
		// (set) Token: 0x060046F1 RID: 18161 RVA: 0x000F96AF File Offset: 0x000F78AF
		public byte[] Salt
		{
			get
			{
				return (byte[])this.m_salt.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length < 8)
				{
					throw new ArgumentException(Environment.GetResourceString("Salt is not at least eight bytes."));
				}
				this.m_salt = (byte[])value.Clone();
				this.Initialize();
			}
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x000F96EC File Offset: 0x000F78EC
		public override byte[] GetBytes(int cb)
		{
			if (cb <= 0)
			{
				throw new ArgumentOutOfRangeException("cb", Environment.GetResourceString("Positive number required."));
			}
			byte[] array = new byte[cb];
			int i = 0;
			int num = this.m_endIndex - this.m_startIndex;
			if (num > 0)
			{
				if (cb < num)
				{
					Buffer.InternalBlockCopy(this.m_buffer, this.m_startIndex, array, 0, cb);
					this.m_startIndex += cb;
					return array;
				}
				Buffer.InternalBlockCopy(this.m_buffer, this.m_startIndex, array, 0, num);
				this.m_startIndex = (this.m_endIndex = 0);
				i += num;
			}
			while (i < cb)
			{
				byte[] array2 = this.Func();
				int num2 = cb - i;
				if (num2 <= 20)
				{
					Buffer.InternalBlockCopy(array2, 0, array, i, num2);
					i += num2;
					Buffer.InternalBlockCopy(array2, num2, this.m_buffer, this.m_startIndex, 20 - num2);
					this.m_endIndex += 20 - num2;
					return array;
				}
				Buffer.InternalBlockCopy(array2, 0, array, i, 20);
				i += 20;
			}
			return array;
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x000F97F4 File Offset: 0x000F79F4
		public override void Reset()
		{
			this.Initialize();
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x000F97FC File Offset: 0x000F79FC
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				if (this.m_hmacsha1 != null)
				{
					((IDisposable)this.m_hmacsha1).Dispose();
				}
				if (this.m_buffer != null)
				{
					Array.Clear(this.m_buffer, 0, this.m_buffer.Length);
				}
				if (this.m_salt != null)
				{
					Array.Clear(this.m_salt, 0, this.m_salt.Length);
				}
			}
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x000F9860 File Offset: 0x000F7A60
		private void Initialize()
		{
			if (this.m_buffer != null)
			{
				Array.Clear(this.m_buffer, 0, this.m_buffer.Length);
			}
			this.m_buffer = new byte[20];
			this.m_block = 1U;
			this.m_startIndex = (this.m_endIndex = 0);
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x000F98B0 File Offset: 0x000F7AB0
		private byte[] Func()
		{
			byte[] array = Utils.Int(this.m_block);
			this.m_hmacsha1.TransformBlock(this.m_salt, 0, this.m_salt.Length, null, 0);
			this.m_hmacsha1.TransformBlock(array, 0, array.Length, null, 0);
			this.m_hmacsha1.TransformFinalBlock(EmptyArray<byte>.Value, 0, 0);
			byte[] array2 = this.m_hmacsha1.HashValue;
			this.m_hmacsha1.Initialize();
			byte[] array3 = array2;
			int num = 2;
			while ((long)num <= (long)((ulong)this.m_iterations))
			{
				this.m_hmacsha1.TransformBlock(array2, 0, array2.Length, null, 0);
				this.m_hmacsha1.TransformFinalBlock(EmptyArray<byte>.Value, 0, 0);
				array2 = this.m_hmacsha1.HashValue;
				for (int i = 0; i < 20; i++)
				{
					byte[] array4 = array3;
					int num2 = i;
					array4[num2] ^= array2[i];
				}
				this.m_hmacsha1.Initialize();
				num++;
			}
			this.m_block += 1U;
			return array3;
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x000F8F8D File Offset: 0x000F718D
		[SecuritySafeCritical]
		public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV)
		{
			if (keySize < 0)
			{
				throw new CryptographicException(Environment.GetResourceString("Specified key is not a valid size for this algorithm."));
			}
			throw new NotSupportedException("CspParameters are not supported by Mono");
		}

		// Token: 0x0400246C RID: 9324
		private byte[] m_buffer;

		// Token: 0x0400246D RID: 9325
		private byte[] m_salt;

		// Token: 0x0400246E RID: 9326
		private HMACSHA1 m_hmacsha1;

		// Token: 0x0400246F RID: 9327
		private byte[] m_password;

		// Token: 0x04002470 RID: 9328
		private uint m_iterations;

		// Token: 0x04002471 RID: 9329
		private uint m_block;

		// Token: 0x04002472 RID: 9330
		private int m_startIndex;

		// Token: 0x04002473 RID: 9331
		private int m_endIndex;

		// Token: 0x04002474 RID: 9332
		private const int BlockSize = 20;
	}
}
