// - Microsoft provide Microsoft.Bcl.* packages that backport newer .NET Base Class Library (BCL) APIs to older frameworks.
// - These provide polyfills for features like async/await enhancements, HashCode, Span-like utilities, time and primitives.
// - Packages includes:
//   - Microsoft.Bcl.AsyncInterfaces
//   - Microsoft.Bcl.Async
//   - Microsoft.Bcl.HashCode
//   - Microsoft.Bcl.TimeProvider
//   - Microsoft.Bcl.Cryptography
//   - Microsoft.Bcl.Memory
//   - Microsoft.Bcl.Compression
//   - Microsoft.Bcl.Build
//   - Microsoft.Bcl.Numerics
//   - Microsoft.Bcl.Symbols
// - Enable using modern APIs on .NET Framework and older .NET/.NET Core versions without upgrading the runtime.
// - PolySharp is a popular open source polyfill library for supporting many more new C# features.
//   - https://www.nuget.org/packages/PolySharp/