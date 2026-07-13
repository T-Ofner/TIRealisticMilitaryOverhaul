using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security;
using System.Threading;

namespace System.Globalization
{
	// Token: 0x02000404 RID: 1028
	[ComVisible(true)]
	[Serializable]
	public sealed class DateTimeFormatInfo : ICloneable, IFormatProvider
	{
		// Token: 0x0600309C RID: 12444 RVA: 0x00015ED5 File Offset: 0x000140D5
		[SecuritySafeCritical]
		private static bool InitPreferExistingTokens()
		{
			return false;
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x000ADC7A File Offset: 0x000ABE7A
		private string CultureName
		{
			get
			{
				if (this.m_name == null)
				{
					this.m_name = this.m_cultureData.CultureName;
				}
				return this.m_name;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x000ADC9B File Offset: 0x000ABE9B
		private CultureInfo Culture
		{
			get
			{
				if (this.m_cultureInfo == null)
				{
					this.m_cultureInfo = CultureInfo.GetCultureInfo(this.CultureName);
				}
				return this.m_cultureInfo;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x000ADCBC File Offset: 0x000ABEBC
		private string LanguageName
		{
			[SecurityCritical]
			get
			{
				if (this.m_langName == null)
				{
					this.m_langName = this.m_cultureData.SISO639LANGNAME;
				}
				return this.m_langName;
			}
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000ADCDD File Offset: 0x000ABEDD
		private string[] internalGetAbbreviatedDayOfWeekNames()
		{
			if (this.abbreviatedDayNames == null)
			{
				this.abbreviatedDayNames = this.m_cultureData.AbbreviatedDayNames(this.Calendar.ID);
			}
			return this.abbreviatedDayNames;
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000ADD09 File Offset: 0x000ABF09
		private string[] internalGetSuperShortDayNames()
		{
			if (this.m_superShortDayNames == null)
			{
				this.m_superShortDayNames = this.m_cultureData.SuperShortDayNames(this.Calendar.ID);
			}
			return this.m_superShortDayNames;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000ADD35 File Offset: 0x000ABF35
		private string[] internalGetDayOfWeekNames()
		{
			if (this.dayNames == null)
			{
				this.dayNames = this.m_cultureData.DayNames(this.Calendar.ID);
			}
			return this.dayNames;
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000ADD61 File Offset: 0x000ABF61
		private string[] internalGetAbbreviatedMonthNames()
		{
			if (this.abbreviatedMonthNames == null)
			{
				this.abbreviatedMonthNames = this.m_cultureData.AbbreviatedMonthNames(this.Calendar.ID);
			}
			return this.abbreviatedMonthNames;
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000ADD8D File Offset: 0x000ABF8D
		private string[] internalGetMonthNames()
		{
			if (this.monthNames == null)
			{
				this.monthNames = this.m_cultureData.MonthNames(this.Calendar.ID);
			}
			return this.monthNames;
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000ADDB9 File Offset: 0x000ABFB9
		public DateTimeFormatInfo()
			: this(CultureInfo.InvariantCulture.m_cultureData, GregorianCalendar.GetDefaultInstance())
		{
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x000ADDD0 File Offset: 0x000ABFD0
		internal DateTimeFormatInfo(CultureData cultureData, Calendar cal)
		{
			this.m_cultureData = cultureData;
			this.Calendar = cal;
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x000ADDFC File Offset: 0x000ABFFC
		[SecuritySafeCritical]
		private void InitializeOverridableProperties(CultureData cultureData, int calendarID)
		{
			if (this.firstDayOfWeek == -1)
			{
				this.firstDayOfWeek = cultureData.IFIRSTDAYOFWEEK;
			}
			if (this.calendarWeekRule == -1)
			{
				this.calendarWeekRule = cultureData.IFIRSTWEEKOFYEAR;
			}
			if (this.amDesignator == null)
			{
				this.amDesignator = cultureData.SAM1159;
			}
			if (this.pmDesignator == null)
			{
				this.pmDesignator = cultureData.SPM2359;
			}
			if (this.timeSeparator == null)
			{
				this.timeSeparator = cultureData.TimeSeparator;
			}
			if (this.dateSeparator == null)
			{
				this.dateSeparator = cultureData.DateSeparator(calendarID);
			}
			this.allLongTimePatterns = this.m_cultureData.LongTimes;
			this.allShortTimePatterns = this.m_cultureData.ShortTimes;
			this.allLongDatePatterns = cultureData.LongDates(calendarID);
			this.allShortDatePatterns = cultureData.ShortDates(calendarID);
			this.allYearMonthPatterns = cultureData.YearMonths(calendarID);
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x000ADED0 File Offset: 0x000AC0D0
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
			if (this.m_name != null)
			{
				this.m_cultureData = CultureData.GetCultureData(this.m_name, this.m_useUserOverride);
				if (this.m_cultureData == null)
				{
					throw new CultureNotFoundException("m_name", this.m_name, Environment.GetResourceString("Culture is not supported."));
				}
			}
			else
			{
				this.m_cultureData = CultureData.GetCultureData(this.CultureID, this.m_useUserOverride);
			}
			if (this.calendar == null)
			{
				this.calendar = (Calendar)GregorianCalendar.GetDefaultInstance().Clone();
				this.calendar.SetReadOnlyState(this.m_isReadOnly);
			}
			else
			{
				CultureInfo.CheckDomainSafetyObject(this.calendar, this);
			}
			this.InitializeOverridableProperties(this.m_cultureData, this.calendar.ID);
			bool isReadOnly = this.m_isReadOnly;
			this.m_isReadOnly = false;
			if (this.longDatePattern != null)
			{
				this.LongDatePattern = this.longDatePattern;
			}
			if (this.shortDatePattern != null)
			{
				this.ShortDatePattern = this.shortDatePattern;
			}
			if (this.yearMonthPattern != null)
			{
				this.YearMonthPattern = this.yearMonthPattern;
			}
			if (this.longTimePattern != null)
			{
				this.LongTimePattern = this.longTimePattern;
			}
			if (this.shortTimePattern != null)
			{
				this.ShortTimePattern = this.shortTimePattern;
			}
			this.m_isReadOnly = isReadOnly;
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000AE004 File Offset: 0x000AC204
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
			this.CultureID = this.m_cultureData.ILANGUAGE;
			this.m_useUserOverride = this.m_cultureData.UseUserOverride;
			this.m_name = this.CultureName;
			if (DateTimeFormatInfo.s_calendarNativeNames == null)
			{
				DateTimeFormatInfo.s_calendarNativeNames = new Hashtable();
			}
			string text = this.LongTimePattern;
			string text2 = this.LongDatePattern;
			string text3 = this.ShortTimePattern;
			string text4 = this.ShortDatePattern;
			string text5 = this.YearMonthPattern;
			string[] array = this.AllLongTimePatterns;
			string[] array2 = this.AllLongDatePatterns;
			string[] array3 = this.AllShortTimePatterns;
			string[] array4 = this.AllShortDatePatterns;
			string[] array5 = this.AllYearMonthPatterns;
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x000AE09A File Offset: 0x000AC29A
		public static DateTimeFormatInfo InvariantInfo
		{
			get
			{
				if (DateTimeFormatInfo.invariantInfo == null)
				{
					DateTimeFormatInfo dateTimeFormatInfo = new DateTimeFormatInfo();
					dateTimeFormatInfo.Calendar.SetReadOnlyState(true);
					dateTimeFormatInfo.m_isReadOnly = true;
					DateTimeFormatInfo.invariantInfo = dateTimeFormatInfo;
				}
				return DateTimeFormatInfo.invariantInfo;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x000AE0CC File Offset: 0x000AC2CC
		public static DateTimeFormatInfo CurrentInfo
		{
			get
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				if (!currentCulture.m_isInherited)
				{
					DateTimeFormatInfo dateTimeInfo = currentCulture.dateTimeInfo;
					if (dateTimeInfo != null)
					{
						return dateTimeInfo;
					}
				}
				return (DateTimeFormatInfo)currentCulture.GetFormat(typeof(DateTimeFormatInfo));
			}
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000AE110 File Offset: 0x000AC310
		public static DateTimeFormatInfo GetInstance(IFormatProvider provider)
		{
			CultureInfo cultureInfo = provider as CultureInfo;
			if (cultureInfo != null && !cultureInfo.m_isInherited)
			{
				return cultureInfo.DateTimeFormat;
			}
			DateTimeFormatInfo dateTimeFormatInfo = provider as DateTimeFormatInfo;
			if (dateTimeFormatInfo != null)
			{
				return dateTimeFormatInfo;
			}
			if (provider != null)
			{
				dateTimeFormatInfo = provider.GetFormat(typeof(DateTimeFormatInfo)) as DateTimeFormatInfo;
				if (dateTimeFormatInfo != null)
				{
					return dateTimeFormatInfo;
				}
			}
			return DateTimeFormatInfo.CurrentInfo;
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000AE165 File Offset: 0x000AC365
		public object GetFormat(Type formatType)
		{
			if (!(formatType == typeof(DateTimeFormatInfo)))
			{
				return null;
			}
			return this;
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x000AE17C File Offset: 0x000AC37C
		public object Clone()
		{
			DateTimeFormatInfo dateTimeFormatInfo = (DateTimeFormatInfo)base.MemberwiseClone();
			dateTimeFormatInfo.calendar = (Calendar)this.Calendar.Clone();
			dateTimeFormatInfo.m_isReadOnly = false;
			return dateTimeFormatInfo;
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x000AE1A6 File Offset: 0x000AC3A6
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x000AE1AE File Offset: 0x000AC3AE
		public string AMDesignator
		{
			get
			{
				return this.amDesignator;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.ClearTokenHashTable();
				this.amDesignator = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x000AE1ED File Offset: 0x000AC3ED
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x000AE1F8 File Offset: 0x000AC3F8
		public Calendar Calendar
		{
			get
			{
				return this.calendar;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Object cannot be null."));
				}
				if (value == this.calendar)
				{
					return;
				}
				CultureInfo.CheckDomainSafetyObject(value, this);
				for (int i = 0; i < this.OptionalCalendars.Length; i++)
				{
					if (this.OptionalCalendars[i] == value.ID)
					{
						if (this.calendar != null)
						{
							this.m_eraNames = null;
							this.m_abbrevEraNames = null;
							this.m_abbrevEnglishEraNames = null;
							this.monthDayPattern = null;
							this.dayNames = null;
							this.abbreviatedDayNames = null;
							this.m_superShortDayNames = null;
							this.monthNames = null;
							this.abbreviatedMonthNames = null;
							this.genitiveMonthNames = null;
							this.m_genitiveAbbreviatedMonthNames = null;
							this.leapYearMonthNames = null;
							this.formatFlags = DateTimeFormatFlags.NotInitialized;
							this.allShortDatePatterns = null;
							this.allLongDatePatterns = null;
							this.allYearMonthPatterns = null;
							this.dateTimeOffsetPattern = null;
							this.longDatePattern = null;
							this.shortDatePattern = null;
							this.yearMonthPattern = null;
							this.fullDateTimePattern = null;
							this.generalShortTimePattern = null;
							this.generalLongTimePattern = null;
							this.dateSeparator = null;
							this.ClearTokenHashTable();
						}
						this.calendar = value;
						this.InitializeOverridableProperties(this.m_cultureData, this.calendar.ID);
						return;
					}
				}
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Not a valid calendar for the given culture."));
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x000AE35E File Offset: 0x000AC55E
		private int[] OptionalCalendars
		{
			get
			{
				if (this.optionalCalendars == null)
				{
					this.optionalCalendars = this.m_cultureData.CalendarIds;
				}
				return this.optionalCalendars;
			}
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000AE380 File Offset: 0x000AC580
		public int GetEra(string eraName)
		{
			if (eraName == null)
			{
				throw new ArgumentNullException("eraName", Environment.GetResourceString("String reference not set to an instance of a String."));
			}
			if (eraName.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < this.EraNames.Length; i++)
			{
				if (this.m_eraNames[i].Length > 0 && string.Compare(eraName, this.m_eraNames[i], this.Culture, CompareOptions.IgnoreCase) == 0)
				{
					return i + 1;
				}
			}
			for (int j = 0; j < this.AbbreviatedEraNames.Length; j++)
			{
				if (string.Compare(eraName, this.m_abbrevEraNames[j], this.Culture, CompareOptions.IgnoreCase) == 0)
				{
					return j + 1;
				}
			}
			for (int k = 0; k < this.AbbreviatedEnglishEraNames.Length; k++)
			{
				if (string.Compare(eraName, this.m_abbrevEnglishEraNames[k], StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return k + 1;
				}
			}
			return -1;
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x000AE444 File Offset: 0x000AC644
		internal string[] EraNames
		{
			get
			{
				if (this.m_eraNames == null)
				{
					this.m_eraNames = this.m_cultureData.EraNames(this.Calendar.ID);
				}
				return this.m_eraNames;
			}
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000AE470 File Offset: 0x000AC670
		public string GetEraName(int era)
		{
			if (era == 0)
			{
				era = this.Calendar.CurrentEraValue;
			}
			if (--era < this.EraNames.Length && era >= 0)
			{
				return this.m_eraNames[era];
			}
			throw new ArgumentOutOfRangeException("era", Environment.GetResourceString("Era value was not valid."));
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x000AE4BE File Offset: 0x000AC6BE
		internal string[] AbbreviatedEraNames
		{
			get
			{
				if (this.m_abbrevEraNames == null)
				{
					this.m_abbrevEraNames = this.m_cultureData.AbbrevEraNames(this.Calendar.ID);
				}
				return this.m_abbrevEraNames;
			}
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000AE4EC File Offset: 0x000AC6EC
		public string GetAbbreviatedEraName(int era)
		{
			if (this.AbbreviatedEraNames.Length == 0)
			{
				return this.GetEraName(era);
			}
			if (era == 0)
			{
				era = this.Calendar.CurrentEraValue;
			}
			if (--era < this.m_abbrevEraNames.Length && era >= 0)
			{
				return this.m_abbrevEraNames[era];
			}
			throw new ArgumentOutOfRangeException("era", Environment.GetResourceString("Era value was not valid."));
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x000AE54B File Offset: 0x000AC74B
		internal string[] AbbreviatedEnglishEraNames
		{
			get
			{
				if (this.m_abbrevEnglishEraNames == null)
				{
					this.m_abbrevEnglishEraNames = this.m_cultureData.AbbreviatedEnglishEraNames(this.Calendar.ID);
				}
				return this.m_abbrevEnglishEraNames;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060030BA RID: 12474 RVA: 0x000AE577 File Offset: 0x000AC777
		// (set) Token: 0x060030BB RID: 12475 RVA: 0x000AE57F File Offset: 0x000AC77F
		public string DateSeparator
		{
			get
			{
				return this.dateSeparator;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.ClearTokenHashTable();
				this.dateSeparator = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060030BC RID: 12476 RVA: 0x000AE5BE File Offset: 0x000AC7BE
		// (set) Token: 0x060030BD RID: 12477 RVA: 0x000AE5C8 File Offset: 0x000AC7C8
		public DayOfWeek FirstDayOfWeek
		{
			get
			{
				return (DayOfWeek)this.firstDayOfWeek;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value >= DayOfWeek.Sunday && value <= DayOfWeek.Saturday)
				{
					this.firstDayOfWeek = (int)value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					DayOfWeek.Sunday,
					DayOfWeek.Saturday
				}));
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060030BE RID: 12478 RVA: 0x000AE629 File Offset: 0x000AC829
		// (set) Token: 0x060030BF RID: 12479 RVA: 0x000AE634 File Offset: 0x000AC834
		public CalendarWeekRule CalendarWeekRule
		{
			get
			{
				return (CalendarWeekRule)this.calendarWeekRule;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value >= CalendarWeekRule.FirstDay && value <= CalendarWeekRule.FirstFourDayWeek)
				{
					this.calendarWeekRule = (int)value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					CalendarWeekRule.FirstDay,
					CalendarWeekRule.FirstFourDayWeek
				}));
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060030C0 RID: 12480 RVA: 0x000AE695 File Offset: 0x000AC895
		// (set) Token: 0x060030C1 RID: 12481 RVA: 0x000AE6C1 File Offset: 0x000AC8C1
		public string FullDateTimePattern
		{
			get
			{
				if (this.fullDateTimePattern == null)
				{
					this.fullDateTimePattern = this.LongDatePattern + " " + this.LongTimePattern;
				}
				return this.fullDateTimePattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.fullDateTimePattern = value;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x000AE6FA File Offset: 0x000AC8FA
		// (set) Token: 0x060030C3 RID: 12483 RVA: 0x000AE718 File Offset: 0x000AC918
		public string LongDatePattern
		{
			get
			{
				if (this.longDatePattern == null)
				{
					this.longDatePattern = this.UnclonedLongDatePatterns[0];
				}
				return this.longDatePattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.longDatePattern = value;
				this.ClearTokenHashTable();
				this.fullDateTimePattern = null;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x000AE769 File Offset: 0x000AC969
		// (set) Token: 0x060030C5 RID: 12485 RVA: 0x000AE788 File Offset: 0x000AC988
		public string LongTimePattern
		{
			get
			{
				if (this.longTimePattern == null)
				{
					this.longTimePattern = this.UnclonedLongTimePatterns[0];
				}
				return this.longTimePattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.longTimePattern = value;
				this.ClearTokenHashTable();
				this.fullDateTimePattern = null;
				this.generalLongTimePattern = null;
				this.dateTimeOffsetPattern = null;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060030C6 RID: 12486 RVA: 0x000AE7E7 File Offset: 0x000AC9E7
		// (set) Token: 0x060030C7 RID: 12487 RVA: 0x000AE813 File Offset: 0x000ACA13
		public string MonthDayPattern
		{
			get
			{
				if (this.monthDayPattern == null)
				{
					this.monthDayPattern = this.m_cultureData.MonthDay(this.Calendar.ID);
				}
				return this.monthDayPattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.monthDayPattern = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060030C8 RID: 12488 RVA: 0x000AE84C File Offset: 0x000ACA4C
		// (set) Token: 0x060030C9 RID: 12489 RVA: 0x000AE854 File Offset: 0x000ACA54
		public string PMDesignator
		{
			get
			{
				return this.pmDesignator;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.ClearTokenHashTable();
				this.pmDesignator = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060030CA RID: 12490 RVA: 0x000AE893 File Offset: 0x000ACA93
		public string RFC1123Pattern
		{
			get
			{
				return "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x000AE89A File Offset: 0x000ACA9A
		// (set) Token: 0x060030CC RID: 12492 RVA: 0x000AE8B8 File Offset: 0x000ACAB8
		public string ShortDatePattern
		{
			get
			{
				if (this.shortDatePattern == null)
				{
					this.shortDatePattern = this.UnclonedShortDatePatterns[0];
				}
				return this.shortDatePattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.shortDatePattern = value;
				this.ClearTokenHashTable();
				this.generalLongTimePattern = null;
				this.generalShortTimePattern = null;
				this.dateTimeOffsetPattern = null;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x000AE917 File Offset: 0x000ACB17
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x000AE938 File Offset: 0x000ACB38
		public string ShortTimePattern
		{
			get
			{
				if (this.shortTimePattern == null)
				{
					this.shortTimePattern = this.UnclonedShortTimePatterns[0];
				}
				return this.shortTimePattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.shortTimePattern = value;
				this.ClearTokenHashTable();
				this.generalShortTimePattern = null;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x000AE989 File Offset: 0x000ACB89
		public string SortableDateTimePattern
		{
			get
			{
				return "yyyy'-'MM'-'dd'T'HH':'mm':'ss";
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060030D0 RID: 12496 RVA: 0x000AE990 File Offset: 0x000ACB90
		internal string GeneralShortTimePattern
		{
			get
			{
				if (this.generalShortTimePattern == null)
				{
					this.generalShortTimePattern = this.ShortDatePattern + " " + this.ShortTimePattern;
				}
				return this.generalShortTimePattern;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x000AE9BC File Offset: 0x000ACBBC
		internal string GeneralLongTimePattern
		{
			get
			{
				if (this.generalLongTimePattern == null)
				{
					this.generalLongTimePattern = this.ShortDatePattern + " " + this.LongTimePattern;
				}
				return this.generalLongTimePattern;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060030D2 RID: 12498 RVA: 0x000AE9E8 File Offset: 0x000ACBE8
		internal string DateTimeOffsetPattern
		{
			get
			{
				if (this.dateTimeOffsetPattern == null)
				{
					this.dateTimeOffsetPattern = this.ShortDatePattern + " " + this.LongTimePattern;
					bool flag = false;
					bool flag2 = false;
					char c = '\'';
					int num = 0;
					while (!flag && num < this.LongTimePattern.Length)
					{
						char c2 = this.LongTimePattern[num];
						if (c2 <= '%')
						{
							if (c2 == '"')
							{
								goto IL_006D;
							}
							if (c2 == '%')
							{
								goto IL_0097;
							}
						}
						else
						{
							if (c2 == '\'')
							{
								goto IL_006D;
							}
							if (c2 == '\\')
							{
								goto IL_0097;
							}
							if (c2 == 'z')
							{
								flag = !flag2;
							}
						}
						IL_009B:
						num++;
						continue;
						IL_006D:
						if (flag2 && c == this.LongTimePattern[num])
						{
							flag2 = false;
							goto IL_009B;
						}
						if (!flag2)
						{
							c = this.LongTimePattern[num];
							flag2 = true;
							goto IL_009B;
						}
						goto IL_009B;
						IL_0097:
						num++;
						goto IL_009B;
					}
					if (!flag)
					{
						this.dateTimeOffsetPattern += " zzz";
					}
				}
				return this.dateTimeOffsetPattern;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060030D3 RID: 12499 RVA: 0x000AEAC4 File Offset: 0x000ACCC4
		// (set) Token: 0x060030D4 RID: 12500 RVA: 0x000AEACC File Offset: 0x000ACCCC
		public string TimeSeparator
		{
			get
			{
				return this.timeSeparator;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.ClearTokenHashTable();
				this.timeSeparator = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x000AEB0B File Offset: 0x000ACD0B
		public string UniversalSortableDateTimePattern
		{
			get
			{
				return "yyyy'-'MM'-'dd HH':'mm':'ss'Z'";
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x000AEB12 File Offset: 0x000ACD12
		// (set) Token: 0x060030D7 RID: 12503 RVA: 0x000AEB30 File Offset: 0x000ACD30
		public string YearMonthPattern
		{
			get
			{
				if (this.yearMonthPattern == null)
				{
					this.yearMonthPattern = this.UnclonedYearMonthPatterns[0];
				}
				return this.yearMonthPattern;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("String reference not set to an instance of a String."));
				}
				this.yearMonthPattern = value;
				this.ClearTokenHashTable();
			}
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x000AEB70 File Offset: 0x000ACD70
		private static void CheckNullValue(string[] values, int length)
		{
			for (int i = 0; i < length; i++)
			{
				if (values[i] == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Found a null value within an array."));
				}
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x000AEBA3 File Offset: 0x000ACDA3
		// (set) Token: 0x060030DA RID: 12506 RVA: 0x000AEBB8 File Offset: 0x000ACDB8
		public string[] AbbreviatedDayNames
		{
			get
			{
				return (string[])this.internalGetAbbreviatedDayOfWeekNames().Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 7)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 7 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length);
				this.ClearTokenHashTable();
				this.abbreviatedDayNames = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060030DB RID: 12507 RVA: 0x000AEC35 File Offset: 0x000ACE35
		// (set) Token: 0x060030DC RID: 12508 RVA: 0x000AEC48 File Offset: 0x000ACE48
		[ComVisible(false)]
		public string[] ShortestDayNames
		{
			get
			{
				return (string[])this.internalGetSuperShortDayNames().Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 7)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 7 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length);
				this.m_superShortDayNames = value;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060030DD RID: 12509 RVA: 0x000AECBF File Offset: 0x000ACEBF
		// (set) Token: 0x060030DE RID: 12510 RVA: 0x000AECD4 File Offset: 0x000ACED4
		public string[] DayNames
		{
			get
			{
				return (string[])this.internalGetDayOfWeekNames().Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 7)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 7 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length);
				this.ClearTokenHashTable();
				this.dayNames = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060030DF RID: 12511 RVA: 0x000AED51 File Offset: 0x000ACF51
		// (set) Token: 0x060030E0 RID: 12512 RVA: 0x000AED64 File Offset: 0x000ACF64
		public string[] AbbreviatedMonthNames
		{
			get
			{
				return (string[])this.internalGetAbbreviatedMonthNames().Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 13)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 13 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length - 1);
				this.ClearTokenHashTable();
				this.abbreviatedMonthNames = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x000AEDE5 File Offset: 0x000ACFE5
		// (set) Token: 0x060030E2 RID: 12514 RVA: 0x000AEDF8 File Offset: 0x000ACFF8
		public string[] MonthNames
		{
			get
			{
				return (string[])this.internalGetMonthNames().Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 13)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 13 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length - 1);
				this.monthNames = value;
				this.ClearTokenHashTable();
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x000AEE79 File Offset: 0x000AD079
		internal bool HasSpacesInMonthNames
		{
			get
			{
				return (this.FormatFlags & DateTimeFormatFlags.UseSpacesInMonthNames) > DateTimeFormatFlags.None;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x000AEE86 File Offset: 0x000AD086
		internal bool HasSpacesInDayNames
		{
			get
			{
				return (this.FormatFlags & DateTimeFormatFlags.UseSpacesInDayNames) > DateTimeFormatFlags.None;
			}
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000AEE94 File Offset: 0x000AD094
		internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated)
		{
			string[] array;
			if (style != MonthNameStyles.Genitive)
			{
				if (style != MonthNameStyles.LeapYear)
				{
					array = (abbreviated ? this.internalGetAbbreviatedMonthNames() : this.internalGetMonthNames());
				}
				else
				{
					array = this.internalGetLeapYearMonthNames();
				}
			}
			else
			{
				array = this.internalGetGenitiveMonthNames(abbreviated);
			}
			if (month < 1 || month > array.Length)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 1, array.Length }));
			}
			return array[month - 1];
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000AEF10 File Offset: 0x000AD110
		private string[] internalGetGenitiveMonthNames(bool abbreviated)
		{
			if (abbreviated)
			{
				if (this.m_genitiveAbbreviatedMonthNames == null)
				{
					this.m_genitiveAbbreviatedMonthNames = this.m_cultureData.AbbreviatedGenitiveMonthNames(this.Calendar.ID);
				}
				return this.m_genitiveAbbreviatedMonthNames;
			}
			if (this.genitiveMonthNames == null)
			{
				this.genitiveMonthNames = this.m_cultureData.GenitiveMonthNames(this.Calendar.ID);
			}
			return this.genitiveMonthNames;
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000AEF75 File Offset: 0x000AD175
		internal string[] internalGetLeapYearMonthNames()
		{
			if (this.leapYearMonthNames == null)
			{
				this.leapYearMonthNames = this.m_cultureData.LeapYearMonthNames(this.Calendar.ID);
			}
			return this.leapYearMonthNames;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000AEFA1 File Offset: 0x000AD1A1
		public string GetAbbreviatedDayName(DayOfWeek dayofweek)
		{
			if (dayofweek < DayOfWeek.Sunday || dayofweek > DayOfWeek.Saturday)
			{
				throw new ArgumentOutOfRangeException("dayofweek", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					DayOfWeek.Sunday,
					DayOfWeek.Saturday
				}));
			}
			return this.internalGetAbbreviatedDayOfWeekNames()[(int)dayofweek];
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000AEFE0 File Offset: 0x000AD1E0
		[ComVisible(false)]
		public string GetShortestDayName(DayOfWeek dayOfWeek)
		{
			if (dayOfWeek < DayOfWeek.Sunday || dayOfWeek > DayOfWeek.Saturday)
			{
				throw new ArgumentOutOfRangeException("dayOfWeek", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					DayOfWeek.Sunday,
					DayOfWeek.Saturday
				}));
			}
			return this.internalGetSuperShortDayNames()[(int)dayOfWeek];
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000AF020 File Offset: 0x000AD220
		private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString)
		{
			string[] array = new string[patterns1.Length * patterns2.Length];
			int num = 0;
			for (int i = 0; i < patterns1.Length; i++)
			{
				for (int j = 0; j < patterns2.Length; j++)
				{
					array[num++] = patterns1[i] + connectString + patterns2[j];
				}
			}
			return array;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000AF06C File Offset: 0x000AD26C
		public string[] GetAllDateTimePatterns()
		{
			List<string> list = new List<string>(132);
			for (int i = 0; i < DateTimeFormat.allStandardFormats.Length; i++)
			{
				string[] allDateTimePatterns = this.GetAllDateTimePatterns(DateTimeFormat.allStandardFormats[i]);
				for (int j = 0; j < allDateTimePatterns.Length; j++)
				{
					list.Add(allDateTimePatterns[j]);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000AF0C4 File Offset: 0x000AD2C4
		public string[] GetAllDateTimePatterns(char format)
		{
			if (format <= 'U')
			{
				switch (format)
				{
				case 'D':
					return this.AllLongDatePatterns;
				case 'E':
					goto IL_01AF;
				case 'F':
					break;
				case 'G':
					return DateTimeFormatInfo.GetCombinedPatterns(this.AllShortDatePatterns, this.AllLongTimePatterns, " ");
				default:
					switch (format)
					{
					case 'M':
						goto IL_013D;
					case 'N':
					case 'P':
					case 'Q':
					case 'S':
						goto IL_01AF;
					case 'O':
						goto IL_014F;
					case 'R':
						goto IL_0160;
					case 'T':
						return this.AllLongTimePatterns;
					case 'U':
						break;
					default:
						goto IL_01AF;
					}
					break;
				}
				return DateTimeFormatInfo.GetCombinedPatterns(this.AllLongDatePatterns, this.AllLongTimePatterns, " ");
			}
			if (format != 'Y')
			{
				switch (format)
				{
				case 'd':
					return this.AllShortDatePatterns;
				case 'e':
					goto IL_01AF;
				case 'f':
					return DateTimeFormatInfo.GetCombinedPatterns(this.AllLongDatePatterns, this.AllShortTimePatterns, " ");
				case 'g':
					return DateTimeFormatInfo.GetCombinedPatterns(this.AllShortDatePatterns, this.AllShortTimePatterns, " ");
				default:
					switch (format)
					{
					case 'm':
						goto IL_013D;
					case 'n':
					case 'p':
					case 'q':
					case 'v':
					case 'w':
					case 'x':
						goto IL_01AF;
					case 'o':
						goto IL_014F;
					case 'r':
						goto IL_0160;
					case 's':
						return new string[] { "yyyy'-'MM'-'dd'T'HH':'mm':'ss" };
					case 't':
						return this.AllShortTimePatterns;
					case 'u':
						return new string[] { this.UniversalSortableDateTimePattern };
					case 'y':
						break;
					default:
						goto IL_01AF;
					}
					break;
				}
			}
			return this.AllYearMonthPatterns;
			IL_013D:
			return new string[] { this.MonthDayPattern };
			IL_014F:
			return new string[] { "yyyy'-'MM'-'dd'T'HH':'mm':'ss.fffffffK" };
			IL_0160:
			return new string[] { "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'" };
			IL_01AF:
			throw new ArgumentException(Environment.GetResourceString("Format specifier was invalid."), "format");
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000AF296 File Offset: 0x000AD496
		public string GetDayName(DayOfWeek dayofweek)
		{
			if (dayofweek < DayOfWeek.Sunday || dayofweek > DayOfWeek.Saturday)
			{
				throw new ArgumentOutOfRangeException("dayofweek", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					DayOfWeek.Sunday,
					DayOfWeek.Saturday
				}));
			}
			return this.internalGetDayOfWeekNames()[(int)dayofweek];
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x000AF2D8 File Offset: 0x000AD4D8
		public string GetAbbreviatedMonthName(int month)
		{
			if (month < 1 || month > 13)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 1, 13 }));
			}
			return this.internalGetAbbreviatedMonthNames()[month - 1];
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000AF328 File Offset: 0x000AD528
		public string GetMonthName(int month)
		{
			if (month < 1 || month > 13)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 1, 13 }));
			}
			return this.internalGetMonthNames()[month - 1];
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x000AF378 File Offset: 0x000AD578
		private static string[] GetMergedPatterns(string[] patterns, string defaultPattern)
		{
			if (defaultPattern == patterns[0])
			{
				return (string[])patterns.Clone();
			}
			int num = 0;
			while (num < patterns.Length && !(defaultPattern == patterns[num]))
			{
				num++;
			}
			string[] array;
			if (num < patterns.Length)
			{
				array = (string[])patterns.Clone();
				array[num] = array[0];
			}
			else
			{
				array = new string[patterns.Length + 1];
				Array.Copy(patterns, 0, array, 1, patterns.Length);
			}
			array[0] = defaultPattern;
			return array;
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x000AF3EB File Offset: 0x000AD5EB
		private string[] AllYearMonthPatterns
		{
			get
			{
				return DateTimeFormatInfo.GetMergedPatterns(this.UnclonedYearMonthPatterns, this.YearMonthPattern);
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000AF3FE File Offset: 0x000AD5FE
		private string[] AllShortDatePatterns
		{
			get
			{
				return DateTimeFormatInfo.GetMergedPatterns(this.UnclonedShortDatePatterns, this.ShortDatePattern);
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x000AF411 File Offset: 0x000AD611
		private string[] AllShortTimePatterns
		{
			get
			{
				return DateTimeFormatInfo.GetMergedPatterns(this.UnclonedShortTimePatterns, this.ShortTimePattern);
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x000AF424 File Offset: 0x000AD624
		private string[] AllLongDatePatterns
		{
			get
			{
				return DateTimeFormatInfo.GetMergedPatterns(this.UnclonedLongDatePatterns, this.LongDatePattern);
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x000AF437 File Offset: 0x000AD637
		private string[] AllLongTimePatterns
		{
			get
			{
				return DateTimeFormatInfo.GetMergedPatterns(this.UnclonedLongTimePatterns, this.LongTimePattern);
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x000AF44A File Offset: 0x000AD64A
		private string[] UnclonedYearMonthPatterns
		{
			get
			{
				if (this.allYearMonthPatterns == null)
				{
					this.allYearMonthPatterns = this.m_cultureData.YearMonths(this.Calendar.ID);
				}
				return this.allYearMonthPatterns;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x000AF476 File Offset: 0x000AD676
		private string[] UnclonedShortDatePatterns
		{
			get
			{
				if (this.allShortDatePatterns == null)
				{
					this.allShortDatePatterns = this.m_cultureData.ShortDates(this.Calendar.ID);
				}
				return this.allShortDatePatterns;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x000AF4A2 File Offset: 0x000AD6A2
		private string[] UnclonedLongDatePatterns
		{
			get
			{
				if (this.allLongDatePatterns == null)
				{
					this.allLongDatePatterns = this.m_cultureData.LongDates(this.Calendar.ID);
				}
				return this.allLongDatePatterns;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x000AF4CE File Offset: 0x000AD6CE
		private string[] UnclonedShortTimePatterns
		{
			get
			{
				if (this.allShortTimePatterns == null)
				{
					this.allShortTimePatterns = this.m_cultureData.ShortTimes;
				}
				return this.allShortTimePatterns;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x000AF4EF File Offset: 0x000AD6EF
		private string[] UnclonedLongTimePatterns
		{
			get
			{
				if (this.allLongTimePatterns == null)
				{
					this.allLongTimePatterns = this.m_cultureData.LongTimes;
				}
				return this.allLongTimePatterns;
			}
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000AF510 File Offset: 0x000AD710
		public static DateTimeFormatInfo ReadOnly(DateTimeFormatInfo dtfi)
		{
			if (dtfi == null)
			{
				throw new ArgumentNullException("dtfi", Environment.GetResourceString("Object cannot be null."));
			}
			if (dtfi.IsReadOnly)
			{
				return dtfi;
			}
			DateTimeFormatInfo dateTimeFormatInfo = (DateTimeFormatInfo)dtfi.MemberwiseClone();
			dateTimeFormatInfo.calendar = Calendar.ReadOnly(dtfi.Calendar);
			dateTimeFormatInfo.m_isReadOnly = true;
			return dateTimeFormatInfo;
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x000AF562 File Offset: 0x000AD762
		public bool IsReadOnly
		{
			get
			{
				return this.m_isReadOnly;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x000AF56A File Offset: 0x000AD76A
		[ComVisible(false)]
		public string NativeCalendarName
		{
			get
			{
				return this.m_cultureData.CalendarName(this.Calendar.ID);
			}
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x000AF584 File Offset: 0x000AD784
		[ComVisible(false)]
		public void SetAllDateTimePatterns(string[] patterns, char format)
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
			}
			if (patterns == null)
			{
				throw new ArgumentNullException("patterns", Environment.GetResourceString("Array cannot be null."));
			}
			if (patterns.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Array must not be of length zero."), "patterns");
			}
			for (int i = 0; i < patterns.Length; i++)
			{
				if (patterns[i] == null)
				{
					throw new ArgumentNullException(Environment.GetResourceString("Found a null value within an array."));
				}
			}
			if (format <= 'Y')
			{
				if (format == 'D')
				{
					this.allLongDatePatterns = patterns;
					this.longDatePattern = this.allLongDatePatterns[0];
					goto IL_011E;
				}
				if (format == 'T')
				{
					this.allLongTimePatterns = patterns;
					this.longTimePattern = this.allLongTimePatterns[0];
					goto IL_011E;
				}
				if (format != 'Y')
				{
					goto IL_0109;
				}
			}
			else
			{
				if (format == 'd')
				{
					this.allShortDatePatterns = patterns;
					this.shortDatePattern = this.allShortDatePatterns[0];
					goto IL_011E;
				}
				if (format == 't')
				{
					this.allShortTimePatterns = patterns;
					this.shortTimePattern = this.allShortTimePatterns[0];
					goto IL_011E;
				}
				if (format != 'y')
				{
					goto IL_0109;
				}
			}
			this.allYearMonthPatterns = patterns;
			this.yearMonthPattern = this.allYearMonthPatterns[0];
			goto IL_011E;
			IL_0109:
			throw new ArgumentException(Environment.GetResourceString("Format specifier was invalid."), "format");
			IL_011E:
			this.ClearTokenHashTable();
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x000AF6B5 File Offset: 0x000AD8B5
		// (set) Token: 0x06003100 RID: 12544 RVA: 0x000AF6C8 File Offset: 0x000AD8C8
		[ComVisible(false)]
		public string[] AbbreviatedMonthGenitiveNames
		{
			get
			{
				return (string[])this.internalGetGenitiveMonthNames(true).Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 13)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 13 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length - 1);
				this.ClearTokenHashTable();
				this.m_genitiveAbbreviatedMonthNames = value;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x000AF749 File Offset: 0x000AD949
		// (set) Token: 0x06003102 RID: 12546 RVA: 0x000AF75C File Offset: 0x000AD95C
		[ComVisible(false)]
		public string[] MonthGenitiveNames
		{
			get
			{
				return (string[])this.internalGetGenitiveMonthNames(false).Clone();
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", Environment.GetResourceString("Array cannot be null."));
				}
				if (value.Length != 13)
				{
					throw new ArgumentException(Environment.GetResourceString("Length of the array must be {0}.", new object[] { 13 }), "value");
				}
				DateTimeFormatInfo.CheckNullValue(value, value.Length - 1);
				this.genitiveMonthNames = value;
				this.ClearTokenHashTable();
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06003103 RID: 12547 RVA: 0x000AF7E0 File Offset: 0x000AD9E0
		internal string FullTimeSpanPositivePattern
		{
			get
			{
				if (this.m_fullTimeSpanPositivePattern == null)
				{
					CultureData cultureData;
					if (this.m_cultureData.UseUserOverride)
					{
						cultureData = CultureData.GetCultureData(this.m_cultureData.CultureName, false);
					}
					else
					{
						cultureData = this.m_cultureData;
					}
					string numberDecimalSeparator = new NumberFormatInfo(cultureData).NumberDecimalSeparator;
					this.m_fullTimeSpanPositivePattern = "d':'h':'mm':'ss'" + numberDecimalSeparator + "'FFFFFFF";
				}
				return this.m_fullTimeSpanPositivePattern;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x000AF845 File Offset: 0x000ADA45
		internal string FullTimeSpanNegativePattern
		{
			get
			{
				if (this.m_fullTimeSpanNegativePattern == null)
				{
					this.m_fullTimeSpanNegativePattern = "'-'" + this.FullTimeSpanPositivePattern;
				}
				return this.m_fullTimeSpanNegativePattern;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x000AF86B File Offset: 0x000ADA6B
		internal CompareInfo CompareInfo
		{
			get
			{
				if (this.m_compareInfo == null)
				{
					this.m_compareInfo = CompareInfo.GetCompareInfo(this.m_cultureData.SCOMPAREINFO);
				}
				return this.m_compareInfo;
			}
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x000AF894 File Offset: 0x000ADA94
		internal static void ValidateStyles(DateTimeStyles style, string parameterName)
		{
			if ((style & ~(DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal | DateTimeStyles.AssumeUniversal | DateTimeStyles.RoundtripKind)) != DateTimeStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("An undefined DateTimeStyles value is being used."), parameterName);
			}
			if ((style & DateTimeStyles.AssumeLocal) != DateTimeStyles.None && (style & DateTimeStyles.AssumeUniversal) != DateTimeStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("The DateTimeStyles values AssumeLocal and AssumeUniversal cannot be used together."), parameterName);
			}
			if ((style & DateTimeStyles.RoundtripKind) != DateTimeStyles.None && (style & (DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal | DateTimeStyles.AssumeUniversal)) != DateTimeStyles.None)
			{
				throw new ArgumentException(Environment.GetResourceString("The DateTimeStyles value RoundtripKind cannot be used with the values AssumeLocal, AssumeUniversal or AdjustToUniversal."), parameterName);
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x000AF8F8 File Offset: 0x000ADAF8
		internal DateTimeFormatFlags FormatFlags
		{
			get
			{
				if (this.formatFlags == DateTimeFormatFlags.NotInitialized)
				{
					this.formatFlags = DateTimeFormatFlags.None;
					this.formatFlags |= (DateTimeFormatFlags)DateTimeFormatInfoScanner.GetFormatFlagGenitiveMonth(this.MonthNames, this.internalGetGenitiveMonthNames(false), this.AbbreviatedMonthNames, this.internalGetGenitiveMonthNames(true));
					this.formatFlags |= (DateTimeFormatFlags)DateTimeFormatInfoScanner.GetFormatFlagUseSpaceInMonthNames(this.MonthNames, this.internalGetGenitiveMonthNames(false), this.AbbreviatedMonthNames, this.internalGetGenitiveMonthNames(true));
					this.formatFlags |= (DateTimeFormatFlags)DateTimeFormatInfoScanner.GetFormatFlagUseSpaceInDayNames(this.DayNames, this.AbbreviatedDayNames);
					this.formatFlags |= (DateTimeFormatFlags)DateTimeFormatInfoScanner.GetFormatFlagUseHebrewCalendar(this.Calendar.ID);
				}
				return this.formatFlags;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000AF9B4 File Offset: 0x000ADBB4
		internal bool HasForceTwoDigitYears
		{
			get
			{
				int id = this.calendar.ID;
				return id - 3 <= 1;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x000AF9D6 File Offset: 0x000ADBD6
		internal bool HasYearMonthAdjustment
		{
			get
			{
				return (this.FormatFlags & DateTimeFormatFlags.UseHebrewRule) > DateTimeFormatFlags.None;
			}
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x000AF9E4 File Offset: 0x000ADBE4
		internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName)
		{
			if ((this.FormatFlags & DateTimeFormatFlags.UseHebrewRule) != DateTimeFormatFlags.None)
			{
				if (year < 1000)
				{
					year += 5000;
				}
				if (year < this.Calendar.GetYear(this.Calendar.MinSupportedDateTime) || year > this.Calendar.GetYear(this.Calendar.MaxSupportedDateTime))
				{
					return false;
				}
				if (parsedMonthName && !this.Calendar.IsLeapYear(year))
				{
					if (month >= 8)
					{
						month--;
					}
					else if (month == 7)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000AFA6C File Offset: 0x000ADC6C
		internal static DateTimeFormatInfo GetJapaneseCalendarDTFI()
		{
			DateTimeFormatInfo dateTimeFormat = DateTimeFormatInfo.s_jajpDTFI;
			if (dateTimeFormat == null)
			{
				dateTimeFormat = new CultureInfo("ja-JP", false).DateTimeFormat;
				dateTimeFormat.Calendar = JapaneseCalendar.GetDefaultInstance();
				DateTimeFormatInfo.s_jajpDTFI = dateTimeFormat;
			}
			return dateTimeFormat;
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000AFAAC File Offset: 0x000ADCAC
		internal static DateTimeFormatInfo GetTaiwanCalendarDTFI()
		{
			DateTimeFormatInfo dateTimeFormat = DateTimeFormatInfo.s_zhtwDTFI;
			if (dateTimeFormat == null)
			{
				dateTimeFormat = new CultureInfo("zh-TW", false).DateTimeFormat;
				dateTimeFormat.Calendar = TaiwanCalendar.GetDefaultInstance();
				DateTimeFormatInfo.s_zhtwDTFI = dateTimeFormat;
			}
			return dateTimeFormat;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000AFAE9 File Offset: 0x000ADCE9
		private void ClearTokenHashTable()
		{
			this.m_dtfiTokenHash = null;
			this.formatFlags = DateTimeFormatFlags.NotInitialized;
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000AFAFC File Offset: 0x000ADCFC
		[SecurityCritical]
		internal TokenHashValue[] CreateTokenHashTable()
		{
			TokenHashValue[] array = this.m_dtfiTokenHash;
			if (array == null)
			{
				array = new TokenHashValue[199];
				bool flag = this.LanguageName.Equals("ko");
				string text = this.TimeSeparator.Trim();
				if ("," != text)
				{
					this.InsertHash(array, ",", TokenType.IgnorableSymbol, 0);
				}
				if ("." != text)
				{
					this.InsertHash(array, ".", TokenType.IgnorableSymbol, 0);
				}
				if ("시" != text && "時" != text && "时" != text)
				{
					this.InsertHash(array, this.TimeSeparator, TokenType.SEP_Time, 0);
				}
				this.InsertHash(array, this.AMDesignator, (TokenType)1027, 0);
				this.InsertHash(array, this.PMDesignator, (TokenType)1284, 1);
				if (this.LanguageName.Equals("sq"))
				{
					this.InsertHash(array, "." + this.AMDesignator, (TokenType)1027, 0);
					this.InsertHash(array, "." + this.PMDesignator, (TokenType)1284, 1);
				}
				this.InsertHash(array, "年", TokenType.SEP_YearSuff, 0);
				this.InsertHash(array, "년", TokenType.SEP_YearSuff, 0);
				this.InsertHash(array, "月", TokenType.SEP_MonthSuff, 0);
				this.InsertHash(array, "월", TokenType.SEP_MonthSuff, 0);
				this.InsertHash(array, "日", TokenType.SEP_DaySuff, 0);
				this.InsertHash(array, "일", TokenType.SEP_DaySuff, 0);
				this.InsertHash(array, "時", TokenType.SEP_HourSuff, 0);
				this.InsertHash(array, "时", TokenType.SEP_HourSuff, 0);
				this.InsertHash(array, "分", TokenType.SEP_MinuteSuff, 0);
				this.InsertHash(array, "秒", TokenType.SEP_SecondSuff, 0);
				if (flag)
				{
					this.InsertHash(array, "시", TokenType.SEP_HourSuff, 0);
					this.InsertHash(array, "분", TokenType.SEP_MinuteSuff, 0);
					this.InsertHash(array, "초", TokenType.SEP_SecondSuff, 0);
				}
				if (this.LanguageName.Equals("ky"))
				{
					this.InsertHash(array, "-", TokenType.IgnorableSymbol, 0);
				}
				else
				{
					this.InsertHash(array, "-", TokenType.SEP_DateOrOffset, 0);
				}
				DateTimeFormatInfoScanner dateTimeFormatInfoScanner = new DateTimeFormatInfoScanner();
				string[] array2 = (this.m_dateWords = dateTimeFormatInfoScanner.GetDateWordsOfDTFI(this));
				DateTimeFormatFlags dateTimeFormatFlags = this.FormatFlags;
				bool flag2 = false;
				if (array2 != null)
				{
					for (int i = 0; i < array2.Length; i++)
					{
						char c = array2[i][0];
						if (c != '\ue000')
						{
							if (c != '\ue001')
							{
								this.InsertHash(array, array2[i], TokenType.DateWordToken, 0);
								if (this.LanguageName.Equals("eu"))
								{
									this.InsertHash(array, "." + array2[i], TokenType.DateWordToken, 0);
								}
							}
							else
							{
								string text2 = array2[i].Substring(1);
								this.InsertHash(array, text2, TokenType.IgnorableSymbol, 0);
								if (this.DateSeparator.Trim(null).Equals(text2))
								{
									flag2 = true;
								}
							}
						}
						else
						{
							string text3 = array2[i].Substring(1);
							this.AddMonthNames(array, text3);
						}
					}
				}
				if (!flag2)
				{
					this.InsertHash(array, this.DateSeparator, TokenType.SEP_Date, 0);
				}
				this.AddMonthNames(array, null);
				for (int j = 1; j <= 13; j++)
				{
					this.InsertHash(array, this.GetAbbreviatedMonthName(j), TokenType.MonthToken, j);
				}
				if ((this.FormatFlags & DateTimeFormatFlags.UseGenitiveMonth) != DateTimeFormatFlags.None)
				{
					for (int k = 1; k <= 13; k++)
					{
						string text4 = this.internalGetMonthName(k, MonthNameStyles.Genitive, false);
						this.InsertHash(array, text4, TokenType.MonthToken, k);
					}
				}
				if ((this.FormatFlags & DateTimeFormatFlags.UseLeapYearMonth) != DateTimeFormatFlags.None)
				{
					for (int l = 1; l <= 13; l++)
					{
						string text5 = this.internalGetMonthName(l, MonthNameStyles.LeapYear, false);
						this.InsertHash(array, text5, TokenType.MonthToken, l);
					}
				}
				for (int m = 0; m < 7; m++)
				{
					string text6 = this.GetDayName((DayOfWeek)m);
					this.InsertHash(array, text6, TokenType.DayOfWeekToken, m);
					text6 = this.GetAbbreviatedDayName((DayOfWeek)m);
					this.InsertHash(array, text6, TokenType.DayOfWeekToken, m);
				}
				int[] eras = this.calendar.Eras;
				for (int n = 1; n <= eras.Length; n++)
				{
					this.InsertHash(array, this.GetEraName(n), TokenType.EraToken, n);
					this.InsertHash(array, this.GetAbbreviatedEraName(n), TokenType.EraToken, n);
				}
				if (this.LanguageName.Equals("ja"))
				{
					for (int num = 0; num < 7; num++)
					{
						string text7 = "(" + this.GetAbbreviatedDayName((DayOfWeek)num) + ")";
						this.InsertHash(array, text7, TokenType.DayOfWeekToken, num);
					}
					if (this.Calendar.GetType() != typeof(JapaneseCalendar))
					{
						DateTimeFormatInfo japaneseCalendarDTFI = DateTimeFormatInfo.GetJapaneseCalendarDTFI();
						for (int num2 = 1; num2 <= japaneseCalendarDTFI.Calendar.Eras.Length; num2++)
						{
							this.InsertHash(array, japaneseCalendarDTFI.GetEraName(num2), TokenType.JapaneseEraToken, num2);
							this.InsertHash(array, japaneseCalendarDTFI.GetAbbreviatedEraName(num2), TokenType.JapaneseEraToken, num2);
							this.InsertHash(array, japaneseCalendarDTFI.AbbreviatedEnglishEraNames[num2 - 1], TokenType.JapaneseEraToken, num2);
						}
					}
				}
				else if (this.CultureName.Equals("zh-TW"))
				{
					DateTimeFormatInfo taiwanCalendarDTFI = DateTimeFormatInfo.GetTaiwanCalendarDTFI();
					for (int num3 = 1; num3 <= taiwanCalendarDTFI.Calendar.Eras.Length; num3++)
					{
						if (taiwanCalendarDTFI.GetEraName(num3).Length > 0)
						{
							this.InsertHash(array, taiwanCalendarDTFI.GetEraName(num3), TokenType.TEraToken, num3);
						}
					}
				}
				this.InsertHash(array, DateTimeFormatInfo.InvariantInfo.AMDesignator, (TokenType)1027, 0);
				this.InsertHash(array, DateTimeFormatInfo.InvariantInfo.PMDesignator, (TokenType)1284, 1);
				for (int num4 = 1; num4 <= 12; num4++)
				{
					string text8 = DateTimeFormatInfo.InvariantInfo.GetMonthName(num4);
					this.InsertHash(array, text8, TokenType.MonthToken, num4);
					text8 = DateTimeFormatInfo.InvariantInfo.GetAbbreviatedMonthName(num4);
					this.InsertHash(array, text8, TokenType.MonthToken, num4);
				}
				for (int num5 = 0; num5 < 7; num5++)
				{
					string text9 = DateTimeFormatInfo.InvariantInfo.GetDayName((DayOfWeek)num5);
					this.InsertHash(array, text9, TokenType.DayOfWeekToken, num5);
					text9 = DateTimeFormatInfo.InvariantInfo.GetAbbreviatedDayName((DayOfWeek)num5);
					this.InsertHash(array, text9, TokenType.DayOfWeekToken, num5);
				}
				for (int num6 = 0; num6 < this.AbbreviatedEnglishEraNames.Length; num6++)
				{
					this.InsertHash(array, this.AbbreviatedEnglishEraNames[num6], TokenType.EraToken, num6 + 1);
				}
				this.InsertHash(array, "T", TokenType.SEP_LocalTimeMark, 0);
				this.InsertHash(array, "GMT", TokenType.TimeZoneToken, 0);
				this.InsertHash(array, "Z", TokenType.TimeZoneToken, 0);
				this.InsertHash(array, "/", TokenType.SEP_Date, 0);
				this.InsertHash(array, ":", TokenType.SEP_Time, 0);
				this.m_dtfiTokenHash = array;
			}
			return array;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000B01B8 File Offset: 0x000AE3B8
		private void AddMonthNames(TokenHashValue[] temp, string monthPostfix)
		{
			for (int i = 1; i <= 13; i++)
			{
				string text = this.GetMonthName(i);
				if (text.Length > 0)
				{
					if (monthPostfix != null)
					{
						this.InsertHash(temp, text + monthPostfix, TokenType.MonthToken, i);
					}
					else
					{
						this.InsertHash(temp, text, TokenType.MonthToken, i);
					}
				}
				text = this.GetAbbreviatedMonthName(i);
				this.InsertHash(temp, text, TokenType.MonthToken, i);
			}
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000B0214 File Offset: 0x000AE414
		private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number)
		{
			number = -1;
			badFormat = false;
			int index = str.Index;
			if (!HebrewNumber.IsDigit(str.Value[index]))
			{
				return false;
			}
			HebrewNumberParsingContext hebrewNumberParsingContext = new HebrewNumberParsingContext(0);
			HebrewNumberParsingState hebrewNumberParsingState;
			for (;;)
			{
				hebrewNumberParsingState = HebrewNumber.ParseByChar(str.Value[index++], ref hebrewNumberParsingContext);
				if (hebrewNumberParsingState <= HebrewNumberParsingState.NotHebrewDigit)
				{
					break;
				}
				if (index >= str.Value.Length || hebrewNumberParsingState == HebrewNumberParsingState.FoundEndOfHebrewNumber)
				{
					goto IL_005A;
				}
			}
			return false;
			IL_005A:
			if (hebrewNumberParsingState != HebrewNumberParsingState.FoundEndOfHebrewNumber)
			{
				return false;
			}
			str.Advance(index - str.Index);
			number = hebrewNumberParsingContext.result;
			return true;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000B0299 File Offset: 0x000AE499
		private static bool IsHebrewChar(char ch)
		{
			return ch >= '\u0590' && ch <= '\u05ff';
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000B02B0 File Offset: 0x000AE4B0
		[SecurityCritical]
		internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str)
		{
			tokenType = TokenType.UnknownToken;
			tokenValue = 0;
			char c = str.m_current;
			bool flag = char.IsLetter(c);
			if (flag)
			{
				c = char.ToLower(c, this.Culture);
				bool flag2;
				if (DateTimeFormatInfo.IsHebrewChar(c) && TokenMask == TokenType.RegularTokenMask && DateTimeFormatInfo.TryParseHebrewNumber(ref str, out flag2, out tokenValue))
				{
					if (flag2)
					{
						tokenType = TokenType.UnknownToken;
						return false;
					}
					tokenType = TokenType.HebrewNumber;
					return true;
				}
			}
			int num = (int)(c % 'Ç');
			int num2 = (int)('\u0001' + c % 'Å');
			int num3 = str.len - str.Index;
			int num4 = 0;
			TokenHashValue[] array = this.m_dtfiTokenHash;
			if (array == null)
			{
				array = this.CreateTokenHashTable();
			}
			TokenHashValue tokenHashValue;
			int num5;
			int num6;
			for (;;)
			{
				tokenHashValue = array[num];
				if (tokenHashValue == null)
				{
					return false;
				}
				if ((tokenHashValue.tokenType & TokenMask) > (TokenType)0 && tokenHashValue.tokenString.Length <= num3)
				{
					if (string.Compare(str.Value, str.Index, tokenHashValue.tokenString, 0, tokenHashValue.tokenString.Length, this.Culture, CompareOptions.IgnoreCase) == 0)
					{
						break;
					}
					if (tokenHashValue.tokenType == TokenType.MonthToken && this.HasSpacesInMonthNames)
					{
						num5 = 0;
						if (str.MatchSpecifiedWords(tokenHashValue.tokenString, true, ref num5))
						{
							goto Block_16;
						}
					}
					else if (tokenHashValue.tokenType == TokenType.DayOfWeekToken && this.HasSpacesInDayNames)
					{
						num6 = 0;
						if (str.MatchSpecifiedWords(tokenHashValue.tokenString, true, ref num6))
						{
							goto Block_19;
						}
					}
				}
				num4++;
				num += num2;
				if (num >= 199)
				{
					num -= 199;
				}
				if (num4 >= 199)
				{
					return false;
				}
			}
			int num7;
			if (flag && (num7 = str.Index + tokenHashValue.tokenString.Length) < str.len && char.IsLetter(str.Value[num7]))
			{
				return false;
			}
			tokenType = tokenHashValue.tokenType & TokenMask;
			tokenValue = tokenHashValue.tokenValue;
			str.Advance(tokenHashValue.tokenString.Length);
			return true;
			Block_16:
			tokenType = tokenHashValue.tokenType & TokenMask;
			tokenValue = tokenHashValue.tokenValue;
			str.Advance(num5);
			return true;
			Block_19:
			tokenType = tokenHashValue.tokenType & TokenMask;
			tokenValue = tokenHashValue.tokenValue;
			str.Advance(num6);
			return true;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000B04B4 File Offset: 0x000AE6B4
		private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe)
		{
			TokenHashValue tokenHashValue = hashTable[hashcode];
			hashTable[hashcode] = new TokenHashValue(str, tokenType, tokenValue);
			while (++pos < 199)
			{
				hashcode += hashProbe;
				if (hashcode >= 199)
				{
					hashcode -= 199;
				}
				TokenHashValue tokenHashValue2 = hashTable[hashcode];
				if (tokenHashValue2 == null || char.ToLower(tokenHashValue2.tokenString[0], this.Culture) == ch)
				{
					hashTable[hashcode] = tokenHashValue;
					if (tokenHashValue2 == null)
					{
						return;
					}
					tokenHashValue = tokenHashValue2;
				}
			}
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000B052C File Offset: 0x000AE72C
		private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue)
		{
			if (str == null || str.Length == 0)
			{
				return;
			}
			int num = 0;
			if (char.IsWhiteSpace(str[0]) || char.IsWhiteSpace(str[str.Length - 1]))
			{
				str = str.Trim(null);
				if (str.Length == 0)
				{
					return;
				}
			}
			char c = char.ToLower(str[0], this.Culture);
			int num2 = (int)(c % 'Ç');
			int num3 = (int)('\u0001' + c % 'Å');
			for (;;)
			{
				TokenHashValue tokenHashValue = hashTable[num2];
				if (tokenHashValue == null)
				{
					break;
				}
				if (str.Length >= tokenHashValue.tokenString.Length && string.Compare(str, 0, tokenHashValue.tokenString, 0, tokenHashValue.tokenString.Length, this.Culture, CompareOptions.IgnoreCase) == 0)
				{
					if (str.Length > tokenHashValue.tokenString.Length)
					{
						goto Block_7;
					}
					int tokenType2 = (int)tokenHashValue.tokenType;
					if (DateTimeFormatInfo.preferExistingTokens || BinaryCompatibility.TargetsAtLeast_Desktop_V4_5_1)
					{
						if (((tokenType2 & 255) == 0 && (tokenType & TokenType.RegularTokenMask) != (TokenType)0) || ((tokenType2 & 65280) == 0 && (tokenType & TokenType.SeparatorTokenMask) != (TokenType)0))
						{
							tokenHashValue.tokenType |= tokenType;
							if (tokenValue != 0)
							{
								tokenHashValue.tokenValue = tokenValue;
							}
						}
					}
					else if (((tokenType | (TokenType)tokenType2) & TokenType.RegularTokenMask) == tokenType || ((tokenType | (TokenType)tokenType2) & TokenType.SeparatorTokenMask) == tokenType)
					{
						tokenHashValue.tokenType |= tokenType;
						if (tokenValue != 0)
						{
							tokenHashValue.tokenValue = tokenValue;
						}
					}
				}
				num++;
				num2 += num3;
				if (num2 >= 199)
				{
					num2 -= 199;
				}
				if (num >= 199)
				{
					return;
				}
			}
			hashTable[num2] = new TokenHashValue(str, tokenType, tokenValue);
			return;
			Block_7:
			this.InsertAtCurrentHashNode(hashTable, str, c, tokenType, tokenValue, num, num2, num3);
		}

		// Token: 0x04001956 RID: 6486
		private static volatile DateTimeFormatInfo invariantInfo;

		// Token: 0x04001957 RID: 6487
		[NonSerialized]
		private CultureData m_cultureData;

		// Token: 0x04001958 RID: 6488
		[OptionalField(VersionAdded = 2)]
		internal string m_name;

		// Token: 0x04001959 RID: 6489
		[NonSerialized]
		private string m_langName;

		// Token: 0x0400195A RID: 6490
		[NonSerialized]
		private CompareInfo m_compareInfo;

		// Token: 0x0400195B RID: 6491
		[NonSerialized]
		private CultureInfo m_cultureInfo;

		// Token: 0x0400195C RID: 6492
		internal string amDesignator;

		// Token: 0x0400195D RID: 6493
		internal string pmDesignator;

		// Token: 0x0400195E RID: 6494
		[OptionalField(VersionAdded = 1)]
		internal string dateSeparator;

		// Token: 0x0400195F RID: 6495
		[OptionalField(VersionAdded = 1)]
		internal string generalShortTimePattern;

		// Token: 0x04001960 RID: 6496
		[OptionalField(VersionAdded = 1)]
		internal string generalLongTimePattern;

		// Token: 0x04001961 RID: 6497
		[OptionalField(VersionAdded = 1)]
		internal string timeSeparator;

		// Token: 0x04001962 RID: 6498
		internal string monthDayPattern;

		// Token: 0x04001963 RID: 6499
		[OptionalField(VersionAdded = 2)]
		internal string dateTimeOffsetPattern;

		// Token: 0x04001964 RID: 6500
		internal const string rfc1123Pattern = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";

		// Token: 0x04001965 RID: 6501
		internal const string sortableDateTimePattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

		// Token: 0x04001966 RID: 6502
		internal const string universalSortableDateTimePattern = "yyyy'-'MM'-'dd HH':'mm':'ss'Z'";

		// Token: 0x04001967 RID: 6503
		internal Calendar calendar;

		// Token: 0x04001968 RID: 6504
		internal int firstDayOfWeek = -1;

		// Token: 0x04001969 RID: 6505
		internal int calendarWeekRule = -1;

		// Token: 0x0400196A RID: 6506
		[OptionalField(VersionAdded = 1)]
		[NonSerialized]
		internal string fullDateTimePattern;

		// Token: 0x0400196B RID: 6507
		internal string[] abbreviatedDayNames;

		// Token: 0x0400196C RID: 6508
		[OptionalField(VersionAdded = 2)]
		internal string[] m_superShortDayNames;

		// Token: 0x0400196D RID: 6509
		internal string[] dayNames;

		// Token: 0x0400196E RID: 6510
		internal string[] abbreviatedMonthNames;

		// Token: 0x0400196F RID: 6511
		internal string[] monthNames;

		// Token: 0x04001970 RID: 6512
		[OptionalField(VersionAdded = 2)]
		internal string[] genitiveMonthNames;

		// Token: 0x04001971 RID: 6513
		[OptionalField(VersionAdded = 2)]
		internal string[] m_genitiveAbbreviatedMonthNames;

		// Token: 0x04001972 RID: 6514
		[OptionalField(VersionAdded = 2)]
		internal string[] leapYearMonthNames;

		// Token: 0x04001973 RID: 6515
		internal string longDatePattern;

		// Token: 0x04001974 RID: 6516
		internal string shortDatePattern;

		// Token: 0x04001975 RID: 6517
		internal string yearMonthPattern;

		// Token: 0x04001976 RID: 6518
		internal string longTimePattern;

		// Token: 0x04001977 RID: 6519
		internal string shortTimePattern;

		// Token: 0x04001978 RID: 6520
		[OptionalField(VersionAdded = 3)]
		private string[] allYearMonthPatterns;

		// Token: 0x04001979 RID: 6521
		internal string[] allShortDatePatterns;

		// Token: 0x0400197A RID: 6522
		internal string[] allLongDatePatterns;

		// Token: 0x0400197B RID: 6523
		internal string[] allShortTimePatterns;

		// Token: 0x0400197C RID: 6524
		internal string[] allLongTimePatterns;

		// Token: 0x0400197D RID: 6525
		internal string[] m_eraNames;

		// Token: 0x0400197E RID: 6526
		internal string[] m_abbrevEraNames;

		// Token: 0x0400197F RID: 6527
		internal string[] m_abbrevEnglishEraNames;

		// Token: 0x04001980 RID: 6528
		internal int[] optionalCalendars;

		// Token: 0x04001981 RID: 6529
		private const int DEFAULT_ALL_DATETIMES_SIZE = 132;

		// Token: 0x04001982 RID: 6530
		internal bool m_isReadOnly;

		// Token: 0x04001983 RID: 6531
		[OptionalField(VersionAdded = 2)]
		internal DateTimeFormatFlags formatFlags = DateTimeFormatFlags.NotInitialized;

		// Token: 0x04001984 RID: 6532
		internal static bool preferExistingTokens = DateTimeFormatInfo.InitPreferExistingTokens();

		// Token: 0x04001985 RID: 6533
		[OptionalField(VersionAdded = 1)]
		private int CultureID;

		// Token: 0x04001986 RID: 6534
		[OptionalField(VersionAdded = 1)]
		private bool m_useUserOverride;

		// Token: 0x04001987 RID: 6535
		[OptionalField(VersionAdded = 1)]
		private bool bUseCalendarInfo;

		// Token: 0x04001988 RID: 6536
		[OptionalField(VersionAdded = 1)]
		private int nDataItem;

		// Token: 0x04001989 RID: 6537
		[OptionalField(VersionAdded = 2)]
		internal bool m_isDefaultCalendar;

		// Token: 0x0400198A RID: 6538
		[OptionalField(VersionAdded = 2)]
		private static volatile Hashtable s_calendarNativeNames;

		// Token: 0x0400198B RID: 6539
		[OptionalField(VersionAdded = 1)]
		internal string[] m_dateWords;

		// Token: 0x0400198C RID: 6540
		[NonSerialized]
		private string m_fullTimeSpanPositivePattern;

		// Token: 0x0400198D RID: 6541
		[NonSerialized]
		private string m_fullTimeSpanNegativePattern;

		// Token: 0x0400198E RID: 6542
		internal const DateTimeStyles InvalidDateTimeStyles = ~(DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal | DateTimeStyles.AssumeUniversal | DateTimeStyles.RoundtripKind);

		// Token: 0x0400198F RID: 6543
		[NonSerialized]
		private TokenHashValue[] m_dtfiTokenHash;

		// Token: 0x04001990 RID: 6544
		private const int TOKEN_HASH_SIZE = 199;

		// Token: 0x04001991 RID: 6545
		private const int SECOND_PRIME = 197;

		// Token: 0x04001992 RID: 6546
		private const string dateSeparatorOrTimeZoneOffset = "-";

		// Token: 0x04001993 RID: 6547
		private const string invariantDateSeparator = "/";

		// Token: 0x04001994 RID: 6548
		private const string invariantTimeSeparator = ":";

		// Token: 0x04001995 RID: 6549
		internal const string IgnorablePeriod = ".";

		// Token: 0x04001996 RID: 6550
		internal const string IgnorableComma = ",";

		// Token: 0x04001997 RID: 6551
		internal const string CJKYearSuff = "年";

		// Token: 0x04001998 RID: 6552
		internal const string CJKMonthSuff = "月";

		// Token: 0x04001999 RID: 6553
		internal const string CJKDaySuff = "日";

		// Token: 0x0400199A RID: 6554
		internal const string KoreanYearSuff = "년";

		// Token: 0x0400199B RID: 6555
		internal const string KoreanMonthSuff = "월";

		// Token: 0x0400199C RID: 6556
		internal const string KoreanDaySuff = "일";

		// Token: 0x0400199D RID: 6557
		internal const string KoreanHourSuff = "시";

		// Token: 0x0400199E RID: 6558
		internal const string KoreanMinuteSuff = "분";

		// Token: 0x0400199F RID: 6559
		internal const string KoreanSecondSuff = "초";

		// Token: 0x040019A0 RID: 6560
		internal const string CJKHourSuff = "時";

		// Token: 0x040019A1 RID: 6561
		internal const string ChineseHourSuff = "时";

		// Token: 0x040019A2 RID: 6562
		internal const string CJKMinuteSuff = "分";

		// Token: 0x040019A3 RID: 6563
		internal const string CJKSecondSuff = "秒";

		// Token: 0x040019A4 RID: 6564
		internal const string LocalTimeMark = "T";

		// Token: 0x040019A5 RID: 6565
		internal const string KoreanLangName = "ko";

		// Token: 0x040019A6 RID: 6566
		internal const string JapaneseLangName = "ja";

		// Token: 0x040019A7 RID: 6567
		internal const string EnglishLangName = "en";

		// Token: 0x040019A8 RID: 6568
		private static volatile DateTimeFormatInfo s_jajpDTFI;

		// Token: 0x040019A9 RID: 6569
		private static volatile DateTimeFormatInfo s_zhtwDTFI;
	}
}
