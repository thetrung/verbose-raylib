' Demo 04: First Person Walk
' A simple first-person walk through a walled arena.
' Controls:
'   W A S D          - Move
'   Mouse            - Look around
'   LEFT/RIGHT SHIFT - Sprint
'   SPACE            - Jump
'   ESC              - Quit
Include "raylib.vb"

' Axis-aligned wall / obstacle box on the XZ plane (min/max corners + height)
Structure Wall
  Dim minX, minZ, maxX, maxZ, height As Single
  Dim col As Color
End Structure

' Resolve the player circle (radius) against wall boxes on the XZ plane, pushing out
Private Sub RlResolveWalls(ByRef pos As Vector3, radius As Single, walls() As Wall, count As Integer)
  For i = 0 To count - 1 Do
    With walls(i)
      Dim cx As Single = RlClampF(pos.x, .minX, .maxX)
      Dim cz As Single = RlClampF(pos.z, .minZ, .maxZ)
      Dim dx As Single = pos.x - cx
      Dim dz As Single = pos.z - cz
      Dim d2 As Single = dx * dx + dz * dz
      If d2 < radius * radius Then
        If d2 > 0.000001 Then
          Dim d As Single = sqrtf(d2)
          Dim push As Single = (radius - d) / d
          pos.x = pos.x + dx * push
          pos.z = pos.z + dz * push
        Else
          ' Center inside the box: push out along the axis of least penetration
          Dim pMinX As Single = pos.x - .minX
          Dim pMaxX As Single = .maxX - pos.x
          Dim pMinZ As Single = pos.z - .minZ
          Dim pMaxZ As Single = .maxZ - pos.z
          If pMinX <= pMaxX And pMinX <= pMinZ And pMinX <= pMaxZ Then
            pos.x = .minX - radius
          Else
            If pMaxX <= pMinZ And pMaxX <= pMaxZ Then
              pos.x = .maxX + radius
            Else
              If pMinZ <= pMaxZ Then
                pos.z = .minZ - radius
              Else
                pos.z = .maxZ + radius
              End If
            End If
          End If
        End If
      End If
    End With
  End For
End Sub

