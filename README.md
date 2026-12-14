# IABasicaMatematicas

## Escena nueva: MiEscena
- **Jugador:** el aldeano, controlado con las flechas/WASD mediante
  `VillagerDrive` (como en tu escena).
- **NPC:** el cerdo, con el nuevo script `NPCPatrol`.

## Cambios realizados
- Nueva escena `MiEscena`.
- Nuevo script `NPCPatrol.cs`: el NPC patrulla entre
  waypoints rotando con `Quaternion.Slerp` y, si el jugador se acerca a
  menos de `chaseDistance`, lo persigue. Si se aleja, retoma la patrulla.
