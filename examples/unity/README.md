# Unity: open a door

1. On [polymolly.dev](https://polymolly.dev), open a model with moving parts (for example the
   [Passenger Car](https://polymolly.dev/model/passenger-car)) and download it **for Unity**.
2. Import the package. Its postprocessor builds a prefab with colliders and sockets, and adds a `PolyMollyPart`
   component to every moving part (URP and Built-in).
3. Put the prefab in a scene and add `OpenDoors.cs` (below) to it.

`PolyMollyPart`:

- `SetOpen(t)`: 0 = closed, 1 = open.
- `SetAmount(value)`: degrees for a hinge, meters for a slide.
- `Spin(degrees)`: turns a wheel.
