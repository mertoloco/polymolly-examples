# Poly Molly

**Free low-poly 3D models for games — resize, recolor and weather them in your browser, then drop them into Godot,
Unity, Blender or the web.**

[polymolly.dev](https://polymolly.dev) · [Library](https://polymolly.dev/library) · [Packs](https://polymolly.dev/library#packs) ·
[Characters](https://polymolly.dev/characters) · [Engines](https://polymolly.dev/engines) · [For AI agents](https://polymolly.dev/agents) ·
[License](https://polymolly.dev/license)

This repository holds the **open parts** around Poly Molly: how to connect an AI agent to the catalogue (MCP), small
engine examples that open a door in code, and notes on the file format. The models themselves are not in this repo:
you download them from the site, free, no account needed for GLB.

---

## What you get

- **Every low-poly model is free**, commercial use included, no credit required.
- **Real-world scale** (1 unit = 1 m, +Y up, front +Z) and a **single palette texture** with nearest filtering, so a
  model never opens white and a whole pack uses one material.
- **Settings before you download**: size, shape options and color schemes in [Studio](https://polymolly.dev/studio).
- **Moving parts that move in your engine**: doors, lids, hatches and wheels come as their own nodes with the origin
  on the hinge or axle.
- **Engine packages**: a GLB, a Godot 4 package (`.tscn` with colliders and sockets) or a Unity package (prefab with
  colliders, sockets and moving parts).
- **Packs**: themed sets (a railway station, a medieval village, a harbor, an airport …) where every part shares one
  scale and one palette.

## Connect an AI agent (MCP)

Endpoint (Streamable HTTP, no sign-in): `https://polymolly.dev/mcp`

**Claude Code**

```bash
claude mcp add --transport http polymolly https://polymolly.dev/mcp
```

**Cursor** — `~/.cursor/mcp.json` (or `.cursor/mcp.json` in a project):

```json
{
  "mcpServers": {
    "polymolly": { "url": "https://polymolly.dev/mcp" }
  }
}
```

**Any other client**: point it at the endpoint. A client that only speaks stdio can use a bridge:
`npx mcp-remote https://polymolly.dev/mcp`

Then ask for what you need, for example *"Find a low-poly wooden crate under 600 triangles and give me the GLB"* or
*"Build the passenger car as a Godot package with the doors on"*. The tools: `search_assets`, `get_asset`,
`build_asset`, `build_character`, `list_kits`, `get_kit`, `get_scene` — details on [/agents](https://polymolly.dev/agents).

**No MCP in your chat?** Attach [catalog.txt](https://github.com/mertoloco/polymolly-catalog/blob/main/catalog.txt)
from the [Poly Molly catalog](https://github.com/mertoloco/polymolly-catalog): every model, pack and character in one
list, with their pages.

## Open a door in code

Every model with moving parts lists them in its receipt (`moving_parts`): the node name, the kind (`rotate`, `slide`,
`spin`), the axis and the range. The node's origin is the hinge, so opening means turning one node.

| Engine | How | Example |
|---|---|---|
| Godot 4 | The package's `.tscn` has `polymolly_parts.gd`: `model.set_open("door_driver", 1.0)` | [examples/godot](examples/godot) |
| Unity | The package's postprocessor adds `PolyMollyPart` to each part: `part.SetOpen(1f)` | [examples/unity](examples/unity) |
| three.js | The GLB node carries `userData.polymolly.part` (axis, range, open) | [examples/threejs](examples/threejs) |

## Files and formats

| Format | Notes |
|---|---|
| GLB | One palette material, nearest filtering, sRGB; moving parts as nodes; the receipt in `asset.extras.polymolly` |
| Godot 4 package | `.tscn` + `.glb`: StaticBody3D colliders, Marker3D sockets, moving-parts script |
| Unity package | Prefab built on import (URP or Built-in): colliders, sockets, `PolyMollyPart` on each moving part |
| FBX, OBJ, USDZ | From the site's download menu; FBX for Unreal and Blender pipelines |

Every file is checked in Godot, Unity, Blender and three.js before release; the latest results are on
[polymolly.dev/engines](https://polymolly.dev/engines).

## License

- **The code in this repository** (examples, snippets): [MIT](LICENSE).
- **The models** you download from polymolly.dev: the [Poly Molly Free License](https://polymolly.dev/license) —
  free for commercial use, no credit required; do not resell or re-upload them to asset stores, and do not use them
  to train AI models. HD editions come with [Pro](https://polymolly.dev/pricing).

## Feedback

Found a model that imports wrong in your engine, or want a pack we do not have yet? Open an issue here, or use the
request button on any page of [polymolly.dev](https://polymolly.dev).
