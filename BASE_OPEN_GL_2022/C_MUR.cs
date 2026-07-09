using System;
using OpenGLDotNet;

namespace BASE_OPEN_GL
{
  class C_MUR : C_OBJETS_GRAPHIQUE
  {
    new public int Code = 1;

    public int X;
    public int Y;
    public bool Bordure; // les murs d'enceinte sont plus sombres que les murs intérieurs

    //........................

    public override void Afficher(int P_Qualite)
    {
      if (Bordure) {
        GL.Color3d(0.16, 0.24, 0.42);
      } else {
        // Légère variation de teinte selon la position pour casser la monotonie
        double Variation = ((X * 31 + Y * 17) % 3) * 0.035;
        GL.Color3d(0.22 + Variation, 0.30 + Variation, 0.50 + Variation);
      }
      // 0.98 : un très léger espace entre les cubes dessine des joints
      FG.SolidCube(0.98);
    }
  }
}
