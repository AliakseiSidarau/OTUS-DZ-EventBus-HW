using System;
using Code.Gameplay;
using Code.Gameplay.Signals;
using Code.Infrastructure.Services.Audio;
using Code.Infrastructure.Services.EventBus;
using Code.Infrastructure.Services.Input;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Code.UI
{
  public sealed class UnitView : MonoBehaviour
  {
    [SerializeField] private Image heroImage;
    [SerializeField] private TMP_Text stats;
    [SerializeField] private Button button;
    
    [Header("Active")] 
    [SerializeField, Space] private Image activeImage;
    [SerializeField] private Sprite activeIcon;
    [SerializeField] private Sprite inactiveIcon;
    [SerializeField] private GameObject activeBlur;
    
    [Header("Attack")] 
    [SerializeField] private RectTransform center;
    [SerializeField] private float forwardDuration = 0.2f;
    [SerializeField] private AnimationCurve attackCurve;
    [SerializeField] private AnimationCurve scaleCurve;
    [SerializeField] private float backDuration = 0.5f;
    [SerializeField] private AudioClip punchSFX;
    [SerializeField] private UnitSide side;

    public UnitSide Side => side;

    private Sequence attackAnimation;
    private AudioPlayer audioPlayer;
    private IInputService _input;

    [Inject] private IEventBus _eventBus;

    private void Awake()
    {
      button.onClick.AddListener(OnClick);
    }

    private void Start()
    {
      audioPlayer = AudioPlayer.Instance;
    }

    private void OnClick()
    {
      _eventBus.RaiseEvent(new UnitClickedSignal
      {
        Unit = this
      });
    }

    private void OnEnable()
    {
      _eventBus.Subscribe<UnitSelectedSignal>(OnSelected);
      _eventBus.Subscribe<UnitUnselectedSignal>(OnUnselected);
      _eventBus.Subscribe<AttackEnemySignal>(OnAttack);
      _eventBus.Subscribe<UnitDiedSignal>(OnDied);
    }

    private void OnDisable()
    {
      _eventBus.Unsubscribe<UnitSelectedSignal>(OnSelected);
      _eventBus.Unsubscribe<UnitUnselectedSignal>(OnUnselected);
      _eventBus.Unsubscribe<AttackEnemySignal>(OnAttack);
      _eventBus.Unsubscribe<UnitDiedSignal>(OnDied);
    }
    
    private void OnSelected(UnitSelectedSignal signal)
    {
      if (signal.Unit == this)
      {
        SetActive(true);
      }
    }
    
    private void OnUnselected(UnitUnselectedSignal signal)
    {
      if (signal.Unit == this)
      {
        SetActive(false);
      }
    }
    
    private async void OnAttack(AttackEnemySignal signal)
    {
      if (signal.Attacker == this)
      {
        await AnimateAttack(signal.Target);
      }
    }
    
    private void OnDied(UnitDiedSignal signal)
    {
      if (signal.Unit == this)
      {
        gameObject.SetActive(false);
      }
    }
    
    public void SetIcon(Sprite icon)
    {
      heroImage.sprite = icon;
    }

    public void SetStats(string stats)
    {
      this.stats.text = stats;
    }

    public void SetActive(bool isActive)
    {
      Debug.Log("UnitView Unselect");
      activeImage.sprite = isActive ? activeIcon : inactiveIcon;
      activeBlur.SetActive(isActive);
    }

    public UniTask AnimateAttack(UnitView target)
    {
      if (attackAnimation != null)
      {
        return UniTask.CompletedTask;
      }

      UniTaskCompletionSource tcs = new UniTaskCompletionSource();

      Vector3 sourcePosition = center.position;
      Vector3 targetPosition = target.center.position;

      attackAnimation = DOTween
        .Sequence()
        .Append(center.DOMove(targetPosition, forwardDuration).SetEase(attackCurve))
        .Join(center.DOScale(1.25f, forwardDuration).SetEase(scaleCurve))
        .AppendCallback(() => audioPlayer.PlaySound(punchSFX))
        .Append(center.DOMove(sourcePosition, backDuration))
        .Join(center.DOScale(1, backDuration))
        .OnComplete(() =>
        {
          attackAnimation = null;
          tcs.TrySetResult();
        });

      return tcs.Task;
    }
  }
}