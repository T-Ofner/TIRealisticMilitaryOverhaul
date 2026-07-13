using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System
{
	// Token: 0x020001EB RID: 491
	[ComVisible(true)]
	[Serializable]
	public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version>
	{
		// Token: 0x06001684 RID: 5764 RVA: 0x000599E4 File Offset: 0x00057BE4
		public Version(int major, int minor, int build, int revision)
		{
			if (major < 0)
			{
				throw new ArgumentOutOfRangeException("major", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (minor < 0)
			{
				throw new ArgumentOutOfRangeException("minor", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (build < 0)
			{
				throw new ArgumentOutOfRangeException("build", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (revision < 0)
			{
				throw new ArgumentOutOfRangeException("revision", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			this._Major = major;
			this._Minor = minor;
			this._Build = build;
			this._Revision = revision;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00059A88 File Offset: 0x00057C88
		public Version(int major, int minor, int build)
		{
			if (major < 0)
			{
				throw new ArgumentOutOfRangeException("major", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (minor < 0)
			{
				throw new ArgumentOutOfRangeException("minor", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (build < 0)
			{
				throw new ArgumentOutOfRangeException("build", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			this._Major = major;
			this._Minor = minor;
			this._Build = build;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00059B0C File Offset: 0x00057D0C
		public Version(int major, int minor)
		{
			if (major < 0)
			{
				throw new ArgumentOutOfRangeException("major", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			if (minor < 0)
			{
				throw new ArgumentOutOfRangeException("minor", Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
			}
			this._Major = major;
			this._Minor = minor;
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00059B70 File Offset: 0x00057D70
		public Version(string version)
		{
			Version version2 = Version.Parse(version);
			this._Major = version2.Major;
			this._Minor = version2.Minor;
			this._Build = version2.Build;
			this._Revision = version2.Revision;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00059BC8 File Offset: 0x00057DC8
		public Version()
		{
			this._Major = 0;
			this._Minor = 0;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x00059BEC File Offset: 0x00057DEC
		public int Major
		{
			get
			{
				return this._Major;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x00059BF4 File Offset: 0x00057DF4
		public int Minor
		{
			get
			{
				return this._Minor;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x00059BFC File Offset: 0x00057DFC
		public int Build
		{
			get
			{
				return this._Build;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x00059C04 File Offset: 0x00057E04
		public int Revision
		{
			get
			{
				return this._Revision;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x00059C0C File Offset: 0x00057E0C
		public short MajorRevision
		{
			get
			{
				return (short)(this._Revision >> 16);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x00059C18 File Offset: 0x00057E18
		public short MinorRevision
		{
			get
			{
				return (short)(this._Revision & 65535);
			}
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00059C27 File Offset: 0x00057E27
		public object Clone()
		{
			return new Version
			{
				_Major = this._Major,
				_Minor = this._Minor,
				_Build = this._Build,
				_Revision = this._Revision
			};
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00059C60 File Offset: 0x00057E60
		public int CompareTo(object version)
		{
			if (version == null)
			{
				return 1;
			}
			Version version2 = version as Version;
			if (version2 == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Version."));
			}
			if (this._Major != version2._Major)
			{
				if (this._Major > version2._Major)
				{
					return 1;
				}
				return -1;
			}
			else if (this._Minor != version2._Minor)
			{
				if (this._Minor > version2._Minor)
				{
					return 1;
				}
				return -1;
			}
			else if (this._Build != version2._Build)
			{
				if (this._Build > version2._Build)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (this._Revision == version2._Revision)
				{
					return 0;
				}
				if (this._Revision > version2._Revision)
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00059D14 File Offset: 0x00057F14
		public int CompareTo(Version value)
		{
			if (value == null)
			{
				return 1;
			}
			if (this._Major != value._Major)
			{
				if (this._Major > value._Major)
				{
					return 1;
				}
				return -1;
			}
			else if (this._Minor != value._Minor)
			{
				if (this._Minor > value._Minor)
				{
					return 1;
				}
				return -1;
			}
			else if (this._Build != value._Build)
			{
				if (this._Build > value._Build)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (this._Revision == value._Revision)
				{
					return 0;
				}
				if (this._Revision > value._Revision)
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00059DB0 File Offset: 0x00057FB0
		public override bool Equals(object obj)
		{
			Version version = obj as Version;
			return !(version == null) && this._Major == version._Major && this._Minor == version._Minor && this._Build == version._Build && this._Revision == version._Revision;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00059E0C File Offset: 0x0005800C
		public bool Equals(Version obj)
		{
			return !(obj == null) && this._Major == obj._Major && this._Minor == obj._Minor && this._Build == obj._Build && this._Revision == obj._Revision;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00059E5F File Offset: 0x0005805F
		public override int GetHashCode()
		{
			return 0 | ((this._Major & 15) << 28) | ((this._Minor & 255) << 20) | ((this._Build & 255) << 12) | (this._Revision & 4095);
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00059E9C File Offset: 0x0005809C
		public override string ToString()
		{
			if (this._Build == -1)
			{
				return this.ToString(2);
			}
			if (this._Revision == -1)
			{
				return this.ToString(3);
			}
			return this.ToString(4);
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00059EC8 File Offset: 0x000580C8
		public string ToString(int fieldCount)
		{
			switch (fieldCount)
			{
			case 0:
				return string.Empty;
			case 1:
				return this._Major.ToString();
			case 2:
			{
				StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
				Version.AppendPositiveNumber(this._Major, stringBuilder);
				stringBuilder.Append('.');
				Version.AppendPositiveNumber(this._Minor, stringBuilder);
				return StringBuilderCache.GetStringAndRelease(stringBuilder);
			}
			default:
				if (this._Build == -1)
				{
					throw new ArgumentException(Environment.GetResourceString("Argument must be between {0} and {1}.", new object[] { "0", "2" }), "fieldCount");
				}
				if (fieldCount == 3)
				{
					StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
					Version.AppendPositiveNumber(this._Major, stringBuilder);
					stringBuilder.Append('.');
					Version.AppendPositiveNumber(this._Minor, stringBuilder);
					stringBuilder.Append('.');
					Version.AppendPositiveNumber(this._Build, stringBuilder);
					return StringBuilderCache.GetStringAndRelease(stringBuilder);
				}
				if (this._Revision == -1)
				{
					throw new ArgumentException(Environment.GetResourceString("Argument must be between {0} and {1}.", new object[] { "0", "3" }), "fieldCount");
				}
				if (fieldCount == 4)
				{
					StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
					Version.AppendPositiveNumber(this._Major, stringBuilder);
					stringBuilder.Append('.');
					Version.AppendPositiveNumber(this._Minor, stringBuilder);
					stringBuilder.Append('.');
					Version.AppendPositiveNumber(this._Build, stringBuilder);
					stringBuilder.Append('.');
					Version.AppendPositiveNumber(this._Revision, stringBuilder);
					return StringBuilderCache.GetStringAndRelease(stringBuilder);
				}
				throw new ArgumentException(Environment.GetResourceString("Argument must be between {0} and {1}.", new object[] { "0", "4" }), "fieldCount");
			}
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x0005A064 File Offset: 0x00058264
		private static void AppendPositiveNumber(int num, StringBuilder sb)
		{
			int length = sb.Length;
			do
			{
				int num2 = num % 10;
				num /= 10;
				sb.Insert(length, (char)(48 + num2));
			}
			while (num > 0);
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x0005A094 File Offset: 0x00058294
		public static Version Parse(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			Version.VersionResult versionResult = default(Version.VersionResult);
			versionResult.Init("input", true);
			if (!Version.TryParseVersion(input, ref versionResult))
			{
				throw versionResult.GetVersionParseException();
			}
			return versionResult.m_parsedVersion;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x0005A0DC File Offset: 0x000582DC
		public static bool TryParse(string input, out Version result)
		{
			Version.VersionResult versionResult = default(Version.VersionResult);
			versionResult.Init("input", false);
			bool flag = Version.TryParseVersion(input, ref versionResult);
			result = versionResult.m_parsedVersion;
			return flag;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0005A110 File Offset: 0x00058310
		private static bool TryParseVersion(string version, ref Version.VersionResult result)
		{
			if (version == null)
			{
				result.SetFailure(Version.ParseFailureKind.ArgumentNullException);
				return false;
			}
			string[] array = version.Split(Version.SeparatorsArray);
			int num = array.Length;
			if (num < 2 || num > 4)
			{
				result.SetFailure(Version.ParseFailureKind.ArgumentException);
				return false;
			}
			int num2;
			if (!Version.TryParseComponent(array[0], "version", ref result, out num2))
			{
				return false;
			}
			int num3;
			if (!Version.TryParseComponent(array[1], "version", ref result, out num3))
			{
				return false;
			}
			num -= 2;
			if (num > 0)
			{
				int num4;
				if (!Version.TryParseComponent(array[2], "build", ref result, out num4))
				{
					return false;
				}
				num--;
				if (num > 0)
				{
					int num5;
					if (!Version.TryParseComponent(array[3], "revision", ref result, out num5))
					{
						return false;
					}
					result.m_parsedVersion = new Version(num2, num3, num4, num5);
				}
				else
				{
					result.m_parsedVersion = new Version(num2, num3, num4);
				}
			}
			else
			{
				result.m_parsedVersion = new Version(num2, num3);
			}
			return true;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0005A1E8 File Offset: 0x000583E8
		private static bool TryParseComponent(string component, string componentName, ref Version.VersionResult result, out int parsedComponent)
		{
			if (!int.TryParse(component, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedComponent))
			{
				result.SetFailure(Version.ParseFailureKind.FormatException, component);
				return false;
			}
			if (parsedComponent < 0)
			{
				result.SetFailure(Version.ParseFailureKind.ArgumentOutOfRangeException, componentName);
				return false;
			}
			return true;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0005A213 File Offset: 0x00058413
		public static bool operator ==(Version v1, Version v2)
		{
			if (v1 == null)
			{
				return v2 == null;
			}
			return v1.Equals(v2);
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0005A224 File Offset: 0x00058424
		public static bool operator !=(Version v1, Version v2)
		{
			return !(v1 == v2);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0005A230 File Offset: 0x00058430
		public static bool operator <(Version v1, Version v2)
		{
			if (v1 == null)
			{
				throw new ArgumentNullException("v1");
			}
			return v1.CompareTo(v2) < 0;
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0005A24A File Offset: 0x0005844A
		public static bool operator <=(Version v1, Version v2)
		{
			if (v1 == null)
			{
				throw new ArgumentNullException("v1");
			}
			return v1.CompareTo(v2) <= 0;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0005A267 File Offset: 0x00058467
		public static bool operator >(Version v1, Version v2)
		{
			return v2 < v1;
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0005A270 File Offset: 0x00058470
		public static bool operator >=(Version v1, Version v2)
		{
			return v2 <= v1;
		}

		// Token: 0x04000BDC RID: 3036
		private int _Major;

		// Token: 0x04000BDD RID: 3037
		private int _Minor;

		// Token: 0x04000BDE RID: 3038
		private int _Build = -1;

		// Token: 0x04000BDF RID: 3039
		private int _Revision = -1;

		// Token: 0x04000BE0 RID: 3040
		private static readonly char[] SeparatorsArray = new char[] { '.' };

		// Token: 0x04000BE1 RID: 3041
		private const int ZERO_CHAR_VALUE = 48;

		// Token: 0x020001EC RID: 492
		internal enum ParseFailureKind
		{
			// Token: 0x04000BE3 RID: 3043
			ArgumentNullException,
			// Token: 0x04000BE4 RID: 3044
			ArgumentException,
			// Token: 0x04000BE5 RID: 3045
			ArgumentOutOfRangeException,
			// Token: 0x04000BE6 RID: 3046
			FormatException
		}

		// Token: 0x020001ED RID: 493
		internal struct VersionResult
		{
			// Token: 0x060016A3 RID: 5795 RVA: 0x0005A28B File Offset: 0x0005848B
			internal void Init(string argumentName, bool canThrow)
			{
				this.m_canThrow = canThrow;
				this.m_argumentName = argumentName;
			}

			// Token: 0x060016A4 RID: 5796 RVA: 0x0005A29B File Offset: 0x0005849B
			internal void SetFailure(Version.ParseFailureKind failure)
			{
				this.SetFailure(failure, string.Empty);
			}

			// Token: 0x060016A5 RID: 5797 RVA: 0x0005A2A9 File Offset: 0x000584A9
			internal void SetFailure(Version.ParseFailureKind failure, string argument)
			{
				this.m_failure = failure;
				this.m_exceptionArgument = argument;
				if (this.m_canThrow)
				{
					throw this.GetVersionParseException();
				}
			}

			// Token: 0x060016A6 RID: 5798 RVA: 0x0005A2C8 File Offset: 0x000584C8
			internal Exception GetVersionParseException()
			{
				switch (this.m_failure)
				{
				case Version.ParseFailureKind.ArgumentNullException:
					return new ArgumentNullException(this.m_argumentName);
				case Version.ParseFailureKind.ArgumentException:
					return new ArgumentException(Environment.GetResourceString("Version string portion was too short or too long."));
				case Version.ParseFailureKind.ArgumentOutOfRangeException:
					return new ArgumentOutOfRangeException(this.m_exceptionArgument, Environment.GetResourceString("Version's parameters must be greater than or equal to zero."));
				case Version.ParseFailureKind.FormatException:
					try
					{
						int.Parse(this.m_exceptionArgument, CultureInfo.InvariantCulture);
					}
					catch (FormatException ex)
					{
						return ex;
					}
					catch (OverflowException ex)
					{
						return ex;
					}
					return new FormatException(Environment.GetResourceString("Input string was not in a correct format."));
				default:
					return new ArgumentException(Environment.GetResourceString("Version string portion was too short or too long."));
				}
			}

			// Token: 0x04000BE7 RID: 3047
			internal Version m_parsedVersion;

			// Token: 0x04000BE8 RID: 3048
			internal Version.ParseFailureKind m_failure;

			// Token: 0x04000BE9 RID: 3049
			internal string m_exceptionArgument;

			// Token: 0x04000BEA RID: 3050
			internal string m_argumentName;

			// Token: 0x04000BEB RID: 3051
			internal bool m_canThrow;
		}
	}
}
