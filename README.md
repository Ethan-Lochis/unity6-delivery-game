# Jeu de Livraison — Unity 6 (`Jeu_Cours`)

## 🎯 Présentation du projet
L'objectif de ce projet était de réaliser un petit jeu de conduite arcade 3D sur **Unity 6 (`6000.6.8f1`, URP)** en partant d'assets graphiques gratuits et en développant toute la logique et le gameplay en C#.

Le joueur incarne un **livreur en voiture** dans une ville : il doit récupérer des colis à différents points de retrait et les livrer à des clients dans le temps imparti, tout en gagnant du temps bonus à chaque livraison réussie.

---

## 🎮 Contrôles

| Action | Touches |
| :--- | :--- |
| Accélérer / Reculer | `Z` / `S`, `W` / `S`, ou Flèches Haut / Bas |
| Tourner | `Q` / `D`, `A` / `D`, ou Flèches Gauche / Droite |
| Freiner | `Espace` ou `Shift Gauche` (en ligne droite ou à basse vitesse) |
| **Drifter** | `Espace` ou `Shift Gauche` (maintenu en virage à haute vitesse) |

---

## ✅ Ce qui a été réussi

- **Mise en scène & adaptation URP** : intégration et conversion des matériaux vers URP, ajout des collisions sur la route et les bâtiments, création visuelle des zones de retrait (piles de cartons) et des clients (capsules modulaires).
- **Conduite arcade & Caméra** (`CarController.cs`, `CameraFollow.cs`) :
  - Physique `Rigidbody` fluide avec interpolation, animation des 4 roues (rotation + braquage), effet de tangage à l'accélération/freinage et mode **drift**.
  - Caméra troisième personne avec suivi lissé.
- **Boucle de livraison aléatoire** (`DeliveryPoint.cs`, `DeliveryManager.cs`) :
  - Alternance entre points de retrait (*Pickup*) et points de livraison (*Dropoff*) tirés au hasard sans répétition immédiate.
- **Guidage GPS 3D** (`DeliveryCompass.cs`) :
  - Flèche 3D au-dessus du véhicule qui pointe vers l'objectif actif et change de couleur (jaune pour récupérer le colis, vert pour livrer).
- **Règles de jeu & Interface HUD** (`GameManager.cs`, `UIManager.cs`) :
  - Chronomètre (90s au départ + 15s bonus par colis livré), compteur de gains/livraisons, affichage de l'objectif actuel et écran de fin de partie avec bouton **Rejouer**.

---

## ⚠️ Ce qui a posé problème / limites actuelles

- **Trafic routier** (`TrafficCar.cs`, `TrafficWaypoint.cs`) :
  - J'ai voulu ajouter un trafic autonome basé sur un réseau de waypoints (avec décalage sur la voie de droite, choix aléatoire aux carrefours et capteurs d'obstacles).
  - Bien que le système fonctionne dans les grandes lignes, **le trafic reste buggé par endroits** : les véhicules ont tendance à **s'entasser ou se bloquer aux intersections** quand plusieurs voitures se croisent en même temps, et certains véhicules **buggent ou s'alignent mal au lancement** selon leur placement initial.
- **Audio** : aucun effet sonore (moteur, validation de livraison) n'a encore été ajouté par manque de temps.

---

## 📁 Scripts créés (`Assets/Scripts/`)

- `CarController.cs` : conduite arcade, drift, animation des roues et tangage.
- `CameraFollow.cs` : caméra troisième personne lissée.
- `DeliveryPoint.cs` : zone Trigger de retrait/livraison et gestion du visuel associé.
- `DeliveryManager.cs` : gestion aléatoire des missions Pickup → Dropoff.
- `DeliveryCompass.cs` : flèche GPS 3D au-dessus de la voiture.
- `GameManager.cs` : chronomètre, score, bonus de temps et fin de partie.
- `UIManager.cs` : mise à jour du HUD (`TextMeshPro`) et écran Rejouer.
- `TrafficWaypoint.cs` / `TrafficCar.cs` : réseau routier et circulation du trafic (expérimental).

---

## 🎨 Assets utilisés

- **Voiture** : [ARCADE - FREE Racing Car](https://assetstore.unity.com/packages/3d/vehicles/land/arcade-free-racing-car-161085)
- **Ville** : [SimplePoly City - Low Poly Assets](https://assetstore.unity.com/packages/3d/environments/simplepoly-city-low-poly-assets-58899)
- **Clients** : [GameDev Essential Kit - Capsule (Free Edition)](https://assetstore.unity.com/packages/3d/characters/default-capsule-gamedev-essential-kit-free-edition-307339) (`AssetHunts!`)
- **Colis** : [Cardboard Box (Rigged)](https://assetstore.unity.com/packages/3d/props/cardboard-box-rigged-301834)
