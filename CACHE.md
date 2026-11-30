# verbose-raylib — API Cache

## Project Summary

**verbose-raylib** (`v0.2.1`) is a **100% pure VerBose-Lang** (zero custom C files) idiomatic wrapper for **Raylib 5.x / 6.x**. It exposes ABI-verified Raylib structs/enums, native C FFI bindings (2D/3D drawing, input, cameras, collisions, textures, audio, `rlgl` culling), pure-VerBose 2D/3D vector & rectangle math, color palettes, high-level window/orbital-camera/HUD helpers, and a pure-VerBose headless mock backend for CI.

- **Umbrella Include**: `Include "raylib.vb"` (re-exports `raylib_types.vb`, `raylib_ffi.vb`, `raylib_shim.vb`, `raylib_colors.vb`, `raylib_math.vb`, `raylib_gfx.vb`)
- **Headless CI Mock**: `-I tests/mock -I src` (`tests/mock/raylib_mock.vb` implements pure-VerBose drop-in stubs for all `raylib_ffi.vb` functions)
- **Link Libraries**: `-lraylib -lm`

---

## Public Types (`src/raylib_types.vb`)

- **Structs (23)**: `Vector2`, `Vector3`, `Vector4`, `Matrix`, `Color`, `Rectangle`, `Image`, `Texture2D`, `RenderTexture2D`, `NPatchInfo`, `GlyphInfo`, `Font`, `Camera2D`, `Camera3D`, `Ray`, `RayCollision`, `BoundingBox`, `FilePathList`, `Shader`, `Wave`, `AudioStream`, `Sound`, `Music`
- **Enums (8)**: `ConfigFlags`, `TraceLogLevel`, `KeyboardKey`, `MouseButton`, `BlendMode`, `CameraMode`, `CameraProjection`, `TextureFilter`

---

## High-Level Graphics, Camera & HUD Helpers (`src/raylib_gfx.vb`)

| Function / Sub | Description |
| :--- | :--- |
| `RlOpen(width, height, fps As Integer, title As String)` | Open a Raylib window and set target FPS. |
| `RlOpenQuiet(width, height, fps As Integer, title As String)` | Silence info logs (`LOG_WARNING`), open window, and set target FPS. |
| `RlRunning() As Boolean` | Return `True` while the window should stay open (`Not WindowShouldClose()`). |
| `RlClose()` | Close the active Raylib window and OpenGL context. |
| `RlBeginFrame(bg As Color)` | Begin drawing and clear the background with `bg`. |
| `RlEndFrame()` | Finish drawing and swap framebuffers. |
| `RlCamera2D(offset, target As Vector2, rotation, zoom As Single) As Camera2D` | Construct a `Camera2D` with given offset, target, rotation, and zoom. |
| `RlCamera3D(pos, target As Vector3, fovy As Single) As Camera3D` | Construct a Y-up perspective `Camera3D`. |
| `RlOrbitCamera(ByRef cam As Camera3D, radius, yawRad, pitchRad As Single)` | Position `cam.position` spherically around `cam.target`. |
| `RlDrawGlowCircle(center As Vector2, radius As Single, col As Color)` | Draw a soft multi-layer glowing circle around `center`. |
| `RlDrawPanel(bounds As Rectangle, fill, border As Color)` | Draw a rounded UI panel with fill and 1px border. |
| `RlDrawProgressBar(bounds As Rectangle, ratio As Single, bg, fg, border As Color)` | Draw a clamped `[0..1]` horizontal progress bar. |
| `RlDrawCenteredText(text As String, centerX, posY, fontSize As Integer, col As Color)` | Draw text horizontally centered at `centerX`. |
| `RlDrawHudBanner(title, subtitle As String, panelW As Single)` | Draw a styled top-left HUD title/subtitle panel. |
| `RlButton(bounds As Rectangle, label As String, fontSize As Integer) As Boolean` | Draw an interactive immediate-mode button; returns `True` when clicked. |
| `RlDrawOrbitRing(center As Vector3, radius As Single, segments As Integer, col As Color)` | Draw a horizontal 3D wireframe ring around `center`. |
| `RlDrawAxes3D(origin As Vector3, length As Single)` | Draw RGB X/Y/Z 3D coordinate axes from `origin`. |

