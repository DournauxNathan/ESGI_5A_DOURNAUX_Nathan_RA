# Projet de Réalité Augmentée — Diorama Aquatique et abeilles

**Étudiant :** Nathan Dournaux  
**Formation :** ESGI — Option RVJV, 5ème année (2026–2027)

## 1. Présentation de la simulation

Ce projet met en scène un diorama issu d'un univers fantastique représentant un lac paisible sur lequel flottent des lotus. Au centre se dresse un grand lotus abritant une ruche, entouré de deux petits lotus périphériques.

Deux abeilles luminescentes, constituent les deux sources sonores mobiles spatialisées à l'aide du plug-in **SteamAudio**. Elles effectuent des allers-retours désynchronisés entre la ruche centrale et leurs lotus respectifs. Leur cycle de déplacement permet de mettre en évidence l'**effet Doppler** lors des passages devant la caméra — et des phases de butinage en orbite et de pause sur les pétales.

Un **dôme occultant** joue le rôle d'élément de géométrie occultante : il masque visuellement les éléments situés à l'intérieur, et atténue le son des abeilles en temps réel grâce à ses composants `SteamAudioGeometry` et `SteamAudioDynamicObject`.

---

## 2. Structure du projet Unity

Le projet comporte deux scènes distinctes situées dans le dossier `Assets/Scenes/` :

* **`Assets/Scenes/Scene_SansRA.unity`:** permet de tester, la spatialisation audio SteamAudio, l'effet Doppler, l'occultation visuelle et sonore ainsi que l'ensemble des contrôles de l'interface graphique.
* **`Assets/Scenes/Scene_AvecRA.unity`:** intègre **Vuforia Engine** (`ARCamera` équipée d'un `AudioListener` et d'un `SteamAudioListener`) afin de manipuler physiquement le diorama et le dôme occultant devant une webcam à l'aide de deux cibles suivies simultanément.

Les scripts principaux se trouvent dans `Assets/Scripts/` :
* `abeilleController.cs` : gère la trajectoire complète (vol en arc, pauses, orbite de butinage), la désynchronisation et l'animation des ailes des abeilles.
* `SteamAudioSourceBridge.cs` : relie l'interface graphique aux propriétés de `AudioSource` et `SteamAudioSource` (allumage/extinction, *pitch*, *falloff*, *spatial blend*).
* `DomeOccultantController.cs` : contrôle la visibilité et le déplacement relatif du dôme occultant.
* `SimulationOnGUI.cs` : génère l'interface graphique temps réel (`OnGUI`).

---

## 3. Cibles Vuforia utilisées

La scène `Scene_AvecRA.unity` repose sur **deux marqueurs (`ImageTarget`)** issus de la base de données standard **`VuforiaMars_Images`**, le paramètre `Max Simultaneous Image Targets` est configuré à `3` dans `Assets/Resources/VuforiaConfiguration.asset`).

| Cible 1 : `Astronaut` (Diorama & Sources audio) | Cible 2 : `Oxygen` (Dôme occultant) |
| :---: | :---: |
| ![Marqueur Vuforia Astronaut](Assets/Editor/Vuforia/ImageTargetTextures/VuforiaMars_Images/Astronaut_scaled.jpg) | ![Marqueur Vuforia Oxygen](Assets/Editor/Vuforia/ImageTargetTextures/VuforiaMars_Images/Oxygen_scaled.jpg) |

### Manipulation en Réalité Augmentée

1. Imprimer les deux cartes **`Astronaut`** et **`Oxygen`** sur papier.
2. Lorsque la cible **`Astronaut`** est détectée, le diorama aquatique et les deux abeilles apparaissent et émettent leur bourdonnement spatialisé.
3. Lorsque la cible **`Oxygen`** est détectée simultanément, le dôme occultant apparaît. En déplaçant physiquement ce second marqueur devant ou au-dessus du diorama :
   * le dôme masque visuellement les abeilles et le décor situés derrière ou à l'intérieur ;
   * il projette son ombre en temps réel sur la scène grâce à un plane qui utiliser un matériaux pour caster son ombre ;
   * il filtre et atténue le son des abeilles dès qu'il s'interpose entre une abeille et la caméra (`ARCamera`).

---

## 4. Mode d'emploi de l'interface graphique (GUI)

L'interface graphique est réalisée avec le système `OnGUI` d'Unity (`SimulationOnGUI.cs`).

### Contrôle global (haut centre)
* **`Masquer GUI` / `Afficher GUI`** : permet de masquer ou de réafficher instantanément l'ensemble des panneaux de contrôle afin d'observer la scène en plein écran sans encombrement visuel.

