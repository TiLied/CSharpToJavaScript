//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-weak-ref-objects
[To(ToAttribute.Default)]
public partial class WeakRef : WeakRefPrototype
{
	[Value("prototype")]
	public static WeakRefPrototype Prototype { get; } = new();
	public WeakRef(dynamic target) { }
}
public class WeakRefPrototype : FunctionPrototype 
{
	public WeakRefPrototype() { }

	[Value("deref")]
	public dynamic Deref() 
	{
		throw new System.NotImplementedException();
	}
}