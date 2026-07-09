using System;
using OpenGLDotNet;

namespace BASE_OPEN_GL
{
  // Ennemi : patrouille sur la carte et pourchasse le joueur.
  // Le toucher = GAME OVER.
  class C_ENNEMI : C_OBJETS_GRAPHIQUE
  {
    new public int Code = 6;

    public int Nombre = 3; // écrasé par la configuration JSON

    //.............................

    public override void Afficher(int P_Qualite)
    {
      // Cube rouge qui tournoie sur lui-même avec une pulsation menaçante
      double Angle = (Temps_Animation * 140.0) % 360.0;
      double Pulsation = 0.60 + 0.06 * Math.Sin(Temps_Animation * 8.0);

      GL.Rotated(Angle, 0, 0, 1);
      GL.Scaled(Pulsation, Pulsation, Pulsation);
      GL.Color3d(0.90, 0.12, 0.10); // rouge danger
      FG.SolidCube(1);
    }
  }
}
