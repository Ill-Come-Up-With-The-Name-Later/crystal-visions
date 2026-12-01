using UnityEngine;
using UnityEngine.Pool;

public class DamageNumberPool : MonoBehaviour
{
    [SerializeField]
    private DamageNumber _damageNumber;
    
    private ObjectPool<DamageNumber> _pool;

    void Awake()
    {
        _pool = new ObjectPool<DamageNumber>(
            createFunc: CreateDamageNumber,
            actionOnGet: OnGetDamageNumber,
            actionOnRelease: OnReleaseDamageNumber,
            actionOnDestroy: OnDestroyDamageNumber,
            collectionCheck: true,
            defaultCapacity: 20,
            maxSize: 50);
    }

    DamageNumber CreateDamageNumber()
    {
        DamageNumber damageNumber = Instantiate(_damageNumber);
        damageNumber.gameObject.SetActive(false);
        return damageNumber;
    }
    
    void OnGetDamageNumber(DamageNumber number)
    {
        number.gameObject.SetActive(true);
    }

    void OnReleaseDamageNumber(DamageNumber number)
    {
        number.gameObject.SetActive(false);
    }

    void OnDestroyDamageNumber(DamageNumber number)
    {
        Destroy(number.gameObject);
    }
    
    public DamageNumber Get() => _pool.Get();
    public void Release(DamageNumber number) => _pool.Release(number);
}