### Panneaux des sources sonores (gauche : `bee_01 (Source 1)` — droite : `bee_02 (Source 2)`)
Les deux panneaux sont identiques et indépendants afin de comparer facilement les comportements des deux sources :

* **`Source Allumée` / `Source Éteinte`** *(case à cocher)* : active ou désactive individuellement la abeille (coupe à la fois son émission sonore et son affichage visuel). Utile pour isoler une seule source lors de l'écoute de l'effet Doppler ou de l'occultation.
* **`Vitesse (Doppler)`** *(curseur de `0.0` à `6.0`, défaut : `1.5` pour abeille 1 et `2.0` pour abeille 2)* : fait varier la vitesse de déplacement de l'abeille. Une valeur élevée (`4.0` à `6.0`) accentue nettement le glissement de fréquence caractéristique de l'**effet Doppler** lors des allers-retours. À `0.0`, l'abeille s'immobilise.
* **`Décalage X`** *(de `-1.50` à `1.50`)*, **`Décalage Y`** *(de `-0.50` à `1.50`)* et **`Décalage Z`** *(de `-1.50` à `1.50`)* : déplacent l'ensemble de la trajectoire de la abeille sur les trois axes (pratique pour rapprocher une abeille de la caméra ou la faire traverser le dôme).
* **`Pitch`** *(de `0.50` à `2.00`, défaut : `1.00`)* : modifie la hauteur tonale (fréquence) du bourdonnement de la source.
* **`Falloff (Portée)`** *(de `1.0 m` à `15.0 m`, défaut : `5.0 m`)* : règle la distance maximale d'atténuation sonore (`AudioSource.maxDistance`).
* **`Blend (Spatial)`** *(de `0.00` à `1.00`, défaut : `1.00`)* : ajuste simultanément le mixage direct SteamAudio (`directMixLevel`) et le `spatialBlend` Unity. À `0.00`, le son devient plat (2D) ; à `1.00`, la spatialisation 3D binaurale est pleinement active.

### Panneau de l'élément occultant (bas gauche : `Dôme Occultant`)
* **`Dôme Visible` / `Dôme Masqué`** *(case à cocher)* : fait apparaître ou disparaître le dôme pour comparer instantanément le rendu sonore et visuel avec et sans occultation.
* **`Position X`** *(de `-1.50` à `1.50`)*, **`Position Y`** *(de `-0.20` à `1.50`)* et **`Position Z`** *(de `-1.50` à `1.50`)* : déplacent manuellement le dôme par rapport à sa position d'origine (essentiel dans `Scene_SansRA` pour positionner le dôme autour d'une fleur ou devant une abeille, et également utilisable pour un ajustement fin en RA).
* **`Réinitialiser la Scène`** *(bouton)* : rétablit instantanément les paramètres par défaut des deux abeilles (vitesse, décalages, *pitch*, *falloff*, *blend*) ainsi que la position initiale du dôme.

---

### Scénario de test conseillé pour évaluer rapidement la simulation

1. **Démarrer par la scène sans RA (`Assets/Scenes/Scene_SansRA.unity`) :**
   * Lancer la simulation (*Play*). Les deux abeilles entament immédiatement leurs cycles de vol entre la ruche centrale et les lotus.
   * **Tester l'effet Doppler :** décocher `Source Allumée` sur `bee_02` pour écouter uniquement `bee_01`, puis monter son curseur `Vitesse (Doppler)` entre `4.0` et `6.0`. Le changement de hauteur du son est clairement audible à chaque passage.
   * **Tester la spatialisation SteamAudio :** déplacer `bee_01` de gauche à droite avec `Décalage X` et faire varier `Blend (Spatial)` entre `0.00` et `1.00` ainsi que `Falloff (Portée)`.
   * **Tester l'occultation visuelle et sonore :** déplacer le `Dôme Occultant` à l'aide de `Position X / Y / Z` afin qu'il s'interpose entre une abeille et la caméra, puis cocher/décocher `Dôme Visible` pour comparer l'atténuation acoustique et les ombres portées.
   * Cliquer sur **`Réinitialiser la Scène`** pour revenir à l'état initial, puis tester **`Masquer GUI`** pour profiter de la scène dégagée.

2. **Passer ensuite à la scène en Réalité Augmentée (`Assets/Scenes/Scene_AvecRA.unity`) :**
   * Lancer le mode *Play* avec la webcam active.
   * Présenter la cible **`Astronaut`** devant la caméra : le diorama apparaît et suit les mouvements de la carte.
   * Présenter la cible **`Oxygen`** à côté, puis l'approcher progressivement du diorama ou la placer entre le diorama et la caméra : le dôme occulte visuellement et acoustiquement les abeilles en temps réel tout en projetant ses ombres.
