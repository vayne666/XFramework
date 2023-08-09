using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"UnityEngine.CoreModule.dll",
		"XFrame.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// System.Action<object>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.List<object>
	// UnityEngine.Events.UnityEvent<byte>
	// XFrame.Singleton<object>
	// XFrame.SingletonMono<object>
	// }}

	public void RefMethods()
	{
		// object System.Reflection.CustomAttributeExtensions.GetCustomAttribute<object>(System.Reflection.MemberInfo)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.Object.Instantiate<object>(object)
		// object XFrame.GameObjectExt.GetOrAddComponent<object>(UnityEngine.GameObject)
		// System.Void XFrame.IResLoader.LoadAsync<object>(string,System.Action<object>)
	}
}