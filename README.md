# Jeu de Livraison — Unity 6

Un petit jeu arcade 3D développé sur **Unity 6 (`6000.6.8f1`)** avec **URP** et le **New Input System**.
Le joueur incarne un livreur en voiture dans une ville : il doit récupérer des colis à des points de retrait et les livrer aux clients avant la fin du chronomètre.

---

## 🎮 Contrôles

| Action | Touches |
| :--- | :--- |
| Accélérer / Reculer | `Z` / `S`, `W` / `S`, ou Flèches Haut / Bas |
| Tourner | `Q` / `D`, `A` / `D`, ou Flèches Gauche / Droite |
| Freiner | `Espace` ou `Shift Gauche` (à basse vitesse ou en ligne droite) |
| **Drifter** | `Espace` ou `Shift Gauche` (maintenu en virage à haute vitesse) |

---

## ⚙️ Gameplay implémenté

- **Conduite arcade & Drift** : physique `Rigidbody` interpolée (fluide à 60+ FPS), braquage et rotation des 4 roues, suspension visuelle au freinage/accélération, et mode drift.
- **Boucle de livraison aléatoire** : alternance entre points de retrait (cartons) et points de livraison (clients), sans répétition immédiate du même point.
- **Guidage GPS 3D** : flèche au-dessus de la voiture pointant vers l'objectif actif (jaune pour le retrait, vert pour la livraison).
- **Chronomètre, Score & HUD** : gain d'argent et bonus de temps (+15s) à chaque livraison, écran de fin de partie avec bouton **Rejouer**.

---

## 📁 Structure des scripts (`Assets/Scripts/`)

- `CarController.cs` : conduite arcade, drift, animation des roues et tangage de la carrosserie.
- `CameraFollow.cs` : caméra troisième personne avec lissage.
- `DeliveryPoint.cs` : zone Trigger de retrait ou de livraison avec indicateur visuel activable.
- `DeliveryManager.cs` : gestion aléatoire des missions Pickup → Dropoff.
- `DeliveryCompass.cs` : flèche GPS 3D au-dessus du véhicule.
- `GameManager.cs` : chronomètre, score, bonus de temps et fin de partie.
- `UIManager.cs` : mise à jour du HUD (`TextMeshPro`) et écran de fin.

---

## 🎨 Assets utilisés

- **Voiture** : *ARCADE - FREE Racing Car*
- **Ville** : *SimplePoly City - Low Poly Assets*
- **Clients** : *GameDev Essential Kit - Capsule* (`AssetHunts!`)
- **Colis** : *Cardboard Box (Rigged)*

---

## 📝 Suivi du projet

- [Plan du projet](Docs/PLAN.md)
- [Suivi d'avancement](Docs/AVANCEMENT.md)
