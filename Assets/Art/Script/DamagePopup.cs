using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public float moveSpeed = 80f;
    public float lifeTime = 1f;

    private TextMeshProUGUI text;
    private CanvasGroup canvasGroup;
    private float timer;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(int damage, DamageType type)
    {
        text.text = damage.ToString();

        if (type == DamageType.Player)
            text.color = Color.red;
        else
            text.color = Color.white;

        timer = lifeTime;
    }

    public void SetupText(string value, Color color)
    {
        text.text = value;
        text.color = color;
        timer = lifeTime;
    }

    private void Update()
    {
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        timer -= Time.deltaTime;

        if (timer <= 0f)
            Destroy(gameObject);
    }
}
