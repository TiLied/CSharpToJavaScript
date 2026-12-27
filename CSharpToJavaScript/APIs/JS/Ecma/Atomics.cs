//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

[To(ToAttribute.Default)]
public partial class Atomics : ObjectPrototype
{
	[Value("and")]
	public dynamic And<T>(T typedArray, int index, dynamic value) where T : TypedArray<T> 
	{
		throw new System.NotImplementedException();
	}
	[Value("compareExchange")]
	public dynamic CompareExchange<T>(T typedArray, int index, dynamic expectedValue, dynamic replacementValue) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("exchange")]
	public dynamic Exchange<T>(T typedArray, int index, dynamic value) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("isLockFree")]
	public bool IsLockFree(int size)
	{
		throw new System.NotImplementedException();
	}
	[Value("load")]
	public dynamic Load<T>(T typedArray, int index) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("or")]
	public dynamic Or<T>(T typedArray, int index, dynamic value) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("store")]
	public dynamic Store<T>(T typedArray, int index, dynamic value) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("sub")]
	public dynamic Sub<T>(T typedArray, int index, dynamic value) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("wait")]
	public string Wait<T>(T typedArray, int index, dynamic value, int wait = 0) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("notify")]
	public int Notify<T>(T typedArray, int index, int count = 0) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
	[Value("xor")]
	public dynamic Xor<T>(T typedArray, int index, dynamic value) where T : TypedArray<T>
	{
		throw new System.NotImplementedException();
	}
}