---

## Pure-VerBose 2D/3D Math (`src/raylib_math.vb`)
*Public constants:* `RL_PI`, `RL_TAU`, `RL_DEG2RAD`, `RL_RAD2DEG`

| Function | Description |
| :--- | :--- |
| `RlClampF(v, lo, hi As Single) As Single` | Clamp single-precision float `v` to `[lo, hi]`. |
| `RlLerpF(a, b, t As Single) As Single` | Linear interpolation between floats `a` and `b`. |
| `Vec2(x, y As Single) As Vector2` | Construct a `Vector2(x, y)`. |
| `Vec2Zero() As Vector2` | Return zero `Vector2(0, 0)`. |
| `Vec2Add(a, b As Vector2) As Vector2` | Component-wise `Vector2` addition. |
| `Vec2Sub(a, b As Vector2) As Vector2` | Component-wise `Vector2` subtraction. |
| `Vec2Scale(v As Vector2, s As Single) As Vector2` | Scale `Vector2` by scalar `s`. |
| `Vec2Dot(a, b As Vector2) As Single` | 2D dot product. |
| `Vec2LenSq(v As Vector2) As Single` | Squared length of `Vector2`. |
| `Vec2Len(v As Vector2) As Single` | Euclidean length of `Vector2`. |
| `Vec2Dist(a, b As Vector2) As Single` | Distance between two 2D points. |
| `Vec2Norm(v As Vector2) As Vector2` | Unit-length `Vector2` (safe for zero vector). |
| `Vec2Lerp(a, b As Vector2, t As Single) As Vector2` | Linear interpolation between two `Vector2` values. |
| `Vec2Rotate(v As Vector2, radians As Single) As Vector2` | Rotate `Vector2` counter-clockwise by `radians`. |
| `Vec3(x, y, z As Single) As Vector3` | Construct a `Vector3(x, y, z)`. |
| `Vec3Zero() As Vector3` | Return zero `Vector3(0, 0, 0)`. |
| `Vec3Add(a, b As Vector3) As Vector3` | Component-wise `Vector3` addition. |
| `Vec3Sub(a, b As Vector3) As Vector3` | Component-wise `Vector3` subtraction. |
| `Vec3Scale(v As Vector3, s As Single) As Vector3` | Scale `Vector3` by scalar `s`. |
| `Vec3Dot(a, b As Vector3) As Single` | 3D dot product. |
| `Vec3Cross(a, b As Vector3) As Vector3` | 3D cross product `a × b`. |
| `Vec3Len(v As Vector3) As Single` | Euclidean length of `Vector3`. |
| `Vec3Dist(a, b As Vector3) As Single` | Distance between two 3D points. |
| `Vec3Norm(v As Vector3) As Vector3` | Unit-length `Vector3` (safe for zero vector). |
| `Vec3Lerp(a, b As Vector3, t As Single) As Vector3` | Linear interpolation between two `Vector3` values. |
| `Rect(x, y, w, h As Single) As Rectangle` | Construct a `Rectangle`. |
| `RectCenter(r As Rectangle) As Vector2` | Return center point of `Rectangle`. |
| `RectContains(r As Rectangle, p As Vector2) As Boolean` | Return `True` if point `p` lies inside `r`. |
| `RectOverlaps(a, b As Rectangle) As Boolean` | Return `True` if rectangles `a` and `b` overlap. |

---

## Color Constructors & Palette (`src/raylib_colors.vb`)

| Function | Description |
| :--- | :--- |
| `RlRgba(r, g, b, a As Integer) As Color` | Construct clamped RGBA `Color` from 0..255 integers. |
| `RlRgb(r, g, b As Integer) As Color` | Construct opaque RGB `Color` (`a = 255`). |
| `RlWithAlpha(c As Color, alpha As Single) As Color` | Return `c` with opacity scaled by `alpha` (`0..1`). |
| `RlHsv(hue, sat, val As Single) As Color` | Convert HSV (`0..360`, `0..1`, `0..1`) to `Color`. |
| `RlLerpColor(a, b As Color, t As Single) As Color` | Linearly blend between colors `a` and `b`. |
| `RlBlack()`, `RlWhite()`, `RlRayWhite()`, `RlMidnight()`, `RlSlate()`, `RlDarkGray()`, `RlLightGray()`, `RlRed()`, `RlCoral()`, `RlOrange()`, `RlGold()`, `RlYellow()`, `RlGreen()`, `RlEmerald()`, `RlCyan()`, `RlSkyBlue()`, `RlBlue()`, `RlPurple()`, `RlMagenta()` | Named palette `Color` constructors (`As Color`). |

