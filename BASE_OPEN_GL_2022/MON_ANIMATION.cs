using System;
using System.Diagnostics;
using OpenGLDotNet;

/*
 * Boucle de jeu, entrées clavier/souris et affichage du HUD.
 *
 * Touches :
 *   ZQSD / Flèches : direction de la balle
 *   P : pause          R : rejouer         C : caméra globale / suivi
 *   Y : sauvegarder    T : charger         N : son     M : coordonnées souris
 *   H : aide           Molette : qualité   Echap : quitter
 */
namespace BASE_OPEN_GL
{
   partial class Program
   {
      static C_MONDE Monde;

      static double IPS;
      static double Compteur_Images;
      static Stopwatch Chrono_FPS;
      static Stopwatch Chrono_Deplacement_Balle;
      static Stopwatch Chrono_Deplacement_Ennemis;
      static bool Afficher_Aide = false;

      static void Initialisation_Animation()
      {
         Monde = new C_MONDE();

         if (Monde.Configuration_Jeu.Plein_Ecran) FG.FullScreen();
         WGL.SwapIntervalEXT(Monde.Configuration_Jeu.VSync ? 1 : 0);

         GL.ClearColor(0.015f, 0.020f, 0.045f, 1.0f); // fond bleu nuit
         GL.Enable(GL.GL_NORMALIZE); // normales correctes malgré les GL.Scaled (pulsations)

         Chrono_FPS = Stopwatch.StartNew();
         Chrono_Deplacement_Balle = Stopwatch.StartNew();
         Chrono_Deplacement_Ennemis = Stopwatch.StartNew();

         Monde.Initialisation();

         OPENGL_Active_Reflexion();
      }

      static void Afficher_Ma_Scene()
      {
         Monde.Afficher_Carte();

         if (Monde.Etat() == E_ETAT_JEU.En_Cours) {
            // La vitesse augmente avec le score, sans jamais dépasser le plancher configuré
            double Interval_Deplacement = Monde.Configuration_Jeu.Interval_Deplacement_Personnage - (Math.Log(Monde.Score() + 1) * 30);
            if (Interval_Deplacement < Monde.Configuration_Jeu.Interval_Deplacement_Minimum) {
               Interval_Deplacement = Monde.Configuration_Jeu.Interval_Deplacement_Minimum;
            }
            if (Chrono_Deplacement_Balle.ElapsedMilliseconds >= Interval_Deplacement) {
               Monde.Deplace_Balle();
               Chrono_Deplacement_Balle.Restart();
            }

            if (Chrono_Deplacement_Ennemis.ElapsedMilliseconds >= Monde.Configuration_Jeu.Interval_Deplacement_Ennemis) {
               Monde.Deplace_Ennemis();
               Chrono_Deplacement_Ennemis.Restart();
            }
         }

         // Calculateur IPS ------------------------------------------------------
         Compteur_Images++;
         if (Chrono_FPS.ElapsedMilliseconds >= 1000) {
            IPS = Compteur_Images;
            Compteur_Images = 0;
            Chrono_FPS.Restart();
         }

         Afficher_HUD();
      }

      //=========================================================
      // HUD : dessiné en projection orthographique, en PIXELS.
      // Il reste donc en place quels que soient la caméra ou la taille de la carte.

      static void Texte_HUD(float P_X, float P_Y, string P_Chaine, uint P_Police = 8)
      {
         GL.RasterPos2f(P_X, P_Y);
         for (int Index = 0; Index < P_Chaine.Length; Index++) {
            FG.BitmapCharacter(P_Police, P_Chaine[Index]);
         }
      }

