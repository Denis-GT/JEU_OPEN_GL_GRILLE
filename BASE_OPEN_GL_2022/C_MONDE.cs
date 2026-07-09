using Newtonsoft.Json;
using OpenGLDotNet;
using System;
using System.Diagnostics;
using System.IO;

namespace BASE_OPEN_GL
{
   class C_MONDE
   {
      public (int X, int Y) Direction_Balle { get; set; }
      public C_CONFIGURATION_JEU Configuration_Jeu { get; set; }

      public C_CARTE Carte;

      // ---- Caméra : position lissée (la caméra "glisse" vers sa cible)
      private bool Camera_Suivi = false;
      private bool Camera_Initialisee = false;
      private double Camera_X;
      private double Camera_Y;
      private double Camera_Distance;
      private Stopwatch Chrono_Camera = Stopwatch.StartNew();
      private double Temps_Precedent_Camera;

      public C_MONDE()
      {
         try {
            string Data_Json = File.ReadAllText("CONFIGURATION_JEU.json");
            Configuration_Jeu = JsonConvert.DeserializeObject<C_CONFIGURATION_JEU>(Data_Json);
         } catch (Exception Message) {
            Console.WriteLine("Configuration illisible, valeurs par défaut utilisées : " + Message.Message);
         }
         if (Configuration_Jeu == null) Configuration_Jeu = new C_CONFIGURATION_JEU();

         // Garde-fous : le jeu reste jouable même avec une configuration farfelue
         Configuration_Jeu.Taille_Carte_X = Math.Max(12, Math.Min(150, Configuration_Jeu.Taille_Carte_X));
         Configuration_Jeu.Taille_Carte_Y = Math.Max(12, Math.Min(150, Configuration_Jeu.Taille_Carte_Y));
         Configuration_Jeu.Interval_Deplacement_Personnage = Math.Max(30, Configuration_Jeu.Interval_Deplacement_Personnage);
         Configuration_Jeu.Interval_Deplacement_Minimum = Math.Max(16, Configuration_Jeu.Interval_Deplacement_Minimum);
         Configuration_Jeu.Interval_Deplacement_Ennemis = Math.Max(100, Configuration_Jeu.Interval_Deplacement_Ennemis);

         Carte = new C_CARTE(Configuration_Jeu.Taille_Carte_X, Configuration_Jeu.Taille_Carte_Y, Configuration_Jeu);
      }

      //....................................

      public string Etat_Son()
      {
         return Carte.Return_Etat_Son();
      }

      public int[] Pos_Souris()
      {
         return Carte.Return_Pos_Souris();
      }

      public void Get_Pos_Souris(int P_Souris_X, int P_Souris_Y)
      {
         Carte.Get_Pos_Souris(P_Souris_X, P_Souris_Y);
      }

      public void Change_Param_Pos_Souris()
      {
         Carte.Change_Param_Pos_Souris();
      }

      public string Param_Pos_Souris()
      {
         return Carte.Return_Param_Pos_Souris();
      }

      public int Score()
      {
         return Carte.Return_Score();
      }

      public int Meilleur_Score()
      {
         return Carte.Return_Meilleur_Score();
      }

      public bool Nouveau_Record()
      {
         return Carte.Return_Nouveau_Record();
      }

      public string Temps_Partie()
      {
         return Carte.Return_Temps_Partie();
      }

      public E_ETAT_JEU Etat()
      {
         return Carte.Etat;
      }

      public int Qualite_Decor()
      {
         return Carte.Return_Qualite_Decor();
      }

      public string Description_Qualite()
      {
         return Carte.Return_Description_Qualite();
      }

      public void Change_Param_Son()
      {
         Carte.Change_Paramettre_Son();
      }

      public void Change_Param_Qualite(bool P_Qualite_Plus, bool P_Qualite_Moins)
      {
         Carte.Change_Param_Qualite(P_Qualite_Plus, P_Qualite_Moins);
      }

      public void Basculer_Pause()
      {
         Carte.Basculer_Pause();
      }

