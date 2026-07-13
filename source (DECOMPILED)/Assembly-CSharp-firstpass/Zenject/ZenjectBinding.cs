using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Zenject
{
	// Token: 0x020000C6 RID: 198
	public class ZenjectBinding : MonoBehaviour
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000B9F5 File Offset: 0x00009BF5
		public Context Context
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000B9FD File Offset: 0x00009BFD
		public Component[] Components
		{
			get
			{
				return this._components;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000BA05 File Offset: 0x00009C05
		public string Identifier
		{
			get
			{
				return this._identifier;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000BA0D File Offset: 0x00009C0D
		public ZenjectBinding.BindTypes BindType
		{
			get
			{
				return this._bindType;
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000BA15 File Offset: 0x00009C15
		public void Start()
		{
		}

		// Token: 0x040000B6 RID: 182
		[Tooltip("The component to add to the Zenject container")]
		[SerializeField]
		private Component[] _components;

		// Token: 0x040000B7 RID: 183
		[Tooltip("Note: This value is optional and can be ignored in most cases.  This can be useful to differentiate multiple bindings of the same type.  For example, if you have multiple cameras in your scene, you can 'name' them by giving each one a different identifier.  For your main camera you might call it 'Main' then any class can refer to it by using an attribute like [Inject(Id = 'Main')]")]
		[SerializeField]
		private string _identifier;

		// Token: 0x040000B8 RID: 184
		[Tooltip("Note: This value is optional and can be ignored in most cases.  This value will determine what container the component gets added to.  If unset, the component will be bound on the most 'local' context.  In most cases this will be the SceneContext, unless this component is underneath a GameObjectContext, or ProjectContext, in which case it will bind to that instead by default.  You can also override this default by providing the Context directly.  This can be useful if you want to bind something that is inside a GameObjectContext to the SceneContext container.")]
		[SerializeField]
		[FormerlySerializedAs("_compositionRoot")]
		private Context _context;

		// Token: 0x040000B9 RID: 185
		[Tooltip("This value is used to determine how to bind this component.  When set to 'Self' is equivalent to calling Container.FromInstance inside an installer. When set to 'AllInterfaces' this is equivalent to calling 'Container.BindInterfaces<MyMonoBehaviour>().ToInstance', and similarly for InterfacesAndSelf")]
		[SerializeField]
		private ZenjectBinding.BindTypes _bindType;

		// Token: 0x0200022B RID: 555
		public enum BindTypes
		{
			// Token: 0x040003DC RID: 988
			Self,
			// Token: 0x040003DD RID: 989
			AllInterfaces,
			// Token: 0x040003DE RID: 990
			AllInterfacesAndSelf,
			// Token: 0x040003DF RID: 991
			BaseType
		}
	}
}
