using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Security.Cryptography
{
	// Token: 0x02000649 RID: 1609
	[ComVisible(true)]
	public class ToBase64Transform : ICryptoTransform, IDisposable
	{
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x00028538 File Offset: 0x00026738
		public int InputBlockSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x060045BB RID: 17851 RVA: 0x00028BDC File Offset: 0x00026DDC
		public int OutputBlockSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x060045BC RID: 17852 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool CanTransformMultipleBlocks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x060045BD RID: 17853 RVA: 0x00003B29 File Offset: 0x00001D29
		public virtual bool CanReuseTransform
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x000F4F98 File Offset: 0x000F3198
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			if (inputBuffer == null)
			{
				throw new ArgumentNullException("inputBuffer");
			}
			if (inputOffset < 0)
			{
				throw new ArgumentOutOfRangeException("inputOffset", Environment.GetResourceString("Non-negative number required."));
			}
			if (inputCount < 0 || inputCount > inputBuffer.Length)
			{
				throw new ArgumentException(Environment.GetResourceString("Value was invalid."));
			}
			if (inputBuffer.Length - inputCount < inputOffset)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			char[] array = new char[4];
			Convert.ToBase64CharArray(inputBuffer, inputOffset, 3, array, 0);
			byte[] bytes = Encoding.ASCII.GetBytes(array);
			if (bytes.Length != 4)
			{
				throw new CryptographicException(Environment.GetResourceString("Length of the data to encrypt is invalid."));
			}
			Buffer.BlockCopy(bytes, 0, outputBuffer, outputOffset, bytes.Length);
			return bytes.Length;
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x000F5044 File Offset: 0x000F3244
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			if (inputBuffer == null)
			{
				throw new ArgumentNullException("inputBuffer");
			}
			if (inputOffset < 0)
			{
				throw new ArgumentOutOfRangeException("inputOffset", Environment.GetResourceString("Non-negative number required."));
			}
			if (inputCount < 0 || inputCount > inputBuffer.Length)
			{
				throw new ArgumentException(Environment.GetResourceString("Value was invalid."));
			}
			if (inputBuffer.Length - inputCount < inputOffset)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (inputCount == 0)
			{
				return EmptyArray<byte>.Value;
			}
			char[] array = new char[4];
			Convert.ToBase64CharArray(inputBuffer, inputOffset, inputCount, array, 0);
			return Encoding.ASCII.GetBytes(array);
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x000F50D0 File Offset: 0x000F32D0
		public void Dispose()
		{
			this.Clear();
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x000F50D8 File Offset: 0x000F32D8
		public void Clear()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x000F50E8 File Offset: 0x000F32E8
		~ToBase64Transform()
		{
			this.Dispose(false);
		}
	}
}
