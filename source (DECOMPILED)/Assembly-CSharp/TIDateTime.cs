using System;
using System.Globalization;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000144 RID: 324
[Serializable]
public class TIDateTime : IComparable
{
	// Token: 0x060004CD RID: 1229 RVA: 0x00015A2A File Offset: 0x00013C2A
	public TIDateTime()
	{
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x00015A32 File Offset: 0x00013C32
	public TIDateTime(DateTime time)
	{
		this.ImportTime(time);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00015A41 File Offset: 0x00013C41
	public TIDateTime(TIDateTime initTime)
	{
		this.CopyDateTime(initTime);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00015A50 File Offset: 0x00013C50
	public TIDateTime(TIDateTime initTime, double adjustment_s)
	{
		this.CopyDateTime(initTime);
		this.AddSeconds(adjustment_s);
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00015A66 File Offset: 0x00013C66
	public TIDateTime(DateTime dt, double adjustment_s)
	{
		this.ImportTime(dt);
		this.AddSeconds(adjustment_s);
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00015A7C File Offset: 0x00013C7C
	public TIDateTime(int year, int month, int day)
	{
		this.year = year;
		this.month = month;
		this.day = day;
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x00015A99 File Offset: 0x00013C99
	public TIDateTime(int year, int month, int day, int hour, int minute)
	{
		this.year = year;
		this.month = month;
		this.day = day;
		this.hour = hour;
		this.minute = minute;
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00015AC8 File Offset: 0x00013CC8
	public void ImportTime(DateTime dt)
	{
		this.year = dt.Year;
		this.month = dt.Month;
		this.day = dt.Day;
		this.hour = dt.Hour;
		this.minute = dt.Minute;
		this.second = dt.Second;
		this.millisecond = dt.Millisecond;
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x00015B30 File Offset: 0x00013D30
	public DateTime ExportTime()
	{
		if (this.year == 0 && this.month == 0 && this.day == 0 && this.hour == 0 && this.minute == 0 && this.second == 0 && this.millisecond == 0)
		{
			return DateTime.MinValue;
		}
		return new DateTime(this.year, this.month, this.day, this.hour, this.minute, this.second, this.millisecond);
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x00015BAC File Offset: 0x00013DAC
	public void AddSeconds(double number = 1.0)
	{
		DateTime dateTime = this.ExportTime();
		if ((DateTime.MaxValue - dateTime).TotalSeconds > number && (DateTime.MinValue - dateTime).TotalSeconds < number)
		{
			this.ImportTime(dateTime.AddSeconds(number));
			return;
		}
		Log.Error("Date would have exceeded capacity of DateTime.  Was adding " + number.ToString() + " seconds to " + ((this != null) ? this.ToString() : null), Array.Empty<object>());
		if (number > 0.0)
		{
			this.ImportTime(DateTime.MaxValue);
			return;
		}
		this.ImportTime(DateTime.MinValue);
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x00015C4C File Offset: 0x00013E4C
	public void AddHours(double number = 1.0)
	{
		this.ImportTime(this.ExportTime().AddHours(number));
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x00015C70 File Offset: 0x00013E70
	public void AddDays(float number = 1f)
	{
		this.ImportTime(this.ExportTime().AddDays((double)number));
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x00015C94 File Offset: 0x00013E94
	public bool TryAddDays(float number = 1f)
	{
		bool flag;
		try
		{
			this.AddDays(number);
			flag = true;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x00015CC4 File Offset: 0x00013EC4
	public TIDateTime DaysAdded(float number)
	{
		TIDateTime tidateTime = new TIDateTime(this);
		tidateTime.AddDays(number);
		return tidateTime;
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x00015CD4 File Offset: 0x00013ED4
	public void AddMonths(int number = 1)
	{
		this.ImportTime(this.ExportTime().AddMonths(number));
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x00015CF8 File Offset: 0x00013EF8
	public void AddYears(int number = 1)
	{
		this.ImportTime(this.ExportTime().AddYears(number));
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x00015D1C File Offset: 0x00013F1C
	public void AddMilliseconds(int number = 1)
	{
		this.ImportTime(this.ExportTime().AddMilliseconds((double)number));
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00015D3F File Offset: 0x00013F3F
	public void CopyDateTime(TIDateTime newDateTime)
	{
		this.ImportTime(newDateTime.ExportTime());
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00015D4D File Offset: 0x00013F4D
	public void SetTime(int newYear, int newMonth, int newDay, int newHour = 0, int newMinute = 0, int newSecond = 0, int newMillisec = 0)
	{
		this.year = newYear;
		this.month = newMonth;
		this.day = newDay;
		this.hour = newHour;
		this.minute = newMinute;
		this.second = newSecond;
		this.millisecond = newMillisec;
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00015D84 File Offset: 0x00013F84
	public TIDateTime SetTime(double julianEpoch)
	{
		GregorianCalendar gregorianCalendar = new GregorianCalendar();
		DateTime dateTime = new DateTime(1, 1, 1);
		dateTime = gregorianCalendar.AddYears(dateTime, (int)julianEpoch - 1);
		double num = julianEpoch - (double)((int)julianEpoch);
		dateTime = gregorianCalendar.AddSeconds(dateTime, (int)(num * 31557600.0));
		dateTime = gregorianCalendar.AddHours(dateTime, 12);
		this.ImportTime(dateTime);
		return this;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00015DD8 File Offset: 0x00013FD8
	public double ToJulianDate()
	{
		return this.ExportTime().ToOADate() + 2415018.5;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00015DFD File Offset: 0x00013FFD
	public double ToJulianDateInSeconds()
	{
		return this.ToJulianDate() * 24.0 * 60.0 * 60.0;
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00015E23 File Offset: 0x00014023
	public double ToJulianEpoch()
	{
		return this.ToJulianDateInSeconds() / 31557600.0;
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x00015E38 File Offset: 0x00014038
	public double DifferenceInMillis(TIDateTime toSubtract)
	{
		return (this.ExportTime() - toSubtract.ExportTime()).TotalMilliseconds;
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00015E60 File Offset: 0x00014060
	public double DifferenceInSeconds(TIDateTime toSubtract)
	{
		return (this.ExportTime() - toSubtract.ExportTime()).TotalSeconds;
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00015E88 File Offset: 0x00014088
	public double DifferenceInHours(TIDateTime toSubtract)
	{
		return (this.ExportTime() - toSubtract.ExportTime()).TotalHours;
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00015EB0 File Offset: 0x000140B0
	public double DifferenceInDays(TIDateTime toSubtract)
	{
		return (this.ExportTime() - toSubtract.ExportTime()).TotalDays;
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00015ED8 File Offset: 0x000140D8
	public double DifferenceInJulianYears(TIDateTime toSubtract)
	{
		return (this.ExportTime() - toSubtract.ExportTime()).TotalDays / 365.2421875;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00015F08 File Offset: 0x00014108
	public string ToShortDateString()
	{
		return this.ExportTime().ToShortDateString();
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x00015F24 File Offset: 0x00014124
	public string ToCustomDateString()
	{
		return new StringBuilder(this.ExportTime().ToString("dd ")).Append(TIDateTime.GetMonthString(this.month)).Append(this.ExportTime().ToString(" yyyy")).ToString();
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x00015F78 File Offset: 0x00014178
	public string ToLongDateString()
	{
		return this.ExportTime().ToLongDateString();
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00015F94 File Offset: 0x00014194
	public string ToLongTimeString()
	{
		return this.ExportTime().ToLongTimeString();
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00015FB0 File Offset: 0x000141B0
	public string ToShortTimeString()
	{
		return this.ExportTime().ToShortTimeString();
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00015FCC File Offset: 0x000141CC
	public string ToCustomTimeString()
	{
		return this.ExportTime().ToString("HH:mm:ss");
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00015FEC File Offset: 0x000141EC
	public string ToCustomTimeDateString()
	{
		return new StringBuilder(this.ExportTime().ToString("HH:mm dd ")).Append(TIDateTime.GetMonthString(this.month)).Append(this.ExportTime().ToString(" yyyy")).ToString();
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0001603E File Offset: 0x0001423E
	public static string GetMonthString(int monthIdx)
	{
		return Loc.T(new StringBuilder("UI.Global.Month").Append(monthIdx).ToString());
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001605C File Offset: 0x0001425C
	public override string ToString()
	{
		return this.ExportTime().ToString();
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00016078 File Offset: 0x00014278
	public string ToString(string param)
	{
		return this.ExportTime().ToString(param);
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x00016094 File Offset: 0x00014294
	public static bool operator <(TIDateTime val1, TIDateTime val2)
	{
		return !(val1 == null) && !(val2 == null) && val1.ExportTime() < val2.ExportTime();
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x000160BB File Offset: 0x000142BB
	public static bool operator <=(TIDateTime val1, TIDateTime val2)
	{
		return !(val1 == null) && !(val2 == null) && val1.ExportTime() <= val2.ExportTime();
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x000160E2 File Offset: 0x000142E2
	public static bool operator >(TIDateTime val1, TIDateTime val2)
	{
		return !(val1 == null) && !(val2 == null) && val1.ExportTime() > val2.ExportTime();
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x00016109 File Offset: 0x00014309
	public static bool operator >=(TIDateTime val1, TIDateTime val2)
	{
		return !(val1 == null) && !(val2 == null) && val1.ExportTime() >= val2.ExportTime();
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00016130 File Offset: 0x00014330
	public static bool operator ==(TIDateTime val1, TIDateTime val2)
	{
		if (val1 == null)
		{
			return val2 == null;
		}
		return !(val2 == null) && val1.ExportTime() == val2.ExportTime();
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00016156 File Offset: 0x00014356
	public static TimeSpan operator -(TIDateTime val1, TIDateTime val2)
	{
		if (val1 == null || val2 == null)
		{
			throw new Exception();
		}
		return val1.ExportTime() - val2.ExportTime();
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00016181 File Offset: 0x00014381
	public static bool operator !=(TIDateTime val1, TIDateTime val2)
	{
		return !(val1 == val2);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x00016190 File Offset: 0x00014390
	public override bool Equals(object obj)
	{
		TIDateTime tidateTime = obj as TIDateTime;
		return tidateTime != null && tidateTime == this;
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x000161B8 File Offset: 0x000143B8
	public override int GetHashCode()
	{
		return this.ExportTime().GetHashCode();
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x000161D4 File Offset: 0x000143D4
	public int CompareTo(object obj)
	{
		TIDateTime tidateTime = obj as TIDateTime;
		if (tidateTime == null)
		{
			return 1;
		}
		return this.ExportTime().CompareTo(tidateTime.ExportTime());
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00016201 File Offset: 0x00014401
	public static TIDateTime Min(TIDateTime a, TIDateTime b)
	{
		if (!(a < b))
		{
			return b;
		}
		return a;
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0001620F File Offset: 0x0001440F
	public static TIDateTime Max(TIDateTime a, TIDateTime b)
	{
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	// Token: 0x04000222 RID: 546
	public int year;

	// Token: 0x04000223 RID: 547
	public int month;

	// Token: 0x04000224 RID: 548
	public int day;

	// Token: 0x04000225 RID: 549
	public int hour;

	// Token: 0x04000226 RID: 550
	public int minute;

	// Token: 0x04000227 RID: 551
	public int second;

	// Token: 0x04000228 RID: 552
	public int millisecond;

	// Token: 0x04000229 RID: 553
	private const float GregorianYear_s = 31556952f;

	// Token: 0x0400022A RID: 554
	private const float JulianYear_s = 31557600f;
}
