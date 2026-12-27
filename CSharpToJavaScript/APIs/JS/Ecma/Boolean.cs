//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;
//https://262.ecma-international.org/14.0/#sec-boolean-objects
[To(ToAttribute.Default)]
public partial class Boolean : BooleanPrototype
{
	public dynamic? Value { get; set; }

	public static implicit operator Boolean(bool value) { return new Boolean(value) { Value = value }; }
	public static implicit operator bool(Boolean value) { return new Boolean(value) { Value = value }; }
	
	[Value("prototype")]
	public static BooleanPrototype Prototype { get; } = new();

	public Boolean(dynamic value) { }
}
[Value("booleanPrototype")]
public partial class BooleanPrototype : FunctionPrototype
{

	//public BooleanPrototype() { }

	[Value("toString")]
	public new string ToString()
	{
		throw new System.NotImplementedException();
	}

	[Value("valueOf")]
	public new bool ValueOf()
	{
		throw new System.NotImplementedException();
	}
}