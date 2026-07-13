using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace FullSerializer
{
	// Token: 0x0200045D RID: 1117
	public sealed class fsData
	{
		// Token: 0x0600177F RID: 6015 RVA: 0x0007A519 File Offset: 0x00078719
		public fsData()
		{
			this._value = null;
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0007A528 File Offset: 0x00078728
		public fsData(bool boolean)
		{
			this._value = boolean;
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0007A53C File Offset: 0x0007873C
		public fsData(double f)
		{
			this._value = f;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0007A550 File Offset: 0x00078750
		public fsData(long i)
		{
			this._value = i;
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0007A564 File Offset: 0x00078764
		public fsData(string str)
		{
			this._value = str;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0007A573 File Offset: 0x00078773
		public fsData(Dictionary<string, fsData> dict)
		{
			this._value = dict;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x0007A582 File Offset: 0x00078782
		public fsData(List<fsData> list)
		{
			this._value = list;
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0007A591 File Offset: 0x00078791
		public static fsData CreateDictionary()
		{
			return new fsData(new Dictionary<string, fsData>(fsGlobalConfig.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase));
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x0007A5B0 File Offset: 0x000787B0
		public static fsData CreateList()
		{
			return new fsData(new List<fsData>());
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0007A5BC File Offset: 0x000787BC
		public static fsData CreateList(int capacity)
		{
			return new fsData(new List<fsData>(capacity));
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0007A5C9 File Offset: 0x000787C9
		internal void BecomeDictionary()
		{
			this._value = new Dictionary<string, fsData>();
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0007A5D6 File Offset: 0x000787D6
		internal fsData Clone()
		{
			return new fsData
			{
				_value = this._value
			};
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x0007A5EC File Offset: 0x000787EC
		public fsDataType Type
		{
			get
			{
				if (this._value == null)
				{
					return fsDataType.Null;
				}
				if (this._value is double)
				{
					return fsDataType.Double;
				}
				if (this._value is long)
				{
					return fsDataType.Int64;
				}
				if (this._value is bool)
				{
					return fsDataType.Boolean;
				}
				if (this._value is string)
				{
					return fsDataType.String;
				}
				if (this._value is Dictionary<string, fsData>)
				{
					return fsDataType.Object;
				}
				if (this._value is List<fsData>)
				{
					return fsDataType.Array;
				}
				throw new InvalidOperationException("unknown JSON data type");
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x0007A667 File Offset: 0x00078867
		public bool IsNull
		{
			get
			{
				return this._value == null;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x0007A672 File Offset: 0x00078872
		public bool IsDouble
		{
			get
			{
				return this._value is double;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600178E RID: 6030 RVA: 0x0007A682 File Offset: 0x00078882
		public bool IsInt64
		{
			get
			{
				return this._value is long;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x0007A692 File Offset: 0x00078892
		public bool IsBool
		{
			get
			{
				return this._value is bool;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x0007A6A2 File Offset: 0x000788A2
		public bool IsString
		{
			get
			{
				return this._value is string;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x0007A6B2 File Offset: 0x000788B2
		public bool IsDictionary
		{
			get
			{
				return this._value is Dictionary<string, fsData>;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x0007A6C2 File Offset: 0x000788C2
		public bool IsList
		{
			get
			{
				return this._value is List<fsData>;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x0007A6D2 File Offset: 0x000788D2
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public double AsDouble
		{
			get
			{
				return this.Cast<double>();
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x0007A6DA File Offset: 0x000788DA
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public long AsInt64
		{
			get
			{
				return this.Cast<long>();
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x0007A6E2 File Offset: 0x000788E2
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool AsBool
		{
			get
			{
				return this.Cast<bool>();
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x0007A6EA File Offset: 0x000788EA
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public string AsString
		{
			get
			{
				return this.Cast<string>();
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x0007A6F2 File Offset: 0x000788F2
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public Dictionary<string, fsData> AsDictionary
		{
			get
			{
				return this.Cast<Dictionary<string, fsData>>();
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x0007A6FA File Offset: 0x000788FA
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public List<fsData> AsList
		{
			get
			{
				return this.Cast<List<fsData>>();
			}
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0007A704 File Offset: 0x00078904
		private T Cast<T>()
		{
			if (this._value is T)
			{
				return (T)((object)this._value);
			}
			string[] array = new string[6];
			array[0] = "Unable to cast <";
			array[1] = ((this != null) ? this.ToString() : null);
			array[2] = "> (with type = ";
			int num = 3;
			Type type = this._value.GetType();
			array[num] = ((type != null) ? type.ToString() : null);
			array[4] = ") to type ";
			int num2 = 5;
			Type typeFromHandle = typeof(T);
			array[num2] = ((typeFromHandle != null) ? typeFromHandle.ToString() : null);
			throw new InvalidCastException(string.Concat(array));
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0007A795 File Offset: 0x00078995
		public override string ToString()
		{
			return fsJsonPrinter.CompressedJson(this);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0007A79D File Offset: 0x0007899D
		public override bool Equals(object obj)
		{
			return this.Equals(obj as fsData);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0007A7AC File Offset: 0x000789AC
		public bool Equals(fsData other)
		{
			if (other == null || this.Type != other.Type)
			{
				return false;
			}
			switch (this.Type)
			{
			case fsDataType.Array:
			{
				List<fsData> asList = this.AsList;
				List<fsData> asList2 = other.AsList;
				if (asList.Count != asList2.Count)
				{
					return false;
				}
				for (int i = 0; i < asList.Count; i++)
				{
					if (!asList[i].Equals(asList2[i]))
					{
						return false;
					}
				}
				return true;
			}
			case fsDataType.Object:
			{
				Dictionary<string, fsData> asDictionary = this.AsDictionary;
				Dictionary<string, fsData> asDictionary2 = other.AsDictionary;
				if (asDictionary.Count != asDictionary2.Count)
				{
					return false;
				}
				foreach (string text in asDictionary.Keys)
				{
					if (!asDictionary2.ContainsKey(text))
					{
						return false;
					}
					if (!asDictionary[text].Equals(asDictionary2[text]))
					{
						return false;
					}
				}
				return true;
			}
			case fsDataType.Double:
				return this.AsDouble == other.AsDouble || Math.Abs(this.AsDouble - other.AsDouble) < double.Epsilon;
			case fsDataType.Int64:
				return this.AsInt64 == other.AsInt64;
			case fsDataType.Boolean:
				return this.AsBool == other.AsBool;
			case fsDataType.String:
				return this.AsString == other.AsString;
			case fsDataType.Null:
				return true;
			default:
				throw new Exception("Unknown data type");
			}
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0007A94C File Offset: 0x00078B4C
		public static bool operator ==(fsData a, fsData b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.IsDouble && b.IsDouble)
			{
				return Math.Abs(a.AsDouble - b.AsDouble) < double.Epsilon;
			}
			return a.Equals(b);
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0007A99C File Offset: 0x00078B9C
		public static bool operator !=(fsData a, fsData b)
		{
			return !(a == b);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0007A9A8 File Offset: 0x00078BA8
		public override int GetHashCode()
		{
			return this._value.GetHashCode();
		}

		// Token: 0x04001579 RID: 5497
		private object _value;

		// Token: 0x0400157A RID: 5498
		public static readonly fsData True = new fsData(true);

		// Token: 0x0400157B RID: 5499
		public static readonly fsData False = new fsData(false);

		// Token: 0x0400157C RID: 5500
		public static readonly fsData Null = new fsData();
	}
}
