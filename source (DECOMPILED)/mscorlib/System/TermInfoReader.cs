using System;
using System.IO;
using System.Text;

namespace System
{
	// Token: 0x02000238 RID: 568
	internal class TermInfoReader
	{
		// Token: 0x06001B0D RID: 6925 RVA: 0x00066A4C File Offset: 0x00064C4C
		public TermInfoReader(string term, string filename)
		{
			using (FileStream fileStream = File.OpenRead(filename))
			{
				long length = fileStream.Length;
				if (length > 4096L)
				{
					throw new Exception("File must be smaller than 4K");
				}
				this.buffer = new byte[(int)length];
				if (fileStream.Read(this.buffer, 0, this.buffer.Length) != this.buffer.Length)
				{
					throw new Exception("Short read");
				}
				this.ReadHeader(this.buffer, ref this.booleansOffset);
				this.ReadNames(this.buffer, ref this.booleansOffset);
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00066AF8 File Offset: 0x00064CF8
		public TermInfoReader(string term, byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			this.ReadHeader(buffer, ref this.booleansOffset);
			this.ReadNames(buffer, ref this.booleansOffset);
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x00066B2F File Offset: 0x00064D2F
		private void DetermineVersion(short magic)
		{
			if (magic == 282)
			{
				this.intOffset = 2;
				return;
			}
			if (magic == 542)
			{
				this.intOffset = 4;
				return;
			}
			throw new Exception(string.Format("Magic number is wrong: {0}", magic));
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x00066B68 File Offset: 0x00064D68
		private void ReadHeader(byte[] buffer, ref int position)
		{
			short @int = this.GetInt16(buffer, position);
			position += 2;
			this.DetermineVersion(@int);
			this.GetInt16(buffer, position);
			position += 2;
			this.boolSize = (int)this.GetInt16(buffer, position);
			position += 2;
			this.numSize = (int)this.GetInt16(buffer, position);
			position += 2;
			this.strOffsets = (int)this.GetInt16(buffer, position);
			position += 2;
			this.GetInt16(buffer, position);
			position += 2;
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x00066BEC File Offset: 0x00064DEC
		private void ReadNames(byte[] buffer, ref int position)
		{
			string @string = this.GetString(buffer, position);
			position += @string.Length + 1;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00066C10 File Offset: 0x00064E10
		public bool Get(TermInfoBooleans boolean)
		{
			if (boolean < TermInfoBooleans.AutoLeftMargin || boolean >= TermInfoBooleans.Last || boolean >= (TermInfoBooleans)this.boolSize)
			{
				return false;
			}
			int num = this.booleansOffset;
			num = (int)(num + boolean);
			return this.buffer[num] > 0;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x00066C4C File Offset: 0x00064E4C
		public int Get(TermInfoNumbers number)
		{
			if (number < TermInfoNumbers.Columns || number >= TermInfoNumbers.Last || number > (TermInfoNumbers)this.numSize)
			{
				return -1;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num = (int)(num + number * (TermInfoNumbers)this.intOffset);
			return this.GetInteger(this.buffer, num);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x00066CA0 File Offset: 0x00064EA0
		public string Get(TermInfoStrings tstr)
		{
			if (tstr < TermInfoStrings.BackTab || tstr >= TermInfoStrings.Last || tstr > (TermInfoStrings)this.strOffsets)
			{
				return null;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num += this.numSize * this.intOffset;
			int @int = (int)this.GetInt16(this.buffer, (int)(num + tstr * TermInfoStrings.CarriageReturn));
			if (@int == -1)
			{
				return null;
			}
			return this.GetString(this.buffer, num + this.strOffsets * 2 + @int);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00066D20 File Offset: 0x00064F20
		public byte[] GetStringBytes(TermInfoStrings tstr)
		{
			if (tstr < TermInfoStrings.BackTab || tstr >= TermInfoStrings.Last || tstr > (TermInfoStrings)this.strOffsets)
			{
				return null;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num += this.numSize * this.intOffset;
			int @int = (int)this.GetInt16(this.buffer, (int)(num + tstr * TermInfoStrings.CarriageReturn));
			if (@int == -1)
			{
				return null;
			}
			return this.GetStringBytes(this.buffer, num + this.strOffsets * 2 + @int);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x00066DA0 File Offset: 0x00064FA0
		private short GetInt16(byte[] buffer, int offset)
		{
			int num = (int)buffer[offset];
			int num2 = (int)buffer[offset + 1];
			if (num == 255 && num2 == 255)
			{
				return -1;
			}
			return (short)(num + num2 * 256);
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x00066DD4 File Offset: 0x00064FD4
		private int GetInt32(byte[] buffer, int offset)
		{
			int num = (int)buffer[offset];
			int num2 = (int)buffer[offset + 1];
			int num3 = (int)buffer[offset + 2];
			int num4 = (int)buffer[offset + 3];
			if (num == 255 && num2 == 255 && num3 == 255 && num4 == 255)
			{
				return -1;
			}
			return num + num2 << 8 + num3 << 16 + num4 << 24;
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00066E2E File Offset: 0x0006502E
		private int GetInteger(byte[] buffer, int offset)
		{
			if (this.intOffset == 2)
			{
				return (int)this.GetInt16(buffer, offset);
			}
			return this.GetInt32(buffer, offset);
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00066E4C File Offset: 0x0006504C
		private string GetString(byte[] buffer, int offset)
		{
			int num = 0;
			int num2 = offset;
			while (buffer[num2++] != 0)
			{
				num++;
			}
			return Encoding.ASCII.GetString(buffer, offset, num);
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00066E7C File Offset: 0x0006507C
		private byte[] GetStringBytes(byte[] buffer, int offset)
		{
			int num = 0;
			int num2 = offset;
			while (buffer[num2++] != 0)
			{
				num++;
			}
			byte[] array = new byte[num];
			Buffer.InternalBlockCopy(buffer, offset, array, 0, num);
			return array;
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00066EB0 File Offset: 0x000650B0
		internal static string Escape(string s)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in s)
			{
				if (char.IsControl(c))
				{
					stringBuilder.AppendFormat("\\x{0:X2}", (int)c);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000DA9 RID: 3497
		private int boolSize;

		// Token: 0x04000DAA RID: 3498
		private int numSize;

		// Token: 0x04000DAB RID: 3499
		private int strOffsets;

		// Token: 0x04000DAC RID: 3500
		private byte[] buffer;

		// Token: 0x04000DAD RID: 3501
		private int booleansOffset;

		// Token: 0x04000DAE RID: 3502
		private int intOffset;
	}
}
