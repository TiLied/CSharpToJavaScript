//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-arraybuffer-objects
[To(ToAttribute.Default)]
public partial class ArrayBuffer : ArrayBufferPrototype
{
	[Value("prototype")]
	public static ArrayBufferPrototype Prototype { get; } = new();
	public ArrayBuffer(int length) { }

	[Value("isView")]
	public static bool IsView(Object arg)
	{
		throw new System.NotImplementedException();
	}
}

[Value("arrayBufferPrototype")]
public class ArrayBufferPrototype : FunctionPrototype
{
	[Value("byteLength")]
	public int ByteLength { get; } = 0;
	public ArrayBufferPrototype() { }
	[Value("slice")]
	public ArrayBuffer Slice(int start = 0, int end = 0)
	{
		throw new System.NotImplementedException();
	}
}
