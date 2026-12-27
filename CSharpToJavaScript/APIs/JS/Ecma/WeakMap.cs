//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-weakmap-objects
[To(ToAttribute.Default)]
public partial class WeakMap : WeakMapPrototype
{
	[Value("prototype")]
	public static WeakMapPrototype Prototype { get; } = new();
	public WeakMap(Array? iterable = default) { }
}
public class WeakMapPrototype : FunctionPrototype
{
	public WeakMapPrototype() { }
	[Value("delete")]
	public bool Delete(dynamic key)
	{
		throw new System.NotImplementedException();
	}
	[Value("get")]
	public dynamic? Get(dynamic key)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public bool Has(dynamic key)
	{
		throw new System.NotImplementedException();
	}
	[Value("set")]
	public WeakMap Set(dynamic key, dynamic value)
	{
		throw new System.NotImplementedException();
	}
}
