using System;
using System.Collections.Generic;

namespace System.Reflection
{
	// Token: 0x020002BE RID: 702
	public static class CustomAttributeExtensions
	{
		// Token: 0x06001FEE RID: 8174 RVA: 0x0007DD98 File Offset: 0x0007BF98
		public static Attribute GetCustomAttribute(this Assembly element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0007DDA1 File Offset: 0x0007BFA1
		public static Attribute GetCustomAttribute(this Module element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0007DDAA File Offset: 0x0007BFAA
		public static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x0007DDB3 File Offset: 0x0007BFB3
		public static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0007DDBC File Offset: 0x0007BFBC
		public static T GetCustomAttribute<T>(this Assembly element) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T)));
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x0007DDD3 File Offset: 0x0007BFD3
		public static T GetCustomAttribute<T>(this Module element) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T)));
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x0007DDEA File Offset: 0x0007BFEA
		public static T GetCustomAttribute<T>(this MemberInfo element) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T)));
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x0007DE01 File Offset: 0x0007C001
		public static T GetCustomAttribute<T>(this ParameterInfo element) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T)));
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x0007DE18 File Offset: 0x0007C018
		public static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttribute(element, attributeType, inherit);
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0007DE22 File Offset: 0x0007C022
		public static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttribute(element, attributeType, inherit);
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0007DE2C File Offset: 0x0007C02C
		public static T GetCustomAttribute<T>(this MemberInfo element, bool inherit) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T), inherit));
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0007DE44 File Offset: 0x0007C044
		public static T GetCustomAttribute<T>(this ParameterInfo element, bool inherit) where T : Attribute
		{
			return (T)((object)element.GetCustomAttribute(typeof(T), inherit));
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x0007DE5C File Offset: 0x0007C05C
		public static IEnumerable<Attribute> GetCustomAttributes(this Assembly element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0007DE64 File Offset: 0x0007C064
		public static IEnumerable<Attribute> GetCustomAttributes(this Module element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0007DE6C File Offset: 0x0007C06C
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x0007DE74 File Offset: 0x0007C074
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0007DE7C File Offset: 0x0007C07C
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, inherit);
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0007DE85 File Offset: 0x0007C085
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, inherit);
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x0007DE8E File Offset: 0x0007C08E
		public static IEnumerable<Attribute> GetCustomAttributes(this Assembly element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x0007DE97 File Offset: 0x0007C097
		public static IEnumerable<Attribute> GetCustomAttributes(this Module element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0007DEA0 File Offset: 0x0007C0A0
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0007DEA9 File Offset: 0x0007C0A9
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x0007DEB2 File Offset: 0x0007C0B2
		public static IEnumerable<T> GetCustomAttributes<T>(this Assembly element) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T));
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0007DEC9 File Offset: 0x0007C0C9
		public static IEnumerable<T> GetCustomAttributes<T>(this Module element) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T));
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0007DEE0 File Offset: 0x0007C0E0
		public static IEnumerable<T> GetCustomAttributes<T>(this MemberInfo element) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T));
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0007DEF7 File Offset: 0x0007C0F7
		public static IEnumerable<T> GetCustomAttributes<T>(this ParameterInfo element) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T));
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0007DF0E File Offset: 0x0007C10E
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, attributeType, inherit);
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0007DF18 File Offset: 0x0007C118
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, attributeType, inherit);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0007DF22 File Offset: 0x0007C122
		public static IEnumerable<T> GetCustomAttributes<T>(this MemberInfo element, bool inherit) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T), inherit);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x0007DF3A File Offset: 0x0007C13A
		public static IEnumerable<T> GetCustomAttributes<T>(this ParameterInfo element, bool inherit) where T : Attribute
		{
			return (IEnumerable<T>)element.GetCustomAttributes(typeof(T), inherit);
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0007DF52 File Offset: 0x0007C152
		public static bool IsDefined(this Assembly element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0007DF5B File Offset: 0x0007C15B
		public static bool IsDefined(this Module element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0007DF64 File Offset: 0x0007C164
		public static bool IsDefined(this MemberInfo element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0007DF6D File Offset: 0x0007C16D
		public static bool IsDefined(this ParameterInfo element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0007DF76 File Offset: 0x0007C176
		public static bool IsDefined(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.IsDefined(element, attributeType, inherit);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0007DF80 File Offset: 0x0007C180
		public static bool IsDefined(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.IsDefined(element, attributeType, inherit);
		}
	}
}
