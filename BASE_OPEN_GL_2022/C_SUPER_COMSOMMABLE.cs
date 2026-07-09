using System;
using OpenGLDotNet;

namespace BASE_OPEN_GL
{
  class C_SUPER_COMSOMMABLE : C_OBJETS_GRAPHIQUE
  {
    new public int Code = 4;

    public int Nombre = 1; // écrasé par la configuration JSON

    //.............................

    public override void Afficher(int P_Qualite)
    {
      // Plus rapide que le donut normal + pulsation dorée pour attirer l'oeil
      double Angle = (Temps_Animation * C_CONSOMMABLE.Vitesse_Rotation * 1.6) % 360.0;
      double Pulsation = 1.0 + 0.15 * Math.Sin(Temps_Animation * 5.0);

      GL.Rotated(Angle, 0, 1, 0);
      GL.Scaled(Pulsation, Pulsation, Pulsation);
      GL.Color3d(1.0, 0.84, 0.10); // or
      FG.SolidTorus(0.13, 0.34, 12, P_Qualite);
    }
  }
}