---

## Pure-VerBose Shim & ABI Helpers (`src/raylib_shim.vb`)

| Function / Sub | Description |
| :--- | :--- |
| `RlShimDrawCircleGradient(cx, cy, radius As Single, inner, outer As Color)` | Draw a radial gradient circle using float center coordinates (Raylib 5/6 compat). |
| `RlShimPollDroppedFile(outPath As Pointer, cap As Integer) As Integer` | Copy first OS drag-and-drop file path into `outPath` (`1` if dropped, `0` otherwise). |
| `RlShimRandomFloat(minVal, maxVal As Single) As Single` | Uniform pseudo-random `Single` in `[minVal, maxVal]`. |
| `RlShimIntToFloat(v As Integer) As Single` | Convert `Integer` to `Single`. |
| `RlShimFloatToInt(v As Single) As Integer` | Truncate `Single` to `Integer`. |
| `RlShimClampByte(v As Integer) As Byte` | Clamp integer `v` to `[0, 255]` as `Byte`. |
| `RlShimVersionString() As String` | Return wrapper compatibility identifier (`"6.x-pure-vb"`). |
| `RlShimSizeOfColor()`, `RlShimSizeOfVector2()`, `RlShimSizeOfVector3()`, `RlShimSizeOfRectangle()`, `RlShimSizeOfCamera2D()`, `RlShimSizeOfCamera3D()`, `RlShimSizeOfRay()`, `RlShimSizeOfRayCollision()`, `RlShimSizeOfTexture2D()`, `RlShimSizeOfRenderTexture2D()`, `RlShimSizeOfFont()`, `RlShimSizeOfSound()` | Return verified 64-bit C ABI byte sizes of the corresponding Raylib structs (`As Integer`). |

---

## Native Raylib C FFI Bindings (`src/raylib_ffi.vb`)

