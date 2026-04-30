using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
    [Header("�÷��̾� �̵� �ӵ�")]
    [Range(1f, 10f)]
    public float moveSpeed = 7f;

    CharacterController cc;

    float gravity = -20f;
    [SerializeField]
    float yVelocity = 0;

    [Header("�÷��̾� ����")]
    public float jumpPower = 10f;
    [Space(10f)]
    [HideInInspector]
    public bool isJumping = false;

    [Header("�÷��̾� ü��")]
    public int hp = 20;
    int maxHp = 20;
    public Slider hpSlider;
    public GameObject hitEffect;

    [Header("저체력 이펙트")]
    public Image lowHealthOverlay;
    public float blinkSpeed = 2f;
    public float maxOverlayAlpha = 0.65f;

    Animator anim;

    static readonly float lowHealthThreshold = 0.15f;

    private void Start()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (GameManager.gm.gState != GameManager.GameState.Run)
            return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 dir = new Vector3(h, 0, v);

        dir = dir.normalized;
        anim.SetFloat("MoveMotion", dir.magnitude);

        dir = Camera.main.transform.TransformDirection(dir);

        if (isJumping && cc.collisionFlags == CollisionFlags.Below)
        {
            isJumping = false;
            yVelocity = 0;
        }

        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            yVelocity = jumpPower;
            isJumping = true;
        }

        yVelocity += gravity * Time.deltaTime;
        dir.y = yVelocity;

        cc.Move(dir * moveSpeed * Time.deltaTime);

        UpdateLowHealthOverlay();
    }

    void UpdateLowHealthOverlay()
    {
        if (lowHealthOverlay == null) return;

        bool isLowHealth = hp > 0 && (float)hp / maxHp <= lowHealthThreshold;

        if (isLowHealth)
        {
            if (!lowHealthOverlay.gameObject.activeSelf)
                lowHealthOverlay.gameObject.SetActive(true);

            float alpha = Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed)) * maxOverlayAlpha;
            Color c = lowHealthOverlay.color;
            c.a = alpha;
            lowHealthOverlay.color = c;
        }
        else
        {
            if (lowHealthOverlay.gameObject.activeSelf)
                lowHealthOverlay.gameObject.SetActive(false);
        }
    }

    public void DamageAction(int damage)
    {
        hp -= damage;

        hpSlider.value = (float)hp / (float)maxHp;

        if (hp > 0)
        {
            StartCoroutine(PlayHitEffect());
        }
    }

    IEnumerator PlayHitEffect()
    {
        hitEffect.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        hitEffect.SetActive(false);
    }
}
