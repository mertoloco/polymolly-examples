# Godot 4: open a door

1. On [polymolly.dev](https://polymolly.dev), open a model with moving parts (for example the
   [Passenger Car](https://polymolly.dev/model/passenger-car)) and download it **for Godot**.
2. Unzip the package anywhere under `res://` and keep its folder together.
3. Instance its `.tscn` in your scene and attach `open_doors.gd` (below) to any node, pointing `model` at the instance.

The package's root script (`polymolly_parts.gd`) does the work:

- `set_open(name, t)`: 0 = closed, 1 = open.
- `set_amount(name, value)`: radians for a hinge, meters for a slide.
- `spin(name, radians)`: turns a wheel.

The part names are listed in the package's `receipt.json` (`moving_parts`).
