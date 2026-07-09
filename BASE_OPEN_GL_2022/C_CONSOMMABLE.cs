using System;
using OpenGLDotNet;

namespace BASE_OPEN_GL
{
  class C_CONSOMMABLE : C_OBJETS_GRAPHIQUE
  {
    new public int Code = 3;

    public int Nombre = 30; // écrasé par la configuration JSON

    // Vitesse de rotation des donuts en degrés/seconde (configurable via le JSON)
    public static double Vitesse_Rotation = 90.0;

    //.............................

    public override void Afficher(int P_Qualite)
    {
      double Angle = (Temps_Animation * Vitesse_Rotation) % 360.0;
      GL.Rotated(Angle, 0, 1, 0); // rotation du donut sur lui-même (axe vertical)
      GL.Color3d(0.85, 0.55, 0.20); // caramel
      FG.SolidTorus(0.12, 0.30, 10, P_Qualite);
    }
  }
}