      static void Afficher_HUD()
      {
         int[] Viewport = new int[4];
         GL.GetIntegerv(GL.GL_VIEWPORT, Viewport);
         float Largeur = Math.Max(1, Viewport[2]);
         float Hauteur = Math.Max(1, Viewport[3]);

         // Passage en 2D "pixels"
         GL.MatrixMode(GL.GL_PROJECTION);
         GL.PushMatrix();
         GL.LoadIdentity();
         GL.Ortho(0, Largeur, 0, Hauteur, -1, 1);
         GL.MatrixMode(GL.GL_MODELVIEW);
         GL.PushMatrix();
         GL.LoadIdentity();
         GL.Disable(GL.GL_LIGHTING);
         GL.Disable(GL.GL_DEPTH_TEST);

         // ---- Haut gauche : score / record / temps / IPS
         bool Record_En_Cours = Monde.Score() > 0 && Monde.Score() >= Monde.Meilleur_Score();
         if (Record_En_Cours) {
            GL.Color3d(1.0, 0.84, 0.2); // doré quand on est en train de battre le record
         } else {
            GL.Color3d(0.95, 0.95, 0.95);
         }
         Texte_HUD(15, Hauteur - 30, "Score : " + Monde.Score() + "    Record : " + Monde.Meilleur_Score(), FG.GLUT_BITMAP_TIMES_ROMAN_24);

         GL.Color3d(0.75, 0.78, 0.85);
         Texte_HUD(15, Hauteur - 55, "Temps : " + Monde.Temps_Partie());
         Texte_HUD(15, Hauteur - 78, "IPS : " + IPS);

         // ---- Haut droite : paramètres
         float X_Droite = Largeur - 340;
         GL.Color3d(0.75, 0.78, 0.85);
         Texte_HUD(X_Droite, Hauteur - 30, "Qualité (molette) : " + Monde.Description_Qualite() + " (" + Monde.Qualite_Decor() + ")");
         Texte_HUD(X_Droite, Hauteur - 53, "Son (N) : " + Monde.Etat_Son());
         Texte_HUD(X_Droite, Hauteur - 76, "Caméra (C) : " + Monde.Mode_Camera());
         if (Monde.Param_Pos_Souris() == "ON") {
            Texte_HUD(X_Droite, Hauteur - 99, "Souris (M) : " + Monde.Pos_Souris()[0] + " ; " + Monde.Pos_Souris()[1]);
         }

         // ---- Bas gauche : aide
         GL.Color3d(0.55, 0.60, 0.70);
         if (Afficher_Aide) {
            Texte_HUD(15, 62, "ZQSD / Flèches : direction   |   P : pause   |   R : rejouer   |   C : caméra");
            Texte_HUD(15, 39, "Y : sauvegarder   |   T : charger   |   N : son   |   M : souris   |   Echap : quitter");
            Texte_HUD(15, 16, "H : masquer l'aide");
         } else {
            Texte_HUD(15, 16, "H : aide");
         }

         // ---- Messages centraux
         if (Monde.Etat() == E_ETAT_JEU.Pause) {
            GL.Color3d(0.95, 0.95, 0.95);
            Texte_HUD(Largeur / 2 - 42, Hauteur / 2 + 10, "PAUSE", FG.GLUT_BITMAP_TIMES_ROMAN_24);
            GL.Color3d(0.75, 0.78, 0.85);
            Texte_HUD(Largeur / 2 - 78, Hauteur / 2 - 20, "(P) pour reprendre");
         }

         if (Monde.Etat() == E_ETAT_JEU.Game_Over) {
            GL.Color3d(0.95, 0.20, 0.15);
            Texte_HUD(Largeur / 2 - 75, Hauteur / 2 + 45, "GAME OVER", FG.GLUT_BITMAP_TIMES_ROMAN_24);
            GL.Color3d(0.95, 0.95, 0.95);
            Texte_HUD(Largeur / 2 - 85, Hauteur / 2 + 8, "Score final : " + Monde.Score(), FG.GLUT_BITMAP_TIMES_ROMAN_24);
            if (Monde.Nouveau_Record()) {
               GL.Color3d(1.0, 0.84, 0.2);
               Texte_HUD(Largeur / 2 - 120, Hauteur / 2 - 30, "NOUVEAU RECORD !", FG.GLUT_BITMAP_TIMES_ROMAN_24);
            }
            GL.Color3d(0.75, 0.78, 0.85);
            Texte_HUD(Largeur / 2 - 65, Hauteur / 2 - 62, "(R) pour rejouer");
         }

         // Restauration de l'état 3D
         GL.Enable(GL.GL_DEPTH_TEST);
         GL.Enable(GL.GL_LIGHTING);
         GL.MatrixMode(GL.GL_PROJECTION);
         GL.PopMatrix();
         GL.MatrixMode(GL.GL_MODELVIEW);
         GL.PopMatrix();
      }

      //=========================================================
      // cette fonction est invoquée en boucle par openGl.
      static void Animation_Scene()
      {
         //fortement recommandé
         FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
      }

      //======================================================================
      // touches spéciales (flèches, Fx, ...)
      static void Gestion_Touches_Speciales(int P_Touche, int P_X, int P_Y)
      {
         if (P_Touche == (int)FG.GLUT_KEY_UP) Monde.Direction_Balle = (0, 1);
         if (P_Touche == (int)FG.GLUT_KEY_DOWN) Monde.Direction_Balle = (0, -1);
         if (P_Touche == (int)FG.GLUT_KEY_RIGHT) Monde.Direction_Balle = (1, 0);
         if (P_Touche == (int)FG.GLUT_KEY_LEFT) Monde.Direction_Balle = (-1, 0);

         //fortement recommandé
         FG.PostRedisplay();
      }

      //======================================================================
      // touches normales (A,Z,E, ...)
      static void Gestion_Clavier(byte P_Touche, int P_X, int P_Y)
      {
         if (P_Touche == 27) FG.LeaveMainLoop(); // Echap

         char Touche = char.ToUpperInvariant((char)P_Touche);

         // Direction (ZQSD)
         if (Touche == 'Z') Monde.Direction_Balle = (0, 1);
         if (Touche == 'S') Monde.Direction_Balle = (0, -1);
         if (Touche == 'D') Monde.Direction_Balle = (1, 0);
         if (Touche == 'Q') Monde.Direction_Balle = (-1, 0);

         // Options
         if (Touche == 'N') Monde.Change_Param_Son();
         if (Touche == 'M') Monde.Change_Param_Pos_Souris();
         if (Touche == 'P') Monde.Basculer_Pause();
         if (Touche == 'R') Monde.Reinitialiser();
         if (Touche == 'C') Monde.Basculer_Camera();
         if (Touche == 'H') Afficher_Aide = !Afficher_Aide;

         // Sauvegarde / chargement
         if (Touche == 'Y') Monde.Save("DataGame.json");
         if (Touche == 'T') Monde.Charge("DataGame.json");

         //fortement recommandé
         FG.PostRedisplay();
      }

      //======================================================================
      static void Gestion_Clavier_Relache(byte P_Touche, int P_X, int P_Y)
      {
      }

      //==================================================================================
      static void Gestion_Bouton_Souris(int P_Bouton, int P_Etat, int P_X, int P_Y)
      {
         //fortement recommandé
         FG.PostRedisplay();
      }

      //====================================================================
      static void Gestion_Molette(int P_Molette, int P_Sens, int P_X, int P_Y)
      {
         if (P_Sens == 1) Monde.Change_Param_Qualite(false, true);
         if (P_Sens == -1) Monde.Change_Param_Qualite(true, false);
      }

      //====================================================================
      static void Gestion_Souris_Libre(int P_X, int P_Y)
      {
         Monde.Get_Pos_Souris(P_X, P_Y);
      }

      //====================================================================
      static void Gestion_Souris_Clique(int P_X, int P_Y)
      {
      }
   }
}
