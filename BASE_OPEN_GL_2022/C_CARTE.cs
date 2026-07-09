using Newtonsoft.Json;
using OpenGLDotNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace BASE_OPEN_GL
{
   public enum E_ETAT_JEU
   {
      En_Cours,
      Pause,
      Game_Over
   }

   public class C_CARTE
   {
      public int Taille_Carte_X;
      public int Taille_Carte_Y;
      public int[,] Ma_Carte;
      public int Nombre_Murs;

      public E_ETAT_JEU Etat = E_ETAT_JEU.En_Cours;

      private const string Fichier_Record = "HIGHSCORE.json";
      private int Meilleur_Score;
      private bool Nouveau_Record;
      private Stopwatch Chrono_Partie = new Stopwatch();

      Random Generateur = new Random();

      C_DECOR Decor = new C_DECOR();
      C_PERSONNAGE Personnage = new C_PERSONNAGE();
      C_CONSOMMABLE Consommable = new C_CONSOMMABLE();
      C_SUPER_COMSOMMABLE Super_Consommable = new C_SUPER_COMSOMMABLE();
      C_MALUS Malus = new C_MALUS();
      C_ENNEMI Ennemi = new C_ENNEMI();
      C_MUR Mur = new C_MUR();

      // Positions des ennemis (le code 6 est aussi posé sur la carte pour les collisions)
      List<(int X, int Y)> Ennemis = new List<(int X, int Y)>();

      // Format du fichier de sauvegarde
      private class C_DONNEES_SAUVEGARDE
      {
         public List<List<int>> Carte;
         public int Score;
      }

      private class C_DONNEES_RECORD
      {
         public int MeilleurScore;
      }

      public C_CARTE(int P_Taille_Carte_X, int P_Taille_Carte_Y, C_CONFIGURATION_JEU P_Configuration)
      {
         Ma_Carte = new int[P_Taille_Carte_X, P_Taille_Carte_Y];
         Taille_Carte_X = P_Taille_Carte_X;
         Taille_Carte_Y = P_Taille_Carte_Y;

         Nombre_Murs = (int)((P_Taille_Carte_X + P_Taille_Carte_Y) * P_Configuration.Multiplicateur_Murs);
         Consommable.Nombre = Math.Max(0, P_Configuration.Nombre_Consommables);
         Super_Consommable.Nombre = Math.Max(0, P_Configuration.Nombre_Super_Consommables);
         Malus.Nombre = Math.Max(0, P_Configuration.Nombre_Malus);
         Ennemi.Nombre = Math.Max(0, P_Configuration.Nombre_Ennemis);
         Decor.Son = P_Configuration.Son_Actif;
         if (P_Configuration.Vitesse_Rotation_Donuts > 0) {
            C_CONSOMMABLE.Vitesse_Rotation = P_Configuration.Vitesse_Rotation_Donuts;
         }

         Charge_Meilleur_Score();
      }

      //............................ Paramètres (relais vers le décor)

      public void Change_Param_Qualite(bool P_Qualite_Plus, bool P_Qualite_Moins)
      {
         Decor.Change_Param_Qualite(P_Qualite_Plus, P_Qualite_Moins);
      }

      public int[] Return_Pos_Souris()
      {
         return Decor.Return_Pos_Souris();
      }

      public void Get_Pos_Souris(int P_Souris_X, int P_Souris_Y)
      {
         Decor.Get_Pos_Souris(P_Souris_X, P_Souris_Y);
      }

      public void Change_Param_Pos_Souris()
      {
         Decor.Change_Param_Pos_Souris();
      }

      public string Return_Param_Pos_Souris()
      {
         return Decor.Return_Param_Pos_Souris();
      }

      public string Return_Etat_Son()
      {
         return Decor.Return_Etat_Son();
      }

      public int Return_Score()
      {
         return Decor.Return_Score();
      }

      public int Return_Qualite_Decor()
      {
         return Decor.Return_Qualite();
      }

      public string Return_Description_Qualite()
      {
         return Decor.Return_Description_Qualite();
      }

      public void Change_Paramettre_Son()
      {
         Decor.Change_Param_Son();
      }

      //............................ État de la partie

      public int Return_Meilleur_Score()
      {
         return Meilleur_Score;
      }

      public bool Return_Nouveau_Record()
      {
         return Nouveau_Record;
      }

      public (int X, int Y) Return_Position_Personnage()
      {
         return (Personnage.Position_X, Personnage.Position_Y);
      }

      public string Return_Temps_Partie()
      {
         TimeSpan Temps = TimeSpan.FromMilliseconds(Chrono_Partie.ElapsedMilliseconds);
         return ((int)Temps.TotalMinutes) + ":" + Temps.Seconds.ToString("00");
      }

      public void Basculer_Pause()
      {
         if (Etat == E_ETAT_JEU.En_Cours) {
            Etat = E_ETAT_JEU.Pause;
            Chrono_Partie.Stop();
         } else if (Etat == E_ETAT_JEU.Pause) {
            Etat = E_ETAT_JEU.En_Cours;
            Chrono_Partie.Start();
         }
      }

      //............................ Initialisation

      public void Initialise_Tout()
      {
         Initialise_Limite();
         Initialise_Murs_Random();
         Innitialise_Consommables();
         Initialise_Malus();
         Initialise_Ennemis();
         Etat = E_ETAT_JEU.En_Cours;
         Nouveau_Record = false;
         Chrono_Partie.Restart();
      }

      public void Reinitialiser()
      {
         Array.Clear(Ma_Carte, 0, Ma_Carte.Length);
         Ennemis.Clear();
         Decor.Score = 0;
         Personnage.Position_X = 1;
         Personnage.Position_Y = 1;
         Personnage.Precedente_Position_Personnage_X = 1;
         Personnage.Precedente_Position_Personnage_Y = 1;
         Personnage.Direction_X = 0;
         Personnage.Direction_Y = 0;
         Initialise_Tout();
      }

      public void Initialise_Limite()
      {
         Ma_Carte[Personnage.Position_X, Personnage.Position_Y] = Personnage.Code;
         for (int Index = 0; Index < Taille_Carte_X; Index++) {
            Ma_Carte[Index, 0] = Mur.Code;
            Ma_Carte[Index, Taille_Carte_Y - 1] = Mur.Code;
         }
         for (int Index = 0; Index < Taille_Carte_Y; Index++) {
            Ma_Carte[0, Index] = Mur.Code;
            Ma_Carte[Taille_Carte_X - 1, Index] = Mur.Code;
         }
      }

      public void Initialise_Murs_Random()
      {
         for (int Compteur = 0; Compteur < Nombre_Murs; Compteur++) {
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);

            if (Ma_Carte[X, Y] == 0) {
               Ma_Carte[X, Y] = Mur.Code;
            }
         }
      }

      public void Innitialise_Consommables()
      {
         Innitialise_Super_Consommables();
         for (int Compteur = 0; Compteur < Consommable.Nombre; Compteur++) {
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);

            if (Ma_Carte[X, Y] == 0) {
               Ma_Carte[X, Y] = Consommable.Code;
            }
         }
      }

      public void Innitialise_Super_Consommables()
      {
         for (int Compteur = 0; Compteur < Super_Consommable.Nombre; Compteur++) {
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);

            if (Ma_Carte[X, Y] == 0) {
               Ma_Carte[X, Y] = Super_Consommable.Code;
            }
         }
      }

      public void Initialise_Malus()
      {
         for (int Compteur = 0; Compteur < Malus.Nombre; Compteur++) {
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);

            if (Ma_Carte[X, Y] == 0) {
               Ma_Carte[X, Y] = Malus.Code;
            }
         }
      }

      public void Initialise_Ennemis()
      {
         // Les ennemis apparaissent loin du joueur pour lui laisser une chance
         int Distance_Minimum = Math.Max(6, (Taille_Carte_X + Taille_Carte_Y) / 8);
         int Tentatives = 0;
         while (Ennemis.Count < Ennemi.Nombre && Tentatives < 500) {
            Tentatives++;
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);
            int Distance = Math.Abs(X - Personnage.Position_X) + Math.Abs(Y - Personnage.Position_Y);

            if (Ma_Carte[X, Y] == 0 && Distance >= Distance_Minimum) {
               Ma_Carte[X, Y] = Ennemi.Code;
               Ennemis.Add((X, Y));
            }
         }
      }

      public void Ajoute_Consommable_Random()
      {
         int Nombre_A_Placer = 1 + Generateur.Next(4);
         for (int Compteur = 0; Compteur < Nombre_A_Placer; Compteur++) {
            int X = 1 + Generateur.Next(Taille_Carte_X - 2);
            int Y = 1 + Generateur.Next(Taille_Carte_Y - 2);
            if (Ma_Carte[X, Y] != 0) continue;

            int Tirage = Generateur.Next(12);
            if (Tirage == 0) {
               Ma_Carte[X, Y] = Super_Consommable.Code; // rare
            } else if (Tirage == 1) {
               Ma_Carte[X, Y] = Malus.Code; // rare aussi
            } else {
               Ma_Carte[X, Y] = Consommable.Code;
            }
         }
      }

      //............................ Logique de jeu

      public void Deplacer_Balle(int P_Direction_X, int P_Direction_Y)
      {
         if (Etat != E_ETAT_JEU.En_Cours) return;
         if (P_Direction_X == 0 && P_Direction_Y == 0) return;

         Personnage.Direction_X = P_Direction_X;
         Personnage.Direction_Y = P_Direction_Y;
         int Prochaine_Case_X = Personnage.Position_X + P_Direction_X;
         int Prochaine_Case_Y = Personnage.Position_Y + P_Direction_Y;

         if (Prochaine_Case_X < 0 || Prochaine_Case_X >= Taille_Carte_X ||
             Prochaine_Case_Y < 0 || Prochaine_Case_Y >= Taille_Carte_Y) {
            Personnage.Direction_X = 0;
            Personnage.Direction_Y = 0;
            return;
         }

         int Prochaine_Case = Ma_Carte[Prochaine_Case_X, Prochaine_Case_Y];

         if (Prochaine_Case == Mur.Code) {
            Personnage.Direction_X = 0;
            Personnage.Direction_Y = 0;

         } else if (Prochaine_Case == Ennemi.Code) {
            Fin_De_Partie();

         } else if (Prochaine_Case == 0) {
            Applique_Deplacement_Personnage();
            Joue_Notes(90, 25);

         } else if (Prochaine_Case == Consommable.Code) {
            Applique_Deplacement_Personnage();
            Decor.Score += 1;
            Joue_Notes(400, 60);
            Ajoute_Consommable_Random();

         } else if (Prochaine_Case == Super_Consommable.Code) {
            Applique_Deplacement_Personnage();
            Decor.Score += 5;
            Joue_Notes(300, 70, 400, 70, 520, 90);
            Ajoute_Consommable_Random();

         } else if (Prochaine_Case == Malus.Code) {
            Applique_Deplacement_Personnage();
            Decor.Score = Math.Max(0, Decor.Score - Malus.Penalite);
            Joue_Notes(150, 120, 100, 160);
         }
      }

      private void Applique_Deplacement_Personnage()
      {
         Personnage.Deplacement();
         Ma_Carte[Personnage.Position_X, Personnage.Position_Y] = Personnage.Code;
         Ma_Carte[Personnage.Precedente_Position_Personnage_X, Personnage.Precedente_Position_Personnage_Y] = 0;
      }

      public void Deplacer_Ennemis()
      {
         if (Etat != E_ETAT_JEU.En_Cours) return;

         for (int Index = 0; Index < Ennemis.Count; Index++) {
            var (Ennemi_X, Ennemi_Y) = Ennemis[Index];
            int Direction_X = 0;
            int Direction_Y = 0;

            // 45% du temps l'ennemi se rapproche du joueur, sinon il erre au hasard
            bool Chasse = Generateur.Next(100) < 45;
            int Delta_X = Personnage.Position_X - Ennemi_X;
            int Delta_Y = Personnage.Position_Y - Ennemi_Y;

            if (Chasse && (Delta_X != 0 || Delta_Y != 0)) {
               if (Math.Abs(Delta_X) > Math.Abs(Delta_Y)) {
                  Direction_X = Math.Sign(Delta_X);
               } else {
                  Direction_Y = Math.Sign(Delta_Y);
               }
            } else {
               switch (Generateur.Next(4)) {
                  case 0: Direction_X = 1; break;
                  case 1: Direction_X = -1; break;
                  case 2: Direction_Y = 1; break;
                  case 3: Direction_Y = -1; break;
               }
            }

            int Prochaine_X = Ennemi_X + Direction_X;
            int Prochaine_Y = Ennemi_Y + Direction_Y;
            if (Prochaine_X < 1 || Prochaine_X >= Taille_Carte_X - 1 ||
                Prochaine_Y < 1 || Prochaine_Y >= Taille_Carte_Y - 1) continue;

            int Case_Cible = Ma_Carte[Prochaine_X, Prochaine_Y];

            if (Case_Cible == Personnage.Code) {
               Fin_De_Partie();
               return;
            }
            // L'ennemi ne se déplace que sur les cases vides (il ne mange pas les donuts)
            if (Case_Cible == 0) {
               Ma_Carte[Ennemi_X, Ennemi_Y] = 0;
               Ma_Carte[Prochaine_X, Prochaine_Y] = Ennemi.Code;
               Ennemis[Index] = (Prochaine_X, Prochaine_Y);
            }
         }
      }

      private void Fin_De_Partie()
      {
         Etat = E_ETAT_JEU.Game_Over;
         Chrono_Partie.Stop();
         if (Decor.Score > Meilleur_Score) {
            Meilleur_Score = Decor.Score;
            Nouveau_Record = true;
            Sauve_Meilleur_Score();
         }
         Joue_Notes(440, 160, 330, 160, 220, 200, 110, 350);
      }

      // Joue une suite de notes (fréquence, durée, fréquence, durée, ...) sans bloquer le jeu
      private void Joue_Notes(params int[] P_Notes)
      {
         if (Decor.Son == false) return;
         int[] Notes = (int[])P_Notes.Clone();
         Task.Run(() => {
            for (int Index = 0; Index + 1 < Notes.Length; Index += 2) {
               Console.Beep(Notes[Index], Notes[Index + 1]);
            }
         });
      }

      //............................ Affichage

      public void Afficher()
      {
         Afficher_Sol();

         for (int Index_X = 0; Index_X < Taille_Carte_X; Index_X++) {
            for (int Index_Y = 0; Index_Y < Taille_Carte_Y; Index_Y++) {
               int Code = Ma_Carte[Index_X, Index_Y];
               if (Code == 0) continue; // rien à dessiner : on économise Push/Pop

               GL.PushMatrix();
               GL.Translated(Index_X, Index_Y, 0);
               switch (Code) {
                  case 1:
                     Mur.X = Index_X;
                     Mur.Y = Index_Y;
                     Mur.Bordure = Index_X == 0 || Index_Y == 0 ||
                                   Index_X == Taille_Carte_X - 1 || Index_Y == Taille_Carte_Y - 1;
                     Mur.Afficher(Decor.Qualite);
                     break;
                  case 2: Personnage.Afficher(Decor.Qualite); break;
                  case 3: Consommable.Afficher(Decor.Qualite); break;
                  case 4: Super_Consommable.Afficher(Decor.Qualite); break;
                  case 5: Malus.Afficher(Decor.Qualite); break;
                  case 6: Ennemi.Afficher(Decor.Qualite); break;
               }
               GL.PopMatrix();
            }
         }
      }

      // Sol en damier sous la grille : donne de la profondeur à la scène
      private void Afficher_Sol()
      {
         GL.Normal3d(0, 0, 1);
         GL.Begin(GL.GL_QUADS);
         for (int Index_X = 0; Index_X < Taille_Carte_X; Index_X++) {
            for (int Index_Y = 0; Index_Y < Taille_Carte_Y; Index_Y++) {
               if ((Index_X + Index_Y) % 2 == 0) {
                  GL.Color3d(0.070, 0.085, 0.130);
               } else {
                  GL.Color3d(0.090, 0.110, 0.165);
               }
               GL.Vertex3d(Index_X - 0.5, Index_Y - 0.5, -0.5);
               GL.Vertex3d(Index_X + 0.5, Index_Y - 0.5, -0.5);
               GL.Vertex3d(Index_X + 0.5, Index_Y + 0.5, -0.5);
               GL.Vertex3d(Index_X - 0.5, Index_Y + 0.5, -0.5);
            }
         }
         GL.End();
      }

      //............................ Sauvegarde / chargement

      public void Sauvegarde(string P_Nom)
      {
         var Donnees = new C_DONNEES_SAUVEGARDE {
            Carte = new List<List<int>>(),
            Score = Decor.Score
         };
         for (int Index_X = 0; Index_X < Taille_Carte_X; Index_X++) {
            var Ligne = new List<int>();
            for (int Index_Y = 0; Index_Y < Taille_Carte_Y; Index_Y++) {
               Ligne.Add(Ma_Carte[Index_X, Index_Y]);
            }
            Donnees.Carte.Add(Ligne);
         }
         File.WriteAllText(P_Nom, JsonConvert.SerializeObject(Donnees));
      }

      public void Charge(string P_Nom)
      {
         try {
            string Data_Json = File.ReadAllText(P_Nom);
            var Donnees = JsonConvert.DeserializeObject<C_DONNEES_SAUVEGARDE>(Data_Json);
            if (Donnees == null || Donnees.Carte == null || Donnees.Carte.Count == 0) return;

            // La carte chargée peut avoir une taille différente de la configuration actuelle
            Taille_Carte_X = Donnees.Carte.Count;
            Taille_Carte_Y = Donnees.Carte[0].Count;
            Ma_Carte = new int[Taille_Carte_X, Taille_Carte_Y];
            Ennemis.Clear();
            bool Personnage_Trouve = false;

            for (int Index_X = 0; Index_X < Taille_Carte_X; Index_X++) {
               for (int Index_Y = 0; Index_Y < Taille_Carte_Y; Index_Y++) {
                  int Code = Donnees.Carte[Index_X][Index_Y];
                  Ma_Carte[Index_X, Index_Y] = Code;

                  if (Code == Personnage.Code) {
                     Personnage.Position_X = Index_X;
                     Personnage.Position_Y = Index_Y;
                     Personnage.Precedente_Position_Personnage_X = Index_X;
                     Personnage.Precedente_Position_Personnage_Y = Index_Y;
                     Personnage_Trouve = true;
                  }
                  if (Code == Ennemi.Code) {
                     Ennemis.Add((Index_X, Index_Y));
                  }
               }
            }

            if (Personnage_Trouve == false) {
               Personnage.Position_X = 1;
               Personnage.Position_Y = 1;
               Personnage.Precedente_Position_Personnage_X = 1;
               Personnage.Precedente_Position_Personnage_Y = 1;
               Ma_Carte[1, 1] = Personnage.Code;
            }

            Decor.Score = Donnees.Score;
            Nouveau_Record = false;
            Etat = E_ETAT_JEU.En_Cours;
            Chrono_Partie.Restart();
         } catch (Exception Message) {
            Console.WriteLine("Chargement impossible : " + Message.Message);
         }
      }

      //............................ Meilleur score persistant

      private void Charge_Meilleur_Score()
      {
         try {
            if (File.Exists(Fichier_Record)) {
               var Donnees = JsonConvert.DeserializeObject<C_DONNEES_RECORD>(File.ReadAllText(Fichier_Record));
               if (Donnees != null) Meilleur_Score = Donnees.MeilleurScore;
            }
         } catch (Exception Message) {
            Console.WriteLine("Record illisible : " + Message.Message);
         }
      }

      private void Sauve_Meilleur_Score()
      {
         try {
            File.WriteAllText(Fichier_Record, JsonConvert.SerializeObject(new C_DONNEES_RECORD { MeilleurScore = Meilleur_Score }));
         } catch (Exception Message) {
            Console.WriteLine("Record non sauvegardé : " + Message.Message);
         }
      }
   }
}
