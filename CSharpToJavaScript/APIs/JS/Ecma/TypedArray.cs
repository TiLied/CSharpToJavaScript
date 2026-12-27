//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System;
using System.Collections.Generic;


namespace CSharpToJavaScript.APIs.JS.Ecma;
//https://262.ecma-international.org/14.0/#sec-typedarray-objects
[To(ToAttribute.Default)]
public partial class TypedArray<T> : TypedArrayPrototype<T>
{
	[Value("prototype")]
	public static TypedArrayPrototype<T> Prototype { get; } = new();

	[Value("from")]
	public static T From(dynamic source, Action<dynamic>? mapfn = null, dynamic? thisArg = null) 
	{
		throw new System.NotImplementedException();
	}

	[Value("of")]
	public static T Of(params dynamic[] items)
	{
		throw new System.NotImplementedException();
	}
}
public partial class TypedArrayPrototype<T> : FunctionPrototype
{
	[Value("buffer")]
	public ArrayBuffer? Buffer { get; set; } = null;
	[Value("byteLength")]
	public int ByteLength { get; set; } = 0;
	[Value("byteOffset")]
	public int ByteOffset { get; set; } = 0;
	[Value("length")]
	public int Length { get; set; } = 0;
	public TypedArrayPrototype() { }

	[Value("at")]
	public dynamic? At(int index)
	{
		throw new System.NotImplementedException();
	}
	[Value("copyWithin")]
	public T CopyWithin(int target, int start, int end = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("entries")]
	public List<dynamic> Entries()
	{
		throw new System.NotImplementedException();
	}
	[Value("every")]
	public bool Every(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("fill")]
	public T Fill(dynamic value, int start = 0, int end = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("filter")]
	public T Filter(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("find")]
	public dynamic? Find(Action predicate, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("findIndex")]
	public int FindIndex(Action predicate, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("findLast")]
	public dynamic? FindLast(Action predicate, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("findLastIndex")]
	public int FindLastIndex(Action predicate, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("forEach")]
	public GlobalObject.Undefined ForEach(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("includes")]
	public bool Includes(dynamic searchElement, int fromIndex = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("indexOf")]
	public int IndexOf(dynamic searchElement, int fromIndex = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("join")]
	public string Join(string separator = ",")
	{
		throw new System.NotImplementedException();
	}
	[Value("keys")]
	public List<dynamic> Keys()
	{
		throw new System.NotImplementedException();
	}
	[Value("lastIndexOf")]
	public int LastIndexOf(dynamic searchElement, int fromIndex = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("map")]
	public T Map(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("reduce")]
	public dynamic Reduce(Action callbackfn, dynamic? initialValue = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("reduceRight")]
	public dynamic ReduceRight(Action callbackfn, dynamic? initialValue = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("reverse")]
	public T Reverse()
	{
		throw new System.NotImplementedException();
	}
	//TODO? make generic?

	[Value("set")]
	public GlobalObject.Undefined Set(dynamic source, int offset = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("slice")]
	public T Slice(int start = 0, int end = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("some")]
	public bool Some(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("sort")]
	public T Sort(Action comparefn)
	{
		throw new System.NotImplementedException();
	}
	[Value("subArray")]
	public T SubArray(int begin = 0, int end = 0)
	{
		throw new System.NotImplementedException();
	}
	[Value("toLocaleString")]
	public new string ToLocaleString(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("toReversed")]
	public T ToReversed()
	{
		throw new System.NotImplementedException();
	}
	[Value("toSorted")]
	public T ToSorted(Action comparefn)
	{
		throw new System.NotImplementedException();
	}
	[Value("toString")]
	public new string ToString()
	{
		throw new System.NotImplementedException();
	}
	[Value("values")]
	public List<dynamic> Values()
	{
		throw new System.NotImplementedException();
	}
	[Value("with")]
	public T With(int index, dynamic value)
	{
		throw new System.NotImplementedException();
	}
}

[To(ToAttribute.Default)]
public partial class Int8Array : TypedArray<Int8Array>
{
	public static int BYTES_PER_ELEMENT = 1;
	public Int8Array() { }
	public Int8Array(int length) { }
	
	//TODO!
	//public Int8Array(typedArray) { }
	public Int8Array(Object object_) { }
	public Int8Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }

}
[To(ToAttribute.Default)]
public partial class Uint8Array : TypedArray<Uint8Array>
{
	public static int BYTES_PER_ELEMENT = 1;
	public Uint8Array() { }
	public Uint8Array(int length) { }

	//TODO!
	//public Uint8Array(typedArray) { }
	public Uint8Array(Object object_) { }

	public Uint8Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Uint8ClampedArray : TypedArray<Uint8ClampedArray>
{
	public static int BYTES_PER_ELEMENT = 1;
	public Uint8ClampedArray() { }
	public Uint8ClampedArray(int length) { }

	//TODO!
	//public Uint8ClampedArray(typedArray) { }
	public Uint8ClampedArray(Object object_) { }

	public Uint8ClampedArray(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Int16Array : TypedArray<Int16Array>
{
	public static int BYTES_PER_ELEMENT = 2;
	public Int16Array() { }
	public Int16Array(int length) { }

	//TODO!
	//public Int16Array(typedArray) { }
	public Int16Array(Object object_) { }

	public Int16Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Uint16Array : TypedArray<Uint16Array>
{
	public static int BYTES_PER_ELEMENT = 2;
	public Uint16Array() { }
	public Uint16Array(int length) { }

	//TODO!
	//public Uint16Array(typedArray) { }
	public Uint16Array(Object object_) { }

	public Uint16Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Int32Array : TypedArray<Int32Array>
{
	public static int BYTES_PER_ELEMENT = 4;
	public Int32Array() { }
	public Int32Array(int length) { }

	//TODO!
	//public Int32Array(typedArray) { }
	public Int32Array(Object object_) { }

	public Int32Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Uint32Array : TypedArray<Uint32Array>
{
	public static int BYTES_PER_ELEMENT = 4;
	public Uint32Array() { }
	public Uint32Array(int length) { }

	//TODO!
	//public Uint32Array(typedArray) { }
	public Uint32Array(Object object_) { }

	public Uint32Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class BigInt64Array : TypedArray<BigInt64Array>
{
	public static int BYTES_PER_ELEMENT = 8;
	public BigInt64Array() { }
	public BigInt64Array(int length) { }

	//TODO!
	//public BigInt64Array(typedArray) { }
	public BigInt64Array(Object object_) { }

	public BigInt64Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class BigUint64Array : TypedArray<BigUint64Array>
{
	public static int BYTES_PER_ELEMENT = 8;
	public BigUint64Array() { }
	public BigUint64Array(int length) { }

	//TODO!
	//public BigUint64Array(typedArray) { }
	public BigUint64Array(Object object_) { }

	public BigUint64Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Float32Array : TypedArray<Float32Array>
{
	public static int BYTES_PER_ELEMENT = 4;
	public Float32Array() { }
	public Float32Array(int length) { }

	//TODO!
	//public Float32Array(typedArray) { }
	public Float32Array(Object object_) { }

	public Float32Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
[To(ToAttribute.Default)]
public partial class Float64Array : TypedArray<Float64Array>
{
	public static int BYTES_PER_ELEMENT = 8;
	public Float64Array() { }
	public Float64Array(int length) { }

	//TODO!
	//public Float64Array(typedArray) { }
	public Float64Array(Object object_) { }

	public Float64Array(ArrayBuffer buffer, int byteOffset = 0, int length = 0) { }
}
