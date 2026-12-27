//TODO! Disable missing XML comments.
#pragma warning disable CS1591
//Disable lowercase warning.
#pragma warning disable IDE1006

using CSharpToJavaScript.Utils;
using System;
using System.Collections.Generic;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-array-objects
[To(ToAttribute.Default)]
public partial class Array : ArrayPrototype
{
	[Value("prototype")]
	public static ArrayPrototype Prototype { get; } = new();
	//[To(ToAttribute.Default)]
	public static ArrayPrototype prototype { get; } = new();

	[Value("length")]
	public int Length { get; } = 0;
	public int length { get; } = 0;

	[To(ToAttribute.Default)]
	public Array(params dynamic[] values) { throw new System.NotImplementedException(); }

	//Todo! Function for mapfn?
	[Value("from")]
	public static Array From(dynamic items, Action<dynamic>? mapfn = null, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public static Array from(dynamic items, Action<dynamic>? mapfn = null, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("isArray")]
	public static bool IsArray(dynamic arg) { throw new System.NotImplementedException(); }
	public static bool isArray(dynamic arg) { throw new System.NotImplementedException(); }

	[Value("of")]
	public static Array Of(params dynamic[] items) { throw new System.NotImplementedException(); }
	public static Array of(params dynamic[] items) { throw new System.NotImplementedException(); }
}

[Value("arrayPrototype")]
public partial class ArrayPrototype : FunctionPrototype
{
	public ArrayPrototype() { }
	
	[Value("at")]
	public dynamic? At(int index) { throw new System.NotImplementedException(); }
	public dynamic? at(int index) { throw new System.NotImplementedException(); }
	
	[Value("copyWithin")]
	public Array CopyWithin(dynamic target, int start,int end = 0) { throw new System.NotImplementedException(); }
	public Array copyWithin(dynamic target, int start, int end = 0) { throw new System.NotImplementedException(); }
	
	[Value("entries")]
	public List<dynamic> Entries() { throw new System.NotImplementedException(); }
	public List<dynamic> entries() { throw new System.NotImplementedException(); }
	
	[Value("every")]
	public bool Every(Action callbackfn, dynamic? thisArg = null ) { throw new System.NotImplementedException(); }
	public bool every(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("fill")]
	public Array Fill(dynamic value, int start = 0, int end = 0 ) { throw new System.NotImplementedException(); }
	public Array fill(dynamic value, int start = 0, int end = 0) { throw new System.NotImplementedException(); }
	
