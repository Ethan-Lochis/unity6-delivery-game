# Suivi d'Avancement — Jeu de Livraison

**Dernière mise à jour :** 2026-12-08
**Phase actuelle :** Étape 6 — Trafic routier & Polish

---

## ✅ Ce qui est fait
- **Étapes 1 à 5 terminées et validées**.
- **Correctifs conduite** :
  - `CarController.cs` : désactivation des `WheelCollider` du prefab, vitesse verticale bridée à `0` max, collision continue, inclinaison visuelle (`enableBodyTilt = true`).
- **Trafic routier en réseau (Étape 6)** :
  - `Assets/Scripts/TrafficWaypoint.cs` : nœud de réseau routier avec choix aléatoire aux carrefours et visualisation Gizmos dans la scène.
  - `Assets/Scripts/TrafficCar.cs` : suit le réseau `TrafficWaypoint` (auto-détection du point le plus proche) ou un `Waypoint Path` simple, avec détection d'obstacle devant.

---

## 🔄 En cours
- **Mise en place du réseau de trafic dans Unity** :
  - Placer des `TrafficWaypoint` aux carrefours/virages et relier `Next Waypoints`.
  - Laisser `Starting Waypoint` et `Waypoint Path` vides sur les voitures pour qu'elles trouvent automatiquement le réseau.

---

## ⏭️ Prochaine action immédiate
1. L'utilisateur place son réseau de `TrafficWaypoint` et teste la circulation libre dans la ville.
2. Ajouter des sons simples ou faire le commit final !
