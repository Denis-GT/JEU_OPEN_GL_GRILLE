using System;
using OpenGLDotNet;

namespace BASE_OPEN_GL
{
  // Donut "avarié" : marcher dessus fait perdre des points
  class C_MALUS : C_OBJETS_GRAPHIQUE
  {
    new public int Code = 5;

    public int Nombre = 6; // écrasé par la configuration JSON

    public int Penalite = 3; // points perdus

    //.............................

    public override void Afficher(int P_Qualite)
    {
      // Tourne à l'envers en tanguant : il a l'air "malade"
      double Angle = (-Temps_Animation * C_CONSOMMABLE.Vitesse_Rotation) % 360.0;
      double Tangage = 20.0 * Math.Sin(Temps_Animation * 3.0);

      GL.Rotated(Tangage, 1, 0, 0);
      GL.Rotated(Angle, 0, 1, 0);
      GL.Color3d(0.55, 0.15, 0.65); // violet toxique
      FG.SolidTorus(0.10, 0.28, 10, P_Qualite);
    }
  }
}
