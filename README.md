# Smart.Converter .NET - Type converter library

[![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Converter.svg)](https://www.nuget.org/packages/Usa.Smart.Converter)

## Features

* `IObjectConverter` / `ObjectConverter` — type conversion system with factory-based extensibility
* Built-in converter factories for numeric types, `bool`, `string`, `Enum`, `DateTime`, `Guid`, `DBNull`, `IParsable<T>`, collections, and more
* Supports cast operators, constructors, and parse methods for conversion

## Usage

```csharp
var converter = ObjectConverter.Default;

// Convert
converter.Convert<int>("123");                                // 123
converter.Convert<DateOnly>("2000-01-02");                    // 2000-01-02
converter.Convert<List<int>>(new[] { "1", "2" });             // [1, 2]
converter.Convert<string>(new DateTime(2000, 1, 2, 3, 4, 5)); // "2000-01-02T03:04:05.0000000"

// Invalid or out of range value is converted to the default value
converter.Convert<int>("x");                                  // 0
converter.Convert<int?>("x");                                 // null
converter.Convert<byte>(300);                                 // 0

// TryConvert returns false for invalid or out of range value
converter.TryConvert("x", typeof(int), out var result);       // false

// Unsupported conversion throws ObjectConverterException
converter.CanConvert(typeof(int), typeof(List<int>));         // false

// Undefined enum value is accepted
converter.Convert<DayOfWeek>(9);                              // (DayOfWeek)9
```
