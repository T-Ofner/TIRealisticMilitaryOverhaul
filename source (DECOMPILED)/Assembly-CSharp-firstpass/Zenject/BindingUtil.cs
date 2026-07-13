using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x02000060 RID: 96
	internal static class BindingUtil
	{
		// Token: 0x0600029A RID: 666 RVA: 0x000071C6 File Offset: 0x000053C6
		public static void AssertIsValidPrefab(global::UnityEngine.Object prefab)
		{
			Assert.That(!ZenUtilInternal.IsNull(prefab), "Received null prefab during bind command");
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000071DB File Offset: 0x000053DB
		public static void AssertIsValidGameObject(GameObject gameObject)
		{
			Assert.That(!ZenUtilInternal.IsNull(gameObject), "Received null game object during bind command");
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000071F0 File Offset: 0x000053F0
		public static void AssertIsNotComponent(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsNotComponent(type);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00007238 File Offset: 0x00005438
		public static void AssertIsNotComponent<T>()
		{
			BindingUtil.AssertIsNotComponent(typeof(T));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00007249 File Offset: 0x00005449
		public static void AssertIsNotComponent(Type type)
		{
			Assert.That(!type.DerivesFrom(typeof(Component)), "Invalid type given during bind command.  Expected type '{0}' to NOT derive from UnityEngine.Component", type);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000726C File Offset: 0x0000546C
		public static void AssertDerivesFromUnityObject(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertDerivesFromUnityObject(type);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000072B4 File Offset: 0x000054B4
		public static void AssertDerivesFromUnityObject<T>()
		{
			BindingUtil.AssertDerivesFromUnityObject(typeof(T));
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000072C5 File Offset: 0x000054C5
		public static void AssertDerivesFromUnityObject(Type type)
		{
			Assert.That(type.DerivesFrom<global::UnityEngine.Object>(), "Invalid type given during bind command.  Expected type '{0}' to derive from UnityEngine.Object", type);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000072D8 File Offset: 0x000054D8
		public static void AssertTypesAreNotComponents(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsNotComponent(type);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00007320 File Offset: 0x00005520
		public static void AssertIsValidResourcePath(string resourcePath)
		{
			Assert.That(!string.IsNullOrEmpty(resourcePath), "Null or empty resource path provided");
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00007338 File Offset: 0x00005538
		public static void AssertIsInterfaceOrScriptableObject(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsInterfaceOrScriptableObject(type);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00007380 File Offset: 0x00005580
		public static void AssertIsInterfaceOrScriptableObject<T>()
		{
			BindingUtil.AssertIsInterfaceOrScriptableObject(typeof(T));
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00007391 File Offset: 0x00005591
		public static void AssertIsInterfaceOrScriptableObject(Type type)
		{
			Assert.That(type.DerivesFrom(typeof(ScriptableObject)) || type.IsInterface(), "Invalid type given during bind command.  Expected type '{0}' to either derive from UnityEngine.ScriptableObject or be an interface", type);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000073BC File Offset: 0x000055BC
		public static void AssertIsInterfaceOrComponent(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsInterfaceOrComponent(type);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00007404 File Offset: 0x00005604
		public static void AssertIsInterfaceOrComponent<T>()
		{
			BindingUtil.AssertIsInterfaceOrComponent(typeof(T));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00007415 File Offset: 0x00005615
		public static void AssertIsInterfaceOrComponent(Type type)
		{
			Assert.That(type.DerivesFrom(typeof(Component)) || type.IsInterface(), "Invalid type given during bind command.  Expected type '{0}' to either derive from UnityEngine.Component or be an interface", type);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00007440 File Offset: 0x00005640
		public static void AssertIsComponent(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsComponent(type);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00007488 File Offset: 0x00005688
		public static void AssertIsComponent<T>()
		{
			BindingUtil.AssertIsComponent(typeof(T));
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00007499 File Offset: 0x00005699
		public static void AssertIsComponent(Type type)
		{
			Assert.That(type.DerivesFrom(typeof(Component)), "Invalid type given during bind command.  Expected type '{0}' to derive from UnityEngine.Component", type);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000074B8 File Offset: 0x000056B8
		public static void AssertTypesAreNotAbstract(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsNotAbstract(type);
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00007500 File Offset: 0x00005700
		public static void AssertIsNotAbstract(IEnumerable<Type> types)
		{
			foreach (Type type in types)
			{
				BindingUtil.AssertIsNotAbstract(type);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00007548 File Offset: 0x00005748
		public static void AssertIsNotAbstract<T>()
		{
			BindingUtil.AssertIsNotAbstract(typeof(T));
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00007559 File Offset: 0x00005759
		public static void AssertIsNotAbstract(Type type)
		{
			Assert.That(!type.IsAbstract(), "Invalid type given during bind command.  Expected type '{0}' to not be abstract.", type);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00007570 File Offset: 0x00005770
		public static void AssertIsDerivedFromType(Type concreteType, Type parentType)
		{
			Assert.That(parentType.IsOpenGenericType() == concreteType.IsOpenGenericType(), "Invalid type given during bind command.  Expected type '{0}' and type '{1}' to both either be open generic types or not open generic types", parentType, concreteType);
			if (parentType.IsOpenGenericType())
			{
				Assert.That(concreteType.IsOpenGenericType());
				Assert.That(TypeExtensions.IsAssignableToGenericType(concreteType, parentType), "Invalid type given during bind command.  Expected open generic type '{0}' to derive from open generic type '{1}'", concreteType, parentType);
				return;
			}
			Assert.That(concreteType.DerivesFromOrEqual(parentType), "Invalid type given during bind command.  Expected type '{0}' to derive from type '{1}'", concreteType, parentType.Name());
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000075D6 File Offset: 0x000057D6
		public static void AssertConcreteTypeListIsNotEmpty(IEnumerable<Type> concreteTypes)
		{
			Assert.That(concreteTypes.Count<Type>() >= 1, "Must supply at least one concrete type to the current binding");
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000075EE File Offset: 0x000057EE
		public static void AssertIsDerivedFromTypes(IEnumerable<Type> concreteTypes, IEnumerable<Type> parentTypes, InvalidBindResponses invalidBindResponse)
		{
			if (invalidBindResponse == InvalidBindResponses.Assert)
			{
				BindingUtil.AssertIsDerivedFromTypes(concreteTypes, parentTypes);
				return;
			}
			Assert.IsEqual(invalidBindResponse, InvalidBindResponses.Skip);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000760C File Offset: 0x0000580C
		public static void AssertIsDerivedFromTypes(IEnumerable<Type> concreteTypes, IEnumerable<Type> parentTypes)
		{
			foreach (Type type in concreteTypes)
			{
				BindingUtil.AssertIsDerivedFromTypes(type, parentTypes);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00007654 File Offset: 0x00005854
		public static void AssertIsDerivedFromTypes(Type concreteType, IEnumerable<Type> parentTypes)
		{
			foreach (Type type in parentTypes)
			{
				BindingUtil.AssertIsDerivedFromType(concreteType, type);
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000769C File Offset: 0x0000589C
		public static void AssertInstanceDerivesFromOrEqual(object instance, IEnumerable<Type> parentTypes)
		{
			if (!ZenUtilInternal.IsNull(instance))
			{
				foreach (Type type in parentTypes)
				{
					BindingUtil.AssertInstanceDerivesFromOrEqual(instance, type);
				}
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000076EC File Offset: 0x000058EC
		public static void AssertInstanceDerivesFromOrEqual(object instance, Type baseType)
		{
			if (!ZenUtilInternal.IsNull(instance))
			{
				Assert.That(instance.GetType().DerivesFromOrEqual(baseType), "Invalid type given during bind command.  Expected type '{0}' to derive from type '{1}'", instance.GetType(), baseType.Name());
			}
		}
	}
}