| Category | Exposed Functions / Subs |
| :--- | :--- |
| **Window & Context (17)** | `InitWindow`, `CloseWindow`, `WindowShouldClose`, `IsWindowReady`, `IsWindowResized`, `GetScreenWidth`, `GetScreenHeight`, `GetRenderWidth`, `GetRenderHeight`, `SetWindowTitle`, `SetWindowSize`, `SetWindowMinSize`, `SetWindowMaxSize`, `SetConfigFlags`, `SetTraceLogLevel`, `ToggleFullscreen`, `ToggleBorderlessWindowed` — create/query/resize/toggle window and logging state. |
| **Timing (4)** | `SetTargetFPS`, `GetFrameTime`, `GetTime`, `GetFPS` — frame pacing and elapsed time queries. |
| **Drawing Modes (11)** | `BeginDrawing`, `EndDrawing`, `ClearBackground`, `BeginMode2D`, `EndMode2D`, `BeginMode3D`, `EndMode3D`, `BeginBlendMode`, `EndBlendMode`, `BeginScissorMode`, `EndScissorMode`, `BeginTextureMode`, `EndTextureMode` — frame, 2D/3D camera, blend, scissor, and offscreen render-target scopes. |
| **Keyboard Input (7)** | `IsKeyPressed`, `IsKeyDown`, `IsKeyReleased`, `IsKeyUp`, `GetKeyPressed`, `GetCharPressed`, `SetExitKey` — keyboard state and text input polling. |
| **Mouse Input (12)** | `IsMouseButtonPressed`, `IsMouseButtonDown`, `IsMouseButtonReleased`, `GetMouseX`, `GetMouseY`, `GetMousePosition`, `GetMouseDelta`, `GetMouseWheelMove`, `HideCursor`, `ShowCursor`, `DisableCursor`, `EnableCursor` — mouse buttons, position/delta/wheel, and cursor visibility/lock. |
| **Camera & Projection (6)** | `UpdateCamera`, `UpdateCameraPro`, `GetScreenToWorldRay`, `GetWorldToScreen`, `GetScreenToWorld2D`, `GetWorldToScreen2D` — built-in camera controllers and screen↔world transforms. |
| **2D Shapes (28)** | `DrawPixel`, `DrawPixelV`, `DrawLine`, `DrawLineV`, `DrawLineEx`, `DrawLineBezier`, `DrawCircle`, `DrawCircleV`, `DrawCircleGradient`, `DrawCircleLines`, `DrawCircleLinesV`, `DrawRing`, `DrawEllipse`, `DrawRectangle`, `DrawRectangleV`, `DrawRectangleRec`, `DrawRectanglePro`, `DrawRectangleLines`, `DrawRectangleLinesEx`, `DrawRectangleRounded`, `DrawRectangleRoundedLinesEx`, `DrawRectangleGradientV`, `DrawRectangleGradientH`, `DrawTriangle`, `DrawTriangleLines`, `DrawPoly`, `DrawPolyLines`, `DrawPolyLinesEx` — immediate-mode 2D primitives. |
| **2D Collision (6)** | `CheckCollisionRecs`, `CheckCollisionCircles`, `CheckCollisionCircleRec`, `CheckCollisionPointRec`, `CheckCollisionPointCircle`, `GetCollisionRec` — 2D overlap tests and intersection rectangle. |
| **Text & Fonts (6)** | `DrawFPS`, `DrawText`, `DrawTextEx`, `MeasureText`, `MeasureTextEx`, `GetFontDefault` — bitmap/TTF text rendering and measurement. |
| **Images & Textures (14)** | `GenImageColor`, `UnloadImage`, `LoadTexture`, `LoadTextureFromImage`, `UnloadTexture`, `UpdateTexture`, `SetTextureFilter`, `DrawTexture`, `DrawTextureV`, `DrawTextureEx`, `DrawTextureRec`, `DrawTexturePro`, `LoadRenderTexture`, `UnloadRenderTexture` — CPU image creation, GPU texture upload/filtering/blitting, and FBO render textures. |
| **3D Shapes, rlgl & Collision (26)** | `DrawLine3D`, `DrawPoint3D`, `DrawCircle3D`, `DrawTriangle3D`, `rlDisableBackfaceCulling`, `rlEnableBackfaceCulling`, `DrawCube`, `DrawCubeV`, `DrawCubeWires`, `DrawCubeWiresV`, `DrawSphere`, `DrawSphereEx`, `DrawSphereWires`, `DrawCylinder`, `DrawCylinderEx`, `DrawCylinderWires`, `DrawCapsule`, `DrawPlane`, `DrawRay`, `DrawGrid`, `DrawBoundingBox`, `CheckCollisionSpheres`, `CheckCollisionBoxes`, `CheckCollisionBoxSphere`, `GetRayCollisionSphere`, `GetRayCollisionBox` — 3D geometry drawing, culling toggles, and 3D intersection queries. |
| **Color Utilities (7)** | `Fade`, `ColorToInt`, `ColorFromHSV`, `ColorAlpha`, `ColorTint`, `ColorLerp`, `GetColor` — Raylib color conversion and blending functions. |
| **Audio (13)** | `InitAudioDevice`, `CloseAudioDevice`, `IsAudioDeviceReady`, `SetMasterVolume`, `LoadSound`, `UnloadSound`, `PlaySound`, `StopSound`, `PauseSound`, `ResumeSound`, `IsSoundPlaying`, `SetSoundVolume`, `SetSoundPitch` — sound device and playback control. |
| **Random, Files & Misc (6)** | `GetRandomValue`, `SetRandomSeed`, `TakeScreenshot`, `IsFileDropped`, `LoadDroppedFiles`, `UnloadDroppedFiles` — RNG, screenshot capture, and OS file drop API. |
| **C Math (`-lm`, 6)** | `sqrtf`, `sinf`, `cosf`, `atan2f`, `fabsf`, `fmodf` — single-precision `libm` math functions. |