	[Value("filter")]
	public Array Filter(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public Array filter(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("find")]
	public dynamic? Find(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public dynamic? find(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("findIndex")]
	public int FindIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public int findIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("findLast")]
	public dynamic? FindLast(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public dynamic? findLast(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("findLastIndex")]
	public int FindLastIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public int findLastIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("flat")]
	public Array Flat(int depth = 1 ) { throw new System.NotImplementedException(); }
	public Array flat(int depth = 1) { throw new System.NotImplementedException(); }
	
	[Value("flatMap")]
	public Array FlatMap(Action mapperFunction, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public Array flatMap(Action mapperFunction, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("forEach")]
	public GlobalObject.Undefined ForEach(Action callbackfn, dynamic? thisArg = null) {	throw new System.NotImplementedException(); }
	public GlobalObject.Undefined forEach(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("includes")]
	public bool Includes(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	public bool includes(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	
	[Value("indexOf")]
	public int IndexOf(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	public int indexOf(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	
	[Value("join")]
	public string Join(string separator = ",") { throw new System.NotImplementedException(); }
	public string join(string separator = ",") { throw new System.NotImplementedException(); }
	
	[Value("keys")]
	public List<dynamic> Keys() { throw new System.NotImplementedException(); }
	public List<dynamic> keys() { throw new System.NotImplementedException(); }
	
	[Value("lastIndexOf")]
	public int LastIndexOf(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	public int lastIndexOf(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }
	
	[Value("map")]
	public Array Map(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public Array map(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	
	[Value("pop")]
	public dynamic Pop() { throw new System.NotImplementedException(); }
	public dynamic pop() { throw new System.NotImplementedException(); }
	
	[Value("push")]
	public int Push(params dynamic[] tems ) { throw new System.NotImplementedException(); }
	public int push(params dynamic[] tems) { throw new System.NotImplementedException(); }
	
	[Value("reduce")]
	public dynamic Reduce(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }
	public dynamic reduce(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }
	
	[Value("reduceRight")]
	public dynamic ReduceRight(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }
	public dynamic reduceRight(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }
	
	[Value("reverse")]
	public Array Reverse() { throw new System.NotImplementedException(); }
	public Array reverse() { throw new System.NotImplementedException(); }
	
	[Value("shift")]
	public dynamic? Shift() { throw new System.NotImplementedException(); }
	public dynamic? shift() { throw new System.NotImplementedException(); }
	
	[Value("slice")]
	public Array Slice(int start = 0, int end = 0 ) { throw new System.NotImplementedException(); }
	public Array slice(int start = 0, int end = 0) { throw new System.NotImplementedException(); }

	[Value("some")]
	public bool Some(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }
	public bool some(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("sort")]
	public Array Sort(Action comparefn ) { throw new System.NotImplementedException(); }
	public Array sort(Action comparefn) { throw new System.NotImplementedException(); }

	[Value("splice")]
	public Array Splice(int start, int deleteCount, params dynamic[] items ) { throw new System.NotImplementedException(); }
	public Array splice(int start, int deleteCount, params dynamic[] items) { throw new System.NotImplementedException(); }
	/*
	public string ToLocaleString(dynamic? reserved1 = null, dynamic? reserved2 = null)
	{
		throw new System.NotImplementedException();
	}*/
	
	[Value("toReversed")]
	public Array ToReversed() { throw new System.NotImplementedException(); }
	public Array toReversed() { throw new System.NotImplementedException(); }
	
	[Value("toSorted")]
	public Array ToSorted(Action comparefn ) { throw new System.NotImplementedException(); }
	public Array toSorted(Action comparefn) { throw new System.NotImplementedException(); }

	[Value("toSpliced")]
	public Array ToSpliced(int start, int skipCount,params dynamic[] items ) { throw new System.NotImplementedException(); }
	public Array toSpliced(int start, int skipCount, params dynamic[] items) { throw new System.NotImplementedException(); }

	[Value("toString")]
	public new string ToString() { throw new System.NotImplementedException(); }
	public new string toString() { throw new System.NotImplementedException(); }

	[Value("unshift")]
	public int Unshift(params dynamic[] items ) { throw new System.NotImplementedException(); }
	public int unshift(params dynamic[] items) { throw new System.NotImplementedException(); }

	[Value("values")]
	public List<dynamic> Values() { throw new System.NotImplementedException(); }
	public List<dynamic> values() { throw new System.NotImplementedException(); }

	[Value("with")]
	public Array With(int index, dynamic value ) { throw new System.NotImplementedException(); }
	public Array with(int index, dynamic value) { throw new System.NotImplementedException(); }
}

[To(ToAttribute.Default)]
public partial class Array<T> : ArrayPrototype
{
	[Value("prototype")]
	public static ArrayPrototype<T> Prototype { get; } = new();

	[Value("length")]
	public int Length { get; } = 0;
	public int length { get; } = 0;

	public Array(params T[] values) { throw new System.NotImplementedException(); }

	//Todo! Function for mapfn?
	[Value("from")]
	public static Array<T> From(T items, Action<T>? mapfn = null, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("isArray")]
	public static bool IsArray(dynamic arg) { throw new System.NotImplementedException(); }

	[Value("of")]
	public static Array<T> Of(params T[] items) { throw new System.NotImplementedException(); }
}

[Value("arrayPrototype")]
public partial class ArrayPrototype<T> : FunctionPrototype
{
	public ArrayPrototype() { }

	[Value("at")] 
	public T? At(int index) { throw new System.NotImplementedException(); }

	[Value("copyWithin")]
	public Array<T> CopyWithin(T target, int start, int end = 0) { throw new System.NotImplementedException(); }

	[Value("entries")]
	public List<dynamic> Entries() { throw new System.NotImplementedException(); }

	[Value("every")]
	public bool Every(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("fill")]
	public Array<T> Fill(T value, int start = 0, int end = 0) { throw new System.NotImplementedException(); }

	[Value("filter")]
	public Array<T> Filter(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("find")]
	public T? Find(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("findIndex")]
	public int FindIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("findLast")]
	public T? FindLast(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("findLastIndex")]
	public int FindLastIndex(Action predicate, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("flat")]
	public Array<T> Flat(int depth = 1) { throw new System.NotImplementedException(); }

	[Value("flatMap")]
	public Array<T> FlatMap(Action mapperFunction, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("forEach")]
	public GlobalObject.Undefined ForEach(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("includes")]
	public bool Includes(T searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }

	[Value("indexOf")]
	public int IndexOf(T searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }

	[Value("join")]
	public string Join(string separator = ",") { throw new System.NotImplementedException(); }

	[Value("keys")]
	public List<T> Keys() { throw new System.NotImplementedException(); }

	[Value("lastIndexOf")]
	public int LastIndexOf(dynamic searchElement, int fromIndex = 0) { throw new System.NotImplementedException(); }

	[Value("map")]
	public Array<T> Map(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("pop")]
	public T Pop() { throw new System.NotImplementedException(); }

	[Value("push")]
	public int Push(params T[] tems) { throw new System.NotImplementedException(); }

	[Value("reduce")]
	public T Reduce(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }

	[Value("reduceRight")]
	public T ReduceRight(Action callbackfn, dynamic? initialValue = null) { throw new System.NotImplementedException(); }

	[Value("reverse")]
	public Array<T> Reverse() { throw new System.NotImplementedException(); }

	[Value("shift")]
	public T? Shift() { throw new System.NotImplementedException(); }

	[Value("slice")]
	public Array<T> Slice(int start = 0, int end = 0) { throw new System.NotImplementedException(); }

	[Value("some")]
	public bool Some(Action callbackfn, dynamic? thisArg = null) { throw new System.NotImplementedException(); }

	[Value("sort")]
	public Array<T> Sort(Action comparefn) { throw new System.NotImplementedException(); }

	[Value("splice")]
	public Array<T> Splice(int start, int deleteCount, params T[] items) { throw new System.NotImplementedException(); }

	[Value("toReversed")]
	public Array<T> ToReversed() { throw new System.NotImplementedException(); }

	[Value("toSorted")]
	public Array<T> ToSorted(Action comparefn) { throw new System.NotImplementedException(); }

	[Value("toSpliced")]
	public Array<T> ToSpliced(int start, int skipCount, params dynamic[] items) { throw new System.NotImplementedException(); }

	[Value("toString")]
	public new string ToString() { throw new System.NotImplementedException(); }

	[Value("unshift")]
	public int Unshift(params T[] items) { throw new System.NotImplementedException(); }

	[Value("values")]
	public List<T> Values() { throw new System.NotImplementedException(); }

	[Value("with")]
	public Array<T> With(int index, T value) { throw new System.NotImplementedException(); }
}
