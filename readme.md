# HexGrid

A lightweight C# library for working with hexagonal grids using cube coordinates. Includes algorithms for line drawing, ranges, and shapes, with an optional WPF demo project.

![Hex grid demo](./assets/hexgrid_demo.gif)

## Features
- Cube coordinate system (q, r, s)
- Hex → pixel and pixel → hex conversion
- Line drawing between hexes
- Range and area queries
- Shape generation (lines, rectangles)
- Layout support (pointy-top / flat-top)

## Getting started

#### 1. Create a layout:

Currently, the only layout style supported is called HexGrid, which is a rectangular shape that fills itself with hexes. More are expected to be added in the future.

```
var hexSize = new Point(30, 30);
var gridSize = new Point(15, 8);
var origin = new Point(33, 33);
var style = Hex.Style.FlatTop;

var grid = new HexGrid(hexSize, gridSize, origin, style);
```

#### 2. Get a hex from a screen location (pixel-to-hex):

```
double x = xPos;
double y = yPos;

var coordinates = grid.GetHexCoordinates(x, y);
var hex = grid.GetActualHex(coordinates);
```

#### 3. Get a screen location from hex (hex-to-pixel):

```
HexCoordinates myCoords;
HexPoint screenPos = grid.GetHexLocation(myCoords);

double x = screenPos.X;
double y = screenPos.Y;
```

#### 4. Draw a line between two hexes & add to the layout:

```
HexCoordinates start;
HexCoordinates end;

HexPoint lineStart = grid.GetHexLocation(start);
HexPoint lineEnd = grid.GetHexLocation(end);

HexShapeId id = HexShapeId.NewId();

HexLine line = new(id)
{
	StartLocation = lineStart,
	EndLocation = lineEnd
};

grid.AddShape(line);

var returnedLine = grid.GetShape(id);
```

## Demo

A small WPF demo is included showing:

- Grid rendering
- Mouse hover coordinates
- Shape overlays

## Roadmap

- Further layout styles
- Conversion between coordinate systems
- Field of view/pathfinding
- Shape composition system
- Performance optimisations

## Contributing 

PRs welcome. This project is primarily for learning and demonstration purposes.

## Thanks

Particular thanks is noted to [Red Blob Games](https://www.redblobgames.com/grids/hexagons/) for their excellent guide.

## License

MIT
