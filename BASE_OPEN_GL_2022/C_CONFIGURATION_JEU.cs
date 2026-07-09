using Newtonsoft.Json;

namespace BASE_OPEN_GL
{
   // Tous les champs ont une valeur par défaut : si une clé manque dans le JSON
   // (ou si le fichier est absent/corrompu), le jeu reste jouable.
   public class C_CONFIGURATION_JEU
   {
      [JsonProperty("TailleCarteX")]
      public int Taille_Carte_X = 40;

      [JsonProperty("TailleCarteY")]
      public int Taille_Carte_Y = 25;

      [JsonProperty("IntervalDeplacementPersonnage")]
      public int Interval_Deplacement_Personnage = 200;

      // Plancher de l'intervalle : la vitesse augmente avec le score mais ne dépasse jamais ce rythme
      [JsonProperty("IntervalDeplacementMinimum")]
      public int Interval_Deplacement_Minimum = 60;

      [JsonProperty("NombreConsommables")]
      public int Nombre_Consommables = 45;

      [JsonProperty("NombreSuperConsommables")]
      public int Nombre_Super_Consommables = 2;

      // Donuts avariés : marcher dessus fait perdre des points
      [JsonProperty("NombreMalus")]
      public int Nombre_Malus = 6;

      // Ennemis qui patrouillent et pourchassent le joueur
      [JsonProperty("NombreEnnemis")]
      public int Nombre_Ennemis = 3;

      [JsonProperty("IntervalDeplacementEnnemis")]
      public int Interval_Deplacement_Ennemis = 400;

      // Nombre de murs aléatoires = (X + Y) * multiplicateur
      [JsonProperty("MultiplicateurMurs")]
      public double Multiplicateur_Murs = 1.0;

      [JsonProperty("PleinEcran")]
      public bool Plein_Ecran = true;

      [JsonProperty("VSync")]
      public bool VSync = true;

      [JsonProperty("SonActif")]
      public bool Son_Actif = true;

      [JsonProperty("VitesseRotationDonuts")]
      public double Vitesse_Rotation_Donuts = 90.0;
   }
}