      public void Reinitialiser()
      {
         Direction_Balle = (0, 0);
         Carte.Reinitialiser();
      }

      public void Basculer_Camera()
      {
         Camera_Suivi = !Camera_Suivi;
      }

      public string Mode_Camera()
      {
         return Camera_Suivi ? "SUIVI" : "GLOBALE";
      }

      public void Initialisation()
      {
         Carte.Initialise_Tout();
      }

      //....................................

      public void Afficher_Carte()
      {
         // Temps écoulé depuis la dernière image (pour un lissage indépendant des IPS)
         double Temps = Chrono_Camera.ElapsedMilliseconds / 1000.0;
         double Delta_Temps = Math.Min(0.1, Temps - Temps_Precedent_Camera);
         Temps_Precedent_Camera = Temps;

         int[] Viewport = new int[4];
         GL.GetIntegerv(GL.GL_VIEWPORT, Viewport);
         double Rapport = Math.Max(1, Viewport[2]) / (double)Math.Max(1, Viewport[3]);

         // Cible de la caméra : vue globale (toute la carte) ou suivi du joueur
         double Cible_X;
         double Cible_Y;
         double Cible_Distance;
         double Tangente = Math.Tan(30.0 * Math.PI / 180.0); // moitié du champ de vision vertical (60°)

         if (Camera_Suivi && Carte.Etat != E_ETAT_JEU.Game_Over) {
            var Position = Carte.Return_Position_Personnage();
            Cible_X = Position.X;
            Cible_Y = Position.Y;
            Cible_Distance = 11.0;
         } else {
            Cible_X = (Carte.Taille_Carte_X - 1) / 2.0;
            Cible_Y = (Carte.Taille_Carte_Y - 1) / 2.0;
            // Distance nécessaire pour voir toute la carte, en hauteur comme en largeur
            double Distance_Hauteur = (Carte.Taille_Carte_Y / 2.0 + 1.0) / Tangente;
            double Distance_Largeur = (Carte.Taille_Carte_X / 2.0 + 1.0) / (Tangente * Rapport);
            Cible_Distance = Math.Max(Distance_Hauteur, Distance_Largeur) + 1.0;
         }

         if (Camera_Initialisee == false) {
            Camera_X = Cible_X;
            Camera_Y = Cible_Y;
            Camera_Distance = Cible_Distance;
            Camera_Initialisee = true;
         }

         // Interpolation exponentielle : mouvement fluide quelle que soit la cadence d'affichage
         double Lissage = 1.0 - Math.Exp(-6.0 * Delta_Temps);
         Camera_X += (Cible_X - Camera_X) * Lissage;
         Camera_Y += (Cible_Y - Camera_Y) * Lissage;
         Camera_Distance += (Cible_Distance - Camera_Distance) * Lissage;

         // Projection recalculée chaque image : le plan lointain suit la distance de la caméra
         GL.MatrixMode(GL.GL_PROJECTION);
         GL.LoadIdentity();
         GLU.Perspective(60.0, Rapport, 0.5, Camera_Distance + 60.0);
         GL.MatrixMode(GL.GL_MODELVIEW);
         GL.LoadIdentity();
         GLU.LookAt(Camera_X, Camera_Y, Camera_Distance,
                    Camera_X, Camera_Y, 0.0,
                    0.0, 1.0, 0.0);

         Carte.Afficher();
      }

      public void Deplace_Balle()
      {
         if (Direction_Balle.X == 0 && Direction_Balle.Y == 0) return;
         Carte.Deplacer_Balle(Direction_Balle.X, Direction_Balle.Y);
      }

      public void Deplace_Ennemis()
      {
         Carte.Deplacer_Ennemis();
      }

      public void Save(string P_Nom)
      {
         Carte.Sauvegarde(P_Nom);
      }

      public void Charge(string P_Nom)
      {
         Direction_Balle = (0, 0);
         Carte.Charge(P_Nom);
      }
   }
}
