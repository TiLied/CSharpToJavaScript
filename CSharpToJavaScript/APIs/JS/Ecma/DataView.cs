//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

[To(ToAttribute.Default)]
public partial class DataView : DataViewPrototype
{
	[Value("prototype")]
	public static DataViewPrototype Prototype { get; } = new();
	public DataView(ArrayBuffer buffer, int byteOffset = 0, int byteLength = 0) { }
}
public class DataViewPrototype : FunctionPrototype
{
	[Value("buffer")]
	public ArrayBuffer Buffer { get; } = new(0);
	[Value("byteLength")]
	public int ByteLength { get; } = 0;
	[Value("byteOffset")]
	public int ByteOffset { get; } = 0;

	public DataViewPrototype() { }

	[Value("getBigInt64")]
	public BigInt GetBigInt64(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getUBigInt64")]
	public BigInt GetUBigInt64(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getFloat32")]
	public float GetFloat32(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getFloat64")]
	public float GetFloat64(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getInt8")]
	public int GetInt8(int byteOffset)
	{
		throw new System.NotImplementedException();
	}
	[Value("getInt16")]
	public int GetInt16(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getInt32")]
	public int GetInt32(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getUint8")]
	public int GetUint8(int byteOffset)
	{
		throw new System.NotImplementedException();
	}
	[Value("getUint16")]
	public int GetUint16(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("getUint32")]
	public int GetUint32(int byteOffset, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setBigInt64")]
	public GlobalObject.Undefined SetBigInt64(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setBigUint64")]
	public GlobalObject.Undefined SetBigUint64(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setFloat32")]
	public GlobalObject.Undefined SetFloat32(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setFloat64")]
	public GlobalObject.Undefined SetFloat64(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setInt8")]
	public GlobalObject.Undefined SetInt8(int byteOffset, dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("setInt16")]
	public GlobalObject.Undefined SetInt16(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setInt32")]
	public GlobalObject.Undefined SetInt32(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setUint8")]
	public GlobalObject.Undefined SetUint8(int byteOffset, dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("setUint16")]
	public GlobalObject.Undefined SetUint16(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}
	[Value("setUint32")]
	public GlobalObject.Undefined SetUint32(int byteOffset, dynamic value, bool littleEndian = true)
	{
		throw new System.NotImplementedException();
	}

}
