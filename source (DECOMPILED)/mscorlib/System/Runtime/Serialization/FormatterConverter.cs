using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006CC RID: 1740
	[ComVisible(true)]
	public class FormatterConverter : IFormatterConverter
	{
		// Token: 0x060049BF RID: 18879 RVA: 0x001085D1 File Offset: 0x001067D1
		public object Convert(object value, Type type)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C0 RID: 18880 RVA: 0x001085ED File Offset: 0x001067ED
		public object Convert(object value, TypeCode typeCode)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ChangeType(value, typeCode, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C1 RID: 18881 RVA: 0x00108609 File Offset: 0x00106809
		public bool ToBoolean(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C2 RID: 18882 RVA: 0x00108624 File Offset: 0x00106824
		public char ToChar(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToChar(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C3 RID: 18883 RVA: 0x0010863F File Offset: 0x0010683F
		[CLSCompliant(false)]
		public sbyte ToSByte(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToSByte(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C4 RID: 18884 RVA: 0x0010865A File Offset: 0x0010685A
		public byte ToByte(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToByte(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C5 RID: 18885 RVA: 0x00108675 File Offset: 0x00106875
		public short ToInt16(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToInt16(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x00108690 File Offset: 0x00106890
		[CLSCompliant(false)]
		public ushort ToUInt16(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C7 RID: 18887 RVA: 0x001086AB File Offset: 0x001068AB
		public int ToInt32(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C8 RID: 18888 RVA: 0x001086C6 File Offset: 0x001068C6
		[CLSCompliant(false)]
		public uint ToUInt32(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049C9 RID: 18889 RVA: 0x001086E1 File Offset: 0x001068E1
		public long ToInt64(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CA RID: 18890 RVA: 0x001086FC File Offset: 0x001068FC
		[CLSCompliant(false)]
		public ulong ToUInt64(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CB RID: 18891 RVA: 0x00108717 File Offset: 0x00106917
		public float ToSingle(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToSingle(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CC RID: 18892 RVA: 0x00108732 File Offset: 0x00106932
		public double ToDouble(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CD RID: 18893 RVA: 0x0010874D File Offset: 0x0010694D
		public decimal ToDecimal(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x00108768 File Offset: 0x00106968
		public DateTime ToDateTime(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToDateTime(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x060049CF RID: 18895 RVA: 0x00108783 File Offset: 0x00106983
		public string ToString(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return global::System.Convert.ToString(value, CultureInfo.InvariantCulture);
		}
	}
}
