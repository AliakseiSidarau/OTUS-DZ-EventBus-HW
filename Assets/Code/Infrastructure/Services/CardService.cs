using System;
using Code.Gameplay.Signals;
using Code.Infrastructure.Services.EventBus;
using Code.UI;
using Zenject;

namespace Code.Infrastructure.Services
{
    public class CardService: IInitializable, IDisposable
    {
        private readonly IEventBus _eventBus;
        private UnitView _selected;

        public CardService(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }
        
        public void Initialize()
        {
            _eventBus.Subscribe<UnitClickedSignal>(OnClicked);
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<UnitClickedSignal>(OnClicked);
        }
        
        private void OnClicked(UnitClickedSignal signal)
        {
            if (_selected == null)
            {
                _selected = signal.Unit;

                _eventBus.RaiseEvent(new UnitSelectedSignal
                {
                    Unit = _selected
                });

                return;
            }

            if (_selected == signal.Unit)
            {
                _eventBus.RaiseEvent(new UnitUnselectedSignal
                {
                    Unit = _selected
                });

                _selected = null;
                return;
            }

            if (_selected.Side == signal.Unit.Side)
            {
                _eventBus.RaiseEvent(new UnitUnselectedSignal { Unit = _selected });

                _selected = signal.Unit;

                _eventBus.RaiseEvent(new UnitSelectedSignal { Unit = _selected });

                return;
            }
            
            _eventBus.RaiseEvent(new AttackEnemySignal
            {
                Attacker = _selected,
                Target = signal.Unit
            });
            
            Kill(signal.Unit);

            _selected = null;
        }

        private void Kill(UnitView target)
        {
            _eventBus.RaiseEvent(new UnitDiedSignal
            {
                Unit = target
            });
        }
    }
}