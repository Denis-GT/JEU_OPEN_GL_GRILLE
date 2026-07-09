using System.Diagnostics;

namespace BASE_OPEN_GL
{
  abstract class C_OBJETS_GRAPHIQUE
  {
    public int Code;

    // Chrono partagé par tous les objets pour les animations (rotation, pulsation, ...) :
    // basé sur le temps réel, donc indépendant du nombre d'images par seconde.
    protected static readonly Stopwatch Chrono_Animation = Stopwatch.StartNew();

    protected static double Temps_Animation
    {
      get { return Chrono_Animation.ElapsedMilliseconds / 1000.0; }
    }

    //................................

    public abstract void Afficher(int P_Qualite);
  }
}
