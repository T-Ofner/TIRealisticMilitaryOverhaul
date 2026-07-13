using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D8 RID: 2008
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapHexBinary : ISoapXsd
	{
		// Token: 0x060050C1 RID: 20673 RVA: 0x00120494 File Offset: 0x0011E694
		public SoapHexBinary()
		{
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x001204A7 File Offset: 0x0011E6A7
		public SoapHexBinary(byte[] value)
		{
			this._value = value;
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060050C3 RID: 20675 RVA: 0x001204C1 File Offset: 0x0011E6C1
		// (set) Token: 0x060050C4 RID: 20676 RVA: 0x001204C9 File Offset: 0x0011E6C9
		public byte[] Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x060050C5 RID: 20677 RVA: 0x001204D2 File Offset: 0x0011E6D2
		public static string XsdType
		{
			get
			{
				return "hexBinary";
			}
		}

		// Token: 0x060050C6 RID: 20678 RVA: 0x001204D9 File Offset: 0x0011E6D9
		public string GetXsdType()
		{
			return SoapHexBinary.XsdType;
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x001204E0 File Offset: 0x0011E6E0
		public static SoapHexBinary Parse(string value)
		{
			return new SoapHexBinary(SoapHexBinary.FromBinHexString(value));
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x001204F0 File Offset: 0x0011E6F0
		internal static byte[] FromBinHexString(string value)
		{
			char[] array = value.ToCharArray();
			byte[] array2 = new byte[array.Length / 2 + array.Length % 2];
			int num = array.Length;
			if (num % 2 != 0)
			{
				throw SoapHexBinary.CreateInvalidValueException(value);
			}
			int num2 = 0;
			for (int i = 0; i < num - 1; i += 2)
			{
				array2[num2] = SoapHexBinary.FromHex(array[i], value);
				byte[] array3 = array2;
				int num3 = num2;
				array3[num3] = (byte)(array3[num3] << 4);
				byte[] array4 = array2;
				int num4 = num2;
				array4[num4] += SoapHexBinary.FromHex(array[i + 1], value);
				num2++;
			}
			return array2;
		}

		// Token: 0x060050C9 RID: 20681 RVA: 0x00120570 File Offset: 0x0011E770
		private static byte FromHex(char hexDigit, string value)
		{
			byte b;
			try
			{
				b = byte.Parse(hexDigit.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				throw SoapHexBinary.CreateInvalidValueException(value);
			}
			return b;
		}

		// Token: 0x060050CA RID: 20682 RVA: 0x001205B0 File Offset: 0x0011E7B0
		private static Exception CreateInvalidValueException(string value)
		{
			return new RemotingException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for xsd:{1}.", value, SoapHexBinary.XsdType));
		}

		// Token: 0x060050CB RID: 20683 RVA: 0x001205CC File Offset: 0x0011E7CC
		public override string ToString()
		{
			this.sb.Length = 0;
			foreach (byte b in this._value)
			{
				this.sb.Append(b.ToString("X2"));
			}
			return this.sb.ToString();
		}

		// Token: 0x04002AA2 RID: 10914
		private byte[] _value;

		// Token: 0x04002AA3 RID: 10915
		private StringBuilder sb = new StringBuilder();
	}
}
