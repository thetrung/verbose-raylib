# verbose-raylib

A **100% pure VerBose-Lang** (`v0.13.0`, zero custom C files!) idiomatic wrapper for **Raylib 5.x / 6.x** featuring modular ABI-verified bindings, pure-VerBose 2D/3D vector & rectangle math, color palettes, orbital 3D camera helpers, immediate-mode HUD widgets, pure-VerBose compatibility helpers, a pure-VerBose headless mock for CI, and 4 graphical demos.

## Layout

```text
verbose-raylib/
├── src/
│   ├── raylib.vb              # Single umbrella Include entry point
│   ├── raylib_types.vb        # ABI-verified Raylib structs & enums
│   ├── raylib_ffi.vb          # Native C FFI Declare bindings (2D, 3D, Input, Audio, Textures, rlgl)
│   ├── raylib_shim.vb         # Pure-VerBose compatibility helpers, dropped-file polling & ABI sizes
│   ├── raylib_colors.vb       # Palette constructors (RlRgb, RlRgba, RlHsv, RlCyan, ...)
│   ├── raylib_math.vb         # Pure-VerBose Vector2 / Vector3 / Rectangle math
│   └── raylib_gfx.vb          # High-level lifecycle, orbital camera, glow, HUD & UI helpers
├── demos/
│   ├── 01_particle_arena.vb   # 400 Arena-backed gravity/vortex particles with glow trails
│   ├── 02_solar_system_3d.vb  # Interactive 3D solar system with orbital camera & asteroid belt
│   ├── 03_arcade_breakout.vb  # Complete Breakout game using Match ... With & collision FFI
│   └── 04_first_person_walk.vb  # First-person walk: WASD move, mouse look, jump & wall collisions
├── tests/
│   ├── mock/
│   │   ├── raylib.vb          # Mock umbrella entry point for headless CI
│   │   └── raylib_mock.vb     # 100% pure-VerBose headless mock backend (no GPU/display needed)
│   └── test_raylib_wrapper.vb # ABI sizeof() & math/collision Test/Assert suite
├── verbose.toml               # Package manifest (for verbose-pkg / vpm)
├── CACHE.md                   # Project summary & full public API reference
└── makefile
```

## Quick Start

```vb
Include "raylib.vb"

Public Function main() As Integer
  RlOpenQuiet(800, 450, 60, "Hello VerBose + Raylib")
  While RlRunning() Do
    RlBeginFrame(RlMidnight())
    RlDrawGlowCircle(Vec2(400.0, 225.0), 42.0, RlCyan())
    RlDrawHudBanner("VerBose-Lang + Raylib", $"FPS: {GetFPS()}", 320.0)
    RlEndFrame()
  End While
  RlClose()
  Return 0
End Function
```

Compile and run directly with system `libraylib` (zero custom C shims required):

```bash
verbose app.vb -I src -lraylib -lm
```

Or install via `vpm` (`verbose-pkg`):

```bash
vpm add verbose-raylib thetrung/verbose-raylib
```

## API Reference

See **[CACHE.md](CACHE.md)** for the full list of accessible structs, enums, FFI bindings, and helper functions.

## Demos & Tests

```bash
# Build all 4 graphical demos against system libraylib
make demos

# Run individual graphical demos
make run-particles
make run-solar
make run-breakout
make run-walk

# Run headless test suite + all 4 demos headlessly (no display required)
make test

# Verify C ABI struct sizes directly against installed raylib.h / libraylib
make test-real
```
