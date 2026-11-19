# Projet Réalité Augmentée — Diorama Aquatique et Abeilles Luminescentes

**Cours :** Réalité Augmentée — ESGI (Option RVJV, 5ème année)[cite: 1]  
**Version d'Unity :** Unity 6.3 (Universal Render Pipeline)[cite: 1]  
**Plug-ins utilisés :** SteamAudio, Vuforia Engine[cite: 1]

---

## 1. Présentation de la Simulation

Ce projet met en scène un diorama issu d'un univers fantastique représentant un lac paisible sur lequel flottent des lotus. Au centre se dresse un lotus géant abritant une ruche, entouré de plus petits lotus périphériques.

Deux abeilles luminescentes (sources sonores mobiles spatialisées via **SteamAudio**) effectuent des trajets réguliers entre la ruche centrale et les petits lotus pour butiner[cite: 1]. Leur comportement alterne entre des phases de vol rapide (mettant en évidence l'**effet Doppler** lors des accélérations et des passages devant la caméra) et des phases de pose sur les pétales[cite: 1]. Un dôme magique agit comme un **élément occultant** capable de masquer visuellement les abeilles et d'atténuer leur bourdonnement[cite: 1].

---

## 2. Structure du Projet Unity

Le projet contient deux scènes distinctes situées dans le dossier `Assets/_Project/Scenes/`[cite: 1] :

* **`Scene_SansRA.unity` :** Permet de tester l'ensemble de la simulation, l'effet Doppler et l'occultation sonore et visuelle sur ordinateur, sans caméra physique[cite: 1].
* **`Scene_AvecRA.unity` :** Intègre les cibles **Vuforia** pour manipuler le diorama et l'élément occultant en Réalité Augmentée[cite: 1].

---

## 3. Cibles Vuforia Utilisées

La scène en Réalité Augmentée repose sur **deux marqueurs (`ImageTarget`)** suivis simultanément par la caméra[cite: 1] :

1. **`ImageTarget_Diorama` (Base de la scène) :**
    * **Visuel utilisé :** *[Indiquer ici le nom ou la description de l'image cible 1 — ex. : carte illustrée du lac / cible Vuforia standard]*[cite: 1].
    * **Contenu virtuel :** Supporte le disque d'eau, le lotus géant central (la ruche), les petits lotus périphériques et les deux abeilles luminescentes en mouvement[cite: 1].
2. **`ImageTarget_Dome` (Élément occultant) :**
    * **Visuel utilisé :** *[Indiquer ici le nom ou la description de l'image cible 2 — ex. : carte runique / seconde cible Vuforia]*[cite: 1].
    * **Contenu virtuel :** Supporte le dôme magique opaque muni d'un composant `SteamAudioGeometry`[cite: 1].

### Manipulation en Réalité Augmentée
* Placer les deux marqueurs imprimés devant la caméra (le paramètre `Max Simultaneous Tracked Images` est configuré sur `2` dans Vuforia).
* Déplacer physiquement le marqueur du dôme au-dessus de l'un des petits lotus ou entre le diorama et la caméra : le dôme projette son ombre sur le lac, masque visuellement les abeilles situées derrière ou à l'intérieur, et filtre leur son en temps réel via SteamAudio[cite: 1].

---

## 4. Mode d'Emploi de l'Interface Graphique (GUI)

Une interface utilisateur (`OnGUI`) inspirée des affichages tête haute (HUD) permet de contrôler tous les paramètres de la simulation en temps réel[cite: 1] :

* **Bouton supérieur (`◈ MASQUER HUD` / `◈ AFFICHER HUD`) :** Permet de replier ou d'afficher l'ensemble des panneaux de contrôle pour dégager la vue sur la scène.
* **Panneaux Latéraux (`Abeille 01` à gauche, `Abeille 02` à droite) :**
    * **`● SOURCE ACTIVE` / `○ SOURCE COUPÉE` :** Allume ou éteint individuellement chaque abeille (coupe l'émission sonore et masque l'objet)[cite: 1].
    * **`Vitesse (Doppler)` :** Fait varier la vitesse de déplacement des abeilles entre la ruche et les fleurs afin d'accentuer ou de réduire le glissement de fréquence lié à l'effet Doppler[cite: 1].
    * **`Décalage X / Y / Z` :** Modifie l'altitude de vol et le décalage spatial de la trajectoire de chaque abeille[cite: 1].
    * **`SteamAudio Pitch` :** Modifie la hauteur tonale (fréquence) du bourdonnement[cite: 1].
    * **`Falloff (Portée)` :** Ajuste la distance maximale d'atténuation du son dans l'espace[cite: 1].
    * **`Spatial Blend` :** Règle le niveau de mixage spatialisé de la source audio[cite: 1].
* **Panneau Inférieur Gauche (`◈ DÔME OCCULTANT`) :**
    * **`● DÔME ACTIF` / `○ DÔME MASQUÉ` :** Fait apparaître ou disparaître l'élément occultant pour comparer le rendu sonore et visuel avec et sans occultation[cite: 1].
    * **`Position X / Y / Z` *(disponible dans `Scene_SansRA`)* :** Permet de déplacer manuellement le dôme au-dessus des lotus ou sur la trajectoire des abeilles[cite: 1].
    * **`↺ RÉINITIALISER SIMULATION` :** Replace tous les éléments à leurs coordonnées d'origine et rétablit les paramètres audio par défaut.