Public Function main() As Integer
  RlOpenQuiet(1120, 680, 60, "VerBose-Raylib :: 04 First Person Walk")
  HideCursor()

  ' Player state: eye height 1.7, spawn near the south wall facing north (yaw = 0 looks -Z)
  Dim pos As Vector3 = Vec3(0.0, 1.7, 9.0)
  Dim vy As Single = 0.0
  Dim yaw As Single = 0.0
  Dim pitch As Single = 0.0
  Dim grounded As Boolean = True
  Dim walkPhase As Single = 0.0

  ' World: arena walls + pillars / crates
  Dim walls(10) As Wall
  walls(0) = Wall With ( minX = -15.0, minZ = -15.0, maxX = -14.0, maxZ = 15.0, height = 3.0, col = RlSlate() )
  walls(1) = Wall With ( minX = 14.0, minZ = -15.0, maxX = 15.0, maxZ = 15.0, height = 3.0, col = RlSlate() )
  walls(2) = Wall With ( minX = -15.0, minZ = -15.0, maxX = 15.0, maxZ = -14.0, height = 3.0, col = RlSlate() )
  walls(3) = Wall With ( minX = -15.0, minZ = 14.0, maxX = 15.0, maxZ = 15.0, height = 3.0, col = RlSlate() )
  walls(4) = Wall With ( minX = -8.0, minZ = -4.0, maxX = -5.0, maxZ = -1.0, height = 3.0, col = RlCoral() )
  walls(5) = Wall With ( minX = 5.0, minZ = 5.0, maxX = 8.0, maxZ = 8.0, height = 3.0, col = RlEmerald() )
  walls(6) = Wall With ( minX = -3.0, minZ = 4.0, maxX = 0.0, maxZ = 7.0, height = 2.0, col = RlCyan() )
  walls(7) = Wall With ( minX = 4.0, minZ = -6.0, maxX = 7.0, maxZ = -3.0, height = 3.0, col = RlGold() )
  walls(8) = Wall With ( minX = -10.0, minZ = 8.0, maxX = -8.0, maxZ = 10.0, height = 6.0, col = RlPurple() )
  walls(9) = Wall With ( minX = 10.0, minZ = 0.0, maxX = 12.0, maxZ = 2.0, height = 1.2, col = RlOrange() )

  Dim walkSpeed As Single = 5.5
  Dim sprintSpeed As Single = 9.5
  Dim gravity As Single = 22.0
  Dim jumpSpeed As Single = 6.5
  Dim mouseSens As Single = 0.0025
  Dim playerRadius As Single = 0.35
  Dim eyeHeight As Single = 1.7

  While RlRunning() Do
    Dim dt As Single = RlClampF(GetFrameTime(), 0.001, 0.05)

    ' --- Look around (mouse) ---
    Dim md As Vector2 = GetMouseDelta()
    yaw = yaw - md.x * mouseSens
    pitch = pitch - md.y * mouseSens
    pitch = RlClampF(pitch, -1.5, 1.5)

    ' --- Move (WASD, camera-relative) ---
    Dim fwd As Single = 0.0
    Dim strafe As Single = 0.0
    If IsKeyDown(KEY_W) Then
      fwd = fwd + 1.0
    End If
    If IsKeyDown(KEY_S) Then
      fwd = fwd - 1.0
    End If
    If IsKeyDown(KEY_D) Then
      strafe = strafe + 1.0
    End If
    If IsKeyDown(KEY_A) Then
      strafe = strafe - 1.0
    End If
    Dim moveLen As Single = sqrtf(fwd * fwd + strafe * strafe)
    If moveLen > 0.0 Then
      fwd = fwd / moveLen
      strafe = strafe / moveLen
    End If
    Dim speed As Single = walkSpeed
    If IsKeyDown(KEY_LEFT_SHIFT) Or IsKeyDown(KEY_RIGHT_SHIFT) Then
      speed = sprintSpeed
    End If

    ' Camera basis on the XZ plane (yaw = 0 faces -Z, right = +X)
    Dim fx As Single = -sinf(yaw)
    Dim fz As Single = -cosf(yaw)
    Dim rx As Single = cosf(yaw)
    Dim rz As Single = -sinf(yaw)
    pos.x = pos.x + (fx * fwd + rx * strafe) * speed * dt
    pos.z = pos.z + (fz * fwd + rz * strafe) * speed * dt

    ' Keep player inside the arena and resolve wall collisions
    pos.x = RlClampF(pos.x, -14.6, 14.6)
    pos.z = RlClampF(pos.z, -14.6, 14.6)
    RlResolveWalls(ByRef pos, playerRadius, walls, 10)

    ' --- Jump + gravity ---
    If grounded And IsKeyPressed(KEY_SPACE) Then
      vy = jumpSpeed
      grounded = False
    End If
    vy = vy - gravity * dt
    pos.y = pos.y + vy * dt
    If pos.y <= eyeHeight Then
      pos.y = eyeHeight
      vy = 0.0
      grounded = True
    End If

    ' --- Walk bob (subtle camera bob while moving on the ground) ---
    Dim moving As Boolean = (fwd <> 0.0) Or (strafe <> 0.0)
    If grounded And moving Then
      walkPhase = walkPhase + dt * 11.0
    End If
    Dim bob As Single = 0.0
    If grounded And moving Then
      bob = sinf(walkPhase) * 0.05
    End If

    ' --- Camera ---
    Dim cp As Single = cosf(pitch)
    Dim sp As Single = sinf(pitch)
    Dim camPos As Vector3 = Vec3(pos.x, pos.y + bob, pos.z)
    Dim camTarget As Vector3 = Vec3(pos.x + fx * cp, pos.y + sp, pos.z + fz * cp)
    Dim cam As Camera3D = RlCamera3D(camPos, camTarget, 70.0)

    ' --- Render ---
    RlBeginFrame(RlRgb(8, 10, 18))
    BeginMode3D(cam)
    DrawGrid(15, 2.0)

    ' Walls / pillars / crates
    For i = 0 To 9 Do
      With walls(i)
        Dim cx As Single = (.minX + .maxX) * 0.5
        Dim cz As Single = (.minZ + .maxZ) * 0.5
        Dim w As Single = .maxX - .minX
        Dim l As Single = .maxZ - .minZ
        DrawCube(Vec3(cx, .height * 0.5, cz), w, .height, l, .col)
        DrawCubeWires(Vec3(cx, .height * 0.5, cz), w, .height, l, RlRgba(160, 170, 200, 110))
      End With
    End For

    ' Floating gate rings + sun
    DrawCircle3D(Vec3(0.0, 1.7, -8.0), 1.5, Vec3(1.0, 0.0, 0.0), 0.0, RlCyan())
    DrawCircle3D(Vec3(-6.0, 1.7, -10.0), 1.5, Vec3(0.0, 0.0, 1.0), 0.5, RlGold())
    DrawSphere(Vec3(0.0, 25.0, 0.0), 3.0, RlGold())
    DrawSphereWires(Vec3(0.0, 25.0, 0.0), 3.2, 8, 12, RlRgba(255, 203, 0, 120))
    EndMode3D()

    ' --- HUD ---
    Dim cxx As Integer = GetScreenWidth() / 2
    Dim cy As Integer = GetScreenHeight() / 2
    DrawLine(cxx - 8, cy, cxx + 8, cy, RlRgba(255, 255, 255, 160))
    DrawLine(cxx, cy - 8, cxx, cy + 8, RlRgba(255, 255, 255, 160))
    RlDrawHudBanner("First Person Walk", $"WASD Move | Mouse Look | Shift Sprint | Space Jump | Pos: ({pos.x}, {pos.y}, {pos.z}) | FPS: {GetFPS()}", 640.0)
    RlEndFrame()
  End While

  RlClose()
  Return 0
End Function
