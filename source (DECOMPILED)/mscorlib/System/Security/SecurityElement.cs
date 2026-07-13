using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Text;
using Mono.Xml;

namespace System.Security
{
	// Token: 0x0200054A RID: 1354
	[ComVisible(true)]
	[Serializable]
	public sealed class SecurityElement
	{
		// Token: 0x06003CE8 RID: 15592 RVA: 0x000DB608 File Offset: 0x000D9808
		public SecurityElement(string tag)
			: this(tag, null)
		{
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x000DB614 File Offset: 0x000D9814
		public SecurityElement(string tag, string text)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (!SecurityElement.IsValidTag(tag))
			{
				throw new ArgumentException(Locale.GetText("Invalid XML string") + ": " + tag);
			}
			this.tag = tag;
			this.Text = text;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x000DB668 File Offset: 0x000D9868
		internal SecurityElement(SecurityElement se)
		{
			this.Tag = se.Tag;
			this.Text = se.Text;
			if (se.attributes != null)
			{
				foreach (object obj in se.attributes)
				{
					SecurityElement.SecurityAttribute securityAttribute = (SecurityElement.SecurityAttribute)obj;
					this.AddAttribute(securityAttribute.Name, securityAttribute.Value);
				}
			}
			if (se.children != null)
			{
				foreach (object obj2 in se.children)
				{
					SecurityElement securityElement = (SecurityElement)obj2;
					this.AddChild(securityElement);
				}
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003CEB RID: 15595 RVA: 0x000DB744 File Offset: 0x000D9944
		// (set) Token: 0x06003CEC RID: 15596 RVA: 0x000DB7C4 File Offset: 0x000D99C4
		public Hashtable Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					return null;
				}
				Hashtable hashtable = new Hashtable(this.attributes.Count);
				foreach (object obj in this.attributes)
				{
					SecurityElement.SecurityAttribute securityAttribute = (SecurityElement.SecurityAttribute)obj;
					hashtable.Add(securityAttribute.Name, securityAttribute.Value);
				}
				return hashtable;
			}
			set
			{
				if (value == null || value.Count == 0)
				{
					this.attributes.Clear();
					return;
				}
				if (this.attributes == null)
				{
					this.attributes = new ArrayList();
				}
				else
				{
					this.attributes.Clear();
				}
				IDictionaryEnumerator enumerator = value.GetEnumerator();
				while (enumerator.MoveNext())
				{
					this.attributes.Add(new SecurityElement.SecurityAttribute((string)enumerator.Key, (string)enumerator.Value));
				}
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06003CED RID: 15597 RVA: 0x000DB840 File Offset: 0x000D9A40
		// (set) Token: 0x06003CEE RID: 15598 RVA: 0x000DB848 File Offset: 0x000D9A48
		public ArrayList Children
		{
			get
			{
				return this.children;
			}
			set
			{
				if (value != null)
				{
					using (IEnumerator enumerator = value.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new ArgumentNullException();
							}
						}
					}
				}
				this.children = value;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003CEF RID: 15599 RVA: 0x000DB8A4 File Offset: 0x000D9AA4
		// (set) Token: 0x06003CF0 RID: 15600 RVA: 0x000DB8AC File Offset: 0x000D9AAC
		public string Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Tag");
				}
				if (!SecurityElement.IsValidTag(value))
				{
					throw new ArgumentException(Locale.GetText("Invalid XML string") + ": " + value);
				}
				this.tag = value;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003CF1 RID: 15601 RVA: 0x000DB8E6 File Offset: 0x000D9AE6
		// (set) Token: 0x06003CF2 RID: 15602 RVA: 0x000DB8EE File Offset: 0x000D9AEE
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (value != null && !SecurityElement.IsValidText(value))
				{
					throw new ArgumentException(Locale.GetText("Invalid XML string") + ": " + value);
				}
				this.text = SecurityElement.Unescape(value);
			}
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x000DB924 File Offset: 0x000D9B24
		public void AddAttribute(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.GetAttribute(name) != null)
			{
				throw new ArgumentException(Locale.GetText("Duplicate attribute : " + name));
			}
			if (this.attributes == null)
			{
				this.attributes = new ArrayList();
			}
			this.attributes.Add(new SecurityElement.SecurityAttribute(name, value));
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x000DB992 File Offset: 0x000D9B92
		public void AddChild(SecurityElement child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (this.children == null)
			{
				this.children = new ArrayList();
			}
			this.children.Add(child);
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000DB9C4 File Offset: 0x000D9BC4
		public string Attribute(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			SecurityElement.SecurityAttribute attribute = this.GetAttribute(name);
			if (attribute != null)
			{
				return attribute.Value;
			}
			return null;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000DB9F2 File Offset: 0x000D9BF2
		[ComVisible(false)]
		public SecurityElement Copy()
		{
			return new SecurityElement(this);
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000DB9FC File Offset: 0x000D9BFC
		public bool Equal(SecurityElement other)
		{
			if (other == null)
			{
				return false;
			}
			if (this == other)
			{
				return true;
			}
			if (this.text != other.text)
			{
				return false;
			}
			if (this.tag != other.tag)
			{
				return false;
			}
			if (this.attributes == null && other.attributes != null && other.attributes.Count != 0)
			{
				return false;
			}
			if (other.attributes == null && this.attributes != null && this.attributes.Count != 0)
			{
				return false;
			}
			if (this.attributes != null && other.attributes != null)
			{
				if (this.attributes.Count != other.attributes.Count)
				{
					return false;
				}
				foreach (object obj in this.attributes)
				{
					SecurityElement.SecurityAttribute securityAttribute = (SecurityElement.SecurityAttribute)obj;
					SecurityElement.SecurityAttribute attribute = other.GetAttribute(securityAttribute.Name);
					if (attribute == null || securityAttribute.Value != attribute.Value)
					{
						return false;
					}
				}
			}
			if (this.children == null && other.children != null && other.children.Count != 0)
			{
				return false;
			}
			if (other.children == null && this.children != null && this.children.Count != 0)
			{
				return false;
			}
			if (this.children != null && other.children != null)
			{
				if (this.children.Count != other.children.Count)
				{
					return false;
				}
				for (int i = 0; i < this.children.Count; i++)
				{
					if (!((SecurityElement)this.children[i]).Equal((SecurityElement)other.children[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000DBBD0 File Offset: 0x000D9DD0
		public static string Escape(string str)
		{
			if (str == null)
			{
				return null;
			}
			if (str.IndexOfAny(SecurityElement.invalid_chars) == -1)
			{
				return str;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int length = str.Length;
			int i = 0;
			while (i < length)
			{
				char c = str[i];
				if (c <= '&')
				{
					if (c != '"')
					{
						if (c != '&')
						{
							goto IL_0096;
						}
						stringBuilder.Append("&amp;");
					}
					else
					{
						stringBuilder.Append("&quot;");
					}
				}
				else if (c != '\'')
				{
					if (c != '<')
					{
						if (c != '>')
						{
							goto IL_0096;
						}
						stringBuilder.Append("&gt;");
					}
					else
					{
						stringBuilder.Append("&lt;");
					}
				}
				else
				{
					stringBuilder.Append("&apos;");
				}
				IL_009E:
				i++;
				continue;
				IL_0096:
				stringBuilder.Append(c);
				goto IL_009E;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x000DBC8C File Offset: 0x000D9E8C
		private static string Unescape(string str)
		{
			if (str == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(str);
			stringBuilder.Replace("&lt;", "<");
			stringBuilder.Replace("&gt;", ">");
			stringBuilder.Replace("&amp;", "&");
			stringBuilder.Replace("&quot;", "\"");
			stringBuilder.Replace("&apos;", "'");
			return stringBuilder.ToString();
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x000DBD00 File Offset: 0x000D9F00
		public static SecurityElement FromString(string xml)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (xml.Length == 0)
			{
				throw new XmlSyntaxException(Locale.GetText("Empty string."));
			}
			SecurityElement securityElement;
			try
			{
				SecurityParser securityParser = new SecurityParser();
				securityParser.LoadXml(xml);
				securityElement = securityParser.ToXml();
			}
			catch (Exception ex)
			{
				throw new XmlSyntaxException(Locale.GetText("Invalid XML."), ex);
			}
			return securityElement;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x000DBD6C File Offset: 0x000D9F6C
		public static bool IsValidAttributeName(string name)
		{
			return name != null && name.IndexOfAny(SecurityElement.invalid_attr_name_chars) == -1;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x000DBD81 File Offset: 0x000D9F81
		public static bool IsValidAttributeValue(string value)
		{
			return value != null && value.IndexOfAny(SecurityElement.invalid_attr_value_chars) == -1;
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x000DBD96 File Offset: 0x000D9F96
		public static bool IsValidTag(string tag)
		{
			return tag != null && tag.IndexOfAny(SecurityElement.invalid_tag_chars) == -1;
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x000DBDAB File Offset: 0x000D9FAB
		public static bool IsValidText(string text)
		{
			return text != null && text.IndexOfAny(SecurityElement.invalid_text_chars) == -1;
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x000DBDC0 File Offset: 0x000D9FC0
		public SecurityElement SearchForChildByTag(string tag)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (this.children == null)
			{
				return null;
			}
			for (int i = 0; i < this.children.Count; i++)
			{
				SecurityElement securityElement = (SecurityElement)this.children[i];
				if (securityElement.tag == tag)
				{
					return securityElement;
				}
			}
			return null;
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x000DBE20 File Offset: 0x000DA020
		public string SearchForTextOfTag(string tag)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			if (this.tag == tag)
			{
				return this.text;
			}
			if (this.children == null)
			{
				return null;
			}
			for (int i = 0; i < this.children.Count; i++)
			{
				string text = ((SecurityElement)this.children[i]).SearchForTextOfTag(tag);
				if (text != null)
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x000DBE90 File Offset: 0x000DA090
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.ToXml(ref stringBuilder, 0);
			return stringBuilder.ToString();
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x000DBEB4 File Offset: 0x000DA0B4
		private void ToXml(ref StringBuilder s, int level)
		{
			s.Append("<");
			s.Append(this.tag);
			if (this.attributes != null)
			{
				s.Append(" ");
				for (int i = 0; i < this.attributes.Count; i++)
				{
					SecurityElement.SecurityAttribute securityAttribute = (SecurityElement.SecurityAttribute)this.attributes[i];
					s.Append(securityAttribute.Name).Append("=\"").Append(SecurityElement.Escape(securityAttribute.Value))
						.Append("\"");
					if (i != this.attributes.Count - 1)
					{
						s.Append(Environment.NewLine);
					}
				}
			}
			if ((this.text == null || this.text == string.Empty) && (this.children == null || this.children.Count == 0))
			{
				s.Append("/>").Append(Environment.NewLine);
				return;
			}
			s.Append(">").Append(SecurityElement.Escape(this.text));
			if (this.children != null)
			{
				s.Append(Environment.NewLine);
				foreach (object obj in this.children)
				{
					((SecurityElement)obj).ToXml(ref s, level + 1);
				}
			}
			s.Append("</").Append(this.tag).Append(">")
				.Append(Environment.NewLine);
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x000DC060 File Offset: 0x000DA260
		internal SecurityElement.SecurityAttribute GetAttribute(string name)
		{
			if (this.attributes != null)
			{
				foreach (object obj in this.attributes)
				{
					SecurityElement.SecurityAttribute securityAttribute = (SecurityElement.SecurityAttribute)obj;
					if (securityAttribute.Name == name)
					{
						return securityAttribute;
					}
				}
			}
			return null;
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06003D04 RID: 15620 RVA: 0x000DB8A4 File Offset: 0x000D9AA4
		internal string m_strTag
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06003D05 RID: 15621 RVA: 0x000DB8E6 File Offset: 0x000D9AE6
		// (set) Token: 0x06003D06 RID: 15622 RVA: 0x000DC0D0 File Offset: 0x000DA2D0
		internal string m_strText
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06003D07 RID: 15623 RVA: 0x000DC0D9 File Offset: 0x000DA2D9
		internal ArrayList m_lAttributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06003D08 RID: 15624 RVA: 0x000DB840 File Offset: 0x000D9A40
		internal ArrayList InternalChildren
		{
			get
			{
				return this.children;
			}
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x000DC0E4 File Offset: 0x000DA2E4
		internal string SearchForTextOfLocalName(string strLocalName)
		{
			if (strLocalName == null)
			{
				throw new ArgumentNullException("strLocalName");
			}
			if (this.tag == null)
			{
				return null;
			}
			if (this.tag.Equals(strLocalName) || this.tag.EndsWith(":" + strLocalName, StringComparison.Ordinal))
			{
				return SecurityElement.Unescape(this.text);
			}
			if (this.children == null)
			{
				return null;
			}
			foreach (object obj in this.children)
			{
				string text = ((SecurityElement)obj).SearchForTextOfLocalName(strLocalName);
				if (text != null)
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x04001F69 RID: 8041
		private string text;

		// Token: 0x04001F6A RID: 8042
		private string tag;

		// Token: 0x04001F6B RID: 8043
		private ArrayList attributes;

		// Token: 0x04001F6C RID: 8044
		private ArrayList children;

		// Token: 0x04001F6D RID: 8045
		private static readonly char[] invalid_tag_chars = new char[] { ' ', '<', '>' };

		// Token: 0x04001F6E RID: 8046
		private static readonly char[] invalid_text_chars = new char[] { '<', '>' };

		// Token: 0x04001F6F RID: 8047
		private static readonly char[] invalid_attr_name_chars = new char[] { ' ', '<', '>' };

		// Token: 0x04001F70 RID: 8048
		private static readonly char[] invalid_attr_value_chars = new char[] { '"', '<', '>' };

		// Token: 0x04001F71 RID: 8049
		private static readonly char[] invalid_chars = new char[] { '<', '>', '"', '\'', '&' };

		// Token: 0x0200054B RID: 1355
		internal class SecurityAttribute
		{
			// Token: 0x06003D0B RID: 15627 RVA: 0x000DC1F0 File Offset: 0x000DA3F0
			public SecurityAttribute(string name, string value)
			{
				if (!SecurityElement.IsValidAttributeName(name))
				{
					throw new ArgumentException(Locale.GetText("Invalid XML attribute name") + ": " + name);
				}
				if (!SecurityElement.IsValidAttributeValue(value))
				{
					throw new ArgumentException(Locale.GetText("Invalid XML attribute value") + ": " + value);
				}
				this._name = name;
				this._value = SecurityElement.Unescape(value);
			}

			// Token: 0x170009F6 RID: 2550
			// (get) Token: 0x06003D0C RID: 15628 RVA: 0x000DC25C File Offset: 0x000DA45C
			public string Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x170009F7 RID: 2551
			// (get) Token: 0x06003D0D RID: 15629 RVA: 0x000DC264 File Offset: 0x000DA464
			public string Value
			{
				get
				{
					return this._value;
				}
			}

			// Token: 0x04001F72 RID: 8050
			private string _name;

			// Token: 0x04001F73 RID: 8051
			private string _value;
		}
	}
}
