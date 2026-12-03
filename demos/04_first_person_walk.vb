' Demo 04: First Person Walk
' A simple FPS-style walk through a small arena.
' Controls:
'   W / A / S / D   - Move
'   Mouse           - Look around (cursor hidden)
'   Shift           - Sprint
'   R               - Reset to spawn
'   ESC / window close - Quit
Include "raylib.vb"

Structure Pillar
  Dim x, z, radius As Single
  Dim color As Color
End Structure

Structure Orb
  Dim x, z, baseY, radius As Single
  Dim phase As Single
  Dim color As Color
End Structure

Public Function main() As Integer
  RlOpenQuiet(1120, 680, 60, "VerBose-Raylib :: 04 First Person Walk")
  HideCursor()

  ' --- Player state (eye height ~1.7, facing -Z at yaw = 0) ---
  Dim pos As Vector3 = Vec3(0.0, 1.7, 15.0)
  Dim yaw As Single = 0.0
  Dim pitch As Single = 0.0
  Dim walkSpeed As Single = 7.0
  Dim sprintSpeed As Single = 12.0
  Dim bobPhase As Single = 0.0
  Dim bob As Single = 0.0
  Dim distance As Single = 0.0
  Dim sprinting As Boolean = False

  ' --- World: 4 corner pillars in a +/-20 arena ---
  Dim pillars(4) As Pillar
  pillars(0) = Pillar With ( x = -8.0, z = -8.0, radius = 1.5, color = RlLightGray() )
  pillars(1) = Pillar With ( x =  8.0, z = -8.0, radius = 1.5, color = RlLightGray() )
  pillars(2) = Pillar With ( x = -8.0, z =  8.0, radius = 1.5, color = RlLightGray() )
  pillars(3) = Pillar With ( x =  8.0, z =  8.0, radius = 1.5, color = RlLightGray() )

  ' --- World: floating orbs ---
  Dim orbs(3) As Orb
  orbs(0) = Orb With ( x = -13.0, z = -13.0, baseY = 2.5, radius = 0.8, phase = 0.0, color = RlCyan() )
  orbs(1) = Orb With ( x = 13.0, z = 13.0, baseY = 3.0, radius = 0.9, phase = 2.1, color = RlOrange() )
  orbs(2) = Orb With ( x = 13.0, z = -13.0, baseY = 2.2, radius = 0.7, phase = 4.2, color = RlEmerald() )

  While RlRunning() Do
    Dim dt As Single = RlClampF(GetFrameTime(), 0.001, 0.05)

    ' --- Mouse look ---
    Dim mouseD As Vector2 = GetMouseDelta()
    yaw = yaw - mouseD.x * 0.0025
    pitch = pitch - mouseD.y * 0.0025
    pitch = RlClampF(pitch, -1.5, 1.5)

    ' --- Movement input (W/S = forward/back, D/A = right/left) ---
    Dim forward As Single = 0.0
    Dim right As Single = 0.0
    If IsKeyDown(KEY_W) Then
      forward = forward + 1.0
    End If
    If IsKeyDown(KEY_S) Then
      forward = forward - 1.0
    End If
    If IsKeyDown(KEY_D) Then
      right = right + 1.0
    End If
    If IsKeyDown(KEY_A) Then
      right = right - 1.0
    End If
    sprinting = IsKeyDown(KEY_LEFT_SHIFT) Or IsKeyDown(KEY_RIGHT_SHIFT)

    ' Horizontal basis vectors (y-up right-handed): yaw = 0 looks down -Z
    Dim fwdX As Single = -cosf(yaw)
    Dim fwdZ As Single = -sinf(yaw)
    Dim rightX As Single = sinf(yaw)
    Dim rightZ As Single = -cosf(yaw)

    Dim moveX As Single = fwdX * forward + rightX * right
    Dim moveZ As Single = fwdZ * forward + rightZ * right
    Dim moveLen As Single = sqrtf(moveX * moveX + moveZ * moveZ)
    Dim moving As Boolean = (moveLen > 0.0001)
    If moving Then
      moveX = moveX / moveLen
      moveZ = moveZ / moveLen
      Dim speed As Single = walkSpeed
      If sprinting Then
        speed = sprintSpeed
      End If
      pos.x = pos.x + moveX * speed * dt
      pos.z = pos.z + moveZ * speed * dt
      distance = distance + speed * dt
      bobPhase = bobPhase + dt * 11.0
    End If

    ' --- Head bob (smoothed) ---
    Dim bobTarget As Single = 0.0
    If moving Then
      bobTarget = sinf(bobPhase) * 0.06
    End If
    bob = RlLerpF(bob, bobTarget, RlClampF(dt * 10.0, 0.0, 1.0))

    ' --- Pillar collision (circle push-out) ---
    For i = 0 To 3 Do
      Dim dx As Single = pos.x - pillars(i).x
      Dim dz As Single = pos.z - pillars(i).z
      Dim d2 As Single = dx * dx + dz * dz
      Dim minD As Single = pillars(i).radius + 0.35
      If d2 < minD * minD Then
        Dim d As Single = sqrtf(d2)
        If d > 0.0001 Then
          Dim push As Single = (minD - d) / d
          pos.x = pos.x + dx * push
          pos.z = pos.z + dz * push
        End If
      End If
    End For

    ' --- Arena bounds ---
    pos.x = RlClampF(pos.x, -19.0, 19.0)
    pos.z = RlClampF(pos.z, -19.0, 19.0)

    ' --- Reset ---
    If IsKeyPressed(KEY_R) Then
      pos = Vec3(0.0, 1.7, 15.0)
      yaw = 0.0
      pitch = 0.0
      distance = 0.0
    End If

    ' --- Camera (first person: target = eye + look direction) ---
    Dim eye As Vector3 = Vec3(pos.x, pos.y + bob, pos.z)
    Dim cosP As Single = cosf(pitch)
    Dim dirX As Single = -cosf(yaw) * cosP
    Dim dirY As Single = sinf(pitch)
    Dim dirZ As Single = -sinf(yaw) * cosP
    Dim camTarget As Vector3 = Vec3(eye.x + dirX, eye.y + dirY, eye.z + dirZ)
    Dim cam As Camera3D = RlCamera3D(eye, camTarget, 75.0)

    ' --- Draw world ---
    RlBeginFrame(RlRgb(8, 12, 24))
    BeginMode3D(cam)
      ' Floor + grid
      DrawPlane(Vec3(0.0, -0.02, 0.0), Vec2(200.0, 200.0), RlDarkGray())
      DrawGrid(16, 2.5)

      ' Arena walls
      DrawCube(Vec3(0.0, 1.5, -20.5), 42.0, 3.0, 1.0, RlSlate())
      DrawCube(Vec3(0.0, 1.5, 20.5), 42.0, 3.0, 1.0, RlSlate())
      DrawCube(Vec3(-20.5, 1.5, 0.0), 1.0, 3.0, 42.0, RlSlate())
      DrawCube(Vec3(20.5, 1.5, 0.0), 1.0, 3.0, 42.0, RlSlate())

      ' Pillars
      For i = 0 To 3 Do
        DrawCylinder(Vec3(pillars(i).x, 1.75, pillars(i).z), pillars(i).radius, pillars(i).radius, 3.5, 12, pillars(i).color)
      End For

      ' Crates
      DrawCube(Vec3(-12.0, 0.75, -12.0), 1.5, 1.5, 1.5, RlOrange())
      DrawCube(Vec3(12.0, 0.75, 12.0), 1.5, 1.5, 1.5, RlEmerald())
      DrawCube(Vec3(-14.0, 0.5, 14.0), 1.0, 1.0, 1.0, RlCyan())
      DrawCube(Vec3(14.0, 0.5, -14.0), 1.0, 1.0, 1.0, RlCoral())

      ' Central beacon with gyroscope rings
      Dim t As Single = Single(GetTime())
      DrawCylinder(Vec3(0.0, 2.5, 0.0), 1.0, 1.4, 5.0, 16, RlSlate())
      DrawSphere(Vec3(0.0, 5.4, 0.0), 1.4, RlGold())
      DrawCircle3D(Vec3(0.0, 5.4, 0.0), 2.0, Vec3(0.0, 1.0, 0.0), 0.0, RlCyan())
      DrawCircle3D(Vec3(0.0, 5.4, 0.0), 2.0, Vec3(cosf(t * 0.8), 1.0, sinf(t * 0.8)), 0.0, RlOrange())

      ' Floating orbs
      For i = 0 To 2 Do
        Dim oy As Single = orbs(i).baseY + sinf(t + orbs(i).phase) * 0.5
        DrawSphere(Vec3(orbs(i).x, oy, orbs(i).z), orbs(i).radius, orbs(i).color)
      End For
    EndMode3D()

    ' --- 2D HUD ---
    Dim stateLabel As String = "WALK"
    If sprinting Then
      stateLabel = "SPRINT"
    End If
    RlDrawHudBanner("First Person Walk", $"Pos: {Integer(pos.x)},{Integer(pos.z)} | {stateLabel} | {Integer(distance)}m | FPS: {GetFPS()}", 560.0)

    ' Crosshair
    Dim cx As Integer = GetScreenWidth() / 2
    Dim cy As Integer = GetScreenHeight() / 2
    DrawLine(cx - 12, cy, cx + 12, cy, RlWithAlpha(RlWhite(), 0.85))
    DrawLine(cx, cy - 12, cx, cy + 12, RlWithAlpha(RlWhite(), 0.85))
    DrawCircle(cx, cy, 2.0, RlCyan())

    RlEndFrame()
  End While

  ShowCursor()
  RlClose()
  Return 0
End Function
