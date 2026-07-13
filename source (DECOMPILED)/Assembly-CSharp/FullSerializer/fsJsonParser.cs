using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FullSerializer
{
	// Token: 0x02000464 RID: 1124
	public class fsJsonParser
	{
		// Token: 0x060017B0 RID: 6064 RVA: 0x0007AB04 File Offset: 0x00078D04
		private fsResult MakeFailure(string message)
		{
			int num = Math.Max(0, this._start - 20);
			int num2 = Math.Min(50, this._input.Length - num);
			return fsResult.Fail(string.Concat(new string[]
			{
				"Error while parsing: ",
				message,
				"; context = <",
				this._input.Substring(num, num2),
				">"
			}));
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0007AB72 File Offset: 0x00078D72
		private bool TryMoveNext()
		{
			if (this._start < this._input.Length)
			{
				this._start++;
				return true;
			}
			return false;
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0007AB98 File Offset: 0x00078D98
		private bool HasValue()
		{
			return this.HasValue(0);
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0007ABA1 File Offset: 0x00078DA1
		private bool HasValue(int offset)
		{
			return this._start + offset >= 0 && this._start + offset < this._input.Length;
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0007ABC5 File Offset: 0x00078DC5
		private char Character()
		{
			return this.Character(0);
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0007ABCE File Offset: 0x00078DCE
		private char Character(int offset)
		{
			return this._input[this._start + offset];
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0007ABE4 File Offset: 0x00078DE4
		private void SkipSpace()
		{
			while (this.HasValue())
			{
				if (char.IsWhiteSpace(this.Character()))
				{
					this.TryMoveNext();
				}
				else
				{
					if (!this.HasValue(1) || this.Character(0) != '/')
					{
						break;
					}
					if (this.Character(1) == '/')
					{
						while (this.HasValue())
						{
							if (Environment.NewLine.Contains(this.Character().ToString() ?? ""))
							{
								break;
							}
							this.TryMoveNext();
						}
					}
					else if (this.Character(1) == '*')
					{
						this.TryMoveNext();
						this.TryMoveNext();
						while (this.HasValue(1))
						{
							if (this.Character(0) == '*' && this.Character(1) == '/')
							{
								this.TryMoveNext();
								this.TryMoveNext();
								this.TryMoveNext();
								break;
							}
							this.TryMoveNext();
						}
					}
				}
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0007ACCD File Offset: 0x00078ECD
		private bool IsHex(char c)
		{
			return (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x0007ACF4 File Offset: 0x00078EF4
		private uint ParseSingleChar(char c1, uint multipliyer)
		{
			uint num = 0U;
			if (c1 >= '0' && c1 <= '9')
			{
				num = (uint)(c1 - '0') * multipliyer;
			}
			else if (c1 >= 'A' && c1 <= 'F')
			{
				num = (uint)(c1 - 'A' + '\n') * multipliyer;
			}
			else if (c1 >= 'a' && c1 <= 'f')
			{
				num = (uint)(c1 - 'a' + '\n') * multipliyer;
			}
			return num;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0007AD44 File Offset: 0x00078F44
		private uint ParseUnicode(char c1, char c2, char c3, char c4)
		{
			uint num = this.ParseSingleChar(c1, 4096U);
			uint num2 = this.ParseSingleChar(c2, 256U);
			uint num3 = this.ParseSingleChar(c3, 16U);
			uint num4 = this.ParseSingleChar(c4, 1U);
			return num + num2 + num3 + num4;
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0007AD84 File Offset: 0x00078F84
		private fsResult TryUnescapeChar(out char escaped)
		{
			this.TryMoveNext();
			if (!this.HasValue())
			{
				escaped = ' ';
				return this.MakeFailure("Unexpected end of input after \\");
			}
			char c = this.Character();
			if (c <= '\\')
			{
				if (c <= '/')
				{
					if (c == '"')
					{
						this.TryMoveNext();
						escaped = '"';
						return fsResult.Success;
					}
					if (c == '/')
					{
						this.TryMoveNext();
						escaped = '/';
						return fsResult.Success;
					}
				}
				else
				{
					if (c == '0')
					{
						this.TryMoveNext();
						escaped = '\0';
						return fsResult.Success;
					}
					if (c == '\\')
					{
						this.TryMoveNext();
						escaped = '\\';
						return fsResult.Success;
					}
				}
			}
			else if (c <= 'b')
			{
				if (c == 'a')
				{
					this.TryMoveNext();
					escaped = '\a';
					return fsResult.Success;
				}
				if (c == 'b')
				{
					this.TryMoveNext();
					escaped = '\b';
					return fsResult.Success;
				}
			}
			else
			{
				if (c == 'f')
				{
					this.TryMoveNext();
					escaped = '\f';
					return fsResult.Success;
				}
				if (c == 'n')
				{
					this.TryMoveNext();
					escaped = '\n';
					return fsResult.Success;
				}
				switch (c)
				{
				case 'r':
					this.TryMoveNext();
					escaped = '\r';
					return fsResult.Success;
				case 't':
					this.TryMoveNext();
					escaped = '\t';
					return fsResult.Success;
				case 'u':
					this.TryMoveNext();
					if (this.IsHex(this.Character(0)) && this.IsHex(this.Character(1)) && this.IsHex(this.Character(2)) && this.IsHex(this.Character(3)))
					{
						uint num = this.ParseUnicode(this.Character(0), this.Character(1), this.Character(2), this.Character(3));
						this.TryMoveNext();
						this.TryMoveNext();
						this.TryMoveNext();
						this.TryMoveNext();
						escaped = (char)num;
						return fsResult.Success;
					}
					escaped = '\0';
					return this.MakeFailure(string.Format("invalid escape sequence '\\u{0}{1}{2}{3}'\n", new object[]
					{
						this.Character(0),
						this.Character(1),
						this.Character(2),
						this.Character(3)
					}));
				}
			}
			escaped = '\0';
			return this.MakeFailure(string.Format("Invalid escape sequence \\{0}", this.Character()));
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0007AFC8 File Offset: 0x000791C8
		private fsResult TryParseExact(string content)
		{
			for (int i = 0; i < content.Length; i++)
			{
				if (this.Character() != content[i])
				{
					return this.MakeFailure("Expected " + content[i].ToString());
				}
				if (!this.TryMoveNext())
				{
					return this.MakeFailure("Unexpected end of content when parsing " + content);
				}
			}
			return fsResult.Success;
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0007B034 File Offset: 0x00079234
		private fsResult TryParseTrue(out fsData data)
		{
			fsResult fsResult = this.TryParseExact("true");
			if (fsResult.Succeeded)
			{
				data = new fsData(true);
				return fsResult.Success;
			}
			data = null;
			return fsResult;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0007B068 File Offset: 0x00079268
		private fsResult TryParseFalse(out fsData data)
		{
			fsResult fsResult = this.TryParseExact("false");
			if (fsResult.Succeeded)
			{
				data = new fsData(false);
				return fsResult.Success;
			}
			data = null;
			return fsResult;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0007B09C File Offset: 0x0007929C
		private fsResult TryParseNull(out fsData data)
		{
			fsResult fsResult = this.TryParseExact("null");
			if (fsResult.Succeeded)
			{
				data = new fsData();
				return fsResult.Success;
			}
			data = null;
			return fsResult;
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0007B0CF File Offset: 0x000792CF
		private bool IsSeparator(char c)
		{
			return char.IsWhiteSpace(c) || c == ',' || c == '}' || c == ']';
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0007B0EC File Offset: 0x000792EC
		private fsResult TryParseNumber(out fsData data)
		{
			int start = this._start;
			while (this.TryMoveNext() && this.HasValue() && !this.IsSeparator(this.Character()))
			{
			}
			string text = this._input.Substring(start, this._start - start);
			bool flag = false;
			double num;
			if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out num) && num > 9.223372036854776E+18)
			{
				flag = true;
			}
			if (text.Contains(".") || text.Contains("e") || text.Contains("E") || text == "Infinity" || text == "-Infinity" || text == "NaN" || flag)
			{
				if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
				{
					data = null;
					return this.MakeFailure("Bad double format with " + text);
				}
				data = new fsData(num);
				return fsResult.Success;
			}
			else
			{
				long num2;
				if (!long.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out num2))
				{
					data = null;
					return this.MakeFailure("Bad Int64 format with " + text);
				}
				data = new fsData(num2);
				return fsResult.Success;
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0007B218 File Offset: 0x00079418
		private fsResult TryParseString(out string str)
		{
			this._cachedStringBuilder.Length = 0;
			if (this.Character() != '"' || !this.TryMoveNext())
			{
				str = string.Empty;
				return this.MakeFailure("Expected initial \" when parsing a string");
			}
			while (this.HasValue() && this.Character() != '"')
			{
				char c = this.Character();
				if (c == '\\')
				{
					char c2;
					fsResult fsResult = this.TryUnescapeChar(out c2);
					if (fsResult.Failed)
					{
						str = string.Empty;
						return fsResult;
					}
					this._cachedStringBuilder.Append(c2);
				}
				else
				{
					this._cachedStringBuilder.Append(c);
					if (!this.TryMoveNext())
					{
						str = string.Empty;
						return this.MakeFailure("Unexpected end of input when reading a string");
					}
				}
			}
			if (!this.HasValue() || this.Character() != '"' || !this.TryMoveNext())
			{
				str = string.Empty;
				return this.MakeFailure("No closing \" when parsing a string");
			}
			str = this._cachedStringBuilder.ToString();
			return fsResult.Success;
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0007B308 File Offset: 0x00079508
		private fsResult TryParseArray(out fsData arr)
		{
			if (this.Character() != '[')
			{
				arr = null;
				return this.MakeFailure("Expected initial [ when parsing an array");
			}
			if (!this.TryMoveNext())
			{
				arr = null;
				return this.MakeFailure("Unexpected end of input when parsing an array");
			}
			this.SkipSpace();
			List<fsData> list = new List<fsData>();
			while (this.HasValue() && this.Character() != ']')
			{
				fsData fsData;
				fsResult fsResult = this.RunParse(out fsData);
				if (fsResult.Failed)
				{
					arr = null;
					return fsResult;
				}
				list.Add(fsData);
				this.SkipSpace();
				if (this.HasValue() && this.Character() == ',')
				{
					if (!this.TryMoveNext())
					{
						break;
					}
					this.SkipSpace();
				}
			}
			if (!this.HasValue() || this.Character() != ']' || !this.TryMoveNext())
			{
				arr = null;
				return this.MakeFailure("No closing ] for array");
			}
			arr = new fsData(list);
			return fsResult.Success;
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0007B3E0 File Offset: 0x000795E0
		private fsResult TryParseObject(out fsData obj)
		{
			if (this.Character() != '{')
			{
				obj = null;
				return this.MakeFailure("Expected initial { when parsing an object");
			}
			if (!this.TryMoveNext())
			{
				obj = null;
				return this.MakeFailure("Unexpected end of input when parsing an object");
			}
			this.SkipSpace();
			Dictionary<string, fsData> dictionary = new Dictionary<string, fsData>(fsGlobalConfig.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
			while (this.HasValue() && this.Character() != '}')
			{
				this.SkipSpace();
				string text;
				fsResult fsResult = this.TryParseString(out text);
				if (fsResult.Failed)
				{
					obj = null;
					return fsResult;
				}
				this.SkipSpace();
				if (!this.HasValue() || this.Character() != ':' || !this.TryMoveNext())
				{
					obj = null;
					return this.MakeFailure("Expected : after key \"" + text + "\"");
				}
				this.SkipSpace();
				fsData fsData;
				fsResult = this.RunParse(out fsData);
				if (fsResult.Failed)
				{
					obj = null;
					return fsResult;
				}
				dictionary.Add(text, fsData);
				this.SkipSpace();
				if (this.HasValue() && this.Character() == ',')
				{
					if (!this.TryMoveNext())
					{
						break;
					}
					this.SkipSpace();
				}
			}
			if (!this.HasValue() || this.Character() != '}' || !this.TryMoveNext())
			{
				obj = null;
				return this.MakeFailure("No closing } for object");
			}
			obj = new fsData(dictionary);
			return fsResult.Success;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0007B530 File Offset: 0x00079730
		private fsResult RunParse(out fsData data)
		{
			this.SkipSpace();
			if (!this.HasValue())
			{
				data = null;
				return this.MakeFailure("Unexpected end of input");
			}
			char c = this.Character();
			if (c <= '[')
			{
				if (c <= 'I')
				{
					switch (c)
					{
					case '"':
					{
						string text;
						fsResult fsResult = this.TryParseString(out text);
						if (fsResult.Failed)
						{
							data = null;
							return fsResult;
						}
						data = new fsData(text);
						return fsResult.Success;
					}
					case '#':
					case '$':
					case '%':
					case '&':
					case '\'':
					case '(':
					case ')':
					case '*':
					case ',':
					case '/':
						goto IL_011F;
					case '+':
					case '-':
					case '.':
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						break;
					default:
						if (c != 'I')
						{
							goto IL_011F;
						}
						break;
					}
				}
				else if (c != 'N')
				{
					if (c != '[')
					{
						goto IL_011F;
					}
					return this.TryParseArray(out data);
				}
				return this.TryParseNumber(out data);
			}
			if (c <= 'n')
			{
				if (c == 'f')
				{
					return this.TryParseFalse(out data);
				}
				if (c == 'n')
				{
					return this.TryParseNull(out data);
				}
			}
			else
			{
				if (c == 't')
				{
					return this.TryParseTrue(out data);
				}
				if (c == '{')
				{
					return this.TryParseObject(out data);
				}
			}
			IL_011F:
			data = null;
			return this.MakeFailure("unable to parse; invalid token \"" + this.Character().ToString() + "\"");
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0007B682 File Offset: 0x00079882
		public static fsResult Parse(string input, out fsData data)
		{
			if (string.IsNullOrEmpty(input))
			{
				data = null;
				return fsResult.Fail("No input");
			}
			return new fsJsonParser(input).RunParse(out data);
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0007B6A8 File Offset: 0x000798A8
		public static fsData Parse(string input)
		{
			fsData fsData;
			fsJsonParser.Parse(input, out fsData).AssertSuccess();
			return fsData;
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0007B6C7 File Offset: 0x000798C7
		private fsJsonParser(string input)
		{
			this._input = input;
			this._start = 0;
		}

		// Token: 0x0400157D RID: 5501
		private int _start;

		// Token: 0x0400157E RID: 5502
		private string _input;

		// Token: 0x0400157F RID: 5503
		private readonly StringBuilder _cachedStringBuilder = new StringBuilder(256);
	}
}
