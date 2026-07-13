using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Threading;

namespace System.Globalization
{
	// Token: 0x02000421 RID: 1057
	[ComVisible(true)]
	[Serializable]
	public sealed class NumberFormatInfo : ICloneable, IFormatProvider
	{
		// Token: 0x06003272 RID: 12914 RVA: 0x000B565F File Offset: 0x000B385F
		public NumberFormatInfo()
			: this(null)
		{
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x000B5668 File Offset: 0x000B3868
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
			if (this.numberDecimalSeparator != this.numberGroupSeparator)
			{
				this.validForParseAsNumber = true;
			}
			else
			{
				this.validForParseAsNumber = false;
			}
			if (this.numberDecimalSeparator != this.numberGroupSeparator && this.numberDecimalSeparator != this.currencyGroupSeparator && this.currencyDecimalSeparator != this.numberGroupSeparator && this.currencyDecimalSeparator != this.currencyGroupSeparator)
			{
				this.validForParseAsCurrency = true;
				return;
			}
			this.validForParseAsCurrency = false;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x00002194 File Offset: 0x00000394
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x00002194 File Offset: 0x00000394
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000B56F3 File Offset: 0x000B38F3
		private static void VerifyDecimalSeparator(string decSep, string propertyName)
		{
			if (decSep == null)
			{
				throw new ArgumentNullException(propertyName, Environment.GetResourceString("String reference not set to an instance of a String."));
			}
			if (decSep.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Decimal separator cannot be the empty string."));
			}
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000B5721 File Offset: 0x000B3921
		private static void VerifyGroupSeparator(string groupSep, string propertyName)
		{
			if (groupSep == null)
			{
				throw new ArgumentNullException(propertyName, Environment.GetResourceString("String reference not set to an instance of a String."));
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000B5738 File Offset: 0x000B3938
		private static void VerifyNativeDigits(string[] nativeDig, string propertyName)
		{
			if (nativeDig == null)
			{
				throw new ArgumentNullException(propertyName, Environment.GetResourceString("Array cannot be null."));
			}
			if (nativeDig.Length != 10)
			{
				throw new ArgumentException(Environment.GetResourceString("The NativeDigits array must contain exactly ten members."), propertyName);
			}
			for (int i = 0; i < nativeDig.Length; i++)
			{
				if (nativeDig[i] == null)
				{
					throw new ArgumentNullException(propertyName, Environment.GetResourceString("Found a null value within an array."));
				}
				if (nativeDig[i].Length != 1)
				{
					if (nativeDig[i].Length != 2)
					{
						throw new ArgumentException(Environment.GetResourceString("Each member of the NativeDigits array must be a single text element (one or more UTF16 code points) with a Unicode Nd (Number, Decimal Digit) property indicating it is a digit."), propertyName);
					}
					if (!char.IsSurrogatePair(nativeDig[i][0], nativeDig[i][1]))
					{
						throw new ArgumentException(Environment.GetResourceString("Each member of the NativeDigits array must be a single text element (one or more UTF16 code points) with a Unicode Nd (Number, Decimal Digit) property indicating it is a digit."), propertyName);
					}
				}
				if (CharUnicodeInfo.GetDecimalDigitValue(nativeDig[i], 0) != i && CharUnicodeInfo.GetUnicodeCategory(nativeDig[i], 0) != UnicodeCategory.PrivateUse)
				{
					throw new ArgumentException(Environment.GetResourceString("Each member of the NativeDigits array must be a single text element (one or more UTF16 code points) with a Unicode Nd (Number, Decimal Digit) property indicating it is a digit."), propertyName);
				}
			}
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x000B5816 File Offset: 0x000B3A16
		private static void VerifyDigitSubstitution(DigitShapes digitSub, string propertyName)
		{
			if (digitSub > DigitShapes.NativeNational)
			{
				throw new ArgumentException(Environment.GetResourceString("The DigitSubstitution property must be of a valid member of the DigitShapes enumeration. Valid entries include Context, NativeNational or None."), propertyName);
			}
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x000B5830 File Offset: 0x000B3A30
		[SecuritySafeCritical]
		internal NumberFormatInfo(CultureData cultureData)
		{
			if (cultureData != null)
			{
				cultureData.GetNFIValues(this);
				if (cultureData.IsInvariantCulture)
				{
					this.m_isInvariant = true;
				}
			}
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x000B59B5 File Offset: 0x000B3BB5
		private void VerifyWritable()
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000B59CF File Offset: 0x000B3BCF
		public static NumberFormatInfo InvariantInfo
		{
			get
			{
				if (NumberFormatInfo.invariantInfo == null)
				{
					NumberFormatInfo.invariantInfo = NumberFormatInfo.ReadOnly(new NumberFormatInfo
					{
						m_isInvariant = true
					});
				}
				return NumberFormatInfo.invariantInfo;
			}
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000B59FC File Offset: 0x000B3BFC
		public static NumberFormatInfo GetInstance(IFormatProvider formatProvider)
		{
			CultureInfo cultureInfo = formatProvider as CultureInfo;
			if (cultureInfo != null && !cultureInfo.m_isInherited)
			{
				NumberFormatInfo numberFormatInfo = cultureInfo.numInfo;
				if (numberFormatInfo != null)
				{
					return numberFormatInfo;
				}
				return cultureInfo.NumberFormat;
			}
			else
			{
				NumberFormatInfo numberFormatInfo = formatProvider as NumberFormatInfo;
				if (numberFormatInfo != null)
				{
					return numberFormatInfo;
				}
				if (formatProvider != null)
				{
					numberFormatInfo = formatProvider.GetFormat(typeof(NumberFormatInfo)) as NumberFormatInfo;
					if (numberFormatInfo != null)
					{
						return numberFormatInfo;
					}
				}
				return NumberFormatInfo.CurrentInfo;
			}
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x000B5A5F File Offset: 0x000B3C5F
		public object Clone()
		{
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)base.MemberwiseClone();
			numberFormatInfo.isReadOnly = false;
			return numberFormatInfo;
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600327F RID: 12927 RVA: 0x000B5A73 File Offset: 0x000B3C73
		// (set) Token: 0x06003280 RID: 12928 RVA: 0x000B5A7C File Offset: 0x000B3C7C
		public int CurrencyDecimalDigits
		{
			get
			{
				return this.currencyDecimalDigits;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException("CurrencyDecimalDigits", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 99));
				}
				this.VerifyWritable();
				this.currencyDecimalDigits = value;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x000B5ACB File Offset: 0x000B3CCB
		// (set) Token: 0x06003282 RID: 12930 RVA: 0x000B5AD3 File Offset: 0x000B3CD3
		public string CurrencyDecimalSeparator
		{
			get
			{
				return this.currencyDecimalSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyDecimalSeparator(value, "CurrencyDecimalSeparator");
				this.currencyDecimalSeparator = value;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x000B5AED File Offset: 0x000B3CED
		public bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000B5AF8 File Offset: 0x000B3CF8
		internal static void CheckGroupSize(string propName, int[] groupSize)
		{
			int i = 0;
			while (i < groupSize.Length)
			{
				if (groupSize[i] < 1)
				{
					if (i == groupSize.Length - 1 && groupSize[i] == 0)
					{
						return;
					}
					throw new ArgumentException(Environment.GetResourceString("Every element in the value array should be between one and nine, except for the last element, which can be zero."), propName);
				}
				else
				{
					if (groupSize[i] > 9)
					{
						throw new ArgumentException(Environment.GetResourceString("Every element in the value array should be between one and nine, except for the last element, which can be zero."), propName);
					}
					i++;
				}
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x000B5B50 File Offset: 0x000B3D50
		// (set) Token: 0x06003286 RID: 12934 RVA: 0x000B5B64 File Offset: 0x000B3D64
		public int[] CurrencyGroupSizes
		{
			get
			{
				return (int[])this.currencyGroupSizes.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("CurrencyGroupSizes", Environment.GetResourceString("Object cannot be null."));
				}
				this.VerifyWritable();
				int[] array = (int[])value.Clone();
				NumberFormatInfo.CheckGroupSize("CurrencyGroupSizes", array);
				this.currencyGroupSizes = array;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x000B5BAD File Offset: 0x000B3DAD
		// (set) Token: 0x06003288 RID: 12936 RVA: 0x000B5BC0 File Offset: 0x000B3DC0
		public int[] NumberGroupSizes
		{
			get
			{
				return (int[])this.numberGroupSizes.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("NumberGroupSizes", Environment.GetResourceString("Object cannot be null."));
				}
				this.VerifyWritable();
				int[] array = (int[])value.Clone();
				NumberFormatInfo.CheckGroupSize("NumberGroupSizes", array);
				this.numberGroupSizes = array;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x000B5C09 File Offset: 0x000B3E09
		// (set) Token: 0x0600328A RID: 12938 RVA: 0x000B5C1C File Offset: 0x000B3E1C
		public int[] PercentGroupSizes
		{
			get
			{
				return (int[])this.percentGroupSizes.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PercentGroupSizes", Environment.GetResourceString("Object cannot be null."));
				}
				this.VerifyWritable();
				int[] array = (int[])value.Clone();
				NumberFormatInfo.CheckGroupSize("PercentGroupSizes", array);
				this.percentGroupSizes = array;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x000B5C65 File Offset: 0x000B3E65
		// (set) Token: 0x0600328C RID: 12940 RVA: 0x000B5C6D File Offset: 0x000B3E6D
		public string CurrencyGroupSeparator
		{
			get
			{
				return this.currencyGroupSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyGroupSeparator(value, "CurrencyGroupSeparator");
				this.currencyGroupSeparator = value;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x000B5C87 File Offset: 0x000B3E87
		// (set) Token: 0x0600328E RID: 12942 RVA: 0x000B5C8F File Offset: 0x000B3E8F
		public string CurrencySymbol
		{
			get
			{
				return this.currencySymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("CurrencySymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.currencySymbol = value;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x000B5CB8 File Offset: 0x000B3EB8
		public static NumberFormatInfo CurrentInfo
		{
			get
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				if (!currentCulture.m_isInherited)
				{
					NumberFormatInfo numInfo = currentCulture.numInfo;
					if (numInfo != null)
					{
						return numInfo;
					}
				}
				return (NumberFormatInfo)currentCulture.GetFormat(typeof(NumberFormatInfo));
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x000B5CFB File Offset: 0x000B3EFB
		// (set) Token: 0x06003291 RID: 12945 RVA: 0x000B5D03 File Offset: 0x000B3F03
		public string NaNSymbol
		{
			get
			{
				return this.nanSymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("NaNSymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.nanSymbol = value;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x000B5D2A File Offset: 0x000B3F2A
		// (set) Token: 0x06003293 RID: 12947 RVA: 0x000B5D34 File Offset: 0x000B3F34
		public int CurrencyNegativePattern
		{
			get
			{
				return this.currencyNegativePattern;
			}
			set
			{
				if (value < 0 || value > 15)
				{
					throw new ArgumentOutOfRangeException("CurrencyNegativePattern", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 15));
				}
				this.VerifyWritable();
				this.currencyNegativePattern = value;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06003294 RID: 12948 RVA: 0x000B5D83 File Offset: 0x000B3F83
		// (set) Token: 0x06003295 RID: 12949 RVA: 0x000B5D8C File Offset: 0x000B3F8C
		public int NumberNegativePattern
		{
			get
			{
				return this.numberNegativePattern;
			}
			set
			{
				if (value < 0 || value > 4)
				{
					throw new ArgumentOutOfRangeException("NumberNegativePattern", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 4));
				}
				this.VerifyWritable();
				this.numberNegativePattern = value;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x000B5DD9 File Offset: 0x000B3FD9
		// (set) Token: 0x06003297 RID: 12951 RVA: 0x000B5DE4 File Offset: 0x000B3FE4
		public int PercentPositivePattern
		{
			get
			{
				return this.percentPositivePattern;
			}
			set
			{
				if (value < 0 || value > 3)
				{
					throw new ArgumentOutOfRangeException("PercentPositivePattern", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 3));
				}
				this.VerifyWritable();
				this.percentPositivePattern = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x000B5E31 File Offset: 0x000B4031
		// (set) Token: 0x06003299 RID: 12953 RVA: 0x000B5E3C File Offset: 0x000B403C
		public int PercentNegativePattern
		{
			get
			{
				return this.percentNegativePattern;
			}
			set
			{
				if (value < 0 || value > 11)
				{
					throw new ArgumentOutOfRangeException("PercentNegativePattern", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 11));
				}
				this.VerifyWritable();
				this.percentNegativePattern = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x000B5E8B File Offset: 0x000B408B
		// (set) Token: 0x0600329B RID: 12955 RVA: 0x000B5E93 File Offset: 0x000B4093
		public string NegativeInfinitySymbol
		{
			get
			{
				return this.negativeInfinitySymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("NegativeInfinitySymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.negativeInfinitySymbol = value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x000B5EBA File Offset: 0x000B40BA
		// (set) Token: 0x0600329D RID: 12957 RVA: 0x000B5EC2 File Offset: 0x000B40C2
		public string NegativeSign
		{
			get
			{
				return this.negativeSign;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("NegativeSign", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.negativeSign = value;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600329E RID: 12958 RVA: 0x000B5EE9 File Offset: 0x000B40E9
		// (set) Token: 0x0600329F RID: 12959 RVA: 0x000B5EF4 File Offset: 0x000B40F4
		public int NumberDecimalDigits
		{
			get
			{
				return this.numberDecimalDigits;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException("NumberDecimalDigits", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 99));
				}
				this.VerifyWritable();
				this.numberDecimalDigits = value;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x000B5F43 File Offset: 0x000B4143
		// (set) Token: 0x060032A1 RID: 12961 RVA: 0x000B5F4B File Offset: 0x000B414B
		public string NumberDecimalSeparator
		{
			get
			{
				return this.numberDecimalSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyDecimalSeparator(value, "NumberDecimalSeparator");
				this.numberDecimalSeparator = value;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060032A2 RID: 12962 RVA: 0x000B5F65 File Offset: 0x000B4165
		// (set) Token: 0x060032A3 RID: 12963 RVA: 0x000B5F6D File Offset: 0x000B416D
		public string NumberGroupSeparator
		{
			get
			{
				return this.numberGroupSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyGroupSeparator(value, "NumberGroupSeparator");
				this.numberGroupSeparator = value;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x000B5F87 File Offset: 0x000B4187
		// (set) Token: 0x060032A5 RID: 12965 RVA: 0x000B5F90 File Offset: 0x000B4190
		public int CurrencyPositivePattern
		{
			get
			{
				return this.currencyPositivePattern;
			}
			set
			{
				if (value < 0 || value > 3)
				{
					throw new ArgumentOutOfRangeException("CurrencyPositivePattern", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 3));
				}
				this.VerifyWritable();
				this.currencyPositivePattern = value;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060032A6 RID: 12966 RVA: 0x000B5FDD File Offset: 0x000B41DD
		// (set) Token: 0x060032A7 RID: 12967 RVA: 0x000B5FE5 File Offset: 0x000B41E5
		public string PositiveInfinitySymbol
		{
			get
			{
				return this.positiveInfinitySymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PositiveInfinitySymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.positiveInfinitySymbol = value;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x000B600C File Offset: 0x000B420C
		// (set) Token: 0x060032A9 RID: 12969 RVA: 0x000B6014 File Offset: 0x000B4214
		public string PositiveSign
		{
			get
			{
				return this.positiveSign;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PositiveSign", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.positiveSign = value;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x000B603B File Offset: 0x000B423B
		// (set) Token: 0x060032AB RID: 12971 RVA: 0x000B6044 File Offset: 0x000B4244
		public int PercentDecimalDigits
		{
			get
			{
				return this.percentDecimalDigits;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException("PercentDecimalDigits", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 99));
				}
				this.VerifyWritable();
				this.percentDecimalDigits = value;
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060032AC RID: 12972 RVA: 0x000B6093 File Offset: 0x000B4293
		// (set) Token: 0x060032AD RID: 12973 RVA: 0x000B609B File Offset: 0x000B429B
		public string PercentDecimalSeparator
		{
			get
			{
				return this.percentDecimalSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyDecimalSeparator(value, "PercentDecimalSeparator");
				this.percentDecimalSeparator = value;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060032AE RID: 12974 RVA: 0x000B60B5 File Offset: 0x000B42B5
		// (set) Token: 0x060032AF RID: 12975 RVA: 0x000B60BD File Offset: 0x000B42BD
		public string PercentGroupSeparator
		{
			get
			{
				return this.percentGroupSeparator;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyGroupSeparator(value, "PercentGroupSeparator");
				this.percentGroupSeparator = value;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x000B60D7 File Offset: 0x000B42D7
		// (set) Token: 0x060032B1 RID: 12977 RVA: 0x000B60DF File Offset: 0x000B42DF
		public string PercentSymbol
		{
			get
			{
				return this.percentSymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PercentSymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.percentSymbol = value;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x000B6106 File Offset: 0x000B4306
		// (set) Token: 0x060032B3 RID: 12979 RVA: 0x000B610E File Offset: 0x000B430E
		public string PerMilleSymbol
		{
			get
			{
				return this.perMilleSymbol;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PerMilleSymbol", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.VerifyWritable();
				this.perMilleSymbol = value;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x000B6135 File Offset: 0x000B4335
		// (set) Token: 0x060032B5 RID: 12981 RVA: 0x000B6147 File Offset: 0x000B4347
		[ComVisible(false)]
		public string[] NativeDigits
		{
			get
			{
				return (string[])this.nativeDigits.Clone();
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyNativeDigits(value, "NativeDigits");
				this.nativeDigits = value;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060032B6 RID: 12982 RVA: 0x000B6161 File Offset: 0x000B4361
		// (set) Token: 0x060032B7 RID: 12983 RVA: 0x000B6169 File Offset: 0x000B4369
		[ComVisible(false)]
		public DigitShapes DigitSubstitution
		{
			get
			{
				return (DigitShapes)this.digitSubstitution;
			}
			set
			{
				this.VerifyWritable();
				NumberFormatInfo.VerifyDigitSubstitution(value, "DigitSubstitution");
				this.digitSubstitution = (int)value;
			}
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000B6183 File Offset: 0x000B4383
		public object GetFormat(Type formatType)
		{
			if (!(formatType == typeof(NumberFormatInfo)))
			{
				return null;
			}
			return this;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x000B619A File Offset: 0x000B439A
		public static NumberFormatInfo ReadOnly(NumberFormatInfo nfi)
		{
			if (nfi == null)
			{
				throw new ArgumentNullException("nfi");
			}
			if (nfi.IsReadOnly)
			{
				return nfi;
			}
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)nfi.MemberwiseClone();
			numberFormatInfo.isReadOnly = true;
			return numberFormatInfo;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000B61C8 File Offset: 0x000B43C8
		internal static void ValidateParseStyleInteger(NumberStyles style)
		{
			if ((style & ~(NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowParentheses | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowHexSpecifier)) != NumberStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("An undefined NumberStyles value is being used."), "style");
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None && (style & ~(NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowHexSpecifier)) != NumberStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("With the AllowHexSpecifier bit set in the enum bit field, the only other valid bits that can be combined into the enum value must be a subset of those in HexNumber."));
			}
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x000B6215 File Offset: 0x000B4415
		internal static void ValidateParseStyleFloatingPoint(NumberStyles style)
		{
			if ((style & ~(NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowParentheses | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowHexSpecifier)) != NumberStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("An undefined NumberStyles value is being used."), "style");
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("The number style AllowHexSpecifier is not supported on floating point data types."));
			}
		}

		// Token: 0x04001AB9 RID: 6841
		private static volatile NumberFormatInfo invariantInfo;

		// Token: 0x04001ABA RID: 6842
		internal int[] numberGroupSizes = new int[] { 3 };

		// Token: 0x04001ABB RID: 6843
		internal int[] currencyGroupSizes = new int[] { 3 };

		// Token: 0x04001ABC RID: 6844
		internal int[] percentGroupSizes = new int[] { 3 };

		// Token: 0x04001ABD RID: 6845
		internal string positiveSign = "+";

		// Token: 0x04001ABE RID: 6846
		internal string negativeSign = "-";

		// Token: 0x04001ABF RID: 6847
		internal string numberDecimalSeparator = ".";

		// Token: 0x04001AC0 RID: 6848
		internal string numberGroupSeparator = ",";

		// Token: 0x04001AC1 RID: 6849
		internal string currencyGroupSeparator = ",";

		// Token: 0x04001AC2 RID: 6850
		internal string currencyDecimalSeparator = ".";

		// Token: 0x04001AC3 RID: 6851
		internal string currencySymbol = "¤";

		// Token: 0x04001AC4 RID: 6852
		internal string ansiCurrencySymbol;

		// Token: 0x04001AC5 RID: 6853
		internal string nanSymbol = "NaN";

		// Token: 0x04001AC6 RID: 6854
		internal string positiveInfinitySymbol = "Infinity";

		// Token: 0x04001AC7 RID: 6855
		internal string negativeInfinitySymbol = "-Infinity";

		// Token: 0x04001AC8 RID: 6856
		internal string percentDecimalSeparator = ".";

		// Token: 0x04001AC9 RID: 6857
		internal string percentGroupSeparator = ",";

		// Token: 0x04001ACA RID: 6858
		internal string percentSymbol = "%";

		// Token: 0x04001ACB RID: 6859
		internal string perMilleSymbol = "‰";

		// Token: 0x04001ACC RID: 6860
		[OptionalField(VersionAdded = 2)]
		internal string[] nativeDigits = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

		// Token: 0x04001ACD RID: 6861
		[OptionalField(VersionAdded = 1)]
		internal int m_dataItem;

		// Token: 0x04001ACE RID: 6862
		internal int numberDecimalDigits = 2;

		// Token: 0x04001ACF RID: 6863
		internal int currencyDecimalDigits = 2;

		// Token: 0x04001AD0 RID: 6864
		internal int currencyPositivePattern;

		// Token: 0x04001AD1 RID: 6865
		internal int currencyNegativePattern;

		// Token: 0x04001AD2 RID: 6866
		internal int numberNegativePattern = 1;

		// Token: 0x04001AD3 RID: 6867
		internal int percentPositivePattern;

		// Token: 0x04001AD4 RID: 6868
		internal int percentNegativePattern;

		// Token: 0x04001AD5 RID: 6869
		internal int percentDecimalDigits = 2;

		// Token: 0x04001AD6 RID: 6870
		[OptionalField(VersionAdded = 2)]
		internal int digitSubstitution = 1;

		// Token: 0x04001AD7 RID: 6871
		internal bool isReadOnly;

		// Token: 0x04001AD8 RID: 6872
		[OptionalField(VersionAdded = 1)]
		internal bool m_useUserOverride;

		// Token: 0x04001AD9 RID: 6873
		[OptionalField(VersionAdded = 2)]
		internal bool m_isInvariant;

		// Token: 0x04001ADA RID: 6874
		[OptionalField(VersionAdded = 1)]
		internal bool validForParseAsNumber = true;

		// Token: 0x04001ADB RID: 6875
		[OptionalField(VersionAdded = 1)]
		internal bool validForParseAsCurrency = true;

		// Token: 0x04001ADC RID: 6876
		private const NumberStyles InvalidNumberStyles = ~(NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowParentheses | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowHexSpecifier);
	}
}
