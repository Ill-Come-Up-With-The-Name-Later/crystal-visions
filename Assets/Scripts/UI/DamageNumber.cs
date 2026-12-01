using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] 
    private TextMeshPro _text;
    
    [SerializeField] 
    private float _floatSpeed = 1.5f;
    
    [SerializeField] 
    private float _fadeDuration = 0.8f;

    [SerializeField]
    private float _timer;
    
    [SerializeField]
    private Color _startColor;

    public void Setup(float damageAmount, Vector3 position)
    {
        transform.position = position;
        _text.text = $"{damageAmount:F0}";
        _text.color = Color.white;
        
        _startColor = _text.color;
        _timer = _fadeDuration;
    }

    private void Update()
    {
        transform.position += Vector3.up * _floatSpeed * Time.deltaTime;
        
        Vector3 away = transform.position - GameManager.Instance.Player.transform.position;
        transform.rotation = Quaternion.LookRotation(away);
        
        _timer -= Time.deltaTime;
        float alpha = Mathf.Clamp01(_timer / _fadeDuration);
        _text.color = new Color(_startColor.r, _startColor.g, _startColor.b, alpha);

        if (_timer <= 0f)
            Destroy(gameObject);
    }
}