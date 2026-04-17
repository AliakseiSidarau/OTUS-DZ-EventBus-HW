
using Code.UI;

namespace Code.Gameplay.Signals
{
  public struct AttackEnemySignal
  {
    public UnitView Attacker;
    public UnitView Target;
  }
}