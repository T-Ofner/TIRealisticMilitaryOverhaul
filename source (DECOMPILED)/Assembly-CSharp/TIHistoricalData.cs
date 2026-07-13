using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using FullSerializer;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000437 RID: 1079
public class TIHistoricalData : TIGameState
{
	// Token: 0x1700032B RID: 811
	// (get) Token: 0x06001651 RID: 5713 RVA: 0x00071FE8 File Offset: 0x000701E8
	public static TIHistoricalData Singleton
	{
		get
		{
			if (TIHistoricalData.singleton == null)
			{
				TIHistoricalData.singleton = GameStateManager.IterateByClass<TIHistoricalData>(false).FirstOrDefault<TIHistoricalData>();
				if (TIHistoricalData.singleton == null)
				{
					TIHistoricalData.singleton = GameStateManager.CreateNewGameState<TIHistoricalData>();
				}
				TIHistoricalData.singleton.displayName = "Graph";
			}
			return TIHistoricalData.singleton;
		}
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x0007203D File Offset: 0x0007023D
	public static void ClearStaticData()
	{
		TIHistoricalData.singleton = null;
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06001653 RID: 5715 RVA: 0x00072045 File Offset: 0x00070245
	public static IEnumerable<TIGameState> States
	{
		get
		{
			return TIHistoricalData.Singleton.Data.Keys;
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00072056 File Offset: 0x00070256
	public static IEnumerable<string> GetAttributes(TIGameState state)
	{
		return TIHistoricalData.Singleton.Data[state].Keys;
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x00072070 File Offset: 0x00070270
	public static ValueTuple<TIDateTime, TIDateTime> GetDateRange(TIGameState state, string attribute)
	{
		Dictionary<string, List<KeyValuePair<TIDateTime, float>>> dictionary;
		List<KeyValuePair<TIDateTime, float>> list;
		if (!TIHistoricalData.Singleton.Data.TryGetValue(state, out dictionary) || !dictionary.TryGetValue(attribute, out list) || list.Count == 0)
		{
			return new ValueTuple<TIDateTime, TIDateTime>(new TIDateTime(), new TIDateTime());
		}
		TIDateTime key = list.First<KeyValuePair<TIDateTime, float>>().Key;
		TIDateTime key2 = list.Last<KeyValuePair<TIDateTime, float>>().Key;
		return new ValueTuple<TIDateTime, TIDateTime>(key, key2);
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x000720D8 File Offset: 0x000702D8
	public static ValueTuple<float, float> GetValueRange(TIGameState state, string attribute)
	{
		if (state != TIHistoricalData.valueRangeCachedState || attribute != TIHistoricalData.valueRangeCachedAttribute || TIHistoricalData.cachedValueRangeIsTight)
		{
			List<float> list = (from x in TIHistoricalData.Singleton.Data[state][attribute]
				select x.Value into x
				orderby x
				select x).ToList<float>();
			float num = list.First<float>();
			float num2 = list.Last<float>();
			TIHistoricalData.cachedValueRange = new ValueTuple<float, float>(num, num2);
			TIHistoricalData.valueRangeCachedState = state;
			TIHistoricalData.valueRangeCachedAttribute = attribute;
			TIHistoricalData.cachedValueRangeIsTight = false;
		}
		return TIHistoricalData.cachedValueRange;
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x0007219C File Offset: 0x0007039C
	public static ValueTuple<float, float> GetValueRange_Tight(TIGameState state, string attribute)
	{
		if (state != TIHistoricalData.valueRangeCachedState || attribute != TIHistoricalData.valueRangeCachedAttribute || !TIHistoricalData.cachedValueRangeIsTight)
		{
			List<float> list = (from x in TIHistoricalData.Singleton.Data[state][attribute]
				select x.Value into x
				orderby x
				select x).ToList<float>();
			float num = list.First<float>();
			float num2 = list.Last<float>();
			List<float> list2 = (from x in TIHistoricalData.Singleton.Data[state][attribute].Take_Random<KeyValuePair<TIDateTime, float>>(100)
				select x.Value).ToList<float>();
			float mean = list2.Average();
			float num3 = Mathf.Sqrt(list2.Sum<float>((float x) => Mathf.Pow(x - mean, 2f)) / (float)(list2.Count - 1));
			TIHistoricalData.cachedValueRange = new ValueTuple<float, float>(Mathf.Max(num, mean - num3 * 3f), Mathf.Min(num2, mean + num3 * 3f));
			TIHistoricalData.valueRangeCachedState = state;
			TIHistoricalData.valueRangeCachedAttribute = attribute;
			TIHistoricalData.cachedValueRangeIsTight = true;
		}
		return TIHistoricalData.cachedValueRange;
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00072304 File Offset: 0x00070504
	public static float GetHighestValue(TIGameState state, string attribute)
	{
		Dictionary<string, List<KeyValuePair<TIDateTime, float>>> dictionary;
		List<KeyValuePair<TIDateTime, float>> list;
		if (!TIHistoricalData.Singleton.Data.TryGetValue(state, out dictionary) || !dictionary.TryGetValue(attribute, out list))
		{
			return 0f;
		}
		return list.Max<KeyValuePair<TIDateTime, float>>((KeyValuePair<TIDateTime, float> x) => x.Value);
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x0007235C File Offset: 0x0007055C
	public static TIDateTime GetLerpDate(TIGameState state, string attribute, float lerp)
	{
		ValueTuple<TIDateTime, TIDateTime> dateRange = TIHistoricalData.GetDateRange(state, attribute);
		TIDateTime item = dateRange.Item1;
		float num = (float)(dateRange.Item2 - item).TotalDays;
		TIDateTime tidateTime = new TIDateTime(item);
		tidateTime.AddDays(num * lerp);
		return tidateTime;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x0007239C File Offset: 0x0007059C
	public static void Record(TIGameState state, string attribute, Func<float> GetValue, float resolutionInDays, bool sum, bool isDebugData)
	{
		if (!GameControl.loadcycle100 || (!TIHistoricalData.RecordDebugData && isDebugData))
		{
			return;
		}
		if (!TIHistoricalData.Singleton.Data.ContainsKey(state))
		{
			TIHistoricalData.Singleton.Data[state] = new Dictionary<string, List<KeyValuePair<TIDateTime, float>>>();
		}
		if (!TIHistoricalData.Singleton.Data[state].ContainsKey(attribute))
		{
			TIHistoricalData.Singleton.Data[state][attribute] = new List<KeyValuePair<TIDateTime, float>>();
		}
		List<KeyValuePair<TIDateTime, float>> list = TIHistoricalData.Singleton.Data[state][attribute];
		if (list.Count > 0)
		{
			KeyValuePair<TIDateTime, float> keyValuePair = list.Last<KeyValuePair<TIDateTime, float>>();
			if ((TITimeState.Now() - keyValuePair.Key).TotalDays < (double)resolutionInDays)
			{
				if (sum)
				{
					list[list.Count - 1] = new KeyValuePair<TIDateTime, float>(keyValuePair.Key, keyValuePair.Value + GetValue());
					TIHistoricalData.valueRangeCachedState = null;
				}
				return;
			}
		}
		list.Add(new KeyValuePair<TIDateTime, float>(TITimeState.Now(), GetValue()));
		TIHistoricalData.valueRangeCachedState = null;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000724AC File Offset: 0x000706AC
	public static void Record(TIGameState state, string attribute, float value, float resolutionInDays = 0f, bool isDebugData = true)
	{
		TIHistoricalData.Record(state, attribute, () => value, resolutionInDays, false, isDebugData);
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000724E0 File Offset: 0x000706E0
	public static void Record_Sum(TIGameState state, string attribute, float value, float resolutionInDays, bool isDebugData = true)
	{
		TIHistoricalData.Record(state, attribute, () => value, resolutionInDays, true, isDebugData);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00072514 File Offset: 0x00070714
	public static void Clear(TIGameState state, string attribute)
	{
		Dictionary<string, List<KeyValuePair<TIDateTime, float>>> dictionary;
		List<KeyValuePair<TIDateTime, float>> list;
		if (TIHistoricalData.Singleton.Data.TryGetValue(state, out dictionary) && dictionary.TryGetValue(attribute, out list))
		{
			list.Clear();
		}
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00072548 File Offset: 0x00070748
	public static float Sample(TIGameState state, string attribute, TIDateTime date)
	{
		Dictionary<string, List<KeyValuePair<TIDateTime, float>>> dictionary;
		List<KeyValuePair<TIDateTime, float>> list;
		if (!TIHistoricalData.Singleton.Data.TryGetValue(state, out dictionary) || !dictionary.TryGetValue(attribute, out list))
		{
			return 0f;
		}
		if (list.Count == 0)
		{
			return 0f;
		}
		if (list.Count == 1)
		{
			return list.First<KeyValuePair<TIDateTime, float>>().Value;
		}
		int num = list.BinarySearch(new KeyValuePair<TIDateTime, float>(date, 0f), new TIHistoricalData.DatumComparer());
		if (num > 0)
		{
			return list[num].Value;
		}
		int num2 = ~num - 1;
		int num3 = num2 + 1;
		if (num2 < 0)
		{
			return list[0].Value;
		}
		if (num2 == list.Count - 1)
		{
			return list[num2].Value;
		}
		TIDateTime key = list[num2].Key;
		TIDateTime key2 = list[num3].Key;
		float num4 = (float)(key - key2).Duration().TotalDays;
		return list[num2].Value * (float)(1.0 - (key - date).Duration().TotalDays / (double)num4) + list[num3].Value * (float)(1.0 - (key2 - date).Duration().TotalDays / (double)num4);
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x000726C1 File Offset: 0x000708C1
	public static float Sample(TIGameState state, string attribute, float lerp)
	{
		return TIHistoricalData.Sample(state, attribute, TIHistoricalData.GetLerpDate(state, attribute, lerp));
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x000726D4 File Offset: 0x000708D4
	public static float GuessNextReading(TIGameState state, string attribute, float windowSize_days, float windowSetback_days, int sampleCount, out bool windowWasTruncated, TIHistoricalData.EstimateType estimateType = TIHistoricalData.EstimateType.Standard)
	{
		ValueTuple<TIDateTime, TIDateTime> dateRange = TIHistoricalData.GetDateRange(state, attribute);
		TIDateTime dataStartDate = dateRange.Item1;
		TIDateTime dataEndDate = dateRange.Item2;
		windowWasTruncated = (dataEndDate - dataStartDate).TotalDays < (double)windowSize_days;
		float sampleLength_days = windowSize_days / (float)sampleCount;
		IEnumerable<ValueTuple<TIDateTime, float>> enumerable = from x in Enumerable.Range(0, sampleCount).Reverse<int>().Select<int, ValueTuple<TIDateTime, float>>(delegate(int index)
			{
				TIDateTime tidateTime = TITimeState.Now();
				tidateTime.AddDays(-(sampleLength_days * (float)index + windowSetback_days));
				float num = Mathf.Pow(1f - (float)index / ((float)sampleCount - 1f), 1.5f);
				return new ValueTuple<TIDateTime, float>(tidateTime, num);
			})
			where x.Item1 >= dataStartDate && x.Item1 <= dataEndDate
			select x;
		if (!enumerable.Any<ValueTuple<TIDateTime, float>>())
		{
			return 0f;
		}
		return enumerable.Sum<ValueTuple<TIDateTime, float>>(([TupleElementNames(new string[] { "Date", "Weight" })] ValueTuple<TIDateTime, float> pair) => TIHistoricalData.Sample(state, attribute, pair.Item1) * pair.Item2) / enumerable.Sum<ValueTuple<TIDateTime, float>>(([TupleElementNames(new string[] { "Date", "Weight" })] ValueTuple<TIDateTime, float> x) => x.Item2);
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x000727D8 File Offset: 0x000709D8
	public static void ExportFactionCSV(HashSet<string> allowedAttributes = null)
	{
		string text = Path.Combine(CreateSaveFileScrollList.GetSaveFolderPath(), "HistoricalData.csv");
		StreamWriter streamWriter = new StreamWriter(text);
		string text2 = "faction_name,attribute,sample,value";
		streamWriter.WriteLine(text2);
		foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
		{
			foreach (string text3 in TIHistoricalData.GetAttributes(tifactionState))
			{
				if (allowedAttributes == null || allowedAttributes.Contains(text3))
				{
					int num = 0;
					for (float num2 = 0f; num2 <= 1f; num2 += 0.1f)
					{
						string text4 = string.Format("{0},{1},{2},{3}", new object[]
						{
							tifactionState.displayName,
							text3,
							num++,
							TIHistoricalData.Sample(tifactionState, text3, num2)
						});
						streamWriter.WriteLine(text4);
					}
				}
			}
		}
		streamWriter.Close();
		Log.Debug("Created historical data save named " + text, Array.Empty<object>());
	}

	// Token: 0x04001469 RID: 5225
	[fsProperty]
	private Dictionary<TIGameState, Dictionary<string, List<KeyValuePair<TIDateTime, float>>>> Data = new Dictionary<TIGameState, Dictionary<string, List<KeyValuePair<TIDateTime, float>>>>();

	// Token: 0x0400146A RID: 5226
	private static TIHistoricalData singleton;

	// Token: 0x0400146B RID: 5227
	public static bool RecordDebugData;

	// Token: 0x0400146C RID: 5228
	private static ValueTuple<float, float> cachedValueRange;

	// Token: 0x0400146D RID: 5229
	private static TIGameState valueRangeCachedState;

	// Token: 0x0400146E RID: 5230
	private static string valueRangeCachedAttribute;

	// Token: 0x0400146F RID: 5231
	private static bool cachedValueRangeIsTight;

	// Token: 0x02000C25 RID: 3109
	private class DatumComparer : IComparer<KeyValuePair<TIDateTime, float>>
	{
		// Token: 0x06006B67 RID: 27495 RVA: 0x002FA244 File Offset: 0x002F8444
		public int Compare(KeyValuePair<TIDateTime, float> x, KeyValuePair<TIDateTime, float> y)
		{
			return x.Key.CompareTo(y.Key);
		}
	}

	// Token: 0x02000C26 RID: 3110
	public enum EstimateType
	{
		// Token: 0x04004CF6 RID: 19702
		Standard,
		// Token: 0x04004CF7 RID: 19703
		Low,
		// Token: 0x04004CF8 RID: 19704
		High
	}
}
