# Plan du Projet — Jeu de Livraison (Unity 6)

## 🎯 Objectif principal
Créer un petit jeu 3D simple et fonctionnel sur **Unity 6 (`6000.6.8f1`, URP)** :
- Le joueur incarne un **livreur en voiture** dans une ville.
- Il doit **récupérer des colis** à des points de retrait et les **livrer** à des destinations avant la fin du temps imparti.
- Les modèles 3D (ville et voiture) proviennent d'**assets gratuits** ; notre travail porte principalement sur le **gameplay, le code C# et la mise en scène**.

---

## 🏗️ Architecture & Scripts prévus

Les scripts seront rangés dans `Assets/Scripts/` :

1. **`CarController.cs`** *(Conduite)*
   - Contrôle arcade simple (accélérer, reculer, tourner, freiner) via `Rigidbody` et le `InputSystem` déjà présent (`Assets/InputSystem_Actions.inputactions`).
2. **`CameraFollow.cs`** *(Caméra)*
   - Suit la voiture avec un léger lissage de position et de rotation.
3. **`DeliveryPoint.cs`** *(Zone de retrait / livraison)*
   - Trigger 3D avec visuel (ex. cercle/colonne lumineuse) qui détecte l'arrivée du joueur.
4. **`DeliveryManager.cs`** *(Boucle de livraison)*
   - Gère l'état actuel (en attente de colis / colis à bord), choisit les points de retrait et de livraison, et valide les livraisons.
5. **`DeliveryCompass.cs`** *(Guidage GPS)*
   - Flèche 3D ou indicateur qui pointe vers la cible active (colis à récupérer ou client à livrer).
6. **`GameManager.cs`** *(Règles & Timer)*
   - Gère le chronomètre, le score/argent gagné, le début et la fin de partie (écran Rejouer).
7. **`UIManager.cs`** *(Interface HUD)*
   - Met à jour l'affichage : score, temps restant, objectif actuel, écran de fin.

---

## 🗺️ Feuille de route (Milestones)

### Étape 1 : Scène & Assets
- [x] Importer les assets gratuits (ville + voiture).
- [x] Configurer une zone jouable avec des **Colliders** (sol, routes, bâtiments).
- [x] Préparer le GameObject Voiture (`Rigidbody` + `Collider`).

### Étape 2 : Conduite & Caméra (MVP technique)
- [x] Créer `CarController.cs` et le brancher sur la voiture.
- [x] Créer `CameraFollow.cs` et le brancher sur la caméra.
- [x] Tester la conduite en mode Play.

### Étape 3 : Boucle de livraison
- [x] Créer `DeliveryPoint.cs` (prefab de zone de retrait/livraison).
- [x] Créer `DeliveryManager.cs` et placer plusieurs points dans la ville.
- [x] Tester le cycle complet : aller au point A -> récupérer -> aller au point B -> livrer.

### Étape 4 : Guidage du joueur
- [x] Créer `DeliveryCompass.cs` (flèche qui pointe vers l'objectif actif).
- [x] Placer la flèche GPS sur la voiture et tester le guidage.

### Étape 5 : Timer, Score & UI
- [x] Créer `GameManager.cs` et `UIManager.cs`.
- [x] Créer le Canvas HUD (Score, Timer, Message d'objectif).
- [x] Ajouter l'écran de fin de partie + bouton Rejouer.

### Étape 6 : Polish & Bonus
- [x] Corriger les saccades de la voiture (`RigidbodyInterpolation.Interpolate`) et animer les 4 roues (braquage + rotation).
- [ ] Ajuster la maniabilité de la voiture et les timers.
- [ ] Ajouter des sons simples (moteur, livraison réussie) et effets visuels légers.
- [x] **Trafic routier (bonus)** : utiliser les véhicules de `SimplePoly City` avec un système simple de *waypoints* (boucles de route + détection d'obstacle devant la voiture).
