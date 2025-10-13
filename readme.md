iiCalmForfeit
=========

iiCalmForfeit is a C# library targetting .NET8 providing basic functions to support modifications to Dominion: Storm over Gift 3, the 1998 RTS by Ion Storm.

| Name   | Read | Write | Comment
|--------|:----:|-------|--------
| 000    | ✗   |   ✗   | 
| BIN    | ✗   |   ✗   | 
| BLD    | ✗   |   ✗   | 
| DAT    | ✗   |   ✗   | Multiple formats?
| RDF    | ✔   |   ✔   | 
| SDC    | ✗   |   ✗   | 
| TBL    | ✔   |   ✔   | Plain text
| TL2    | ✔   |   ✗   | 
| TLH    | ✔   |   ✗   | 
| TLX    | ✗   |   ✗   | 
| WXM    | ✗   |   ✗   | 


## Usage

Sample code to use the library is provided below.

```csharp
// TBL
var tblProcessor = new TblProcessor();
var dependencyInfo = tblProcessor.Read<TblDepends>(@"D:\Games\DominionStormOverGift3\depends.tbl", TblType.Depends);

// RDF
var rdfProcessor = new RdfProcessor();
var files = rdfProcessor.Read(@"D:\Games\DominionStormOverGift3\audio.rdf");
foreach (var file in files)
{
    File.WriteAllBytes(@$"D:\data\DominionStormOverGift3\{file.filename}", file.bytes);
}

// TL2 / TLH
var tl2Processor = new Tl2Processor();
var tiles = tl2Processor.Read(@"D:\Games\DominionStormOverGift3\ARCTIC.TL2", @"D:\Games\DominionStormOverGift3\arctic.tlh", @"D:\Games\DominionStormOverGift3\colormap.dat");
foreach (var tile in tiles)
{
    Console.WriteLine($"Tile {tile.Index}: {tile.Image.Width}x{tile.Image.Height}, Attribute: 0x{tile.Attribute:X2}");
    tile.Image.SaveAsPng($"tile_{tile.Index}.png");
}
```

## Download

Compiled downloads are not available.

## Compiling

To clone and run this application, you'll need [Git](https://git-scm.com) and [.NET](https://dotnet.microsoft.com/) installed on your computer. From your command line:

```
# Clone this repository
$ git clone https://github.com/btigi/iiCalmForfeit

# Go into the repository
$ cd src

# Build  the app
$ dotnet build
```

## Licencing

iiCalmForfeit is licensed under the MIT license. Full licence details are available in license.md

Thanks to 'Black Nyasher' for the 'Dominion Modding Guide' for information on the TBL files.